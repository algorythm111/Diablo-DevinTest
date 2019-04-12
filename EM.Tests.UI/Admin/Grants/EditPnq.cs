using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Equityholders;
using EM.Tests.UI.Factory;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Linq;

namespace EM.Tests.UI.Admin.Grants
{
    [TestFixture(GrantStatus.Active)]
    [TestFixture(GrantStatus.Pending)]
    [Priority(3)]
    public class EditPnq : BaseDiabloTest
    {
        private GrantDetailsProfile page;

        private string futureDate;
        private string pastDate;
        private string today;
        private string newGrantNum;

        EquityHolder equityHolder;
        PNQ award;

        GrantStatus grantStatus;
        public EditPnq(GrantStatus grantStatus)
        {
            this.grantStatus = grantStatus;
        }

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            var perfCycleId = ApiClient.GetPerformanceCycleParameters().Single(x => x.CycleScheduleName == TestData.PerformanceCycleName.OneMonthCycle).Id;
            var vestingTemlateId = ApiClient.GetVestingTemplates().Single(x => x.ScheduleName == TestData.VestingTemplateName.OneMonth).Id;

            equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);

            var date = DateTime.Now.AddMonths(-3);
            award = new PNQ()
            {
                GrantDate = date,
                VestingStartDate = date,
                AccountingCreateDate = date,
                EquityHolder = equityHolder,
                PlanId = TestData.PlanId.OptionPlan,
                SharesGranted = 200,
                GrantPrice = 100,
                PerformanceTreatmentType = PerformanceTreatmentType.Performance,
                PerformanceScheduleId = perfCycleId,
                VestingTemplateId = vestingTemlateId,
                AwardNumber = StaticRandom.GetString(),
            };

