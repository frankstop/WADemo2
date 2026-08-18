namespace SpendLog.Models;

public enum PacingStatus
{
    UnderPace,
    OnEdge,
    OverPace
}

public class CategorySpendSummary
{
    public string CategoryId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Icon { get; set; } = "📁";
    public string Color { get; set; } = "#10b981";
    public decimal TotalAmount { get; set; }
    public decimal Percentage { get; set; }
    public decimal? BudgetCap { get; set; }
    public decimal? CapUtilizationPercentage => BudgetCap.HasValue && BudgetCap.Value > 0 
        ? (TotalAmount / BudgetCap.Value) * 100m 
        : null;
    public int TransactionCount { get; set; }
}

public class DailySpendSummary
{
    public DateTime Date { get; set; }
    public string DayLabel { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public int TransactionCount { get; set; }
    public bool IsToday { get; set; }
}

public class SpendingSummary
{
    public string MonthYear { get; set; } = string.Empty;
    public decimal TotalSpent { get; set; }
    public decimal MonthlyBudget { get; set; }
    public decimal RemainingBudget => Math.Max(0m, MonthlyBudget - TotalSpent);
    public decimal OverspendAmount => TotalSpent > MonthlyBudget ? TotalSpent - MonthlyBudget : 0m;
    public decimal BudgetPercentage => MonthlyBudget > 0 ? (TotalSpent / MonthlyBudget) * 100m : 0m;

    public int TotalDaysInMonth { get; set; }
    public int DaysElapsed { get; set; }
    public int DaysRemaining => Math.Max(1, TotalDaysInMonth - DaysElapsed + 1);

    public decimal SafeDailySpend => DaysRemaining > 0 ? RemainingBudget / DaysRemaining : 0m;
    public decimal AverageDailySpend => DaysElapsed > 0 ? TotalSpent / DaysElapsed : TotalSpent;
    public decimal ExpectedPacingSpend => TotalDaysInMonth > 0 ? (MonthlyBudget * DaysElapsed) / TotalDaysInMonth : 0m;
    public decimal PacingDelta => TotalSpent - ExpectedPacingSpend;

    public PacingStatus PacingStatus
    {
        get
        {
            if (MonthlyBudget <= 0) return PacingStatus.UnderPace;
            decimal diff = PacingDelta;
            if (diff <= 0) return PacingStatus.UnderPace;
            if (diff <= (MonthlyBudget * 0.10m)) return PacingStatus.OnEdge;
            return PacingStatus.OverPace;
        }
    }

    public List<CategorySpendSummary> CategorySummaries { get; set; } = new();
    public List<DailySpendSummary> DailyExpenses { get; set; } = new();
    public int TotalTransactions { get; set; }
}
