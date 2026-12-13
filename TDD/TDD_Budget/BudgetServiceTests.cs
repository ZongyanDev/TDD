using System;
using System.Linq;
using NSubstitute;
using NUnit.Framework;
using UnitTest;

namespace TDD_Budget;

public class BudgetServiceTests
{
    private static BudgetService CreateService(params (string Month, int Amount)[] entries)
    {
        var repo = Substitute.For<IBudgetRepo>();
        repo.GetAll().Returns(entries.Select(e => new Budget { YearMonth = e.Month, Amount = e.Amount }).ToList());
        return new BudgetService(repo);
    }

    [TestCase(1, 1, 100)]
    [TestCase(30, 30, 100)]
    [TestCase(1, 30, 3000)]
    [TestCase(4, 10, 700)]
    public void Query_WithinOneMonth_IncludesBothDates(int first, int last, int expected)
    {
        var service = CreateService(("202111", 3000));
        Assert.That(service.Query(new(2021, 11, first), new(2021, 11, last)), Is.EqualTo((decimal)expected));
    }

    [Test]
    public void Query_TwoFullMonths_AddsBothBudgets()
    {
        var service = CreateService(("202111", 3000), ("202112", 3100));
        Assert.That(service.Query(new(2021, 11, 1), new(2021, 12, 31)), Is.EqualTo(6100m));
    }

    [TestCase(3100, 600)]
    [TestCase(6200, 900)]
    public void Query_AcrossMonths_UsesEachMonthsOwnRate(int december, int expected)
    {
        var service = CreateService(("202111", 3000), ("202112", december), ("202101", 3100), ("202201", 100));
        Assert.That(service.Query(new(2021, 11, 28), new(2021, 12, 3)), Is.EqualTo((decimal)expected));
    }

    [TestCase(2023, 28, 2800)]
    [TestCase(2024, 29, 2900)]
    [TestCase(2100, 28, 2800)]
    public void Query_EndOfFebruary_UsesCalendarMonthLength(int year, int day, int amount)
    {
        var service = CreateService(($"{year}02", amount));
        var date = new DateTime(year, 2, day);
        Assert.That(service.Query(date, date), Is.EqualTo(100m));
    }

    [Test]
    public void Query_AcrossNewYear_IncludesFullMiddleMonths()
    {
        var service = CreateService(("202402", 5800), ("202312", 3100), ("202401", 2000), ("202311", 3000));
        Assert.That(service.Query(new(2023, 11, 30), new(2024, 2, 2)), Is.EqualTo(5600m));
    }

    [Test]
    public void Query_TwoDays_KeepsFractionalAmount()
    {
        var service = CreateService(("202111", 1000));
        Assert.That(service.Query(new(2021, 11, 1), new(2021, 11, 2)), Is.EqualTo(66.67m));
    }

    [Test]
    public void Query_AcrossMonths_RoundsOnlyTheFinalSum()
    {
        var service = CreateService(("202111", 1000), ("202112", 1003));
        Assert.That(service.Query(new(2021, 11, 30), new(2021, 12, 1)), Is.EqualTo(65.69m));
    }

    [Test]
    public void Query_NegativeBudget_RoundsSymmetrically()
    {
        var service = CreateService(("202111", -1000));
        Assert.That(service.Query(new(2021, 11, 1), new(2021, 11, 2)), Is.EqualTo(-66.67m));
    }

    [Test]
    public void Query_LastRepresentableMonth_PreservesLargeAmounts()
    {
        var service = CreateService(("999912", int.MaxValue));
        Assert.That(service.Query(new(9999, 12, 1), DateTime.MaxValue), Is.EqualTo((decimal)int.MaxValue));
    }

    [Test]
    public void Query_MissingMonthAndDuplicateEntries_SumsOnlyAvailableBudgets()
    {
        var service = CreateService(("202111", 500), ("202111", 700), ("202201", 900));
        Assert.That(service.Query(new(2021, 11, 1), new(2022, 1, 31)), Is.EqualTo(2100m));
    }

    [Test]
    public void Query_EmptyRepo_ReturnsZero()
    {
        Assert.That(CreateService().Query(DateTime.MinValue, DateTime.MaxValue), Is.Zero);
    }

    [TestCase(28, 3)]
    [TestCase(1, 1)]
    public void Query_ReversedRange_SkipsRepository(int first, int last)
    {
        var repo = Substitute.For<IBudgetRepo>();
        var result = new BudgetService(repo).Query(new(2021, 11, first, 12, 0, 0), new(2021, 11, last));
        Assert.That(result, Is.Zero);
        repo.DidNotReceive().GetAll();
    }

    [Test]
    public void Query_AcrossMidnight_CountsBothCalendarDays()
    {
        var service = CreateService(("202111", 3000));
        Assert.That(service.Query(new(2021, 11, 1, 23, 59, 0), new(2021, 11, 2)), Is.EqualTo(200m));
    }

    [TestCase("202113")]
    [TestCase("20211")]
    public void Query_InvalidMonth_RejectsMalformedInput(string month)
    {
        var service = CreateService((month, 100));
        Assert.Throws<FormatException>(() => service.Query(new(2021, 11, 1), new(2021, 11, 2)));
    }
}
