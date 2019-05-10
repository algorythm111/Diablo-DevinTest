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
    [TestFixture(AwardType.PSUB, GrantStatus.Active)]
    [TestFixture(AwardType.PSUB, GrantStatus.Pending)]
    [TestFixture(AwardType.PSUM, GrantStatus.Active)]
    [TestFixture(AwardType.PSUM, GrantStatus.Pending)]
    public class EditPsu : BaseDiabloTest
    {
        private GrantDetailsProfile page;

        private string futureDate;
        private string pastDate;
        private string today;
        private string newGrantNum;

        EquityHolder equityHolder;
        PerformanceRestrictedAward award;
        private readonly AwardType awardType;
        private readonly GrantStatus grantStatus;

        public EditPsu(AwardType awardType, GrantStatus grantStatus)
        {
            this.awardType = awardType;
            this.grantStatus = grantStatus;
        }

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);

            award = (PerformanceRestrictedAward)AwardFactory.CreateAward(awardType, equityHolder.Id);
            award.AwardNumber = GetNextName();
            award = FixtureTemporaryEntities.CreateAndGetAward(award, grantStatus == GrantStatus.Active);
            page = new GrantDetailsProfile(Driver, award.AwardType, award.Id, SecuredPage);

            // test params
            today = DiabloHelper.Today();
            futureDate = DiabloHelper.Date(DateTime.Today.AddYears(10));
            pastDate = DiabloHelper.Date(DateTime.Today.AddYears(-10));
            newGrantNum = StaticRandom.GetString();
        }

        /// <summary>
        /// Open PSU created, Change Plan to Award Plan Save
        /// </summary>
        [Test]
        [Priority(1)]
        public void GrantPsumChangeOptionPlan_TC16610_TC24228()
        {
            page.Load().SelectPlan(TestData.PlanName.AwardPlan);
            GrantDetailsActions.Save();
            page.Load();
            Assert.That(page.Plan, Is.EqualTo(TestData.PlanName.AwardPlan));
        }

        /// <summary>
        /// Open PSU Created, change Grant number to 2042
        /// </summary>
        [Test]
        [Priority(1)]
        public void GrantPsumChangeGrantNumber_TC16611_TC24229()
        {
            var newGrantNum = GetNextName();
            page.Load().EnterGrantNumber(newGrantNum);
            GrantDetailsActions.Save();
            page.Load();
            Assert.That(page.GrantNumber, Is.EqualTo(newGrantNum));
        }


        /// <summary>
        /// Open PSU Created, Change Accounting Method Variable
        /// </summary>
        [Test]
        [Priority(1)]
        public void GrantPsumChangeAccountingMethodFromFixedToVariable_TC16612_TC24230()
        {
            var value = "Variable";
            page.Load().SelectAccountingMethod(value);
            GrantDetailsActions.Save();
            page.Load();
            Assert.That(page.AccountingMethod, Is.EqualTo(value));
        }


        /// <summary>
        /// Open PSU Created, change Amortize Expense from to Future Date
        /// </summary>
        [Test]
        [Priority(1)]
        public void GrantPsumChangeAmortizeExpenseToVestingStartDateWithFutureDate_TC16613_TC24231()
        {
            var value = "Vesting Start Date";
            page.Load().SelectAmortizeExpenseFrom(value);
            page.EnterVestingStartDate(futureDate);
            GrantDetailsActions.Save();
            page.Load();
            Assert.That(page.AmortizeExpenseFrom, Is.EqualTo(value));
            Assert.That(page.VestingStartDate, Is.EqualTo(futureDate));
        }

        /// <summary>
        /// Open PSU Created, Change Vesting Schedule to Cliff 5 year
        /// </summary>
        [Test]
        [Priority(1)]
        public void GrantPsumChangeVestingSchedule_TC16614_TC24232()
        {
            var value = TestData.VestingTemplateName.Cliff5Years;
            page.Load().SelectVestingTemplate(value);
            GrantDetailsActions.SaveAndConfirm();
            page.Load();
            Assert.That(page.VestingTemplate, Is.EqualTo(value));
        }

        /// <summary>
        /// Open PSU Created, change vesting start date to future date
        /// </summary>
        [Test]
        [Priority(1)]
        public void GrantPsumChangeVestingStartDateToFutureDate_TC16615_TC24233()
        {
            page.Load().EnterVestingStartDate(futureDate);
            GrantDetailsActions.Save();
            page.Load();
            Assert.That(page.VestingStartDate, Is.EqualTo(futureDate));
        }

        /// <summary>
        /// open PSU Created, change grant date to future date
        /// </summary>
        [Test]
        [Priority(1)]
        public void GrantPsumChangeGrantDateToFutureDate_TC16616_TC24234()
        {
            page.Load().EnterGrantDate(futureDate);
            GrantDetailsActions.Save();
            page.Load();
            Assert.That(page.GrantDate, Is.EqualTo(futureDate));
        }

        /// <summary>
        /// open PSU Created, change accounting create date to future date.
        /// </summary>
        [Test]
        [Priority(1)]
        public void GrantPsumChangeAccountingCreateDateToFutureDate_TC16617_TC24235()
        {
            page.Load().EnterAccountingCreateDate(futureDate);
            GrantDetailsActions.Save();
            page.Load();
            Assert.That(page.AccountingCreateDate, Is.EqualTo(futureDate));
        }

        /// <summary>
        /// Open PSU Created, change vesting start date to date further in the past
        /// </summary>
        [Test]
        [Priority(1)]
        public void GrantPsumChangeVestingStartDateToPastDate_TC16618_TC24236()
        {
            page.Load().EnterVestingStartDate(pastDate);
            GrantDetailsActions.Save();
            page.Load();
            Assert.That(page.VestingStartDate, Is.EqualTo(pastDate));
        }

        /// <summary>
        /// open PSU Created, change grant date to date further in the past
        /// </summary>
        [Test]
        [Priority(1)]
        public void GrantPsumChangeGrantDateToPastDate_TC16619_TC24237()
        {
            page.Load().EnterGrantDate(pastDate);
            GrantDetailsActions.Save();
            page.Load();
            Assert.That(page.GrantDate, Is.EqualTo(pastDate));
        }

        /// <summary>
        /// open PSU Created, change accounting create date to date further in the past.
        /// </summary>
        [Test]
        [Priority(1)]
        public void GrantPsumChangeAccountingCreateDateToPastDate_TC16620_TC24238()
        {
            page.Load().EnterAccountingCreateDate(pastDate);
            GrantDetailsActions.Save();
            page.Load();
            Assert.That(page.AccountingCreateDate, Is.EqualTo(pastDate));
        }

        /// <summary>
        /// open PSU created, enter retirement eligibility date to today.
        /// </summary>
        [Test]
        [Priority(1)]
        public void GrantPsumChangeRetirementEligibilityDateToToday_TC16621_TC24239()
        {
            page.Load().EnterRetirementEligibilityDate(today);
            GrantDetailsActions.Save();
            page.Load();
            Assert.That(page.RetirementEligibilityDate, Is.EqualTo(today));
        }

        /// <summary>
        /// open PSU Created, enter award label.
        /// </summary>
        [Test]
        [Priority(1)]
        public void GrantPsumChangeAwardLabel_TC16622_TC24240()
        {
            var label = TestData.GrantLabel.HceLabel;
            page.Load().SelectLabel(label);
            GrantDetailsActions.Save();
            page.Load();
            Assert.That(page.AwardLabels, Does.Contain(label));
        }

        /// <summary>
        /// Open PSU Created, enter Purchase Price $150, Save, and then Change to $50
        /// </summary>
        [TestCase("16624, 24242", "150")]
        [TestCase("16624, 24243", "50")]
        [Priority(1)]
        public void GrantPsumChangePurchasePrice(string TC, string value)
        {
            page.Load().EnterMarketPrice(value);
            GrantDetailsActions.Save();
            page.Load();
            Assert.That(page.MarketPriceAtGrant, Is.EqualTo(value));
        }

        /// <summary>
        /// Open PSU Created enter Performance Type Market
        /// </summary>
        [Test]
        [Priority(1)]
        public void GrantPsumEnterPerformanceTypeMarket_TC16627_TC24245()
        {
            var value = "Market";
            page.Load().SelectPerformanceType(value);
            GrantDetailsActions.Save();
            page.Load();
            Assert.That(page.PerformanceType, Is.EqualTo(value));
        }


        /// <summary>
        /// Open PSU Created, Update several fields, Save Exit, and then Revert these fields back to default 
        /// 
        /// Open PSU Created change all to default.	
        /// </summary>
        [Test]
        [Priority(1)]
        public void GrantPsumUpdateSeveralFields_TC16628_TC24246()
        {
            var plan = TestData.PlanName.AwardPlan;
            var price = "100";
            var label = TestData.GrantLabel.HceLabel;

            page.Load().EnterGrantNumber(newGrantNum);
            page.SelectPlan(plan);
            page.EnterMarketPrice(price);
            page.SelectLabel(label);
            GrantDetailsActions.Save();

            page.Reload();
            Assert.That(page.GrantNumber, Is.EqualTo(newGrantNum));
            Assert.That(page.Plan, Is.EqualTo(plan));
            Assert.That(page.MarketPriceAtGrant, Is.EqualTo(price));
            Assert.That(page.AwardLabels, Does.Contain(label));
        }
    }
}
