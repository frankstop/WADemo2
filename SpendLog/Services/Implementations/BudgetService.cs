using SpendLog.Models;
using SpendLog.Services.Interfaces;

namespace SpendLog.Services.Implementations;

public class BudgetService : IBudgetService
{
    private const string SettingsKey = "spendlog_settings_v1";
    private const string BudgetsKey = "spendlog_budgets_v1";
    private const string SubscriptionsKey = "spendlog_subscriptions_v1";

    private readonly IStorageService _storageService;

    public BudgetService(IStorageService storageService)
    {
        _storageService = storageService;
    }

    public async Task<AppSettings> GetSettingsAsync()
    {
        var settings = await _storageService.GetItemAsync<AppSettings>(SettingsKey);
        if (settings == null)
        {
            settings = new AppSettings();
            await _storageService.SetItemAsync(SettingsKey, settings);
        }
        return settings;
    }

    public async Task SaveSettingsAsync(AppSettings settings)
    {
        await _storageService.SetItemAsync(SettingsKey, settings);
    }

    public async Task<MonthlyBudget> GetBudgetForMonthAsync(string monthYear, decimal defaultBudget)
    {
        var budgets = await _storageService.GetItemAsync<List<MonthlyBudget>>(BudgetsKey) ?? new List<MonthlyBudget>();
        var budget = budgets.FirstOrDefault(b => b.MonthYear == monthYear);
        if (budget == null)
        {
            budget = new MonthlyBudget
            {
                MonthYear = monthYear,
                TargetAmount = defaultBudget > 0 ? defaultBudget : 3000m
            };
            budgets.Add(budget);
            await _storageService.SetItemAsync(BudgetsKey, budgets);
        }
        return budget;
    }

    public async Task<MonthlyBudget> SaveBudgetAsync(MonthlyBudget budget)
    {
        var budgets = await _storageService.GetItemAsync<List<MonthlyBudget>>(BudgetsKey) ?? new List<MonthlyBudget>();
        var index = budgets.FindIndex(b => b.MonthYear == budget.MonthYear);
        if (index >= 0)
        {
            budgets[index] = budget;
        }
        else
        {
            budgets.Add(budget);
        }
        await _storageService.SetItemAsync(BudgetsKey, budgets);
        return budget;
    }

    public async Task<List<RecurringSubscription>> GetSubscriptionsAsync()
    {
        var subs = await _storageService.GetItemAsync<List<RecurringSubscription>>(SubscriptionsKey);
        if (subs == null)
        {
            subs = GenerateDefaultSubscriptions();
            await _storageService.SetItemAsync(SubscriptionsKey, subs);
        }
        return subs.OrderBy(s => s.NextBillingDate).ToList();
    }

    public async Task<RecurringSubscription> SaveSubscriptionAsync(RecurringSubscription subscription)
    {
        var subs = await GetSubscriptionsAsync();
        if (string.IsNullOrWhiteSpace(subscription.Id))
        {
            subscription.Id = Guid.NewGuid().ToString("N");
        }

        var index = subs.FindIndex(s => s.Id == subscription.Id);
        if (index >= 0)
        {
            subs[index] = subscription;
        }
        else
        {
            subs.Add(subscription);
        }
        await _storageService.SetItemAsync(SubscriptionsKey, subs);
        return subscription;
    }

    public async Task<bool> DeleteSubscriptionAsync(string id)
    {
        var subs = await GetSubscriptionsAsync();
        var item = subs.FirstOrDefault(s => s.Id == id);
        if (item == null) return false;

        subs.Remove(item);
        await _storageService.SetItemAsync(SubscriptionsKey, subs);
        return true;
    }

    private static List<RecurringSubscription> GenerateDefaultSubscriptions()
    {
        var today = DateTime.Today;
        return new List<RecurringSubscription>
        {
            new() { Name = "Music Streaming (Spotify)", Amount = 10.99m, CategoryId = "cat_tech", CategoryName = "Tech & Subscriptions", CategoryIcon = "💻", CategoryColor = "#8b5cf6", Cycle = BillingCycle.Monthly, NextBillingDate = today.AddDays(4) },
            new() { Name = "Video Streaming (Netflix)", Amount = 15.49m, CategoryId = "cat_entertainment", CategoryName = "Entertainment", CategoryIcon = "🎬", CategoryColor = "#ec4899", Cycle = BillingCycle.Monthly, NextBillingDate = today.AddDays(12) },
            new() { Name = "Gym Membership", Amount = 49.00m, CategoryId = "cat_health", CategoryName = "Health & Wellness", CategoryIcon = "💊", CategoryColor = "#14b8a6", Cycle = BillingCycle.Monthly, NextBillingDate = today.AddDays(18) },
            new() { Name = "Cloud Storage Backup", Amount = 2.99m, CategoryId = "cat_tech", CategoryName = "Tech & Subscriptions", CategoryIcon = "💻", CategoryColor = "#8b5cf6", Cycle = BillingCycle.Monthly, NextBillingDate = today.AddDays(25) }
        };
    }
}
