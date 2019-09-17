using EM.Tests.Core;
using EM.Tests.UI.Model.Diablo.Administration.Transactions.Tabs;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using static EM.Tests.UI.Model.Diablo.SharedPages.UiGrid;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Admin.Transactions
{
    public class PnqVestingEventsList : BaseDiabloTest
    {
        //[Ignore("Bug 37659: UX - endless spinner appears upon sorting the UiGrid")]
        [TestCase(PnqVestingEvents.Column.Name)]
        [TestCase(PnqVestingEvents.Column.ParticipantId)]
        [TestCase(PnqVestingEvents.Column.GrantNumber)]
        [TestCase(PnqVestingEvents.Column.Plan)]
        [Priority(100)]
        public void PnqVestingEventsSortByString(string columnName)
        {
            PnqVestingEvents.Reload();
            PnqVestingEvents.Grid.FilterReset();

            PnqVestingEvents.Grid.SortBy(columnName, SortMode.Ascending);
            if (columnName == PnqVestingEvents.Column.Plan)
            {
                Assume.That(PnqVestingEvents.Grid.GetColumn(columnName), Is.Ordered.Ascending,
                    "Bug 37660: UX - Grant list sorting by Plan column not working");
                PnqVestingEvents.Grid.SortBy(columnName, SortMode.Descending);
                Assume.That(PnqVestingEvents.Grid.GetColumn(columnName), Is.Ordered.Descending,
                    "Bug 37660: UX - Grant list sorting by Plan column not working");
            }
            else
            {
                Assert.That(PnqVestingEvents.Grid.GetColumn(columnName), Is.Ordered.Ascending);
                PnqVestingEvents.Grid.SortBy(columnName, SortMode.Descending);
                Assert.That(PnqVestingEvents.Grid.GetColumn(columnName), Is.Ordered.Descending);
            }
        }

        //[Ignore("Bug 37659: UX - endless spinner appears upon sorting the UiGrid")]
        [TestCase(PnqVestingEvents.Column.SharesGranted)]
        [TestCase(PnqVestingEvents.Column.IncrementalShares)]
        [TestCase(PnqVestingEvents.Column.PerformanceCancelledShares)]
        [Priority(100)]
        public void PnqVestingEventsSortByDecimal(string columnName)
        {
            PnqVestingEvents.Reload();
            PnqVestingEvents.Grid.FilterReset();

            PnqVestingEvents.Grid.SortBy(columnName, SortMode.Ascending);
            Assert.That(PnqVestingEvents.Grid.GetColumnOfDecimals(columnName), Is.Ordered.Ascending);

            PnqVestingEvents.Grid.SortBy(columnName, SortMode.Descending);
            Assert.That(PnqVestingEvents.Grid.GetColumnOfDecimals(columnName), Is.Ordered.Descending);
        }

        //[Ignore("Bug 37659: UX - endless spinner appears upon sorting the UiGrid")]
        [TestCase(PnqVestingEvents.Column.GrantDate)]
        [TestCase(PnqVestingEvents.Column.VestDate)]
        [Priority(100)]
        public void PnqVestingEventsSortByDate(string columnName)
        {
            PnqVestingEvents.Reload();
            PnqVestingEvents.Grid.FilterReset();

            PnqVestingEvents.Grid.SortBy(columnName, SortMode.Ascending);
            Assert.That(PnqVestingEvents.Grid.GetColumnOfDates(columnName), Is.Ordered.Ascending);

            PnqVestingEvents.Grid.SortBy(columnName, SortMode.Descending);
            Assert.That(PnqVestingEvents.Grid.GetColumnOfDates(columnName), Is.Ordered.Descending);
        }
    }
}
