using System.Globalization;
using System.Text;
using System.Text.Json;
using SpendLog.Models;
using SpendLog.Services.Interfaces;

namespace SpendLog.Services.Implementations;

public class ExportImportService : IExportImportService
{
    private readonly IExpenseService _expenseService;
    private readonly ICategoryService _categoryService;
    private readonly IBudgetService _budgetService;
    private readonly IStorageService _storageService;

    private static readonly JsonSerializerOptions IndentedJsonOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    public ExportImportService(
        IExpenseService expenseService,
        ICategoryService categoryService,
        IBudgetService budgetService,
        IStorageService storageService)
    {
        _expenseService = expenseService;
        _categoryService = categoryService;
        _budgetService = budgetService;
        _storageService = storageService;
    }

    public async Task<string> ExportToJsonAsync()
    {
        var settings = await _budgetService.GetSettingsAsync();
        var categories = await _categoryService.GetCategoriesAsync();
        var expenses = await _expenseService.GetAllExpensesAsync();
        var budgets = await _storageService.GetItemAsync<List<MonthlyBudget>>("spendlog_budgets_v1") ?? new();
        var subscriptions = await _budgetService.GetSubscriptionsAsync();

        var package = new BackupDataPackage
        {
            SchemaVersion = 1,
            ExportedAt = DateTime.UtcNow,
            AppVersion = "1.0.0",
            Settings = settings,
            Categories = categories,
            Expenses = expenses,
            Budgets = budgets,
            Subscriptions = subscriptions
        };

        return JsonSerializer.Serialize(package, IndentedJsonOptions);
    }

    public async Task<string> ExportToCsvAsync()
    {
        var expenses = await _expenseService.GetAllExpensesAsync();
        var sb = new StringBuilder();
        sb.AppendLine("Date,Category,Title,Amount,PaymentMethod,Tags,Notes,IsRecurring");

        foreach (var item in expenses)
        {
            var dateStr = item.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            var cat = EscapeCsv(item.CategoryName);
            var title = EscapeCsv(item.Title);
            var amountStr = item.Amount.ToString("F2", CultureInfo.InvariantCulture);
            var payment = EscapeCsv(item.PaymentMethod);
            var tags = EscapeCsv(string.Join(";", item.Tags));
            var notes = EscapeCsv(item.Notes ?? string.Empty);
            var recurring = item.IsRecurring ? "true" : "false";

            sb.AppendLine($"{dateStr},{cat},{title},{amountStr},{payment},{tags},{notes},{recurring}");
        }

        return sb.ToString();
    }

