using SpendLog.Models;

namespace SpendLog.Services.Interfaces;

public interface ICategoryService
{
    Task<List<ExpenseCategory>> GetCategoriesAsync();
    Task<ExpenseCategory?> GetCategoryByIdAsync(string id);
    Task<ExpenseCategory> SaveCategoryAsync(ExpenseCategory category);
    Task<bool> DeleteCategoryAsync(string id);
    Task ResetToDefaultsAsync();
}
