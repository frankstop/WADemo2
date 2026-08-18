namespace SpendLog.Models;

public enum BillingCycle
{
    Weekly,
    Monthly,
    Quarterly,
    Yearly
}

public class RecurringSubscription
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string Name { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string CategoryId { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public string CategoryColor { get; set; } = "#6366f1";
    public string CategoryIcon { get; set; } = "💳";
    public BillingCycle Cycle { get; set; } = BillingCycle.Monthly;
    public DateTime NextBillingDate { get; set; } = DateTime.Today.AddDays(7);
    public bool IsActive { get; set; } = true;
    public bool AutoLog { get; set; } = false;
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public decimal AnnualCost => Cycle switch
    {
        BillingCycle.Weekly => Amount * 52m,
        BillingCycle.Monthly => Amount * 12m,
        BillingCycle.Quarterly => Amount * 4m,
        BillingCycle.Yearly => Amount,
        _ => Amount * 12m
    };

    public decimal MonthlyEquivalent => Cycle switch
    {
        BillingCycle.Weekly => (Amount * 52m) / 12m,
        BillingCycle.Monthly => Amount,
        BillingCycle.Quarterly => Amount / 3m,
        BillingCycle.Yearly => Amount / 12m,
        _ => Amount
    };
}
