using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Plans;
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
    [TestFixture(GrantStatus.Active)]
    [TestFixture(GrantStatus.Pending)]
    [Priority(2)]
    public class EditCsar : BaseDiabloTest
    {
        private readonly GrantStatus grantStatus;

        string today;
        string futureDate;
        string pastDate;

        GrantDetailsProfile page;
        EquityHolder equityHolder;
        StockIncentivePlan plan;
        CSAR award;
        public EditCsar(GrantStatus grantStatus)
        {
            this.grantStatus = grantStatus;
        }

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            var securityId = TestData.SecurityId.OptionShares;

            plan = PlanFactory.CreateStockIncentivePlan(CompanyId, securityId);
            plan.Id = FixtureTemporaryEntities.CreatePlan(plan);

            equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);

            award = AwardFactory.CreateCSAR(equityHolder.Id, plan.Id);
            award.AwardNumber = StaticRandom.GetString();
            award = FixtureTemporaryEntities.CreateAndGetAward(award, grantStatus == GrantStatus.Active);
            page = new GrantDetailsProfile(Driver, award.AwardType, award.Id, SecuredPage);

            // test params
            today = DiabloHelper.Today();
            futureDate = DiabloHelper.Date(DateTime.Today.AddYears(10));
            pastDate = DiabloHelper.Date(DateTime.Today.AddYears(-10));
        }

        [Test]
        public void ChangePlan_TC16482_TC24107()
        {
            var plan = TestData.PlanName.AwardPlan;
            page.Load().SelectPlan(plan);
            GrantDetailsActions.SaveAndExit();
            page.Load();
            Assert.That(page.Plan, Is.EqualTo(plan));
        }

        [Test]
        public void ChangeGrantNumber_TC16483_TC24108()
        {
            var newGrantNumber = GetNextName();

            page.Load().EnterGrantNumber(newGrantNumber);
            GrantDetailsActions.SaveAndExit();
            page.Load();
            Assert.That(page.GrantNumber, Is.EqualTo(newGrantNumber));
        }

        [Test]
        public void ChangeAccountingMethodVariable_TC16484_TC24109()
        {
            var value = "Variable";
            page.Load().SelectAccountingMethod(value);
            GrantDetailsActions.SaveAndExit();
            page.Load();
            Assert.That(page.AccountingMethod, Is.EqualTo(value));
        }

        [Test]
        public void ChangeAmortizeExpenseFromToFutureDate_TC16485_TC24110()
        {
            var value = "Vesting Start Date";
            page.Load().SelectAmortizeExpenseFrom(value);
            page.EnterVestingStartDate(futureDate);
            GrantDetailsActions.SaveAndExit();
            page.Load();
            Assert.That(page.AmortizeExpenseFrom, Is.EqualTo(value));
            Assert.That(page.VestingStartDate, Is.EqualTo(futureDate));
        }

        [Test]
        public void ChangeVestingSchedule_TC16486_TC24111()
        {
            var value = TestData.VestingTemplateName.Cliff5Years;
            page.Load().SelectVestingTemplate(value);
            GrantDetailsActions.SaveAndConfirm();
            page.Load();
            Assert.That(page.VestingTemplate, Is.EqualTo(value));
        }

        [Test]
        public void ChangeVestingStartDateToFutureDate_TC16487_TC24112()
        {
            page.Load().EnterVestingStartDate(futureDate);
            GrantDetailsActions.SaveAndExit();
            page.Load();
            Assert.That(page.VestingStartDate, Is.EqualTo(futureDate));
        }

        [Test]
        public void ChangeGrantDateToFutureDate_TC16488_TC24113()
        {
            page.Load().EnterGrantDate(futureDate);
            GrantDetailsActions.SaveAndExit();
            page.Load();
            Assert.That(page.GrantDate, Is.EqualTo(futureDate));
        }

        [Test]
        public void ChangeAccountingCreateDateToFutureDate_TC16489_TC24114()
        {
            page.Load().EnterAccountingCreateDate(futureDate);
            GrantDetailsActions.SaveAndExit();
            page.Load();
            Assert.That(page.AccountingCreateDate, Is.EqualTo(futureDate));
        }

        [Test]
        public void ChangeVestingStartDateToDateFurtherInThePast_TC16490_TC24115()
        {
            page.Load().EnterVestingStartDate(pastDate);
            GrantDetailsActions.SaveAndExit();
            page.Load();
            Assert.That(page.VestingStartDate, Is.EqualTo(pastDate));
        }

        [Test]
        public void ChangeGrantDateToDateFurtherInThePast_TC16491_TC24116()
        {
            page.Load().EnterGrantDate(pastDate);
            GrantDetailsActions.SaveAndExit();
            page.Load();
            Assert.That(page.GrantDate, Is.EqualTo(pastDate));
        }

        [Test]
        public void ChangeAccountingCreateDateToDateFurtherInThePast_TC16492_TC24117()
        {
            page.Load().EnterAccountingCreateDate(pastDate);
            GrantDetailsActions.SaveAndExit();
            page.Load();
            Assert.That(page.AccountingCreateDate, Is.EqualTo(pastDate));
        }

        [Test]
        public void EnterRetirementEligibilityDateToToday_TC16493_TC24118()
        {
            page.Load().EnterRetirementEligibilityDate(today);
            GrantDetailsActions.SaveAndExit();
            page.Load();
            Assert.That(page.RetirementEligibilityDate, Is.EqualTo(today));
        }

        [Test]
        public void EnterAwardLabel_TC16494_TC24119()
        {
            page.Load().SelectLabel(TestData.GrantLabel.HceLabel);
            GrantDetailsActions.SaveAndExit();
            page.Load();
            Assert.That(page.AwardLabels, Does.Contain(TestData.GrantLabel.HceLabel));
        }

        [Test]
        public void ChangeOptionExpirationToToday_TC16495_TC24120()
        {
            page.Load().EnterOptionExpirationDate(today);
            GrantDetailsActions.SaveAndExit();
            page.Load();
            Assert.That(page.OptionExpirationDate, Is.EqualTo(today));
        }

        [TestCase("16496, 24121", "150")]
        [TestCase("16497, 24122", "50")]
        public void ChangePurchasePriceTo150_TC(string TC, string value)
        {
            page.Load().EnterGrantPrice(value);
            GrantDetailsActions.SaveAndExit();
            page.Load();
            Assert.That(page.GrantPrice, Is.EqualTo(value));
        }

        [Test]
        public void ChangeAllToDefault_TC16498_TC24123()
        {
            var plan = TestData.PlanName.OptionPlan;
            var method = "Variable";
            var expense = "Grant Date";
            var date = DiabloHelper.Date(DateTime.Now.AddYears(-2));

            page.Load().SelectPlan(plan);
            page.SelectAccountingMethod(method);
            page.SelectAmortizeExpenseFrom(expense);

            page.EnterGrantDate(date);
            page.EnterAccountingCreateDate(date);
            page.EnterRetirementEligibilityDate(date);
            page.EnterOptionExpirationDate(date);

            GrantDetailsActions.SaveAndExit();

            page.Load();
            Assert.That(page.Plan, Is.EqualTo(plan));
            Assert.That(page.AccountingMethod, Is.EqualTo(method));
            Assert.That(page.AmortizeExpenseFrom, Is.EqualTo(expense));

            Assert.That(page.GrantDate, Is.EqualTo(date));
            Assert.That(page.AccountingCreateDate, Is.EqualTo(date));
            Assert.That(page.RetirementEligibilityDate, Is.EqualTo(date));
            Assert.That(page.OptionExpirationDate, Is.EqualTo(date));
        }
    }
}
