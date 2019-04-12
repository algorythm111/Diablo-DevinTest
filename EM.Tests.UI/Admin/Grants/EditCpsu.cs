using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Plans;
using EM.Tests.UI.Factory;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;

namespace EM.Tests.UI.Admin.Grants
{
    [Priority(3)]
    [TestFixture(AwardType.CPSUB, GrantStatus.Active)]
    [TestFixture(AwardType.CPSUB, GrantStatus.Pending)]
    [TestFixture(AwardType.CPSUM, GrantStatus.Active)]
    [TestFixture(AwardType.CPSUM, GrantStatus.Pending)]
    public class EditCpsu : BaseDiabloTest
    {
        private readonly AwardType awardType;
        private readonly GrantStatus grantStatus;
        private StockIncentivePlan plan;
        private PerformanceCycleParameter cycle;
        private EquityHolder equityHolder;
        private PerformanceRestrictedAward award;
        private GrantDetailsProfile grantDetailsProfile;
        private string futureDate;
        private string pastDate;
        private string today;

        public EditCpsu(AwardType awardType, GrantStatus grantStatus)
        {
            this.awardType = awardType;
            this.grantStatus = grantStatus;
        }

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.Id = FixtureTemporaryEntities.CreatePlan(plan);

            cycle = PerformanceCycleFactory.PerformanceCycle(plan.Id, plan.PlanName);
            cycle.Id = FixtureTemporaryEntities.CreatePerformanceCycleParameter(cycle);

            equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);

