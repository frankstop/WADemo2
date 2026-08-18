namespace SpendLog.Models;

public class MonthlyBudget
{
    public string MonthYear { get; set; } = DateTime.Today.ToString("yyyy-MM");
    public decimal TargetAmount { get; set; } = 3000m;
    public bool RolloverSavings { get; set; }
    public string? Notes { get; set; }
}
