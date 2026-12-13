using System;
using System.Globalization;

namespace UnitTest;

public class BudgetService(IBudgetRepo budgetRepo)
{
    public decimal Query(DateTime start, DateTime end)
    {
        if (start > end)
        {
            return 0m;
        }

        var firstDay = DateOnly.FromDateTime(start).DayNumber;
        var lastDay = DateOnly.FromDateTime(end).DayNumber;
        decimal total = 0m;

        foreach (var budget in budgetRepo.GetAll())
        {
            var month = DateOnly.ParseExact(budget.YearMonth, "yyyyMM", CultureInfo.InvariantCulture);
            var daysInMonth = DateTime.DaysInMonth(month.Year, month.Month);
            var from = Math.Max(firstDay, month.DayNumber);
            var to = Math.Min(lastDay, month.DayNumber + daysInMonth - 1);
            var coveredDays = Math.Max(0, to - from + 1);

            total += (decimal)budget.Amount * coveredDays / daysInMonth;
        }

        return decimal.Round(total, 2, MidpointRounding.AwayFromZero);
    }
}