    public async Task<bool> ImportFromJsonAsync(string jsonContent, bool merge)
    {
        if (string.IsNullOrWhiteSpace(jsonContent))
            return false;

        try
        {
            var package = JsonSerializer.Deserialize<BackupDataPackage>(jsonContent, IndentedJsonOptions);
            if (package == null)
                return false;

            if (package.Settings != null)
            {
                await _budgetService.SaveSettingsAsync(package.Settings);
            }

            if (package.Categories != null && package.Categories.Count > 0)
            {
                if (merge)
                {
                    var existingCats = await _categoryService.GetCategoriesAsync();
                    foreach (var c in package.Categories)
                    {
                        if (!existingCats.Any(x => x.Id == c.Id || string.Equals(x.Name, c.Name, StringComparison.OrdinalIgnoreCase)))
                        {
                            await _categoryService.SaveCategoryAsync(c);
                        }
                    }
                }
                else
                {
                    await _storageService.SetItemAsync("spendlog_categories_v1", package.Categories);
                }
            }

            if (package.Expenses != null)
            {
                if (merge)
                {
                    var existing = await _expenseService.GetAllExpensesAsync();
                    var existingIds = existing.Select(e => e.Id).ToHashSet();
                    foreach (var exp in package.Expenses)
                    {
                        if (!existingIds.Contains(exp.Id))
                        {
                            await _expenseService.AddExpenseAsync(exp);
                        }
                    }
                }
                else
                {
                    await _storageService.SetItemAsync("spendlog_expenses_v1", package.Expenses);
                }
            }

            if (package.Budgets != null && package.Budgets.Count > 0)
            {
                await _storageService.SetItemAsync("spendlog_budgets_v1", package.Budgets);
            }

            if (package.Subscriptions != null && package.Subscriptions.Count > 0)
            {
                await _storageService.SetItemAsync("spendlog_subscriptions_v1", package.Subscriptions);
            }

            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"JSON import error: {ex.Message}");
            return false;
        }
    }

    public async Task<int> ImportFromCsvAsync(string csvContent)
    {
        if (string.IsNullOrWhiteSpace(csvContent))
            return 0;

        var categories = await _categoryService.GetCategoriesAsync();
        var catLookup = categories.ToDictionary(c => c.Name.ToLowerInvariant(), c => c);
        var lines = csvContent.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.RemoveEmptyEntries);

        int importedCount = 0;
        bool isFirstLine = true;

        foreach (var rawLine in lines)
        {
            var line = rawLine.Trim();
            if (string.IsNullOrWhiteSpace(line)) continue;

            if (isFirstLine && (line.StartsWith("Date", StringComparison.OrdinalIgnoreCase) || line.Contains(",")))
            {
                isFirstLine = false;
                if (line.StartsWith("Date", StringComparison.OrdinalIgnoreCase))
                    continue;
            }

            var parts = ParseCsvLine(line);
            if (parts.Count < 4) continue;

            // 0: Date, 1: Category, 2: Title, 3: Amount, 4: PaymentMethod, 5: Tags, 6: Notes, 7: IsRecurring
            if (!DateTime.TryParse(parts[0], CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
            {
                if (!DateTime.TryParse(parts[0], out date))
                {
                    date = DateTime.Today;
                }
            }

            var catName = parts[1].Trim();
            var title = parts[2].Trim();
            if (!decimal.TryParse(parts[3], NumberStyles.Any, CultureInfo.InvariantCulture, out var amount))
            {
                if (!decimal.TryParse(parts[3], NumberStyles.Any, CultureInfo.CurrentCulture, out amount))
                {
                    continue;
                }
            }

            var payment = parts.Count > 4 ? parts[4].Trim() : "Card";
            var tagsRaw = parts.Count > 5 ? parts[5].Trim() : "";
            var notes = parts.Count > 6 ? parts[6].Trim() : "";
            var isRec = parts.Count > 7 && (parts[7].Equals("true", StringComparison.OrdinalIgnoreCase) || parts[7] == "1");

            // Find or create category
            ExpenseCategory cat;
            if (catLookup.TryGetValue(catName.ToLowerInvariant(), out var foundCat))
            {
                cat = foundCat;
            }
            else
            {
                cat = new ExpenseCategory
                {
                    Id = Guid.NewGuid().ToString("N"),
                    Name = string.IsNullOrWhiteSpace(catName) ? "General" : catName,
                    Color = "#6366f1",
                    Icon = "💳"
                };
                cat = await _categoryService.SaveCategoryAsync(cat);
                catLookup[cat.Name.ToLowerInvariant()] = cat;
            }

            var item = new ExpenseItem
            {
                Id = Guid.NewGuid().ToString("N"),
                Date = date,
                Amount = Math.Abs(amount),
                Title = string.IsNullOrWhiteSpace(title) ? "Expense" : title,
                CategoryId = cat.Id,
                CategoryName = cat.Name,
                CategoryColor = cat.Color,
                CategoryIcon = cat.Icon,
                PaymentMethod = string.IsNullOrWhiteSpace(payment) ? "Card" : payment,
                Notes = notes,
                IsRecurring = isRec,
                Tags = string.IsNullOrWhiteSpace(tagsRaw)
                    ? new List<string>()
                    : tagsRaw.Split(';', StringSplitOptions.RemoveEmptyEntries).Select(t => t.Trim()).ToList(),
                CreatedAt = DateTime.UtcNow
            };

            await _expenseService.AddExpenseAsync(item);
            importedCount++;
        }

        return importedCount;
    }

    private static string EscapeCsv(string value)
    {
        if (string.IsNullOrEmpty(value)) return "";
        if (value.Contains(",") || value.Contains("\"") || value.Contains("\n") || value.Contains("\r"))
        {
            return $"\"{value.Replace("\"", "\"\"")}\"";
        }
        return value;
    }

    private static List<string> ParseCsvLine(string line)
    {
        var results = new List<string>();
        bool inQuotes = false;
        var current = new StringBuilder();

        for (int i = 0; i < line.Length; i++)
        {
            char c = line[i];
            if (c == '\"')
            {
                if (inQuotes && i + 1 < line.Length && line[i + 1] == '\"')
                {
                    current.Append('\"');
                    i++;
                }
                else
                {
                    inQuotes = !inQuotes;
                }
            }
            else if (c == ',' && !inQuotes)
            {
                results.Add(current.ToString());
                current.Clear();
            }
            else
            {
                current.Append(c);
            }
        }
        results.Add(current.ToString());
        return results;
    }
}
