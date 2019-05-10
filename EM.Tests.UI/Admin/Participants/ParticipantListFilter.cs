using EM.BusinessLogic.Equityholders.Enums;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Administration.Participants;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using EM.Entities.Enums;
using EM.Tests.Core;
using EM.Tests.Core.Enums;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;
using EM.Tests.UI.Model.Diablo.Administration.Participants.Tabs;
using EM.Tests.UI.Model.Diablo.Enums;
using static EM.Tests.UI.Model.Diablo.SharedPages.UiGrid;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Admin.Participants
{
    [Priority(2)]
    [Category(TestCategory.BamlAndNonBaml)]
    public class ParticipantFilter : BaseDiabloTest
    {
        //[Ignore("Bug 37659: UX - endless spinner appears upon sorting the UiGrid")]
        [TestCase(ParticipantsList.Column.Name)]
        [TestCase(ParticipantsList.Column.ParticipantId)]
        [TestCase(ParticipantsList.Column.Relationship)]
        [TestCase(ParticipantsList.Column.Status)]
        [TestCase(ParticipantsList.Column.Department)]
        [TestCase(ParticipantsList.Column.Section16Insider)]
        [Priority(100)]
        public void ParticipantsListSortByString(string columnName)
        {
            ParticipantsList.Reload();
            ParticipantsList.Grid.FilterReset();

            ParticipantsList.Grid.SortBy(columnName, SortMode.Ascending);
            Assert.That(ParticipantsList.Grid.GetColumn(columnName).Where(s => !string.IsNullOrEmpty(s)), Is.Ordered.Ascending);

            ParticipantsList.Grid.SortBy(columnName, SortMode.Descending);
            Assert.That(ParticipantsList.Grid.GetColumn(columnName).Where(s => !string.IsNullOrEmpty(s)), Is.Ordered.Descending);
        }

        //[Ignore("Bug 37659: UX - endless spinner appears upon sorting the UiGrid")]
        [TestCase(ParticipantsList.Column.HireDate)]
        [TestCase(ParticipantsList.Column.TerminationDate)]
        [Priority(100)]
        public void ParticipantsListSortByDate(string columnName)
        {
            ParticipantsList.Reload();
            ParticipantsList.Grid.FilterReset();

            ParticipantsList.Grid.SortBy(columnName, SortMode.Ascending);
            Assert.That(ParticipantsList.Grid.GetColumnOfDates(columnName).Where(x => x != null), Is.Ordered.Ascending);

            ParticipantsList.Grid.SortBy(columnName, SortMode.Descending);
            Assert.That(ParticipantsList.Grid.GetColumnOfDates(columnName).Where(x => x != null), Is.Ordered.Descending);
        }

        private void TestRangeFilter(string column)
        {
            var expected = string.Empty;

            var page = ParticipantsList.Load().FilterReset();

            for (int i = 0; i < page.Count; i++)
            {
                expected = page.Grid.GetRow(i)[column];
                if (!string.IsNullOrWhiteSpace(expected)) break;
            }

            if (string.IsNullOrEmpty(expected))
            {
                log.Debug($"{column} is empty");
                return;
            }

            //var date = DateTime.ParseExact(expected, dateFormat, null);
            var date = DiabloHelper.ParseDate(expected);
            var fromDate = date.AddDays(-1);
            var toDate = date.AddDays(1);
            var from = DiabloHelper.Date(fromDate);
            var to = DiabloHelper.Date(toDate);

            page.Grid.FilterBy(column, from, to);

            // Assert that there is at least one filtered item
            Assert.True(page.Count > 0, $"Grid filtered by '{column} = {from}, {to}' has no items");

            foreach (var d in page.Grid.GetColumn(column))
            {
                log.Debug($"Testing if {d} is between {from} and {to}");
                var parsedDate = DiabloHelper.ParseDate(d);
                Assert.True(parsedDate >= fromDate);
                Assert.True(parsedDate <= toDate);
            }
        }

        private void TestFilter(string columnName, string value = null)
        {
            var page = ParticipantsList.Reload().FilterReset();
            var expected = value ?? page.Grid.GetRow(0)[columnName];

            if (string.IsNullOrWhiteSpace(expected))
            {
                log.Debug($"Won't filter by {columnName} because the value is empty");
                return;
            }

            page.Grid.FilterBy(columnName, expected);

            // Assert that there is at least one filtered item
            Assert.True(page.Count > 0, $"Grid filtered by '{columnName} = {expected}' has no items");

            foreach (var actual in page.Grid.GetColumn(columnName))
            {
                Assert.That(actual, Is.EqualTo(expected));
            }
        }

        [Test]
        public void FilterForParticipantName_TC15749()
        {
            TestFilter(ParticipantsList.Column.Name);
        }

        [Test]
        public void FilterForEquityholderCode_TC15750()
        {
            TestFilter(ParticipantsList.Column.ParticipantId);
        }

        [Test]
        public void FilterStatus_TC15751()
        {
            TestFilter(ParticipantsList.Column.Status);
        }

        [Test]
        public void FilterForDepartment_TC15752()
        {
            TestFilter(ParticipantsList.Column.Department);
        }

        [Test]
        [Category(TestCategory.Bvt)]
        public void FilterForHireDate_TC15753_TC25367()
        {
            TestRangeFilter(ParticipantsList.Column.HireDate);
        }

        [Test]
        public void FilterTerminationDate_TC15754()
        {
            TestRangeFilter(ParticipantsList.Column.TerminationDate);
        }

        [Test]
        public void FilterForInsider_TC15755()
        {
            TestFilter(ParticipantsList.Column.Section16Insider);
        }

        /// <summary>
        /// Participant List Filters Validation Test
        /// 
        /// Test random filters	
        /// all filters work.
        /// </summary>
        [Test]
        public void ParticipantListFiltersTest_TC15770()
        {
            TestFilter(ParticipantsList.Column.Relationship);
            TestFilter(ParticipantsList.Column.ParticipantId);
            TestFilter(ParticipantsList.Column.Name);
            TestFilter(ParticipantsList.Column.Status);
        }

        [Test]
        // Bug 28289:UX - Filtering by Hire Date field To does not update the filter picker control (1 test)
        public void FilterByHireDate_TC24279()
        {
            TestRangeFilter(ParticipantsList.Column.HireDate);
        }


        [Test]
        [Category(TestCategory.Bvt)]
        public void FilterForRelationship_TC25367()
        {
            TestFilter(ParticipantsList.Column.Relationship, "Employee");
        }

        [Test]
        [Category(TestCategory.Bvt)]
        public void FilterForStatusTerminated_TC25367()
        {
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            ApiClient.TerminateEquityHolder(equityHolder.Id, DateTime.Today.AddMonths(-1), TermReason.DueToRetirement);

            TestFilter(ParticipantsList.Column.Status, "Terminated");
        }

        [Test]
        [Category(TestCategory.Bvt)]
        public void CanOpenParticipantDetails_TC25367()
        {
            var id = FixtureEntityBin.EquityHolder.BusinessObject.EquityHolderCode;
            var page = ParticipantsList.Reload().FilterReset().FilterById(id).OpenFirst(ParticipantsList.Column.ParticipantId, id);
            Assert.That(page.ParticipantId, Is.EqualTo(id));
        }

        [Test]
        [Priority(2)]
        public void FilterByStatusOpenProfileAndGoBack_TC22528()
        {
            var filters = new Dictionary<string, string[]>() {
                { ParticipantsList.Column.Name, new[] { FixtureEntityBin.EquityHolder.BusinessObject.LastName } },
                { ParticipantsList.Column.Status, new[] { "Active" } }
            };

            ParticipantsList.Load();
            ParticipantsList.Grid.FilterReset(filters);
            ParticipantsList.Open(0);
            NavBar.Participants();
            Assert.True(ParticipantsList.Grid.GetFilter(ParticipantsList.Column.Status).Options.Count > 0);
        }

        [Test]
        [Priority(2)]
        public void ParticipantListOpeningFilterDropdowns_TC22239()
        {
            ParticipantsList.Reload();

            var filterBox = ParticipantsList.Grid.GetFilter(ParticipantsList.Column.Relationship);
            filterBox.Load();
            Assert.That(filterBox.IsPopupLoaded);

            filterBox = ParticipantsList.Grid.GetFilter(ParticipantsList.Column.Status);
            filterBox.Load();
            Assert.That(filterBox.IsPopupLoaded);

            filterBox = ParticipantsList.Grid.GetFilter(ParticipantsList.Column.Department);
            filterBox.Load();
            Assert.That(filterBox.IsPopupLoaded);

            filterBox = ParticipantsList.Grid.GetFilter(ParticipantsList.Column.Section16Insider);
            filterBox.Load();
            Assert.That(filterBox.IsPopupLoaded);
        }

        [Test]
        [Priority(2)]
        public void ParticipantListColumns_TC18146()
        {
            var experienceGroup = GetNextName();
            TestTemporaryEntities.CreateLookup(LookupCategory.ExperienceGroup, experienceGroup, GetNextName());

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.EquityHolderInfo.CompensationSource = "United States";
            equityHolder.EquityHolderCompanyInfo.ExperienceGroup = experienceGroup;
            equityHolder.EquityHolderCompanyInfo.OwnershipPercent = 3;
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            ParticipantsList.Reload();
            var cusomizeColumnsDialog = ParticipantsList.Grid.CustomizeColumns();
            cusomizeColumnsDialog.MakeAllColumnsSelected();
            cusomizeColumnsDialog.Ok();

            ParticipantsList.FilterReset();
            ParticipantsList.FilterById(equityHolder.EquityHolderCode);
            Assert.That(ParticipantsList.Grid.Count, Is.EqualTo(1));

            Assert.Multiple(() =>
            {
                Assert.That(ParticipantsList.Grid.GetColumn(ParticipantsList.Column.ParticipantId).Single(), Is.EqualTo(equityHolder.EquityHolderCode));
                Assert.That(ParticipantsList.Grid.GetColumnOfEnums<EquityHolderRelationship>(ParticipantsList.Column.Relationship).Single(), Is.EqualTo(equityHolder.EquityHolderCompanyInfo.Relationship));
                Assert.That(ParticipantsList.Grid.GetColumnOfEnums<EquityHolderStatus>(ParticipantsList.Column.Status).Single(), Is.EqualTo(equityHolder.EquityHolderCompanyInfo.Status));
                Assert.That(ParticipantsList.Grid.GetColumnOfDates(ParticipantsList.Column.HireDate).Single(), Is.EqualTo(equityHolder.AsOfDate));
                Assert.That(ParticipantsList.Grid.GetColumn(ParticipantsList.Column.FirstName).Single(), Is.EqualTo(equityHolder.FirstName));
                ParticipantsList.Grid.ScrollToColumn(ParticipantsList.Column.LastName);
                Assert.That(ParticipantsList.Grid.GetColumn(ParticipantsList.Column.LastName).Single(), Is.EqualTo(equityHolder.LastName));
                ParticipantsList.Grid.ScrollToColumn(ParticipantsList.Column.CompensationSource);
                Assert.That(ParticipantsList.Grid.GetColumn(ParticipantsList.Column.CompensationSource).Single(), Is.EqualTo(equityHolder.EquityHolderInfo.CompensationSource));
                ParticipantsList.Grid.ScrollToColumn(ParticipantsList.Column.ExperienceGroup);
                Assert.That(ParticipantsList.Grid.GetColumn(ParticipantsList.Column.ExperienceGroup).Single(), Is.EqualTo(equityHolder.EquityHolderCompanyInfo.ExperienceGroup));
                ParticipantsList.Grid.ScrollToColumn(ParticipantsList.Column.OwnershipPercent);
                Assert.That(ParticipantsList.Grid.GetColumnOfDecimals(ParticipantsList.Column.OwnershipPercent).Single(), Is.EqualTo(equityHolder.EquityHolderCompanyInfo.OwnershipPercent));
            });
        }
    }
}