            award = FixtureTemporaryEntities.CreateAndGetAward(award, grantStatus == GrantStatus.Active);
        }

        [SetUp]
        public void SetUp()
        {
            // test params
            today = DiabloHelper.Today();
            futureDate = DiabloHelper.Date(DateTime.Today.AddYears(10));
            pastDate = DiabloHelper.Date(DateTime.Today.AddYears(-10));
            newGrantNum = StaticRandom.GetString();

            page = new GrantDetailsProfile(Driver, award.AwardType, award.Id, SecuredPage).Load();
        }

        /// <summary>
        /// Open PNQ created, Change Plan to Award Plan Save
        /// </summary>
        [Test]
        public void OpenPnqChangeOptionPlan_TC16648()
        {
            page.SelectPlan(TestData.PlanName.AwardPlan);
            GrantDetailsActions.Save();
            page.Load();
            Assert.AreEqual(TestData.PlanName.AwardPlan, page.Plan);
        }

        /// <summary>
        /// Open PNQ created, change Grant number to 2042
        /// </summary>
        [Test]
        public void OpenPnqChangeGrantNumber_TC16649()
        {
            page.EnterGrantNumber(newGrantNum);
            GrantDetailsActions.Save();
            page.Load();
            Assert.AreEqual(newGrantNum, page.GrantNumber);
        }


        /// <summary>
        /// Open PNQ created, Change Accounting Method Variable
        /// </summary>
        [Test]
        public void OpenPnqChangeAccountingMethodFromFixedToVariable_TC16650()
        {
            var value = "Variable";
            page.SelectAccountingMethod(value);
            GrantDetailsActions.Save();
            page.Load();
            Assert.AreEqual(value, page.AccountingMethod);
        }


        /// <summary>
        /// Open PNQ created, change Amortize Expense from to Future Date
        /// </summary>
        [Test]
        public void OpenPnqChangeAmortizeExpenseToFutureDate_TC16651()
        {
            var value = "Vesting Start Date";
            page.SelectAmortizeExpenseFrom(value);
            page.EnterVestingStartDate(futureDate);
            GrantDetailsActions.Save();
            page.Load();
            Assert.AreEqual(value, page.AmortizeExpenseFrom);
            Assert.AreEqual(futureDate, page.VestingStartDate);
        }

        /// <summary>
        /// Open PNQ created, Change Vesting Schedule to Cliff 5 year
        /// </summary>
        [Test]
        public void OpenPnqChangeVestingScheduleToCliff5Year_TC16652()
        {
            var value = TestData.VestingTemplateName.Cliff5Years;
            page.SelectVestingTemplate(value);
            GrantDetailsActions.SaveAndConfirm();
            page.Load();
            Assert.AreEqual(value, page.VestingTemplate);
        }

        /// <summary>
        /// Open PNQ created, change vesting start date to future date
        /// </summary>
        [Test]
        public void OpenPnqChangeVestingStartDateToFutureDate_TC16653()
        {
            page.EnterVestingStartDate(futureDate);
            GrantDetailsActions.Save();
            page.Load();
            Assert.AreEqual(futureDate, page.VestingStartDate);
        }

        /// <summary>
        /// Open PNQ created, change grant date to future date
        /// </summary>
        [Test]
        public void OpenPnqChangeGrantDateToFutureDate_TC16654()
        {
            page.EnterGrantDate(futureDate);
            GrantDetailsActions.Save();
            page.Load();
            Assert.AreEqual(futureDate, page.GrantDate);
        }

        /// <summary>
        /// Open PNQ created, change accounting create date to future date.
        /// </summary>
        [Test]
        public void OpenPnqChangeAccountingCreateDateToFutureDate_TC16655()
        {
            page.EnterAccountingCreateDate(futureDate);
            GrantDetailsActions.Save();
            page.Load();
            Assert.AreEqual(futureDate, page.AccountingCreateDate);
        }

        /// <summary>
        /// Open PNQ created, change vesting start date to date further in the past
        /// </summary>
        [Test]
        public void OpenPnqChangeVestingStartDateToPastDate_TC16656()
        {
            page.EnterVestingStartDate(pastDate);
            GrantDetailsActions.Save();
            page.Load();
            Assert.AreEqual(pastDate, page.VestingStartDate);
        }

        /// <summary>
        /// Open PNQ created, change grant date to date further in the past
        /// </summary>
        [Test]
        public void OpenPnqChangeGrantDateToPastDate_TC16657()
        {
            page.EnterGrantDate(pastDate);
            GrantDetailsActions.Save();
            page.Load();
            Assert.AreEqual(pastDate, page.GrantDate);
        }

        /// <summary>
        /// Open PNQ created, change accounting create date to date further in the past.
        /// </summary>
        [Test]
        public void OpenPnqChangeAccountingCreateDateToPastDate_TC16658()
        {
            page.EnterAccountingCreateDate(pastDate);
            GrantDetailsActions.Save();
            page.Load();
            Assert.AreEqual(pastDate, page.AccountingCreateDate);
        }

        /// <summary>
        /// Open PNQ created, enter retirement eligibility date to today.
        /// </summary>
        [Test]
        public void OpenPnqChangeRetirementEligibilityDateToToday_TC16659()
        {
            page.EnterRetirementEligibilityDate(today);
            GrantDetailsActions.Save();
            page.Load();
            Assert.AreEqual(today, page.RetirementEligibilityDate);
        }

        /// <summary>
        /// Open PNQ created, enter award label.
        /// </summary>
        [Test]
        public void OpenPnqChangeAwardLabel_TC16660()
        {
            var label = TestData.GrantLabel.HceLabel;
            page.SelectLabel(label);
            GrantDetailsActions.Save();
            page.Load();
            Assert.That(page.AwardLabels, Does.Contain(label));
        }

        [Test]
        public void OpenPnqChangeOptionExpirationToToday_TC16661()
        {
            page.EnterOptionExpirationDate(today);
            GrantDetailsActions.Save();
            page.Load();
            Assert.AreEqual(today, page.OptionExpirationDate);
        }

        /// <summary>
        /// Open PNQ created, enter Purchase Price $150, Save
        /// </summary>
        [Test]
        public void OpenPnqChangePurchasePrice150_TC16662()
        {
            var value = "150";

            page.EnterGrantPrice(value);
            GrantDetailsActions.Save();
            page.Load();
            Assert.AreEqual(value, page.GrantPrice);
        }

        /// <summary>
        /// Open PNQ created, enter Purchase Price $50, Save
        /// </summary>
        [Test]
        public void OpenPnqChangePurchasePrice50_TC16663()
        {
            var value = "50";

            page.EnterGrantPrice(value);
            GrantDetailsActions.Save();
            page.Load();
            Assert.AreEqual(value, page.GrantPrice);
        }

        /// <summary>
        /// Open PNQ created, Update several fields, Save Exit, and then Revert these fields back to default 
        /// 
        /// Open PNQ created change all to default.	
        /// </summary>
        [Test]
        public void OpenPnqUpdateSeveralFields_TC16664()
        {
            var label = TestData.GrantLabel.HceLabel;
            var plan = TestData.PlanName.AwardPlan;

            page.SelectLabel(label);
            page.SelectPlan(plan);
            page.EnterGrantNumber(newGrantNum);
            GrantDetailsActions.Save();

            page.Load();
            Assert.That(page.AwardLabels, Does.Contain(label));
            Assert.AreEqual(plan, page.Plan);
            Assert.AreEqual(newGrantNum, page.GrantNumber);
        }
    }
}