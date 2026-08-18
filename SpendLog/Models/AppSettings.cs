namespace SpendLog.Models;

public class AppSettings
{
    public string CurrencySymbol { get; set; } = "$";
    public string CurrencyCode { get; set; } = "USD";
    public string Theme { get; set; } = "light"; // "light", "dark", "system"
    public decimal DefaultMonthlyBudget { get; set; } = 3000m;
    public int MonthStartDay { get; set; } = 1;
    public string DateFormat { get; set; } = "MMM dd, yyyy";
    public bool ShowQuickPresets { get; set; } = true;
    public bool SoundEffectsEnabled { get; set; } = false;
}
