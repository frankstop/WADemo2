using SpendLog.Models;

namespace SpendLog.Services.Interfaces;

public class BackupDataPackage
{
    public int SchemaVersion { get; set; } = 1;
    public DateTime ExportedAt { get; set; } = DateTime.UtcNow;
    public string AppVersion { get; set; } = "1.0.0";
    public AppSettings Settings { get; set; } = new();
    public List<ExpenseCategory> Categories { get; set; } = new();
    public List<ExpenseItem> Expenses { get; set; } = new();
    public List<MonthlyBudget> Budgets { get; set; } = new();
    public List<RecurringSubscription> Subscriptions { get; set; } = new();
}

public interface IExportImportService
{
    Task<string> ExportToJsonAsync();
    Task<string> ExportToCsvAsync();
    Task<bool> ImportFromJsonAsync(string jsonContent, bool merge);
    Task<int> ImportFromCsvAsync(string csvContent);
}
