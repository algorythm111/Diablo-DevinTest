using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Taxes.Enums;
using EM.BusinessLogic.Transactions;
using EM.BusinessLogic.Transactions.Enums;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Administration.Grants;
using EM.Tests.UI.Model.Diablo.Administration.Transactions.Tabs;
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
using static EM.Tests.UI.Model.Diablo.Administration.Grants.ProcessRsEventsPage;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Admin.Transactions
{
    [Category(TestCategory.Bvt)]
    [Priority(2)]
    public class TransactionsListAndFilter : BaseDiabloTest
    {
        EquityHolder equityHolder;
        NQSO award;
        NQSO award2;
        ExerciseSubmission exerciseSubmission;
        ExerciseSubmission exerciseSubmission2;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);

            award = AwardFactory.CreateNQSO(equityHolder.Id);
            award = FixtureTemporaryEntities.CreateAndGetAward(award, true);

            exerciseSubmission = TransactionFactory.CreateExerciseSubmission(award);
            exerciseSubmission.Id = FixtureTemporaryEntities.CreateExercise(exerciseSubmission);

            award2 = AwardFactory.CreateNQSO(equityHolder.Id);
            award2 = FixtureTemporaryEntities.CreateAndGetAward(award2, true);

            exerciseSubmission2 = TransactionFactory.CreateExerciseSubmission(award2);
            exerciseSubmission2.Id = FixtureTemporaryEntities.CreateExercise(exerciseSubmission2);
        }


        [SetUp]
        public void SetUp()
        {
            EquityTransactionsList.Load().Grid.FilterReset();
        }

        [Test]
        public void EquityTransactionsListFilterByEventType_TC16260()
        {
            EquityTransactionsList.Load();
            var filter = EquityTransactionsList.Grid.GetFilter(EquityTransactionsList.Column.EventType);
            var eventTypes = filter.Options;

            foreach (var eventType in eventTypes)
            {
                var eventTypeStr = eventType == "RSU/ DSU - Retirement Eligibility Date" ? "RSU/ DSU -  Retirement Eligibility Date" : eventType;

                EquityTransactionsList.Grid.FilterReset(EquityTransactionsList.Column.EventType, eventTypeStr);
                var column = EquityTransactionsList.Grid.GetColumn(EquityTransactionsList.Column.EventType);
                Assert.That(column, Is.All.EqualTo(eventTypeStr));
            }
        }

        [Test]
        public void CanOpenTransactionsTabs_TC25369()
        {
            TransactionsTabBar.OpenSecurityTransactions();
            TransactionsTabBar.OpenWarrants();
            TransactionsTabBar.OpenDividendsAndDeus();
            TransactionsTabBar.OpenBankingCycleEvents();
        }

        [Test]
        public void EquityTransactionsListFilterByGrantType_TC25369()
        {
            TestFilter(EquityTransactionsList.Column.GrantType, "NQSO");
        }

        [Test]
        public void EquityTransactionsListFilterByEventType_TC25369()
        {
            TestFilter(EquityTransactionsList.Column.EventType);
        }

        [Test]
        public void EquityTransactionsListFilterByParticipantId_TC24296()
        {
            TestFilter(EquityTransactionsList.Column.ParticipantId);
        }

        [Test]
        // Bug 32342:UX - Filtering by first and last name not working on the Equity Transactions page
        public void EquityTransactionsListFilterByName_TC24295()
        {
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.FirstName = GetNextName();
            equityHolder.LastName = GetNextName();
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var award = AwardFactory.CreateISO(equityHolder.Id);
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            var exercise = TransactionFactory.CreateExerciseSubmission(award);
            exercise.Id = TestTemporaryEntities.CreateExercise(exercise);

            EquityTransactionsList.Reload();

            Assert.Multiple(() =>
            {
                foreach (var value in new[] { equityHolder.FirstName, equityHolder.LastName })
                {
                    EquityTransactionsList.Grid.FilterReset(EquityTransactionsList.Column.Name, value);

                    var row = EquityTransactionsList.Grid.GetData().AsEnumerable().Single();
                    var name = row.Field<string>(EquityTransactionsList.Column.Name);
                    var participantId = row.Field<string>(EquityTransactionsList.Column.ParticipantId);
                    var grantNumber = row.Field<string>(EquityTransactionsList.Column.GrantNumber);
                    var grantType = row.Field<string>(EquityTransactionsList.Column.GrantType);
                    var grantDate = row.Field<string>(EquityTransactionsList.Column.GrantDate);
                    var grantPrice = row.Field<string>(EquityTransactionsList.Column.GrantPrice);
                    var sharesGranted = row.Field<string>(EquityTransactionsList.Column.SharesGranted);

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
        [Priority(2)]
        public void EquityTransactionsListFilterByGrantTypeAndStatus_TC24294()
        {
            var grid = EquityTransactionsList.Load().Grid;

            string grantType = award.AwardType.GetDescription();
            string status = exerciseSubmission.ExerciseStatus.GetDescription();

            var filters = new Dictionary<string, string[]>()
            {
                {EquityTransactionsList.Column.GrantType, new [] { grantType } },
                {EquityTransactionsList.Column.Status, new [] { status } },
            };

            grid.FilterReset(filters);

            Assert.Multiple(() =>
            {
                Assert.That(grid.Count, Is.GreaterThan(0));
                Assert.That(grid.GetColumn(EquityTransactionsList.Column.GrantType), Is.All.EqualTo(grantType));
                Assert.That(grid.GetColumn(EquityTransactionsList.Column.Status), Is.All.EqualTo(status));
            });
        }

        [Test]
        public void EquityTransactionsListOpenTransactionFromListPage_TC25369()
        {
            EquityTransactionsList.Grid.FilterReset(new Dictionary<string, string[]>()
            {
                { EquityTransactionsList.Column.ParticipantId, new [] { equityHolder.EquityHolderCode} },
                { EquityTransactionsList.Column.GrantNumber, new [] { award.AwardNumber} },

            });

            Assert.That(EquityTransactionsList.Grid.Count, Is.GreaterThan(0));
            var page = EquityTransactionsList.OpenTransactionDetails(0);
            Assert.That(page.ParticipantId, Is.Not.Empty);
            Assert.That(page.ParticipantName, Is.Not.Empty);
            Assert.That(page.ParticipantStatus, Is.Not.Empty);
            Assert.That(page.GrantNumber, Is.Not.Empty);
            Assert.That(page.GrantDate, Is.Not.Empty);
            Assert.That(page.GrantType, Is.Not.Empty);
        }

        [Test]
        // Bug 37659: UX - endless spinner appears upon sorting the UiGrid
        public void ReturningToListResetsSorting_TC25369()
        {
            var column = EquityTransactionsList.Column.EventType;
            var value = "Stock Option Exercise";

            EquityTransactionsList.Grid.SortBy(EquityTransactionsList.Column.GrantNumber, UiGrid.SortMode.Ascending);
            EquityTransactionsList.Grid.FilterBy(EquityTransactionsList.Column.ParticipantId, equityHolder.EquityHolderCode);
            EquityTransactionsList.Grid.FilterBy(column, value);
            var page = EquityTransactionsList.OpenTransactionDetails();
            var list = page.ToTransactions();

            // assert filtered
            Assert.That(list.Grid.GetColumn(column), Is.All.EqualTo(value));

            // TODO assert not sorted
        }

        [Test]
        [Priority(2)]
        public void EventSharesForReleaseTransactionsInList_TC22952()
        {
            var awardDate = DateTime.Today.AddDays(-14);
            var vestingDate = awardDate.AddDays(1);
            var deferredReleaseDate = DateTime.Today.AddDays(-7);
            var rsaShares = 75;
            var rsuShares = 32;

            var rsa = AwardFactory.CreateRSA(equityHolder.Id, null, TestData.VestingTemplateId.Cliff, awardDate);
            rsa.AwardNumber = GetNextName();
            rsa.SharesGranted = rsaShares;
            rsa = TestTemporaryEntities.CreateAndGetAward(rsa, true);

            var rsu = AwardFactory.CreateRSU(equityHolder.Id, null, TestData.VestingTemplateId.Cliff, awardDate);
            rsu.AwardNumber = GetNextName();
            rsu.SharesGranted = rsuShares;
            rsu.ReleaseDateAfterDeferral = deferredReleaseDate;
            rsu = TestTemporaryEntities.CreateAndGetAward(rsu, true);

            ApiClient.ProcessRestrictedAwardEvent(TaxEventType.VestWithRelease, rsa.Id, rsa.AwardNumber, vestingDate);
            ApiClient.ProcessRestrictedAwardEvent(TaxEventType.VestWithDeferral, rsu.Id, rsu.AwardNumber, vestingDate);
            ApiClient.ProcessRestrictedAwardEvent(TaxEventType.DeferredRelease, rsu.Id, rsu.AwardNumber, deferredReleaseDate);

            EquityTransactionsList.Reload();
            EquityTransactionsList.FilterByGrantNumber(rsa.AwardNumber);
            var eventSharesColumn = EquityTransactionsList.Grid.GetColumnOfDecimals(EquityTransactionsList.Column.EventShares);
            Assert.That(eventSharesColumn, Is.EquivalentTo(new[] { rsaShares }));

            EquityTransactionsList.FilterByGrantNumber(rsu.AwardNumber);
            eventSharesColumn = EquityTransactionsList.Grid.GetColumnOfDecimals(EquityTransactionsList.Column.EventShares);
            Assert.That(eventSharesColumn, Is.EquivalentTo(new[] { rsuShares, rsuShares }));
        }

        [Test]
        [Priority(2)]
        public void EquityTransactionListColumns_TC24293()
        {
            var nqso = AwardFactory.CreateNQSO(equityHolder.Id, null, TestData.VestingTemplateId.Cliff, DateTime.Today.AddMonths(-1));
            nqso.AwardNumber = GetNextName();
            nqso = TestTemporaryEntities.CreateAndGetAward(nqso, true);

            var exerciseSubmission = TransactionFactory.CreateExerciseSubmission(nqso);
            ApiClient.SubmitNewExercise(exerciseSubmission);

            EquityTransactionsList.Reload();
            var customizeColumnsDialog = EquityTransactionsList.Grid.CustomizeColumns();
            customizeColumnsDialog.MakeAllColumnsSelected();
            customizeColumnsDialog.Ok();

            EquityTransactionsList.FilterByGrantNumber(nqso.AwardNumber);
            Assert.That(EquityTransactionsList.Grid.Count, Is.EqualTo(1));
            Assert.Multiple(() =>
            {
                Assert.That(EquityTransactionsList.Grid.GetColumn(EquityTransactionsList.Column.ParticipantId).Single(), Is.EqualTo(equityHolder.EquityHolderCode));
                Assert.That(EquityTransactionsList.Grid.GetColumn(EquityTransactionsList.Column.GrantNumber).Single(), Is.EqualTo(nqso.AwardNumber));
                Assert.That(EquityTransactionsList.Grid.GetColumnOfEnums<AwardType>(EquityTransactionsList.Column.GrantType).Single(), Is.EqualTo(nqso.AwardType));
                Assert.That(EquityTransactionsList.Grid.GetColumnOfDates(EquityTransactionsList.Column.GrantDate).Single(), Is.EqualTo(nqso.GrantDate));
                Assert.That(EquityTransactionsList.Grid.GetColumnOfDecimals(EquityTransactionsList.Column.GrantPrice).Single(), Is.EqualTo(nqso.GrantPrice));
                Assert.That(EquityTransactionsList.Grid.GetColumnOfDecimals(EquityTransactionsList.Column.SharesGranted).Single(), Is.EqualTo(nqso.SharesGranted));
                Assert.That(EquityTransactionsList.Grid.GetColumnOfEnums<TransactionType>(EquityTransactionsList.Column.EventType).Single(), Is.EqualTo(TransactionType.OptionExercise));
                Assert.That(EquityTransactionsList.Grid.GetColumnOfEnums<ExerciseStatus>(EquityTransactionsList.Column.Status).Single(), Is.EqualTo(exerciseSubmission.ExerciseStatus));
                EquityTransactionsList.Grid.ScrollToColumn(EquityTransactionsList.Column.EventDate);
                Assert.That(EquityTransactionsList.Grid.GetColumnOfDates(EquityTransactionsList.Column.EventDate).Single(), Is.EqualTo(nqso.VestingStopDate));
                EquityTransactionsList.Grid.ScrollToColumn(EquityTransactionsList.Column.EventShares);
                Assert.That(EquityTransactionsList.Grid.GetColumnOfDecimals(EquityTransactionsList.Column.EventShares).Single(), Is.EqualTo(nqso.SharesGranted));
            });
        }

        private void TestFilter(string columnName, string value = null)
        {
            var page = EquityTransactionsList.Load();
            page.Grid.FilterReset();
            var expected = value ?? page.Grid.GetRow(0)[columnName];

            if (string.IsNullOrWhiteSpace(expected))
            {
                log.Debug($"Won't filter by {columnName} because the value is empty");
                return;
            }

            page.Grid.FilterBy(columnName, expected);

            // Assert that there is at least one filtered item
            Assert.True(page.Grid.Count > 0, $"Grid filtered by '{columnName} = {expected}' has no items");
            Assert.That(page.Grid.GetColumn(columnName), Is.All.EqualTo(expected));
        }

        [Category(TestCategory.Smoke)]
        [Test]
        [Priority(2)]
        public void LongSharesTabNotDisplayedTest_TC45867()
        {
            EquityTransactionsList.Load();
            var tabDisplayed = TransactionsTabBar.LongSharesDisplayed;

            Assert.That(tabDisplayed, Is.False);
        }
    }
}
