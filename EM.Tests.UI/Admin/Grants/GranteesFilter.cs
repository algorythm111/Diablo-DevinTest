using EM.Tests.Core;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Admin.Grants
{
    public class GranteesFilter : BaseDiabloTest
    {
        /// <summary>
        /// Create new NQ Test Filter
        /// 
        /// New Grant
        /// Filter for grantees
        /// test ability to filter for applicable participants
        /// 
        /// Test to verify filtering on Grantees Tab
        /// </summary>
        [TestCase("NAME")]
        [TestCase("PARTICIPANT ID")]
        [TestCase("RELATIONSHIP")]
        [TestCase("STATUS")]
        [Priority(2)]
        public void CreateNew_NQ_TestFilter_TC15771(string columnName)
        {
            // Load new grant page
            NewGrantParticipant.Load().FilterReset();

            // Take value from the first list item
            var cellValue = NewGrantParticipant.Grid.GetRow(0)[columnName];

            // and filter by this value
            NewGrantParticipant.Grid.FilterBy(columnName, cellValue);

            // Assert that there is at least one filtered item
            Assert.True(NewGrantParticipant.Grid.Count > 0,
                $"Grid filtered by '{columnName} = {cellValue}' has no items");

            // Test filtered items
            var filtered = NewGrantParticipant.Grid.GetColumn(columnName);
            foreach (var item in filtered)
            {
                Assert.That(cellValue, Does.Contain(item).IgnoreCase);
            }
        }

        [Test]
        [Priority(2)]
        public void CreateNew_NQ_TestFilterDate_TC15771()
        {
            const string columnName = "HIRE DATE";

            var page = NewGrantParticipant.Load().FilterReset();

            var str = page.Grid.GetRow(0)[columnName];
            var date = DiabloHelper.ParseDate(str);
            var fromDate = date.AddDays(-1);
            var toDate = date.AddDays(1);
            var from = DiabloHelper.Date(fromDate);
            var to = DiabloHelper.Date(toDate);

            page.FilterByHireDate(from, to);

            // Assert that there is at least one filtered item
            Assert.True(page.Grid.Count > 0,
                $"Grid filtered by '{columnName} = {from}, {to}' has no items");

            var filtered = page.Grid.GetColumn(columnName);
            foreach (var d in filtered)
            {
                log.Debug($"Testing if {d} is between {from} and {to}");
                var parsedDate = DiabloHelper.ParseDate(d);
                Assert.True(parsedDate >= fromDate);
                Assert.True(parsedDate <= toDate);
            }
        }
    }
}
