namespace SpendLog.Models;

public class ExpenseCategory
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string Name { get; set; } = string.Empty;
    public string Icon { get; set; } = "📁";
    public string Color { get; set; } = "#10b981";
    public decimal? MonthlyBudgetCap { get; set; }
    public bool IsDefault { get; set; }
    public int SortOrder { get; set; }
}
