using SpendLog.Models;
using Xunit;

namespace SpendLog.Tests;

public class BudgetCalculationTests
{
    [Fact]
    public void SafeDailySpend_WithRemainingBudget_CalculatesCorrectDailyAllowance()
    {
        // Arrange: $3000 budget, $1500 spent, 15 days remaining in month
        var summary = new SpendingSummary
        {
            MonthlyBudget = 3000m,
            TotalSpent = 1500m,
            TotalDaysInMonth = 30,
            DaysElapsed = 16
        };

        // Act & Assert
        // Remaining: $1500, Days remaining: 30 - 16 + 1 = 15
        // Safe Daily Spend = 1500 / 15 = $100.00
        Assert.Equal(1500m, summary.RemainingBudget);
        Assert.Equal(15, summary.DaysRemaining);
        Assert.Equal(100m, summary.SafeDailySpend);
    }

    [Fact]
    public void SafeDailySpend_WhenOverBudget_ReturnsZeroAndCalculatesOverspend()
    {
        // Arrange: $2000 budget, $2500 spent
        var summary = new SpendingSummary
        {
            MonthlyBudget = 2000m,
            TotalSpent = 2500m,
            TotalDaysInMonth = 31,
            DaysElapsed = 20
        };

        // Act & Assert
        Assert.Equal(0m, summary.RemainingBudget);
        Assert.Equal(500m, summary.OverspendAmount);
        Assert.Equal(0m, summary.SafeDailySpend);
        Assert.Equal(PacingStatus.OverPace, summary.PacingStatus);
    }

    [Theory]
    [InlineData(1000, 3000, 30, 15, PacingStatus.UnderPace)] // Expected spend: 1500, actual: 1000 -> Under
    [InlineData(1600, 3000, 30, 15, PacingStatus.OnEdge)]   // Expected spend: 1500, actual: 1600 (diff 100 <= 10% of 3000=300) -> OnEdge
    [InlineData(1900, 3000, 30, 15, PacingStatus.OverPace)] // Expected spend: 1500, actual: 1900 (diff 400 > 300) -> OverPace
    public void PacingStatus_ReflectsSpendingRateAccurately(
        decimal totalSpent, decimal monthlyBudget, int totalDays, int daysElapsed, PacingStatus expectedStatus)
    {
        // Arrange
        var summary = new SpendingSummary
        {
            TotalSpent = totalSpent,
            MonthlyBudget = monthlyBudget,
            TotalDaysInMonth = totalDays,
            DaysElapsed = daysElapsed
        };

        // Act & Assert
        Assert.Equal(expectedStatus, summary.PacingStatus);
    }

    [Fact]
    public void RecurringSubscription_CalculatesAnnualAndMonthlyEquivalents()
    {
        // Monthly sub
        var netflix = new RecurringSubscription
        {
            Amount = 15m,
            Cycle = BillingCycle.Monthly
        };
        Assert.Equal(180m, netflix.AnnualCost);
        Assert.Equal(15m, netflix.MonthlyEquivalent);

        // Weekly sub
        var weeklyBox = new RecurringSubscription
        {
            Amount = 25m,
            Cycle = BillingCycle.Weekly
        };
        Assert.Equal(1300m, weeklyBox.AnnualCost); // 25 * 52
        Assert.Equal(1300m / 12m, weeklyBox.MonthlyEquivalent);

        // Yearly sub
        var domain = new RecurringSubscription
        {
            Amount = 120m,
            Cycle = BillingCycle.Yearly
        };
        Assert.Equal(120m, domain.AnnualCost);
        Assert.Equal(10m, domain.MonthlyEquivalent);
    }
}
