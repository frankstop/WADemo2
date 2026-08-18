using SpendLog.Models;
using SpendLog.Services.Interfaces;

namespace SpendLog.Services.Implementations;

public class ExpenseService : IExpenseService
{
    private const string StorageKey = "spendlog_expenses_v1";
    private readonly IStorageService _storageService;
    private readonly ICategoryService _categoryService;

    public ExpenseService(IStorageService storageService, ICategoryService categoryService)
    {
        _storageService = storageService;
        _categoryService = categoryService;
    }

    public async Task<List<ExpenseItem>> GetAllExpensesAsync()
    {
        var list = await _storageService.GetItemAsync<List<ExpenseItem>>(StorageKey);
        if (list == null)
        {
            list = GenerateInitialSampleData();
            await _storageService.SetItemAsync(StorageKey, list);
        }
        return list.OrderByDescending(e => e.Date).ThenByDescending(e => e.CreatedAt).ToList();
    }

    public async Task<List<ExpenseItem>> GetExpensesForMonthAsync(int year, int month)
    {
        var all = await GetAllExpensesAsync();
        return all
            .Where(e => e.Date.Year == year && e.Date.Month == month)
            .OrderByDescending(e => e.Date)
            .ThenByDescending(e => e.CreatedAt)
            .ToList();
    }

    public async Task<List<ExpenseItem>> GetExpensesByDateRangeAsync(DateTime startDate, DateTime endDate)
    {
        var all = await GetAllExpensesAsync();
        return all
            .Where(e => e.Date.Date >= startDate.Date && e.Date.Date <= endDate.Date)
            .OrderByDescending(e => e.Date)
            .ThenByDescending(e => e.CreatedAt)
            .ToList();
    }

    public async Task<ExpenseItem?> GetExpenseByIdAsync(string id)
    {
        var all = await GetAllExpensesAsync();
        return all.FirstOrDefault(e => e.Id == id);
    }

    public async Task<ExpenseItem> AddExpenseAsync(ExpenseItem item)
    {
        var all = await GetAllExpensesAsync();
        if (string.IsNullOrWhiteSpace(item.Id))
        {
            item.Id = Guid.NewGuid().ToString("N");
        }

        // Fill category details if not present
        if (!string.IsNullOrWhiteSpace(item.CategoryId))
        {
            var cat = await _categoryService.GetCategoryByIdAsync(item.CategoryId);
            if (cat != null)
            {
                item.CategoryName = cat.Name;
                item.CategoryColor = cat.Color;
                item.CategoryIcon = cat.Icon;
            }
        }

        all.Insert(0, item);
        await _storageService.SetItemAsync(StorageKey, all);
        return item;
    }

    public async Task<ExpenseItem> UpdateExpenseAsync(ExpenseItem item)
    {
        var all = await GetAllExpensesAsync();
        var index = all.FindIndex(e => e.Id == item.Id);
        if (index >= 0)
        {
            // Sync category metadata
            if (!string.IsNullOrWhiteSpace(item.CategoryId))
            {
                var cat = await _categoryService.GetCategoryByIdAsync(item.CategoryId);
                if (cat != null)
                {
                    item.CategoryName = cat.Name;
                    item.CategoryColor = cat.Color;
                    item.CategoryIcon = cat.Icon;
                }
            }

            all[index] = item;
            await _storageService.SetItemAsync(StorageKey, all);
        }
        return item;
    }

    public async Task<bool> DeleteExpenseAsync(string id)
    {
        var all = await GetAllExpensesAsync();
        var item = all.FirstOrDefault(e => e.Id == id);
        if (item == null) return false;

        all.Remove(item);
        await _storageService.SetItemAsync(StorageKey, all);
        return true;
    }

