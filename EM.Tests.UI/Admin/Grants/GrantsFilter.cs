using EM.BusinessLogic.Awards.Enums;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Administration.Grants;
using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Tests.UI.TestBase;
using EM.Utilities.Extensions;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using static EM.Tests.UI.Model.Diablo.Administration.Grants.GrantsList;
using static EM.Tests.UI.Model.Diablo.SharedPages.UiGrid;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Admin.Grants
{
    public class GrantsFilter : BaseDiabloTest
    {
        [SetUp]
        public void SetUp()
        {
            DashboardPage.Load();
            GrantsList.Load().FilterReset();
        }

        /*
           + Log in as SOA in QA-Diablo Automation Company
           + Administration Grants
           + Filter Grant Type  ISO Three Records Appear
           + Filter Name Mclego Only ISO for Emmet McLego Appears
           + Select Grant 1043	Detail Page Renders
           - Click Grants Page returns to List with filters still in tact only one record showing
           + Select the drop down next to Grants All Filters are cleared all records now show
           + Sort by Grant Number(one click)   Grants are sorted in reverse numerical order
           + Sort by Grant Date(one Click)  Grants are sorted in chronological order Newest first.
           + Filter Grant Status  Active Only Active Grants show up
           + Now Sort by Grant Number (two clicks)   Luke Skywalker Grant Number 10 RSA Grant date 08/01/2015 is first listed.
           --Click Grant Number 10	Detail Page Renders.
        */

        [Test]
        [Category(TestCategory.Bvt)]
        [Priority(2)]
        public void GrantListFilterIsoGrants_TC25368()
        {
            TestSingleInputFilter(Column.GrantType, AwardType.ISO.GetDescription());
        }

        [Test]
        [Category(TestCategory.Bvt)]
        [Priority(2)]
        public void GrantListFilterByNameAndIsoGrants_TC25368()
        {
            var name = ApiClient.GetEquityHolder(TestData.EquityHolderId.Mclego).LastName;
            var type = AwardType.ISO.GetDescription();

            GrantsList.FilterByGrantType(type);
            GrantsList.Grid.FilterBy(Column.Name, name);
            var names = GrantsList.Grid.GetColumn(Column.Name);
            var types = GrantsList.Grid.GetColumn(Column.GrantType);

            Assert.Multiple(() =>
            {
                Assert.That(GrantsList.Grid.Count, Is.GreaterThan(0));
                Assert.That(names, Is.Not.Empty);
                Assert.That(types, Is.Not.Empty);
                Assert.That(names, Is.All.Contain(name).IgnoreCase);
                Assert.That(types, Is.All.EqualTo(type));
            });
        }

        [Test]
        //[Category(TestCategory.Bvt)]
        [Priority(2)]
        // Bug 31396:UX - Filter fields become empty when opening a grant profile page and then going back to the list
        // Bug 34927:UX - Grant list filter does not persist when returning from grant details -- 9/11/2018 active bug on qaintman
        public void GrantListOpenGrantDetailsAndReturnToListPage_TC25368()
        {
            var name = ApiClient.GetEquityHolder(TestData.EquityHolderId.Mclego).LastName;
            var type = AwardType.ISO.GetDescription();

            GrantsList.Grid.FilterBySendingKeys(Column.GrantType, type);
            GrantsList.Grid.FilterBySendingKeys(Column.Name, name);
            var list = GrantsList.OpenFirst().ToGrants();
            var names = list.Grid.GetColumn(Column.Name);
            var types = list.Grid.GetColumn(Column.GrantType);

            Assume.That(names, Is.All.Contain(name).IgnoreCase, "Bug 34927:UX - Grant list filter does not persist when returning from grant details");
            Assume.That(types, Is.All.EqualTo(type), "Bug 34927:UX - Grant list filter does not persist when returning from grant details");

            Assert.Multiple(() =>
            {
                Assert.That(GrantsList.Grid.Count, Is.GreaterThan(0));
                Assert.That(names, Is.Not.Empty);
                Assert.That(types, Is.Not.Empty);
                Assert.That(names, Is.All.Contain(name).IgnoreCase);
                Assert.That(types, Is.All.EqualTo(type));
            });
        }

        [Test]
        [Category(TestCategory.Bvt)]
        [Priority(2)]
        public void GrantListResetFilter_TC25368()
        {
            var name = ApiClient.GetEquityHolder(TestData.EquityHolderId.Mclego).LastName;
            var type = AwardType.ISO.GetDescription();
            GrantsList.FilterByGrantType(type).FilterByName(name);
            GrantsList.Grid.FilterReset();

            // xunit
            //Assert.Contains(GrantsList.Grid.GetColumn(Column.Name), s => !s.Contains(name));
            //Assert.Contains(GrantsList.Grid.GetColumn(Column.GrantType), s => !s.Equals(type));

            var nameColumn = GrantsList.Grid.GetColumn(Column.Name);
            var grantTypeColumn = GrantsList.Grid.GetColumn(Column.GrantType);

            Assert.Multiple(() =>
            {
                Assert.That(nameColumn, Is.Not.All.Contain(name));
                Assert.That(grantTypeColumn, Is.Not.All.EqualTo(type));
            });
        }

        // Bug 27282:UX - Prices when sorting Date and using a range display shows duplicate values

        [Test]
        [Category(TestCategory.Bvt)]
        [Priority(2)]
        public void GrantListSortByGrantNumber_TC25368()
        {
            var column = Column.GrantNumber;
            GrantsList.Grid.SortBy(column, SortMode.Descending);
            var list = GrantsList.Grid.GetColumn(column);

            log.Debug(string.Join(", ", list));

            var zip = list.Zip(list.Skip(1), (a, b) => new { a, b });
            var ordered = zip.All(p => string.Compare(p.a, p.b, StringComparison.OrdinalIgnoreCase) >= 0);
            Assert.True(ordered, "Invalid order");
        }

        [Test]
        [Category(TestCategory.Bvt)]
        [Priority(2)]
        public void GrantListSortByGrantNumberAscend_TC25368()
        {
            var column = Column.GrantNumber;
            GrantsList.Grid.SortBy(column, SortMode.Ascending);
            var list = GrantsList.Grid.GetColumn(column);

            var zip = list.Zip(list.Skip(1), (a, b) => new { a, b });
            var ordered = zip.All(p => string.Compare(p.a, p.b, StringComparison.OrdinalIgnoreCase) <= 0);
            Assert.True(ordered, "Invalid order: " + string.Join("; ", list));

            var page = GrantsList.OpenFirst();
            Assert.That(page.GrantNumber, Is.Not.Empty);
        }

        [Test]
        [Category(TestCategory.Bvt)]
        [Priority(2)]
        public void GrantListSortByGrantDate_TC25368()
        {
            var column = Column.GrantDate;
            GrantsList.Grid.SortBy(column, SortMode.Descending);
            var list = GrantsList.Grid.GetColumn(column);

            var dates = list.Where(s => !string.IsNullOrEmpty(s)).Select(s => DiabloHelper.ParseDate(s));
            var zip = dates.Zip(dates.Skip(1), (a, b) => new { a, b });
            var ordered = zip.All(p => p.a >= p.b);
            Assert.True(ordered, "Invalid order");
        }

        [Test]
        [Category(TestCategory.Bvt)]
        [Priority(2)]
        public void GrantListFilterByStatusActive_TC25368()
        {
            var value = "Active";
            GrantsList.FilterByGrantStatus(value);
            Assert.That(GrantsList.Grid.GetColumn(Column.GrantStatus), Is.All.EqualTo(value));
        }

        [Test]
        [Priority(3)]
        public void GrantListFilterByGrantDate_TC18057()
        {
            const string columnName = "GRANT DATE";

            var str = GrantsList.Grid.GetRow(0)[columnName];
            var date = DiabloHelper.ParseDate(str);
            var fromDate = date.AddDays(-1);
            var toDate = date.AddDays(1);
            var from = DiabloHelper.Date(fromDate);
            var to = DiabloHelper.Date(toDate);

            GrantsList.Grid.FilterBy(columnName, from, to);

            // Assert that there is at least one filtered item
            Assert.True(GrantsList.Grid.Count > 0, $"Grid filtered by '{columnName} = {from}, {to}' has no items");

            var filtered = GrantsList.Grid.GetColumn(columnName);
            foreach (var d in filtered)
            {
                log.Debug($"Testing if {d} is between {from} and {to}");
                var parsedDate = DiabloHelper.ParseDate(d);
                Assert.True(parsedDate >= fromDate, $"{d} is not between {fromDate} and {toDate}");
                Assert.True(parsedDate <= toDate, $"{d} is not between {fromDate} and {toDate}");
            }
        }

        [Test]
        [Priority(3)]
        //Bug 26542:UX - Grants filter does not display any results when entering a comma into Name field (1 test)
        public void GrantListFilterByName_TC18057()
        {
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.FirstName = GetNextName();
            equityHolder.LastName = GetNextName();
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var award = AwardFactory.CreateISO(equityHolder.Id);
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            GrantsList.Reload();

            Assert.Multiple(() =>
            {
                foreach (var value in new[] { equityHolder.FirstName, equityHolder.LastName })
                {
                    GrantsList.Grid.FilterReset(Column.Name, value);

                    var row = EquityTransactionsList.Grid.GetData().AsEnumerable().Single();
                    var name = row.Field<string>(Column.Name);
                    var participantId = row.Field<string>(Column.ParticipantId);
                    var grantNumber = row.Field<string>(Column.GrantNumber);
                    var grantType = row.Field<string>(Column.GrantType);
                    var grantDate = row.Field<string>(Column.GrantDate);
                    var grantPrice = row.Field<string>(Column.GrantPrice);
                    var sharesGranted = row.Field<string>(Column.SharesGranted);

                    Assert.That(name, Is.EqualTo($"{equityHolder.LastName}, {equityHolder.FirstName}"));
                    Assert.That(participantId, Is.EqualTo(equityHolder.EquityHolderCode));
                    Assert.That(grantNumber, Is.EqualTo(award.AwardNumber));
                    Assert.That(grantType, Is.EqualTo(award.AwardType.GetDescription()));
                    Assert.That(DiabloHelper.ParseDate(grantDate), Is.EqualTo(award.GrantDate));
                    Assert.That(decimal.Parse(grantPrice), Is.EqualTo(award.GrantPrice));
                    Assert.That(decimal.Parse(sharesGranted), Is.EqualTo(award.SharesGranted));
                }
            });
        }

        [Test]
        [Priority(3)]
        public void GrantListFilterByParticipantId_TC18057()
        {
            TestSingleInputFilter(Column.ParticipantId);
        }

        [Test]
        [Priority(3)]
        public void GrantListFilterByGrantNumber_TC18057()
        {
            TestSingleInputFilter(Column.GrantNumber);
        }

        [Priority(1)]
        [TestCase("PSUB")]
        [TestCase("PSUM")]
        // Bug 26660:UX - Grants List - Filtering by PSUB and PSUM grant types displays invalid results(1 test) -- fixed
        // Bug 31100:UX - IS4422 Grant List Page Filter Grant Type not distinguishing between -M and -B
        public void GrantListFilterByGrantType_TC31859(string grantType)
        {
            TestSingleInputFilter(Column.GrantType, grantType);
        }

        [Test]
        [Priority(3)]
        public void GrantListFilterByGrantType_TC18057()
        {
            TestSingleInputFilter(Column.GrantType);
        }


        [Test] // Bug 26259:UX - Participant List - Filter wont display any results when entering grant price with decimal part
        [Priority(1)]
        public void GrantListFilterByGrantPriceWithDecimalPart_TC31132()
        {
            var award = AwardFactory.CreateISO(FixtureEntityBin.EquityHolder.BusinessObject.Id);
            award.GrantPrice = 123.45m;
            award = FixtureTemporaryEntities.CreateAndGetAward(award);

            GrantsList.Load();
            GrantsList.Grid.FilterReset(Column.GrantPrice, award.GrantPrice.ToString());

            Assert.That(GrantsList.Grid.Count, Is.GreaterThan(0), $"Grid filtered by GrantPrice = {award.GrantPrice} has no items");
            Assert.That(GrantsList.Grid.GetColumn(Column.GrantPrice).Select(s => decimal.Parse(s)), Is.All.EqualTo(award.GrantPrice));
        }

        [Test]
        [Priority(3)]
        public void GrantListFilterByGrantPrice_TC18057()
        {
            var columnName = Column.GrantPrice;

            // Take value from the first list item
            var value = GrantsList.Grid.GetRow(0)[columnName];
            log.Debug($"value = {value}");
            var cellValue = (int)decimal.Parse(value);
            log.Debug($"cellValue = {cellValue}");

            // and filter by this value
            GrantsList.Grid.FilterBy(columnName, cellValue.ToString());

            // Assert that there is at least one filtered item
            Assert.True(GrantsList.Grid.Count > 0, $"Grid filtered by '{columnName} = {cellValue}' has no items");
        }

        [Test]
        [Priority(3)]
        public void GrantListFilterByGrantStatus_TC18057()
        {
            TestSingleInputFilter(Column.GrantStatus);
        }

        [Test]
        [Priority(3)]
        public void GrantListFilterBySharesGranted_TC18057()
        {
            TestSingleInputFilter(Column.SharesGranted);
        }

        [Test]
        [Priority(3)]
        public void GrantListFilterByPlan_TC18057()
        {
            TestSingleInputFilter(Column.Plan);
        }

        [Priority(3)]
        [Test]
        // Bug 27578:UX - Grants List: Filtering by Shares Vested is not working
        public void GrantListFilterBySharesVested_TC18057()
        {
            TestSingleInputFilter(Column.SharesVested);
        }

        [Priority(3)]
        [Test]
        // Bug 27579:UX - Grants List: Filtering by Options Exercised is not working -- fixed
        // Bug 31397:UX - Grants List: Filtering by Options Exercised is not working
        public void GrantListFilterByOptionsExercised_TC18057()
        {
            TestSingleInputFilter(Column.OptionsExercised);
        }

        [Priority(2)]
        [Test]
        public void FilterByTypeAndStatus_TC24317()
        {
            var awardType = AwardType.RSU;
            var status = GrantStatus.Inactive;

            var award = AwardFactory.CreateAward(awardType, FixtureEntityBin.EquityHolder.BusinessObject.Id);
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award);
            award.GrantStatus = status;
            ApiClient.UpdateAward(award);

            var filter = new Dictionary<string, string[]> {
                { Column.GrantType, new[] { awardType.GetDescription() } },
                { Column.GrantStatus, new[] { status.GetDescription() } }
            };
            GrantsList.Reload().Grid.FilterReset(filter);

            Assert.That(GrantsList.Grid.Count, Is.GreaterThan(0));
        }

        [Priority(2)]
        [Test]
        public void GrantListGrantTypesInFilterList_TC22936()
        {
            var awardTypes = new[]
            {
                AwardType.CPSUB,
                AwardType.CPSUM,
                AwardType.PSSB,
                AwardType.PSSM,
                AwardType.PSUB,
                AwardType.PSUM,
                AwardType.CSAR,
                AwardType.ISO,
                AwardType.NQSO,
                AwardType.PNQ,
                AwardType.SSAR,
                AwardType.RSA,
                AwardType.CRSU,
                AwardType.RSP,
                AwardType.RSU,
            };

            foreach (var awardType in awardTypes)
                TestTemporaryEntities.CreateAndGetAward(AwardFactory.CreateAward(awardType, FixtureEntityBin.EquityHolder.BusinessObject.Id));

            GrantsList.Reload();
            var multiSelect = GrantsList.Grid.GetFilter(Column.GrantType);
            multiSelect.Load();
            Assert.That(multiSelect.Options, Is.SubsetOf(awardTypes.Select(a => a.GetDescription())));
        }

        /// <summary>
        /// Test Case steps are invalid. Testing multiselect input box and clear button instead.
        /// </summary>
        [Test]
        [Priority(2)]
        public void GrantListGrantTypeClearFilterButton_TC22944()
        {
            GrantsList.Load();
            var multiSelect = GrantsList.Grid.GetFilter(Column.GrantType);
            multiSelect.Load();
            multiSelect.ClearFilter();

            var options = multiSelect.Options;
            var option = options.First();
            multiSelect.Filter(option);
            Assert.That(multiSelect.Options, Has.Count.GreaterThan(0));
            Assert.That(multiSelect.Options, Is.All.Contain(option));

            multiSelect.ClearFilter();
            Assert.That(multiSelect.Options, Is.EquivalentTo(options));
        }

        [Test]
        [Priority(2)]
        public void GrantListFilterByNameOpenGrantAndGoBack_TC22242()
        {
            string name = ApiClient.GetEquityHolder(TestData.EquityHolderId.Lcalresien).LastName;

            GrantsList.Reload();
            GrantsList.Grid.FilterReset();
            GrantsList.Grid.FilterBySendingKeys(Column.Name, name);
            GrantsList.Open(0);
            NavBar.Grants();
            var filterOptions = GrantsList.Grid.GetFilterSelectedOptions(Column.Name);

            Assume.That(filterOptions, Has.Exactly(1).Items, "Bug 31396:UX - Filter fields become empty when opening a grant profile page and then going back to the list");
            Assert.That(filterOptions.First(), Is.EqualTo(name));
            Assert.That(GrantsList.Grid.GetColumn(Column.Name), Is.All.Contain(name));
        }

        [Priority(1)]
        [TestCase(AwardType.PSUB)]
        [TestCase(AwardType.PSUM)]
        [TestCase(AwardType.RSA)]
        [TestCase(AwardType.RSU)]
        public void GrantListSearchByGrantNumberAndOpenGrantDetails_TC32081(AwardType awardType)
        {
            var award = AwardFactory.CreateAward(awardType, FixtureEntityBin.EquityHolder.BusinessObject.Id);
            award.AwardNumber = GetNextName();
            var receivedAward = FixtureTemporaryEntities.CreateAndGetAward(award, true);

            var grid = GrantsList.Load().Grid;
            grid.FilterReset(Column.GrantNumber, receivedAward.AwardNumber);
            var row = grid.GetRow(0);
            Assert.That(row[Column.GrantNumber], Is.EqualTo(receivedAward.AwardNumber));
            Assert.That(row[Column.GrantType], Is.EqualTo(awardType.GetDescription()));

            var profile = GrantsList.Open(0);
            Assert.That(profile.GrantNumber, Is.EqualTo(receivedAward.AwardNumber));
            Assert.That(profile.AwardType, Is.EqualTo(receivedAward.AwardType));
            Assert.That(profile.ParticipantId, Is.EqualTo(receivedAward.EquityHolder.EquityHolderCode));
        }

        [Test]
        [Priority(2)]
        public void GrantListOpeningFilterDropdowns_TC22241()
        {
            var filterBox = GrantsList.Grid.GetFilter(Column.GrantType);
            filterBox.Load();
            Assert.That(filterBox.IsPopupLoaded);

            filterBox = GrantsList.Grid.GetFilter(Column.GrantStatus);
            filterBox.Load();
            Assert.That(filterBox.IsPopupLoaded);
        }

        [Test]
        [Priority(1)]
        public void GrantListFilterByMarketAndBankingTypes_TC31393()
        {
            var pssm = AwardFactory.CreateAward(AwardType.PSSM, FixtureEntityBin.EquityHolder.BusinessObject.Id);
            pssm.AwardNumber = GetNextName();
            pssm = TestTemporaryEntities.CreateAndGetAward(pssm);

            var pssb = AwardFactory.CreateAward(AwardType.PSSB, FixtureEntityBin.EquityHolder.BusinessObject.Id);
            pssb.AwardNumber = GetNextName();
            pssb = TestTemporaryEntities.CreateAndGetAward(pssb);

            var psum = AwardFactory.CreateAward(AwardType.PSUM, FixtureEntityBin.EquityHolder.BusinessObject.Id);
            psum.AwardNumber = GetNextName();
            psum = TestTemporaryEntities.CreateAndGetAward(psum);

            var psub = AwardFactory.CreateAward(AwardType.PSUB, FixtureEntityBin.EquityHolder.BusinessObject.Id);
            psub.AwardNumber = GetNextName();
            psub = TestTemporaryEntities.CreateAndGetAward(psub);

            GrantsList.Reload().FilterReset();

            GrantsList.FilterByGrantType(AwardType.PSSM);
            Assert.That(GrantsList.Grid.GetColumn(Column.GrantType), Is.All.EqualTo("PSSM"));
            Assert.That(GrantsList.Grid.Count, Is.Positive);

            GrantsList.FilterByGrantType(AwardType.PSSB);
            Assert.That(GrantsList.Grid.GetColumn(Column.GrantType), Is.All.EqualTo("PSSB"));
            Assert.That(GrantsList.Grid.Count, Is.Positive);

            GrantsList.FilterByGrantType(AwardType.PSUM);
            Assert.That(GrantsList.Grid.GetColumn(Column.GrantType), Is.All.EqualTo("PSUM"));
            Assert.That(GrantsList.Grid.Count, Is.Positive);

            GrantsList.FilterByGrantType(AwardType.PSUB);
            Assert.That(GrantsList.Grid.GetColumn(Column.GrantType), Is.All.EqualTo("PSUB"));
            Assert.That(GrantsList.Grid.Count, Is.Positive);
        }

        [Test]
        [Category(TestCategory.SelfTest)]
        public void GrantListFilterByNonexistentColumn()
        {
            var nonexistentColumnName = StaticRandom.GetString();
            Dictionary<string, string[]> filter = new Dictionary<string, string[]>() { { nonexistentColumnName, new[] { "A" } } };
            GrantsList.Load();
            Assert.Throws<InvalidOperationException>(() => GrantsList.Grid.FilterReset(filter));
        }

        [Test]
        [Category(TestCategory.SelfTest)]
        public void GrantListFilterByNonexistentMultiselectOption()
        {
            var nonexistentGrantType = StaticRandom.GetString();
            Dictionary<string, string[]> filter = new Dictionary<string, string[]>() { { Column.GrantType, new[] { nonexistentGrantType } } };
            GrantsList.Load();
            Assert.Throws<InvalidOperationException>(() => GrantsList.Grid.FilterReset(filter));
        }

        [Test]
        [Category(TestCategory.SelfTest)]
        public void GrantListFilterByExistentMultiselectOption()
        {
            var grantType = GrantsList.Grid.GetColumn(Column.GrantType)[0];
            Dictionary<string, string[]> filter = new Dictionary<string, string[]>() { { Column.GrantType, new[] { grantType } } };
            GrantsList.Load();
            GrantsList.Grid.FilterReset(filter);
            var filteredGrantTypes = GrantsList.Grid.GetColumn(Column.GrantType);
            Assert.That(filteredGrantTypes, Is.All.EqualTo(grantType));
        }

        [Test]
        [Category(TestCategory.SelfTest)]
        public void GrantListFilterByText()
        {
            var name = GrantsList.Grid.GetColumn(Column.Name)[0];
            Dictionary<string, string[]> filter = new Dictionary<string, string[]>() { { Column.Name, new[] { name } } };
            GrantsList.Load();
            GrantsList.Grid.FilterReset(filter);
            var filteredNames = GrantsList.Grid.GetColumn(Column.Name);
            Assert.That(filteredNames, Is.All.Contain(name).IgnoreCase);
        }

        [Test]
        [Category(TestCategory.SelfTest)]
        public void GrantListFilterByTextWithInvalidNumberOfTerms()
        {
            Dictionary<string, string[]> filter = new Dictionary<string, string[]>() { { Column.Name, new[] { "A", "B" } } };
            GrantsList.Load();
            Assert.Throws<InvalidOperationException>(() => GrantsList.Grid.FilterReset(filter));
        }

        private void TestSingleInputFilter(string columnName, string value = null)
        {
            // Take value from the first list item
            var filterTerm = value ?? GrantsList.Grid.GetRow(0)[columnName];

            // Bug 26310:UX - Shares Granted filter field does not support comma thousands separator
            if (columnName.Equals(Column.SharesGranted)) filterTerm = filterTerm.Replace(",", "");

            // and filter by this value
            GrantsList.Grid.FilterBy(columnName, filterTerm);

            // Assert that there is at least one filtered item
            Assert.That(GrantsList.Grid.Count, Is.GreaterThan(0), $"Grid filtered by '{columnName} = {filterTerm}' has no items");

            // Test filtered items
            var filtered = GrantsList.Grid.GetColumn(columnName);
            foreach (var i in filtered)
            {
                var item = i;
                // Bug 26310:UX - Shares Granted filter field does not support comma thousands separator
                if (columnName.Equals(Column.SharesGranted)) item = item.Replace(",", "");
                // Assert.Contains(cellValue, item, StringComparison.InvariantCultureIgnoreCase);
                Assert.That(item, Does.Contain(filterTerm).IgnoreCase);
            }
        }
    }
}