            var date = DateTime.Now.AddMonths(-3);
            award = (PerformanceRestrictedAward)AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneMonth, cycle.Id, date);
            award.AwardNumber = GetNextName();
            award = FixtureTemporaryEntities.CreateAndGetAward(award, grantStatus == GrantStatus.Active);
            grantDetailsProfile = new GrantDetailsProfile(Driver, award.AwardType, award.Id, SecuredPage);

            // test params
            today = DiabloHelper.Today();
            futureDate = DiabloHelper.Date(DateTime.Today.AddYears(10));
            pastDate = DiabloHelper.Date(DateTime.Today.AddYears(-10));
        }

        /// <summary>
        /// Open CRSU created, Change Plan to Award Plan Save
        /// </summary>
        [Test]
        public void GrantCpsuChangePlan_TC16630_TC24247()
        {
            var plan = TestData.PlanName.AwardPlan;

            grantDetailsProfile.Load();
            grantDetailsProfile.SelectPlan(plan);
            GrantDetailsActions.Save();

            grantDetailsProfile.Load();
            Assert.AreEqual(plan, grantDetailsProfile.Plan);
        }

        /// <summary>
        /// Open CRSU Created, change Grant number to 2042
        /// </summary>
        [Test]
        public void GrantCpsuChangeGrantNumber_TC16631_TC24248()
        {
            var newGrantNum = GetNextName();
            grantDetailsProfile.Load().EnterGrantNumber(newGrantNum);
            GrantDetailsActions.Save();

            grantDetailsProfile.Load();
            Assert.AreEqual(newGrantNum, grantDetailsProfile.GrantNumber);
        }

        /// <summary>
        /// Open CRSU Created, Change Accounting Method Variable
        /// </summary>
        [Test]
        public void GrantCpsuChangeAccountingMethodFromFixedToVariable_TC16632_TC24249()
        {
            var value = "Variable";
            grantDetailsProfile.Load().SelectAccountingMethod(value);
            GrantDetailsActions.Save();

            grantDetailsProfile.Load();
            Assert.AreEqual(value, grantDetailsProfile.AccountingMethod);
        }

        /// <summary>
        /// Open CRSU Created, change Amortize Expense from to Future Date
        /// </summary>
        [Test]
        public void GrantCpsuChangeAmortizeExpenseFromToFutureDate_TC16633_TC24250()
        {
            var value = "Vesting Start Date";
            grantDetailsProfile.Load().SelectAmortizeExpenseFrom(value);
            grantDetailsProfile.EnterVestingStartDate(futureDate);
            GrantDetailsActions.Save();

            grantDetailsProfile.Load();
            Assert.AreEqual(value, grantDetailsProfile.AmortizeExpenseFrom);
            Assert.AreEqual(futureDate, grantDetailsProfile.VestingStartDate);
        }

        /// <summary>
        /// Open CRSU Created, Change Vesting Schedule to Cliff 5 year
        /// </summary>
        [Test]
        public void GrantCpsuChangeVestingSchedule_TC16634_TC24251()
        {
            var value = TestData.VestingTemplateName.Cliff5Years;
            grantDetailsProfile.Load().SelectVestingTemplate(value);
            GrantDetailsActions.SaveAndConfirm();
            grantDetailsProfile.Load();
            Assert.AreEqual(value, grantDetailsProfile.VestingTemplate);
        }

        /// <summary>
        /// Open CRSU Created, change vesting start date to future date
        /// </summary>
        [Test]
        public void GrantCpsuChangeVestingStartDateToFutureDate_TC16635_TC24252()
        {
            grantDetailsProfile.Load().EnterVestingStartDate(futureDate);
            GrantDetailsActions.Save();

            grantDetailsProfile.Load();
            Assert.AreEqual(futureDate, grantDetailsProfile.VestingStartDate);
        }

        /// <summary>
        /// Open CRSU Created, change grant date to future date
        /// </summary>
        [Test]
        public void GrantCpsuChangeGrantDateToFutureDate_TC16636_TC24253()
        {
            grantDetailsProfile.Load().EnterGrantDate(futureDate);
            GrantDetailsActions.Save();

            grantDetailsProfile.Load();
            Assert.AreEqual(futureDate, grantDetailsProfile.GrantDate);
        }

        /// <summary>
        /// Open CRSU Created, change accounting create date to future date.
        /// </summary>
        [Test]
        public void GrantCpsuChangeAccountingCreateDateToFutureDate_TC16637_TC24254()
        {
            grantDetailsProfile.Load().EnterAccountingCreateDate(futureDate);
            GrantDetailsActions.Save();

            grantDetailsProfile.Load();
            Assert.AreEqual(futureDate, grantDetailsProfile.AccountingCreateDate);
        }


        /// <summary>
        /// Open CRSU Created, change vesting start date to date further in the past
        /// </summary>
        [Test]
        public void GrantCpsuChangeVestingStartDateToPastDate_TC16638_TC24255()
        {
            grantDetailsProfile.Load().EnterVestingStartDate(pastDate);
            GrantDetailsActions.Save();

            grantDetailsProfile.Load();
            Assert.AreEqual(pastDate, grantDetailsProfile.VestingStartDate);
        }

        /// <summary>
        /// Open CRSU Created, change grant date to date further in the past
        /// </summary>
        [Test]
        public void GrantCpsuChangeGrantDateToPastDate_TC16639_TC24256()
        {
            grantDetailsProfile.Load().EnterGrantDate(pastDate);
            GrantDetailsActions.Save();

            grantDetailsProfile.Load();
            Assert.AreEqual(pastDate, grantDetailsProfile.GrantDate);
        }

        /// <summary>
        /// Open CRSU Created, change accounting create date to date further in the past.
        /// </summary>
        [Test]
        public void GrantCpsuChangeAccountingCreateDateToPastDate_TC16640_TC24257()
        {
            grantDetailsProfile.Load().EnterAccountingCreateDate(pastDate);
            GrantDetailsActions.Save();

            grantDetailsProfile.Load();
            Assert.AreEqual(pastDate, grantDetailsProfile.AccountingCreateDate);
        }

        /// <summary>
        /// Open CRSU created, enter retirement eligibility date to today.
        /// </summary>
        [Test]
        public void GrantCpsuChangeRetirementEligibilityDateToToday_TC16641_TC24258()
        {
            grantDetailsProfile.Load().EnterRetirementEligibilityDate(today);
            GrantDetailsActions.Save();

            grantDetailsProfile.Load();
            Assert.AreEqual(today, grantDetailsProfile.RetirementEligibilityDate);
        }

        /// <summary>
        /// Open CRSU Created, enter award label.
        /// </summary>
        [Test] // not working yet
        public void GrantCpsuEnterAwardLabel_TC16642_TC24259()
        {
            var label = TestData.GrantLabel.HceLabel;
            grantDetailsProfile.Load().SelectLabel(label);
            GrantDetailsActions.Save();

            grantDetailsProfile.Load();
            Assert.That(grantDetailsProfile.AwardLabels, Does.Contain(label));
        }

        /// <summary>
        /// Open CRSU Created, enter Purchase Price $150, save
        /// </summary>
        [TestCase("16644, 24261", "150")]
        [TestCase("16645, 24262", "50")]
        public void GrantCpsuEditPurchasePrice_TC16644_TC24261(string TC, string value)
        {
            grantDetailsProfile.Load().EnterMarketPrice(value);
            GrantDetailsActions.Save();
            grantDetailsProfile.Load();
            Assert.AreEqual(value, grantDetailsProfile.MarketPriceAtGrant);
        }

        /// <summary>
        /// Open CRSU Created, Update several fields, Save Exit, and then Revert these fields to default 
        /// </summary>
        [Test]
        public void GrantCpsuChangeAllToDefault_TC16646_TC24263()
        {
            var price = "100";
            var value = "Other";
            var comment = "Lorem Ipsum";

            grantDetailsProfile.Load().EnterGrantComment(comment)
                .EnterMarketPrice(price)
                .SelectSuspendVestProcessing(value);
            GrantDetailsActions.Save();

            grantDetailsProfile.Load();
            Assert.AreEqual(price, grantDetailsProfile.MarketPriceAtGrant);
            Assert.AreEqual(comment, grantDetailsProfile.GrantComment);
            Assert.AreEqual(value, grantDetailsProfile.SuspendVestProcessing);
        }
    }
}