    public async Task<SpendingSummary> GetSpendingSummaryAsync(int year, int month, decimal budgetCeiling)
    {
        var monthlyExpenses = await GetExpensesForMonthAsync(year, month);
        var categories = await _categoryService.GetCategoriesAsync();

        var totalDays = DateTime.DaysInMonth(year, month);
        var isCurrentMonth = DateTime.Today.Year == year && DateTime.Today.Month == month;
        var daysElapsed = isCurrentMonth ? Math.Min(DateTime.Today.Day, totalDays) : totalDays;

        var totalSpent = monthlyExpenses.Sum(e => e.Amount);

        // Category breakdown
        var categorySummaries = new List<CategorySpendSummary>();
        var groupedByCategory = monthlyExpenses.GroupBy(e => e.CategoryId).ToDictionary(g => g.Key, g => g.ToList());

        foreach (var cat in categories)
        {
            if (groupedByCategory.TryGetValue(cat.Id, out var items))
            {
                var catTotal = items.Sum(i => i.Amount);
                categorySummaries.Add(new CategorySpendSummary
                {
                    CategoryId = cat.Id,
                    Name = cat.Name,
                    Icon = cat.Icon,
                    Color = cat.Color,
                    TotalAmount = catTotal,
                    Percentage = totalSpent > 0 ? (catTotal / totalSpent) * 100m : 0m,
                    BudgetCap = cat.MonthlyBudgetCap,
                    TransactionCount = items.Count
                });
            }
        }

        // Daily breakdown for trend charts
        var dailySummaries = new List<DailySpendSummary>();
        for (int day = 1; day <= totalDays; day++)
        {
            var date = new DateTime(year, month, day);
            var dayItems = monthlyExpenses.Where(e => e.Date.Date == date.Date).ToList();
            dailySummaries.Add(new DailySpendSummary
            {
                Date = date,
                DayLabel = day.ToString(),
                Amount = dayItems.Sum(e => e.Amount),
                TransactionCount = dayItems.Count,
                IsToday = isCurrentMonth && day == DateTime.Today.Day
            });
        }

        return new SpendingSummary
        {
            MonthYear = $"{year:D4}-{month:D2}",
            TotalSpent = totalSpent,
            MonthlyBudget = budgetCeiling,
            TotalDaysInMonth = totalDays,
            DaysElapsed = daysElapsed,
            CategorySummaries = categorySummaries.OrderByDescending(c => c.TotalAmount).ToList(),
            DailyExpenses = dailySummaries,
            TotalTransactions = monthlyExpenses.Count
        };
    }

    private static List<ExpenseItem> GenerateInitialSampleData()
    {
        var today = DateTime.Today;
        return new List<ExpenseItem>
        {
            new() { Amount = 124.50m, CategoryId = "cat_groceries", CategoryName = "Groceries", CategoryIcon = "🛒", CategoryColor = "#10b981", Title = "Weekly Organic Groceries", Date = today.AddDays(-1), PaymentMethod = "Apple Pay" },
            new() { Amount = 42.00m, CategoryId = "cat_dining", CategoryName = "Dining & Coffee", CategoryIcon = "☕", CategoryColor = "#f59e0b", Title = "Artisan Cafe Brunch", Date = today, PaymentMethod = "Card" },
            new() { Amount = 65.00m, CategoryId = "cat_transit", CategoryName = "Transit & Fuel", CategoryIcon = "🚗", CategoryColor = "#3b82f6", Title = "EV Supercharging & Fuel", Date = today.AddDays(-3), PaymentMethod = "Card" },
            new() { Amount = 19.99m, CategoryId = "cat_tech", CategoryName = "Tech & Subscriptions", CategoryIcon = "💻", CategoryColor = "#8b5cf6", Title = "Cloud Storage & Dev Tools", Date = today.AddDays(-5), PaymentMethod = "Transfer", IsRecurring = true },
            new() { Amount = 85.20m, CategoryId = "cat_utilities", CategoryName = "Utilities & Bills", CategoryIcon = "⚡", CategoryColor = "#06b6d4", Title = "High-speed Fiber Internet", Date = today.AddDays(-7), PaymentMethod = "Direct Debit", IsRecurring = true },
            new() { Amount = 34.50m, CategoryId = "cat_entertainment", CategoryName = "Entertainment", CategoryIcon = "🎬", CategoryColor = "#ec4899", Title = "Cinema Tickets & Popcorn", Date = today.AddDays(-8), PaymentMethod = "Apple Pay" },
            new() { Amount = 950.00m, CategoryId = "cat_housing", CategoryName = "Housing & Rent", CategoryIcon = "🏠", CategoryColor = "#6366f1", Title = "Monthly Apartment Rent Share", Date = new DateTime(today.Year, today.Month, 1), PaymentMethod = "Transfer", IsRecurring = true }
        };
    }
}
