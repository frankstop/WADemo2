using SpendLog.Models;

namespace SpendLog.Services.Interfaces;

public interface IExpenseService
{
    Task<List<ExpenseItem>> GetAllExpensesAsync();
    Task<List<ExpenseItem>> GetExpensesForMonthAsync(int year, int month);
    Task<List<ExpenseItem>> GetExpensesByDateRangeAsync(DateTime startDate, DateTime endDate);
    Task<ExpenseItem?> GetExpenseByIdAsync(string id);
    Task<ExpenseItem> AddExpenseAsync(ExpenseItem item);
    Task<ExpenseItem> UpdateExpenseAsync(ExpenseItem item);
    Task<bool> DeleteExpenseAsync(string id);
    Task<SpendingSummary> GetSpendingSummaryAsync(int year, int month, decimal budgetCeiling);
}
