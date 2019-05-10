using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Equityholders;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Admin.Grants
{
    [TestFixture(AwardType.PSSB, GrantStatus.Active)]
    [TestFixture(AwardType.PSSB, GrantStatus.Pending)]
    [TestFixture(AwardType.PSSM, GrantStatus.Active)]
    [TestFixture(AwardType.PSSM, GrantStatus.Pending)]
    [Priority(2)]
    public class EditPss : BaseDiabloTest
    {
        private GrantDetailsProfile grantDetailsProfile;

        private string futureDate;
        private string pastDate;
        private string today;
        private string newGrantNum;
        private EquityHolder equityHolder;
        private PerformanceRestrictedAward award;
        private readonly AwardType awardType;
        private readonly GrantStatus grantStatus;

        public EditPss(AwardType awardType, GrantStatus grantStatus)
        {
            this.awardType = awardType;
            this.grantStatus = grantStatus;
        }

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            var planId = TestData.PlanId.OptionPlan;
            var vestingTemplateId = TestData.VestingTemplateId.OneMonth;
            var performanceCycleId = TestData.PerformanceCycleId.OneMonthCycle;

            equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);

            award = (PerformanceRestrictedAward)AwardFactory.CreateAward(awardType, equityHolder.Id, planId, vestingTemplateId, performanceCycleId, DateTime.Now.AddMonths(-3));
            award = FixtureTemporaryEntities.CreateAndGetAward(award, grantStatus == GrantStatus.Active);
            grantDetailsProfile = new GrantDetailsProfile(Driver, award.AwardType, award.Id, SecuredPage).Load();

            // test params
            today = DiabloHelper.Today();
            futureDate = DiabloHelper.Date(DateTime.Today.AddYears(10));
            pastDate = DiabloHelper.Date(DateTime.Today.AddYears(-10));
            newGrantNum = StaticRandom.GetString();
        }

        /// <summary>
        /// Open PSS created, Change Plan to Award Plan Save
        /// </summary>
        [Test]
        public void GrantPssChangeOptionPlan_TC16590_TC24209()
        {
            var newPlanName = TestData.PlanName.AwardPlan;

            grantDetailsProfile.Reload();
            grantDetailsProfile.SelectPlan(newPlanName);
            GrantDetailsActions.SaveAndExit();
            grantDetailsProfile.Load();
            Assert.That(grantDetailsProfile.Plan, Is.EqualTo(newPlanName));
        }

        /// <summary>
        /// Open PSS Created, change Grant number to 2042
        /// </summary>
        [Test]
        public void GrantPssChangeGrantNumber_TC16591_TC24210()
        {
            grantDetailsProfile.Reload();
            grantDetailsProfile.EnterGrantNumber(newGrantNum);
            GrantDetailsActions.SaveAndExit();
            grantDetailsProfile.Load();
            Assert.That(grantDetailsProfile.GrantNumber, Is.EqualTo(newGrantNum));
        }


        /// <summary>
        /// Open PSS Created, Change Accounting Method Variable
        /// </summary>
        [Test]
        public void GrantPssChangeAccountingMethodFromFixedToVariable_TC16592_TC24211()
        {
            var value = "Variable";

            grantDetailsProfile.Reload();
            grantDetailsProfile.SelectAccountingMethod(value);
            GrantDetailsActions.SaveAndExit();
            grantDetailsProfile.Load();
            Assert.That(grantDetailsProfile.AccountingMethod, Is.EqualTo(value));
        }


        /// <summary>
        /// Open PSS Created, change Amortize Expense from to Future Date
        /// </summary>
        [Test]
        public void GrantPssChangeAmortizeExpenseToVestingStartDateWithFutureDate_TC16593_TC24212()
        {
            var value = "Vesting Start Date";

            grantDetailsProfile.Reload();
            grantDetailsProfile.SelectAmortizeExpenseFrom(value);
            grantDetailsProfile.EnterVestingStartDate(futureDate);
            GrantDetailsActions.SaveAndExit();
            grantDetailsProfile.Load();
            Assert.That(grantDetailsProfile.AmortizeExpenseFrom, Is.EqualTo(value));
            Assert.That(grantDetailsProfile.VestingStartDate, Is.EqualTo(futureDate));
        }

        /// <summary>
        /// Open PSS Created, Change Vesting Schedule to Cliff 5 year
        /// </summary>
        [Test]
        public void GrantPssChangeVestingScheduleToCliff5Year_TC16594_TC24213()
        {
            var value = TestData.VestingTemplateName.Cliff5Years;

            grantDetailsProfile.Reload();
            grantDetailsProfile.SelectVestingTemplate(value);
            GrantDetailsActions.SaveAndConfirm();
            //GrantDetailsActions.SaveAndExit();
            grantDetailsProfile.Load();
            Assert.That(grantDetailsProfile.VestingTemplate, Is.EqualTo(value));
        }

        /// <summary>
        /// Open PSS Created, change vesting start date to future date
        /// </summary>
        [Test]
        public void GrantPssChangeVestingStartDateToFutureDate_TC16595_TC24214()
        {
            grantDetailsProfile.Reload();
            grantDetailsProfile.EnterVestingStartDate(futureDate);
            GrantDetailsActions.SaveAndExit();
            grantDetailsProfile.Load();
            Assert.That(grantDetailsProfile.VestingStartDate, Is.EqualTo(futureDate));
        }

        /// <summary>
        /// Open PSS Created, change grant date to future date
        /// </summary>
        [Test]
        public void GrantPssChangeGrantDateToFutureDate_TC16596_TC24215()
        {
            grantDetailsProfile.Reload();
            grantDetailsProfile.EnterGrantDate(futureDate);
            GrantDetailsActions.SaveAndExit();
            grantDetailsProfile.Load();
            Assert.That(grantDetailsProfile.GrantDate, Is.EqualTo(futureDate));
        }

        /// <summary>
        /// Open PSS Created, change accounting create date to future date.
        /// </summary>
        [Test]
        public void GrantPssChangeAccountingCreateDateToFutureDate_TC16597_TC24216()
        {
            grantDetailsProfile.Reload();
            grantDetailsProfile.EnterAccountingCreateDate(futureDate);
            GrantDetailsActions.SaveAndExit();
            grantDetailsProfile.Load();
            Assert.That(grantDetailsProfile.AccountingCreateDate, Is.EqualTo(futureDate));
        }

        /// <summary>
        /// Open PSS Created, change vesting start date to date further in the past
        /// </summary>
        [Test]
        public void GrantPssChangeVestingStartDateToPastDate_TC16598_TC24217()
        {
            grantDetailsProfile.Reload();
            grantDetailsProfile.EnterVestingStartDate(pastDate);
            GrantDetailsActions.SaveAndExit();
            grantDetailsProfile.Load();
            Assert.That(grantDetailsProfile.VestingStartDate, Is.EqualTo(pastDate));
        }

        /// <summary>
        /// Open PSS Created, change grant date to date further in the past
        /// </summary>
        [Test]
        public void GrantPssChangeGrantDateToPastDate_TC16599_TC24218()
        {
            grantDetailsProfile.Reload();
            grantDetailsProfile.EnterGrantDate(pastDate);
            GrantDetailsActions.SaveAndExit();
            grantDetailsProfile.Load();
            Assert.That(grantDetailsProfile.GrantDate, Is.EqualTo(pastDate));
        }

        /// <summary>
        /// Open PSS Created, change accounting create date to date further in the past.
        /// </summary>
        [Test]
        public void GrantPssChangeAccountingCreateDateToPastDate_TC16600_TC24219()
        {
            grantDetailsProfile.Reload();
            grantDetailsProfile.EnterAccountingCreateDate(pastDate);
            GrantDetailsActions.SaveAndExit();
            grantDetailsProfile.Load();
            Assert.That(grantDetailsProfile.AccountingCreateDate, Is.EqualTo(pastDate));
        }

        /// <summary>
        /// Open PSS created, enter retirement eligibility date to today.
        /// </summary>
        [Test]
        public void GrantPssChangeRetirementEligibilityDateToToday_TC16601_TC24220()
        {
            grantDetailsProfile.Reload();
            grantDetailsProfile.EnterRetirementEligibilityDate(today);
            GrantDetailsActions.SaveAndExit();
            grantDetailsProfile.Load();
            Assert.That(grantDetailsProfile.RetirementEligibilityDate, Is.EqualTo(today));
        }

        /// <summary>
        /// Open PSS Created, enter award label.
        /// </summary>
        [Test]
        public void GrantPssChangeAwardLabel_TC16602_TC24221()
        {
            var label = TestData.GrantLabel.HceLabel;

            grantDetailsProfile.Reload();
            grantDetailsProfile.SelectLabel(label);
            GrantDetailsActions.SaveAndExit();
            grantDetailsProfile.Load();
            Assert.That(grantDetailsProfile.AwardLabels, Does.Contain(label));
        }

        /// <summary>
        /// Open PSS Created, enter Purchase Price $150, Save, and then Change to $50
        /// </summary>
        [TestCase(16604, 24223, 150)]
        [TestCase(16605, 24224, 50)]
        public void GrantPssChangePurchasePrice(int TC, int TC2, int newPrice)
        {
            grantDetailsProfile.Reload();
            grantDetailsProfile.EnterMarketPrice(newPrice);
            GrantDetailsActions.SaveAndExit();
            grantDetailsProfile.Load();
            Assert.That(grantDetailsProfile.MarketPriceAtGrantAsDecimal, Is.EqualTo(newPrice));
        }

        [Test]
        public void GrantPssChangePerformanceCycle_TC16606_TC24225()
        {
            grantDetailsProfile.Reload();

            if (awardType == AwardType.PSSM)
            {
                Assert.That(grantDetailsProfile.PerformanceCycleEnabled, Is.False);
                Assert.Pass();
            }

            var cycle = grantDetailsProfile.ChangePerformanceCycle();
            GrantDetailsActions.SaveAndExit();
            grantDetailsProfile.Load();
            Assert.That(grantDetailsProfile.PerformanceCycle, Is.EqualTo(cycle));
        }

        /// <summary>
        /// Open PSS Created enter Performance Type Market
        /// </summary>
        [Test]
        public void GrantPssChangePerformanceTypeToPerformance_TC16607_TC24226()
        {
            var value = "Performance";

            grantDetailsProfile.Reload();
            grantDetailsProfile.SelectPerformanceType(value);
            GrantDetailsActions.SaveAndExit();
            grantDetailsProfile.Load();
            Assert.That(grantDetailsProfile.PerformanceType, Is.EqualTo(value));
        }

        /// <summary>
        /// Open PSS Created, Update several fields, Save Exit, and then Revert these fields back to default 
        /// 
        /// Open PSS Created change all to default.	
        /// </summary>
        [Test]
        public void GrantPssUpdateSeveralFields_TC16628_TC24227()
        {
            var label = TestData.GrantLabel.HceLabel;
            var price = "100";
            var plan = TestData.PlanName.AwardPlan;

            grantDetailsProfile.Reload();
            grantDetailsProfile.SelectLabel(label);
            grantDetailsProfile.EnterMarketPrice(price);
            grantDetailsProfile.SelectPlan(plan);
            grantDetailsProfile.EnterGrantNumber(newGrantNum);
            GrantDetailsActions.Save();

            grantDetailsProfile.Reload();
            Assert.Multiple(() =>
            {
                Assert.That(grantDetailsProfile.AwardLabels, Does.Contain(label));
                Assert.That(grantDetailsProfile.MarketPriceAtGrant, Is.EqualTo(price));
                Assert.That(grantDetailsProfile.Plan, Is.EqualTo(plan));
                Assert.That(grantDetailsProfile.GrantNumber, Is.EqualTo(newGrantNum));
            });
        }
    }
}