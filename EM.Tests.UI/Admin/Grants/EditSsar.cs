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
    public class EditSsar : BaseDiabloTest
    {
        private readonly GrantStatus grantStatus;

        string today;
        string futureDate;
        string pastDate;
        string newGrantNum;

        GrantDetailsProfile page;

        StockIncentivePlan plan;
        EquityHolder equityHolder;
        IAward award;

        public EditSsar(GrantStatus grantStatus)
        {
            this.grantStatus = grantStatus;
        }

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.Id = FixtureTemporaryEntities.CreatePlan(plan);

            equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);

            award = AwardFactory.CreateSSAR(equityHolder.Id, plan.Id);
            award.AwardNumber = StaticRandom.GetString();
            award = FixtureTemporaryEntities.CreateAndGetAward(award, grantStatus == GrantStatus.Active);
            page = new GrantDetailsProfile(Driver, award.AwardType, award.Id, SecuredPage);

            // test params
            today = DiabloHelper.Today();
            futureDate = DiabloHelper.Date(DateTime.Today.AddYears(10));
            pastDate = DiabloHelper.Date(DateTime.Today.AddYears(-10));
            newGrantNum = StaticRandom.GetString();
        }

        [Test]
        [Priority(2)]
        public void GrantSsarChangePlan_TC16500_TC24124()
        {
            var plan = TestData.PlanName.AwardPlan;
            page.Load().SelectPlan(plan);
            GrantDetailsActions.Save();
            page.Load();
            Assert.That(page.Plan, Is.EqualTo(plan));
        }

        [Test]
        [Priority(2)]
        public void GrantSsarChangeGrantNumber_TC16501_TC15994_TC24125()
        {
            page.Load().EnterGrantNumber(newGrantNum);
            GrantDetailsActions.Save();
            page.Load();
            Assert.That(page.GrantNumber, Is.EqualTo(newGrantNum));
            Assert.That(page.AwardType, Is.EqualTo(award.AwardType));
        }

        [Test]
        [Priority(2)]
        public void GrantSsarChangeAccountingMethodVariable_TC16502_TC24126()
        {
            var value = "Variable";
            page.Load().SelectAccountingMethod(value);
            GrantDetailsActions.Save();
            page.Load();
            Assert.That(page.AccountingMethod, Is.EqualTo(value));
        }

        [Test]
        [Priority(2)]
        public void GrantSsarChangeAmortizeExpenseFromToFutureDate_TC16503_TC24127()
        {
            var value = "Vesting Start Date";
            page.Load().SelectAmortizeExpenseFrom(value);
            page.EnterVestingStartDate(futureDate);
            GrantDetailsActions.Save();
            page.Load();
            Assert.That(page.AmortizeExpenseFrom, Is.EqualTo(value));
            Assert.That(page.VestingStartDate, Is.EqualTo(futureDate));
        }

        [Test]
        [Priority(2)]
        public void GrantSsarChangeVestingSchedule_TC16504_TC24128()
        {
            var value = TestData.VestingTemplateName.Cliff5Years;
            page.Load().SelectVestingTemplate(value);
            GrantDetailsActions.SaveAndConfirm();
            // GrantDetailsActions.Save();
            page.Load();
            Assert.That(page.VestingTemplate, Is.EqualTo(value));
        }

        [Test]
        [Priority(2)]
        public void GrantSsarChangeVestingStartDateToFutureDate_TC16505_TC24129()
        {
            page.Load().EnterVestingStartDate(futureDate);
            GrantDetailsActions.Save();
            page.Load();
            Assert.That(page.VestingStartDate, Is.EqualTo(futureDate));
        }

        [Test]
        [Priority(2)]
        public void GrantSsarChangeGrantDateToFutureDate_TC16506_TC24130()
        {
            page.Load().EnterGrantDate(futureDate);
            GrantDetailsActions.Save();
            page.Load();
            Assert.That(page.GrantDate, Is.EqualTo(futureDate));
        }

        [Test]
        [Priority(2)]
        public void GrantSsarChangeAccountingCreateDateToFutureDate_TC16507_TC24131()
        {
            page.Load().EnterAccountingCreateDate(futureDate);
            GrantDetailsActions.Save();
            page.Load();
            Assert.That(page.AccountingCreateDate, Is.EqualTo(futureDate));
        }

        [Test]
        [Priority(2)]
        public void GrantSsarChangeVestingStartDateToDateFurtherInThePast_TC16508_TC24132()
        {
            page.Load().EnterVestingStartDate(pastDate);
            GrantDetailsActions.Save();
            page.Load();
            Assert.That(page.VestingStartDate, Is.EqualTo(pastDate));
        }

        [Test]
        [Priority(2)]
        public void GrantSsarChangeGrantDateToDateFurtherInThePast_TC16509_TC24133()
        {
            page.Load().EnterGrantDate(pastDate);
            GrantDetailsActions.Save();
            page.Load();
            Assert.That(page.GrantDate, Is.EqualTo(pastDate));
        }

        [Test]
        [Priority(2)]
        public void GrantSsarChangeAccountingCreateDateToDateFurtherInThePast_TC16510_TC24134()
        {
            page.Load().EnterAccountingCreateDate(pastDate);
            GrantDetailsActions.Save();
            page.Load();
            Assert.That(page.AccountingCreateDate, Is.EqualTo(pastDate));
        }

        [Test]
        [Priority(2)]
        public void GrantSsarEnterRetirementEligibilityDateToToday_TC16511_TC24135()
        {
            page.Load().EnterRetirementEligibilityDate(today);
            GrantDetailsActions.Save();
            page.Load();
            Assert.That(page.RetirementEligibilityDate, Is.EqualTo(today));
        }

        [Test]
        [Priority(2)]
        public void GrantSsarEnterAwardLabel_TC16512_TC24136()
        {
            page.Load().SelectLabel(TestData.GrantLabel.HceLabel);
            GrantDetailsActions.Save();
            page.Load();
            Assert.That(page.AwardLabels, Does.Contain(TestData.GrantLabel.HceLabel));
        }

        [Test]
        [Priority(2)]
        public void GrantSsarChangeOptionExpirationToToday_TC16513_TC24137()
        {
            page.Load().EnterOptionExpirationDate(today);
            GrantDetailsActions.Save();
            page.Load();
            Assert.That(page.OptionExpirationDate, Is.EqualTo(today));
        }

        [TestCase("16514, 24138", "50")]
        [TestCase("16515, 24139", "150")]
        [Priority(2)]
        public void GrantSsarChangePurchasePrice(string TC, string value)
        {
            page.Load().EnterGrantPrice(value);
            GrantDetailsActions.Save();
            page.Load();
            Assert.That(page.GrantPrice, Is.EqualTo(value));
        }

        [Test]
        [Priority(2)]
        public void GrantSsarChangeAllToDefault_TC16516_TC24140()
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

            GrantDetailsActions.Save();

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
