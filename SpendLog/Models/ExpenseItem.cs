namespace SpendLog.Models;

public class ExpenseItem
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public decimal Amount { get; set; }
    public string CategoryId { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public string CategoryColor { get; set; } = "#6366f1";
    public string CategoryIcon { get; set; } = "💳";
    public string Title { get; set; } = string.Empty;
    public DateTime Date { get; set; } = DateTime.Today;
    public string PaymentMethod { get; set; } = "Card";
    public string? Notes { get; set; }
    public List<string> Tags { get; set; } = new();
    public bool IsRecurring { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
