using System.Globalization;
using System.Text.Json;
using SpendLog.Models;
using SpendLog.Services.Implementations;
using SpendLog.Services.Interfaces;
using Xunit;

namespace SpendLog.Tests;

public class MockStorageService : IStorageService
{
    private readonly Dictionary<string, object> _store = new();

    public ValueTask<T?> GetItemAsync<T>(string key)
    {
        if (_store.TryGetValue(key, out var val))
        {
            if (val is T typedVal)
                return ValueTask.FromResult<T?>(typedVal);
            var json = JsonSerializer.Serialize(val);
            return ValueTask.FromResult(JsonSerializer.Deserialize<T>(json));
        }
        return ValueTask.FromResult<T?>(default);
    }

    public ValueTask SetItemAsync<T>(string key, T value)
    {
        _store[key] = value!;
        return ValueTask.CompletedTask;
    }

    public ValueTask RemoveItemAsync(string key)
    {
        _store.Remove(key);
        return ValueTask.CompletedTask;
    }

    public ValueTask ClearAsync()
    {
        _store.Clear();
        return ValueTask.CompletedTask;
    }

    public ValueTask<bool> HasKeyAsync(string key)
    {
        return ValueTask.FromResult(_store.ContainsKey(key));
    }
}

public class ExportImportTests
{
    [Fact]
    public async Task ExportAndImportJson_PreservesCompleteVaultData()
    {
        // Arrange
        var storage = new MockStorageService();
        var catService = new CategoryService(storage);
        var expenseService = new ExpenseService(storage, catService);
        var budgetService = new BudgetService(storage);
        var exportImportService = new ExportImportService(expenseService, catService, budgetService, storage);

        // Pre-populate data
        var cat = await catService.SaveCategoryAsync(new ExpenseCategory { Name = "Coffee", Icon = "☕", Color = "#f59e0b" });
        var expense = await expenseService.AddExpenseAsync(new ExpenseItem
        {
            Amount = 6.50m,
            Title = "Espresso Macchiato",
            CategoryId = cat.Id,
            Date = new DateTime(2026, 8, 15),
            PaymentMethod = "Apple Pay"
        });

        // Act: Export to JSON
        var json = await exportImportService.ExportToJsonAsync();
        Assert.False(string.IsNullOrWhiteSpace(json));
        Assert.Contains("Espresso Macchiato", json);
        Assert.Contains("Coffee", json);

        // Reset storage & Re-import
        await storage.ClearAsync();
        var emptyExpenses = await expenseService.GetAllExpensesAsync();
        Assert.NotEqual("Espresso Macchiato", emptyExpenses.FirstOrDefault(e => e.Title == "Espresso Macchiato")?.Title);

        var importSuccess = await exportImportService.ImportFromJsonAsync(json, merge: false);

        // Assert
        Assert.True(importSuccess);
        var restoredExpenses = await expenseService.GetAllExpensesAsync();
        var found = restoredExpenses.FirstOrDefault(e => e.Title == "Espresso Macchiato");
        Assert.NotNull(found);
        Assert.Equal(6.50m, found.Amount);
    }

    [Fact]
    public async Task ImportCsv_ParsesValidAndQuotedLinesProperly()
    {
        // Arrange
        var storage = new MockStorageService();
        var catService = new CategoryService(storage);
        var expenseService = new ExpenseService(storage, catService);
        var budgetService = new BudgetService(storage);
        var exportImportService = new ExportImportService(expenseService, catService, budgetService, storage);

        var csv = @"Date,Category,Title,Amount,PaymentMethod,Tags,Notes,IsRecurring
2026-08-01,Groceries,""Trader Joe's, Market"",85.50,Card,food;organic,""Weekly groceries, fresh fruit"",false
2026-08-02,Transport,Metro Card,30.00,Apple Pay,commute,,true";

        // Act
        var count = await exportImportService.ImportFromCsvAsync(csv);

        // Assert
        Assert.Equal(2, count);
        var all = await expenseService.GetAllExpensesAsync();
        var tj = all.FirstOrDefault(e => e.Title.Contains("Trader Joe's"));
        Assert.NotNull(tj);
        Assert.Equal(85.50m, tj.Amount);
        Assert.Equal("Groceries", tj.CategoryName);
    }
}
