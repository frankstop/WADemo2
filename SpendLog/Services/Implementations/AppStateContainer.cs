using SpendLog.Models;
using SpendLog.Services.Interfaces;

namespace SpendLog.Services.Implementations;

public class ToastNotification
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string Message { get; set; } = string.Empty;
    public string Type { get; set; } = "success"; // "success", "info", "warning", "danger"
    public int DurationMs { get; set; } = 3000;
}

public class AppStateContainer
{
    private readonly IExpenseService _expenseService;
    private readonly ICategoryService _categoryService;
    private readonly IBudgetService _budgetService;

    public event Action? OnChange;
    public event Action<ToastNotification>? OnToast;
    public event Action<ExpenseItem?>? OnOpenExpenseModal;
    public event Action? OnOpenSettingsModal;
    public event Action? OnOpenCategoryModal;
    public event Action? OnOpenBackupModal;

    public AppSettings Settings { get; private set; } = new();
    public List<ExpenseCategory> Categories { get; private set; } = new();
    public MonthlyBudget CurrentBudget { get; private set; } = new();
    public SpendingSummary CurrentSummary { get; private set; } = new();
    public List<RecurringSubscription> Subscriptions { get; private set; } = new();

    public int SelectedYear { get; private set; } = DateTime.Today.Year;
    public int SelectedMonth { get; private set; } = DateTime.Today.Month;
    public bool IsLoading { get; private set; } = true;

    public AppStateContainer(
        IExpenseService expenseService,
        ICategoryService categoryService,
        IBudgetService budgetService)
    {
        _expenseService = expenseService;
        _categoryService = categoryService;
        _budgetService = budgetService;
    }

    public async Task InitializeAsync()
    {
        IsLoading = true;
        NotifyStateChanged();

        Settings = await _budgetService.GetSettingsAsync();
        Categories = await _categoryService.GetCategoriesAsync();
        Subscriptions = await _budgetService.GetSubscriptionsAsync();

        var monthKey = $"{SelectedYear:D4}-{SelectedMonth:D2}";
        CurrentBudget = await _budgetService.GetBudgetForMonthAsync(monthKey, Settings.DefaultMonthlyBudget);
        CurrentSummary = await _expenseService.GetSpendingSummaryAsync(SelectedYear, SelectedMonth, CurrentBudget.TargetAmount);

        IsLoading = false;
        NotifyStateChanged();
    }

    public async Task SetSelectedMonthAsync(int year, int month)
    {
        SelectedYear = year;
        SelectedMonth = month;
        await RefreshSummaryAsync();
    }

    public async Task RefreshSummaryAsync()
    {
        var monthKey = $"{SelectedYear:D4}-{SelectedMonth:D2}";
        CurrentBudget = await _budgetService.GetBudgetForMonthAsync(monthKey, Settings.DefaultMonthlyBudget);
        CurrentSummary = await _expenseService.GetSpendingSummaryAsync(SelectedYear, SelectedMonth, CurrentBudget.TargetAmount);
        Categories = await _categoryService.GetCategoriesAsync();
        Subscriptions = await _budgetService.GetSubscriptionsAsync();
        Settings = await _budgetService.GetSettingsAsync();
        NotifyStateChanged();
    }

    public void ShowToast(string message, string type = "success")
    {
        OnToast?.Invoke(new ToastNotification
        {
            Message = message,
            Type = type
        });
    }

    public void OpenAddExpenseModal(ExpenseItem? itemToEdit = null)
    {
        OnOpenExpenseModal?.Invoke(itemToEdit);
    }

    public void OpenSettingsModal()
    {
        OnOpenSettingsModal?.Invoke();
    }

    public void OpenCategoryModal()
    {
        OnOpenCategoryModal?.Invoke();
    }

    public void OpenBackupModal()
    {
        OnOpenBackupModal?.Invoke();
    }

    public string FormatCurrency(decimal amount)
    {
        return $"{Settings.CurrencySymbol}{amount:N2}";
    }

    public void NotifyStateChanged() => OnChange?.Invoke();
}
