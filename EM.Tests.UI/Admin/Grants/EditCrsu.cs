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
    [TestFixture(GrantStatus.Active)]
    [TestFixture(GrantStatus.Pending)]
    public class EditCrsu : BaseDiabloTest
    {
        private GrantDetailsProfile page;

        private string futureDate;
        private string pastDate;
        private string today;
        private EquityHolder equityHolder;
        private CRSU award;
        private readonly GrantStatus grantStatus;

        public EditCrsu(GrantStatus grantStatus)
        {
            this.grantStatus = grantStatus;
        }

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);

            award = AwardFactory.CreateCRSU(equityHolder.Id);
            award.AwardNumber = GetNextName();
            award = FixtureTemporaryEntities.CreateAndGetAward(award, grantStatus == GrantStatus.Active);
            page = new GrantDetailsProfile(Driver, award.AwardType, award.Id, SecuredPage);

            today = DiabloHelper.Today();
            futureDate = DiabloHelper.Date(DateTime.Today.AddYears(10));
            pastDate = DiabloHelper.Date(DateTime.Today.AddYears(-10));
        }

        /// <summary>
        /// Open CRSU created, Change Plan to Award Plan Save
        /// </summary>
        [Test]
        [Priority(2)]
        public void GrantCRSUChangeOptionPlanToAwardPlan_TC16572_TC24192()
        {
            var plan = TestData.PlanName.AwardPlan;
            page.Load();
            page.SelectPlan(plan);
            GrantDetailsActions.Save();

            page.Reload();
            Assert.That(page.Plan, Is.EqualTo(plan));
        }

        /// <summary>
        /// Open CRSU Created, change Grant number to 2042
        /// </summary>
        [Test]
        [Priority(2)]
        public void GrantCRSUChangeGrantNumber_TC16573_TC24193()
        {
            var newGrantNum = GetNextName();

            page.Load();
            page.EnterGrantNumber(newGrantNum);
            GrantDetailsActions.Save();

            page.Reload();
            Assert.That(page.GrantNumber, Is.EqualTo(newGrantNum));
        }

        /// <summary>
        /// Open CRSU Created, Change Accounting Method Variable
        /// </summary>
        [Test]
        [Priority(2)]
        public void GrantCRSUChangeAccountingMethodFromFixedToVariable_TC16574_TC24194()
        {
            var value = "Variable";

            page.Load();
            page.SelectAccountingMethod(value);
            GrantDetailsActions.Save();

            page.Reload();
            Assert.That(page.AccountingMethod, Is.EqualTo(value));
        }

        /// <summary>
        /// Open CRSU Created, change Amortize Expense from to Future Date
        /// </summary>
        [Test]
        [Priority(2)]
        public void GrantCRSUChangeAmortizeExpenseFromToFutureDate_TC16575_TC24195()
        {
            var value = "Vesting Start Date";

            page.Load();
            page.SelectAmortizeExpenseFrom(value);
            page.EnterVestingStartDate(futureDate);
            GrantDetailsActions.Save();

            page.Reload();
            Assert.That(page.AmortizeExpenseFrom, Is.EqualTo(value));
            Assert.That(page.VestingStartDate, Is.EqualTo(futureDate));
        }

        /// <summary>
        /// Open CRSU Created, Change Vesting Schedule to Cliff 5 year
        /// </summary>
        [Test]
        [Priority(2)]
        public void GrantCRSUChangeVestingScheduleToCliff5Year_TC16576_TC24196()
        {
            var value = TestData.VestingTemplateName.Cliff5Years;

            page.Load();
            page.SelectVestingTemplate(value);
            GrantDetailsActions.SaveAndConfirm();

            page.Reload();
            Assert.That(page.VestingTemplate, Is.EqualTo(value));
        }

        /// <summary>
        /// Open CRSU Created, change vesting start date to future date
        /// </summary>
        [Test]
        [Priority(2)]
        public void GrantCRSUChangeVestingStartDateToFutureDate_TC16577_TC24197()
        {
            page.Load();
            page.EnterVestingStartDate(futureDate);
            GrantDetailsActions.Save();

            page.Reload();
            Assert.That(page.VestingStartDate, Is.EqualTo(futureDate));
        }

        /// <summary>
        /// Open CRSU Created, change grant date to future date
        /// </summary>
        [Test]
        [Priority(2)]
        public void GrantCRSUChangeGrantDateToFutureDate_TC16578_TC24198()
        {
            page.Load();
            page.EnterGrantDate(futureDate);
            GrantDetailsActions.Save();

            page.Reload();
            Assert.That(page.GrantDate, Is.EqualTo(futureDate));
        }

        /// <summary>
        /// Open CRSU Created, change accounting create date to future date.
        /// </summary>
        [Test]
        [Priority(2)]
        public void GrantCRSUChangeAccountingCreateDateToFutureDate_TC16579_TC24199()
        {
            page.Load();
            page.EnterAccountingCreateDate(futureDate);
            GrantDetailsActions.Save();

            page.Reload();
            Assert.That(page.AccountingCreateDate, Is.EqualTo(futureDate));
        }


        /// <summary>
        /// Open CRSU Created, change vesting start date to date further in the past
        /// </summary>
        [Test]
        [Priority(2)]
        public void GrantCRSUChangeVestingStartDateToPastDate_TC16580_TC24200()
        {
            page.Load();
            page.EnterVestingStartDate(pastDate);
            GrantDetailsActions.Save();

            page.Reload();
            Assert.That(page.VestingStartDate, Is.EqualTo(pastDate));
        }

        /// <summary>
        /// Open CRSU Created, change grant date to date further in the past
        /// </summary>
        [Test]
        [Priority(2)]
        public void GrantCRSUChangeGrantDateToPastDate_TC16581_TC24201()
        {
            page.Load();
            page.EnterGrantDate(pastDate);
            GrantDetailsActions.Save();

            page.Reload();
            Assert.That(page.GrantDate, Is.EqualTo(pastDate));
        }

        /// <summary>
        /// Open CRSU Created, change accounting create date to date further in the past.
        /// </summary>
        [Test]
        [Priority(2)]
        public void GrantCRSUChangeAccountingCreateDateToPastDate_TC16582_TC24202()
        {
            page.Load();
            page.EnterAccountingCreateDate(pastDate);
            GrantDetailsActions.Save();

            page.Reload();
            Assert.That(page.AccountingCreateDate, Is.EqualTo(pastDate));
        }

        /// <summary>
        /// Open CRSU created, enter retirement eligibility date to today.
        /// </summary>
        [Test]
        [Priority(2)]
        public void GrantCRSUChangeRetirementEligibilityDateToToday_TC16583_TC24203()
        {
            page.Load();
            page.EnterRetirementEligibilityDate(today);
            GrantDetailsActions.Save();

            page.Reload();
            Assert.That(page.RetirementEligibilityDate, Is.EqualTo(today));
        }

        /// <summary>
        /// Open CRSU Created, enter award label.
        /// </summary>
        [Test]
        [Priority(2)] // not working yet
        public void GrantCRSUEnterAwardLabel_TC16584_TC24204()
        {
            var label = TestData.GrantLabel.HceLabel;

            page.Load();
            page.SelectLabel(label);
            GrantDetailsActions.Save();

            page.Reload();
            Assert.That(page.AwardLabels, Does.Contain(label));
        }

        /// <summary>
        /// Open CRSU Created, enter Purchase Price $150, save
        /// </summary>
        [TestCase("16586, 24206", "150")]
        [TestCase("16587, 24207", "50")]
        public void GrantCRSUChangePurchasePrice150_TC16586(string TC, string value)
        {
            page.Load();
            page.EnterMarketPrice(value);
            GrantDetailsActions.Save();

            page.Reload();
            Assert.That(page.MarketPriceAtGrant, Is.EqualTo(value));
        }

        /// <summary>
        /// Open CRSU Created, Update several fields, Save Exit, and then Revert these fields to default 
        /// </summary>
        [Test]
        [Priority(2)]
        public void GrantCRSUChangeAllToDefault_TC16588_TC24208()
        {
            var price = "100";
            var value = "Other";
            var comment = "Lorem Ipsum";

            page.Load();
            page.EnterGrantComment(comment)
                .EnterMarketPrice(price)
                .SelectSuspendVestProcessing(value);
            GrantDetailsActions.Save();

            page.Reload();
            Assert.That(page.MarketPriceAtGrant, Is.EqualTo(price));
            Assert.That(page.GrantComment, Is.EqualTo(comment));
            Assert.That(page.SuspendVestProcessing, Is.EqualTo(value));
        }

        [Test]
        [Priority(1)]
        public void GrantCRSUActionsMenuContainsNewrRsEvent_TC31550()
        {
            page.Load();
            GrantDetailsActions.Load();
            Assert.That(GrantDetailsActions.NewRsEventDisplayed, "NewRsEventDisplayed");
        }
    }
}