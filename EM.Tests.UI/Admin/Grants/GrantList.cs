using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Awards.Helpers;
using EM.BusinessLogic.Equityholders;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Administration.Grants;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using OpenQA.Selenium;
using System;
using System.Linq;
using EM.BusinessLogic.Plans.Enums;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Utilities.Extensions;
using static EM.Tests.UI.Model.Diablo.SharedPages.UiGrid;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Admin.Grants
{
    public class GrantList : BaseDiabloTest
    {
        [TestCase(GrantsList.Column.Name/*, Ignore = "Bug 37659: UX - endless spinner appears upon sorting the UiGrid"*/)]
        [TestCase(GrantsList.Column.ParticipantId/*, Ignore = "Bug 37659: UX - endless spinner appears upon sorting the UiGrid"*/)]
        [TestCase(GrantsList.Column.GrantNumber)]
        [TestCase(GrantsList.Column.GrantType)]
        [TestCase(GrantsList.Column.GrantStatus)]
        [TestCase(GrantsList.Column.Plan/*, Ignore = "Bug 37660: UX - Grant list sorting by Plan column not working"*/)]
        [Priority(100)]
        public void GrantListSortByString(string columnName)
        {
            GrantsList.Reload();
            GrantsList.Grid.FilterReset();

            try
            {
                GrantsList.Grid.SortBy(columnName, SortMode.Ascending);
            }
            catch (WebDriverTimeoutException)
            {
                if (DiabloHelper.IsSpinnerDisplayed(Driver))
                {
                    Assert.Inconclusive("Bug 37659: UX - endless spinner appears upon sorting the UiGrid");
                }
                throw;
            }

            if (columnName == GrantsList.Column.Plan)
            {
                Assume.That(GrantsList.Grid.GetColumn(columnName), Is.Ordered.Ascending,
                    "Bug 37660: UX - Grant list sorting by Plan column not working");
            }
            else
            {
                Assert.That(GrantsList.Grid.GetColumn(columnName), Is.Ordered.Ascending);
            }

            GrantsList.Grid.SortBy(columnName, SortMode.Descending);
            Assert.That(GrantsList.Grid.GetColumn(columnName), Is.Ordered.Descending);
        }

        [TestCase(GrantsList.Column.GrantPrice)]
        [TestCase(GrantsList.Column.SharesGranted)]
        [TestCase(GrantsList.Column.SharesVested)]
        [TestCase(GrantsList.Column.OptionsExercised)]
        [Priority(100)]
        public void GrantListSortByDecimal(string columnName)
        {
            GrantsList.Reload();
            GrantsList.Grid.FilterReset();

            GrantsList.Grid.SortBy(columnName, SortMode.Ascending);
            Assert.That(GrantsList.Grid.GetColumnOfDecimals(columnName).Where(x => x != null), Is.Ordered.Ascending);

            GrantsList.Grid.SortBy(columnName, SortMode.Descending);
            Assert.That(GrantsList.Grid.GetColumnOfDecimals(columnName).Where(x => x != null), Is.Ordered.Descending);
        }

        [Test]
        [Priority(1)]
        public void GrantListSortByGrantDate_TC31473()
        {
            var startDate = new DateTime(2017, 1, 1);
            var endDate = new DateTime(2017, 12, 31);

            GrantsList.Load();
            GrantsList.FilterReset();
            GrantsList.Grid.FilterBy(GrantsList.Column.GrantDate, DiabloHelper.Date(startDate), DiabloHelper.Date(endDate));
            Assert.That(GrantsList.Grid.Count, Is.Positive);

            GrantsList.Grid.SortBy(GrantsList.Column.GrantDate, SortMode.Ascending);
            var dates = GrantsList.Grid.GetColumnOfDates(GrantsList.Column.GrantDate);
            Assert.That(dates, Is.Ordered.Ascending);
            Assert.That(dates, Is.All.InRange(startDate, endDate));

            GrantsList.Grid.SortBy(GrantsList.Column.GrantDate, SortMode.Descending);
            dates = GrantsList.Grid.GetColumnOfDates(GrantsList.Column.GrantDate);
            Assert.That(dates, Is.Ordered.Descending);
            Assert.That(dates, Is.All.InRange(startDate, endDate));
        }

        [TestCase(AwardType.ISO)]
        [TestCase(AwardType.CSAR)]
        [TestCase(AwardType.RSA)]
        [TestCase(AwardType.CRSU)]
        [TestCase(AwardType.PSSM)]
        [TestCase(AwardType.PSUM)]
        [TestCase(AwardType.CPSUM)]
        [Priority(2)]
        public void GrantListCurrentDate_TC31282(AwardType awardType)
        {
            var equityHolder = FixtureEntityBin.EquityHolder.BusinessObject;
            var planId = TestData.PlanId.OptionPlan;
            var vestingScheduleId = TestData.VestingTemplateId.FourYear25;
            var awardDate = DateTime.Today.AddMonths(-30);
            var sharesPerTranche = 35;
            var awardNumber = GetNextName();

            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, planId, vestingScheduleId, null, awardDate);
            award.SetSharesGranted(sharesPerTranche * 4);
            award.AwardNumber = awardNumber;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            GrantsList.Reload();
            GrantsList.FilterReset();
            GrantsList.FilterByGrantNumber(awardNumber);
            Assert.That(GrantsList.Grid.Count, Is.EqualTo(1));
            Assert.That(GrantsList.Grid.GetData().Rows[0].DecimalField(GrantsList.Column.SharesVested), Is.EqualTo(sharesPerTranche * 2));
            if (awardType.IsOptionGrant())
                Assert.That(GrantsList.Grid.GetData().Rows[0].DecimalField(GrantsList.Column.ExercisableShares), Is.EqualTo(sharesPerTranche * 2));

            GrantsList.Grid.EnterCurrentSelectedDate(DateTime.Today.AddYears(-1));
            Assert.That(GrantsList.Grid.Count, Is.EqualTo(1));
            Assert.That(GrantsList.Grid.GetData().Rows[0].DecimalField(GrantsList.Column.SharesVested), Is.EqualTo(sharesPerTranche));
            if (awardType.IsOptionGrant())
                Assert.That(GrantsList.Grid.GetData().Rows[0].DecimalField(GrantsList.Column.ExercisableShares), Is.EqualTo(sharesPerTranche));

            GrantsList.Grid.EnterCurrentSelectedDate(DateTime.Today.AddYears(1));
            Assert.That(GrantsList.Grid.Count, Is.EqualTo(1));
            Assert.That(GrantsList.Grid.GetData().Rows[0].DecimalField(GrantsList.Column.SharesVested), Is.EqualTo(sharesPerTranche * 3));
            if (awardType.IsOptionGrant())
                Assert.That(GrantsList.Grid.GetData().Rows[0].DecimalField(GrantsList.Column.ExercisableShares), Is.EqualTo(sharesPerTranche * 3));
        }

        [Test]
        public void FilterByGrantPackageCode()
        {
            var grantPackageCode = GetNextName();

            var equityHolder = FixtureEntityBin.EquityHolder.BusinessObject;
            var award = AwardFactory.CreateNQSO(equityHolder.Id, TestData.PlanId.OptionPlan);
            award.AwardNumber = GetNextName();
            award.GrantPackageCode = grantPackageCode;
            award = TestTemporaryEntities.CreateAndGetAward(award);

            GrantsList.Load();
            GrantsList.Grid.CustomizeColumns().MakeColumnsSelected(GrantsList.Column.GrantPackageCode).Ok();
            GrantsList.Grid.ScrollToColumn(GrantsList.Column.GrantPackageCode);

            if (!GrantsList.Grid.GetFilter(GrantsList.Column.GrantPackageCode).Options.Any())
            {
                Assert.Inconclusive("Bug 37891: Unable to filter the award list by Grant Package Code");
            }

            GrantsList.Grid.FilterBy(GrantsList.Column.GrantPackageCode, grantPackageCode);
            Assert.That(GrantsList.Grid.GetColumn(GrantsList.Column.ParticipantId), Is.EqualTo(new[] { equityHolder.EquityHolderCode }));
            Assert.That(GrantsList.Grid.GetColumn(GrantsList.Column.GrantNumber), Is.EqualTo(new[] { award.AwardNumber }));
            Assert.That(GrantsList.Grid.GetColumn(GrantsList.Column.GrantPackageCode), Is.EqualTo(new[] { grantPackageCode }));
        }

        [Test]
        public void FilterByPerformanceTreatmentType_TC42660()
        {
            var awardNamePrefix = GetNextName();

            var equityHolder = FixtureEntityBin.EquityHolder.BusinessObject;

            var award1 = AwardFactory.CreatePSSM(equityHolder.Id, TestData.PlanId.OptionPlan);
            award1.AwardNumber = awardNamePrefix + "1";
            award1.PerformanceTreatmentType = PerformanceTreatmentType.Market;
            award1 = TestTemporaryEntities.CreateAndGetAward(award1);

            var award2 = AwardFactory.CreatePSSM(equityHolder.Id, TestData.PlanId.OptionPlan);
            award2.AwardNumber = awardNamePrefix + "2";
            award2.PerformanceTreatmentType = PerformanceTreatmentType.Performance;
            award2 = TestTemporaryEntities.CreateAndGetAward(award2);

            GrantsList.Load();
            GrantsList.Grid.CustomizeColumns().MakeColumnsSelected(GrantsList.Column.PerformanceType).Ok();
            GrantsList.Grid.ScrollToColumn(GrantsList.Column.PerformanceType);

            GrantsList.Grid.FilterReset(GrantsList.Column.GrantNumber, awardNamePrefix);
            GrantsList.Grid.FilterBy(GrantsList.Column.PerformanceType, PerformanceTreatmentType.Market.GetDescription());
            Assert.That(GrantsList.Grid.GetColumn(GrantsList.Column.GrantNumber), Is.EqualTo(
                new[] { award1.AwardNumber }));

            GrantsList.Grid.FilterReset(GrantsList.Column.GrantNumber, awardNamePrefix);
            GrantsList.Grid.FilterBy(GrantsList.Column.PerformanceType, PerformanceTreatmentType.Performance.GetDescription());
            Assert.That(GrantsList.Grid.GetColumn(GrantsList.Column.GrantNumber), Is.EqualTo(
                new[] { award2.AwardNumber }));
        }

        [Test]
        public void ExpenseStartTypeInGrantList_TC42661()
        {
            var equityHolder = FixtureEntityBin.EquityHolder.BusinessObject;

            var award = AwardFactory.CreatePSSM(equityHolder.Id, TestData.PlanId.OptionPlan);
            award.AwardNumber = GetNextName();
            award.ExpenseStartType = ExpenseStartType.GrantDate;
            award = TestTemporaryEntities.CreateAndGetAward(award);

            GrantsList.Load();
            GrantsList.Grid.CustomizeColumns().MakeColumnsSelected(GrantsList.Column.ExpenseStartType).Ok();

            GrantsList.Grid.FilterReset(GrantsList.Column.GrantNumber, award.AwardNumber);
            GrantsList.Grid.ScrollToColumn(GrantsList.Column.ExpenseStartType);
            Assert.That(GrantsList.Grid.GetColumnOfEnums<ExpenseStartType>(GrantsList.Column.ExpenseStartType), Is.EqualTo(
                new[] { ExpenseStartType.GrantDate }));

            var profilePage = GrantsList.Open(0);
            profilePage.SelectAmortizeExpenseFrom(ExpenseStartType.VestingStartDate);
            profilePage.Actions.SaveAndExit();

            GrantsList.Load();
            GrantsList.Grid.FilterReset(GrantsList.Column.GrantNumber, award.AwardNumber);
            GrantsList.Grid.ScrollToColumn(GrantsList.Column.ExpenseStartType);
            Assert.That(GrantsList.Grid.GetColumnOfEnums<ExpenseStartType>(GrantsList.Column.ExpenseStartType), Is.EqualTo(
                new[] { ExpenseStartType.VestingStartDate }));
        }

        [Test]
        public void GrantPriceInGrantList_TC42661()
        {
            var equityHolder = FixtureEntityBin.EquityHolder.BusinessObject;

            var award = AwardFactory.CreatePSSM(equityHolder.Id, TestData.PlanId.OptionPlan);
            award.AwardNumber = GetNextName();
            award.MarketPriceAtAward = StaticRandom.GetInt(10, 300);
            award = TestTemporaryEntities.CreateAndGetAward(award);

            var iso = AwardFactory.CreateISO(equityHolder.Id, TestData.PlanId.OptionPlan);
            iso.AwardNumber = GetNextName();
            iso.GrantPrice = StaticRandom.GetInt(10, 300);
            iso = TestTemporaryEntities.CreateAndGetAward(iso);

            GrantsList.Load();
            GrantsList.Grid.CustomizeColumns().MakeColumnsSelected(GrantsList.Column.GrantPrice).Ok();

            GrantsList.Grid.FilterReset(GrantsList.Column.GrantNumber, award.AwardNumber);
            GrantsList.Grid.ScrollToColumn(GrantsList.Column.GrantPrice);
            Assert.That(GrantsList.Grid.GetColumnOfDecimals(GrantsList.Column.GrantPrice), Is.EqualTo(
                new[] { award.MarketPriceAtAward }));

            var profilePage = GrantsList.Open(0);
            Assert.That(profilePage.MarketPriceAtGrantAsDecimal, Is.EqualTo(award.MarketPriceAtAward));

            GrantsList.Load();
            GrantsList.Grid.FilterReset(GrantsList.Column.GrantNumber, iso.AwardNumber);
            GrantsList.Grid.ScrollToColumn(GrantsList.Column.GrantPrice);
            Assert.That(GrantsList.Grid.GetColumnOfDecimals(GrantsList.Column.GrantPrice), Is.EqualTo(
                new[] { iso.GrantPrice }));

            profilePage = GrantsList.Open(0);
            Assert.That(profilePage.GrantPriceAsDecimal, Is.EqualTo(iso.GrantPrice));
        }

        [TestCase(AwardType.RSA)]
        [TestCase(AwardType.PSSM)]
        public void FilingDate83bInGrantList_TC45322(AwardType awardType)
        {
            var awardDate = DateTime.Today.AddMonths(-3);
            var filingDate83b = awardDate.AddDays(15);

            var equityHolder = FixtureEntityBin.EquityHolder.BusinessObject;

            var award = (IRestrictedAward)AwardFactory.CreateAward(awardType, equityHolder.Id, TestData.PlanId.OptionPlan);
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award);

            //award.Opted83bElection = true;
            //award.FilingDate83b = filingDate83b;
            //ApiClient.UpdateAward(award);

            var grantDetailsPage = new GrantDetailsProfile(Driver, awardType, award.Id, SecuredPage).Load();
            grantDetailsPage.Select83bElection(true);
            grantDetailsPage.Enter83bFilingDate(filingDate83b);
            grantDetailsPage.Actions.Save();

            GrantsList.Load();
            GrantsList.Grid.CustomizeColumns().MakeColumnsSelected(GrantsList.Column.FilingDate83b).Ok();

            GrantsList.Grid.FilterReset(GrantsList.Column.GrantNumber, award.AwardNumber);
            GrantsList.Grid.ScrollToColumn(GrantsList.Column.FilingDate83b);
            Assert.That(GrantsList.Grid.GetColumnOfDates(GrantsList.Column.FilingDate83b), Is.EqualTo(
                new[] { filingDate83b }));
        }
    }
}
