using SpendLog.Models;

namespace SpendLog.Services.Interfaces;

public interface IBudgetService
{
    Task<MonthlyBudget> GetBudgetForMonthAsync(string monthYear, decimal defaultBudget);
    Task<MonthlyBudget> SaveBudgetAsync(MonthlyBudget budget);
    Task<AppSettings> GetSettingsAsync();
    Task SaveSettingsAsync(AppSettings settings);
    Task<List<RecurringSubscription>> GetSubscriptionsAsync();
    Task<RecurringSubscription> SaveSubscriptionAsync(RecurringSubscription subscription);
    Task<bool> DeleteSubscriptionAsync(string id);
}
