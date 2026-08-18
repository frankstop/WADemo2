using SpendLog.Models;
using SpendLog.Services.Interfaces;

namespace SpendLog.Services.Implementations;

public class CategoryService : ICategoryService
{
    private const string StorageKey = "spendlog_categories_v1";
    private readonly IStorageService _storageService;

    public CategoryService(IStorageService storageService)
    {
        _storageService = storageService;
    }

    public static List<ExpenseCategory> GetDefaultCategories()
    {
        return new List<ExpenseCategory>
        {
            new() { Id = "cat_groceries", Name = "Groceries", Icon = "🛒", Color = "#10b981", MonthlyBudgetCap = 600m, IsDefault = true, SortOrder = 1 },
            new() { Id = "cat_dining", Name = "Dining & Coffee", Icon = "☕", Color = "#f59e0b", MonthlyBudgetCap = 300m, IsDefault = true, SortOrder = 2 },
            new() { Id = "cat_housing", Name = "Housing & Rent", Icon = "🏠", Color = "#6366f1", MonthlyBudgetCap = 1200m, IsDefault = true, SortOrder = 3 },
            new() { Id = "cat_utilities", Name = "Utilities & Bills", Icon = "⚡", Color = "#06b6d4", MonthlyBudgetCap = 200m, IsDefault = true, SortOrder = 4 },
            new() { Id = "cat_transit", Name = "Transit & Fuel", Icon = "🚗", Color = "#3b82f6", MonthlyBudgetCap = 250m, IsDefault = true, SortOrder = 5 },
            new() { Id = "cat_entertainment", Name = "Entertainment", Icon = "🎬", Color = "#ec4899", MonthlyBudgetCap = 150m, IsDefault = true, SortOrder = 6 },
            new() { Id = "cat_tech", Name = "Tech & Subscriptions", Icon = "💻", Color = "#8b5cf6", MonthlyBudgetCap = 100m, IsDefault = true, SortOrder = 7 },
            new() { Id = "cat_health", Name = "Health & Wellness", Icon = "💊", Color = "#14b8a6", MonthlyBudgetCap = 100m, IsDefault = true, SortOrder = 8 },
            new() { Id = "cat_shopping", Name = "Shopping", Icon = "🛍️", Color = "#f97316", MonthlyBudgetCap = 200m, IsDefault = true, SortOrder = 9 },
            new() { Id = "cat_misc", Name = "Miscellaneous", Icon = "📦", Color = "#64748b", MonthlyBudgetCap = 100m, IsDefault = true, SortOrder = 10 }
        };
    }

    public async Task<List<ExpenseCategory>> GetCategoriesAsync()
    {
        var list = await _storageService.GetItemAsync<List<ExpenseCategory>>(StorageKey);
        if (list == null || list.Count == 0)
        {
            list = GetDefaultCategories();
            await _storageService.SetItemAsync(StorageKey, list);
        }
        return list.OrderBy(c => c.SortOrder).ThenBy(c => c.Name).ToList();
    }

    public async Task<ExpenseCategory?> GetCategoryByIdAsync(string id)
    {
        var list = await GetCategoriesAsync();
        return list.FirstOrDefault(c => c.Id == id);
    }

    public async Task<ExpenseCategory> SaveCategoryAsync(ExpenseCategory category)
    {
        var list = await GetCategoriesAsync();
        if (string.IsNullOrWhiteSpace(category.Id))
        {
            category.Id = Guid.NewGuid().ToString("N");
        }

        var existingIndex = list.FindIndex(c => c.Id == category.Id);
        if (existingIndex >= 0)
        {
            list[existingIndex] = category;
        }
        else
        {
            category.SortOrder = list.Count + 1;
            list.Add(category);
        }

        await _storageService.SetItemAsync(StorageKey, list);
        return category;
    }

    public async Task<bool> DeleteCategoryAsync(string id)
    {
        var list = await GetCategoriesAsync();
        var item = list.FirstOrDefault(c => c.Id == id);
        if (item == null) return false;

        list.Remove(item);
        await _storageService.SetItemAsync(StorageKey, list);
        return true;
    }

    public async Task ResetToDefaultsAsync()
    {
        var defaults = GetDefaultCategories();
        await _storageService.SetItemAsync(StorageKey, defaults);
    }
}
