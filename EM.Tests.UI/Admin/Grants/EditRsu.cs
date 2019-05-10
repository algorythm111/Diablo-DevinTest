using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Taxes.Enums;
using EM.BusinessLogic.Transactions.Enums;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Admin.Grants
{
    [TestFixture(GrantStatus.Active)]
    [TestFixture(GrantStatus.Pending)]
    public class EditRsu : BaseDiabloTest
    {
        private readonly GrantStatus grantStatus;

        private GrantDetailsProfile page;
        private RSU award;
        private EquityHolder equityHolder;
        private string futureDate;
        private string pastDate;
        private string today;

        public EditRsu(GrantStatus grantStatus)
        {
            this.grantStatus = grantStatus;
        }

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);

            award = AwardFactory.CreateRSU(equityHolder.Id);
            award.AwardNumber = StaticRandom.GetString();
            award = FixtureTemporaryEntities.CreateAndGetAward(award, grantStatus == GrantStatus.Active);
            page = new GrantDetailsProfile(Driver, award.AwardType, award.Id, SecuredPage);

            // test params
            today = DiabloHelper.Today();
            futureDate = DiabloHelper.Date(DateTime.Today.AddYears(10));
            pastDate = DiabloHelper.Date(DateTime.Today.AddYears(-10));
        }

        /// <summary>
        /// Open RSU created, Change Plan to Award Plan Save
        /// </summary>
        [Test]
        [Priority(1)]
        public void GrantRsuChangeOptionPlan_TC16554_TC24175()
        {
            var plan = TestData.PlanName.AwardPlan;

            page.Reload();
            page.SelectPlan(plan);
            page.Actions.Save();

            page.Reload();
            Assert.That(page.Plan, Is.EqualTo(plan));
        }

        /// <summary>
        /// Open RSU Created, change Grant number
        /// </summary>
        [Test]
        [Priority(1)]
        public void GrantRsuChangeGrantNumber_TC16555_TC24176()
        {
            var newGrantNum = GetNextName();

            page.Reload();
            page.EnterGrantNumber(newGrantNum);
            page.Actions.Save();

            page.Reload();
            Assert.That(page.GrantNumber, Is.EqualTo(newGrantNum));
        }

        /// <summary>
        /// Open RSU Created, Change Accounting Method Variable
        /// </summary>
        [Test]
        [Priority(1)]
        public void GrantRsuChangeAccountingMethodFromFixedToVariable_TC16556_TC24177()
        {
            var value = "Variable";

            page.Reload();
            page.SelectAccountingMethod(value);
            page.Actions.Save();

            page.Reload();
            Assert.That(page.AccountingMethod, Is.EqualTo(value));
        }

        /// <summary>
        /// Open RSU Created, change Amortize Expense from to Future Date
        /// </summary>
        [Test]
        [Priority(1)]
        public void GrantRsuChangeAmortizeExpenseFromToFutureDate_TC16557_TC24178()
        {
            var value = "Vesting Start Date";

            page.Reload();
            page.SelectAmortizeExpenseFrom(value);
            page.EnterVestingStartDate(futureDate);
            page.Actions.Save();

            page.Reload();
            Assert.That(page.AmortizeExpenseFrom, Is.EqualTo(value));
            Assert.That(page.VestingStartDate, Is.EqualTo(futureDate));
        }

        /// <summary>
        /// Open RSU Created, Change Vesting Schedule to Cliff 5 year
        /// </summary>
        [Test]
        [Priority(1)]
        // ASK Confirmation dialog when changing vesting template should appear or not -- yes, it should appear?
        public void GrantRsuChangeVestingSchedule_TC16558_TC24179()
        {
            var value = TestData.VestingTemplateName.Cliff5Years;

            page.Reload();
            page.SelectVestingTemplate(value);
            page.Actions.SaveAndConfirm();

            page.Reload();
            Assert.That(page.VestingTemplate, Is.EqualTo(value));
        }

        /// <summary>
        /// Open RSU Created, change vesting start date to future date
        /// </summary>
        [Test]
        [Priority(1)]
        public void GrantRsuChangeVestingStartDateToFutureDate_TC16559_TC24180()
        {
            page.Reload();
            page.EnterVestingStartDate(futureDate);
            page.Actions.Save();

            page.Reload();
            Assert.That(page.VestingStartDate, Is.EqualTo(futureDate));
        }

        /// <summary>
        /// open RSU Created, change grant date to future date
        /// </summary>
        [Test]
        [Category(TestCategory.Bvt)]
        [Priority(1)]
        public void GrantRsuChangeGrantDateToFutureDate_TC16560_TC16050_TC24181()
        {
            var futureDate = DateTime.Today.AddYears(10);

            page.Reload();
            page.EnterGrantDate(futureDate);
            page.Actions.Save();

            page.Reload();
            Assert.That(page.GrantDateAsDateTime, Is.EqualTo(futureDate));
        }

        /// <summary>
        /// open RSU Created, change accounting create date to future date.
        /// </summary>
        [Test]
        [Priority(1)]
        public void GrantRsuChangeAccountingCreateDateToFutureDate_TC16561_TC24182()
        {
            page.Reload();
            page.EnterAccountingCreateDate(futureDate);
            page.Actions.Save();

            page.Reload();
            Assert.That(page.AccountingCreateDate, Is.EqualTo(futureDate));
        }


        /// <summary>
        /// Open RSU Created, change vesting start date to date further in the past
        /// </summary>
        [Test]
        [Priority(1)]
        public void GrantRsuChangeVestingStartDateToPastDate_TC16562_TC24183()
        {
            page.Reload();
            page.EnterVestingStartDate(pastDate);
            page.Actions.Save();

            page.Reload();
            Assert.That(page.VestingStartDate, Is.EqualTo(pastDate));
        }

        /// <summary>
        /// open RSU Created, change grant date to date further in the past
        /// </summary>
        [Test]
        [Priority(1)]
        public void GrantRsuChangeGrantDateToPastDate_TC16563_TC24184()
        {
            page.Reload();
            page.EnterGrantDate(pastDate);
            page.Actions.Save();

            page.Reload();
            Assert.That(page.GrantDate, Is.EqualTo(pastDate));
        }

        /// <summary>
        /// open RSU Created, change accounting create date to date further in the past.
        /// </summary>
        [Test]
        [Priority(1)]
        public void GrantRsuChangeAccountingCreateDateToPastDate_TC16564_TC24185()
        {
            page.Reload();
            page.EnterAccountingCreateDate(pastDate);
            page.Actions.Save();

            page.Reload();
            Assert.That(page.AccountingCreateDate, Is.EqualTo(pastDate));
        }

        /// <summary>
        /// open RSU created, enter retirement eligibility date to today.
        /// </summary>
        [Test]
        [Priority(1)]
        public void GrantRsuChangeRetirementEligibilityDateToToday_TC16565_TC24186()
        {
            page.Reload();
            page.EnterRetirementEligibilityDate(today);
            page.Actions.Save();

            page.Reload();
            Assert.That(page.RetirementEligibilityDate, Is.EqualTo(today));
        }

        /// <summary>
        /// open RSU Created, enter award label.
        /// </summary>
        [Test]
        [Priority(1)]
        public void GrantRsuEnterAwardLabel_TC16566_TC24187_TC32077()
        {
            var label = TestData.GrantLabel.HceLabel;

            page.Reload();
            page.SelectLabel(label);
            page.Actions.Save();

            page.Reload();
            Assert.That(page.AwardLabels, Does.Contain(label));
        }

        /// <summary>
        /// Open RSU Created, enter Purchase Price $150, save and then update to $50
        /// </summary>
        [TestCase("16568, 24189", "150")]
        [TestCase("24190", "50")]
        [Priority(1)]
        public void GrantRsuEditPurchasePrice_TC(string TC, string value)
        {
            page.Reload();
            page.EnterMarketPrice(value);
            page.Actions.Save();

            page.Reload();
            Assert.That(page.MarketPriceAtGrant, Is.EqualTo(value));
        }

        /// <summary>
        /// Open RSU Created, Update several fields, Save Exit, and then Revert these fields to default 
        /// </summary>
        [Test]
        [Priority(1)]
        public void GrantRsuUpdateSeveralFields_TC16570_TC24191()
        {
            var price = "150";
            var value = "Other";
            var comment = "Lorem Ipsum";

            page.Reload();
            page.EnterGrantComment(comment)
                .EnterMarketPrice(price)
                .SelectSuspendVestProcessing(value);
            page.Actions.Save();

            page.Reload();
            Assert.That(page.MarketPriceAtGrant, Is.EqualTo(price));
            Assert.That(page.GrantComment, Is.EqualTo(comment));
            Assert.That(page.SuspendVestProcessing, Is.EqualTo(value));
        }

        [Test]
        [Priority(2)]
        public void RsuChangeTaxPaymentMethod_TC24311()
        {
            var releaseEvents = new[] { TransactionType.FullRSTax, TransactionType.RSTaxAtRelease, TransactionType.RSUREVestWRel };
            var otherEvents = new[] { TransactionType.RSTaxAtDeferral, TransactionType.RSUREDate, TransactionType.RSUREVestWDef };
            var allEvents = releaseEvents.Union(otherEvents);

            page.Reload();
            foreach (var eventType in allEvents)
            {
                page.GetTaxEvent(eventType).SelectElection(ElectionMethod.HoldAll);
                page.GetTaxEvent(eventType).SelectTaxPaymentMethod(TaxPaymentMethod.CashCheck);
                page.GetTaxEvent(eventType).SelectShareElection(ShareElectionMethod.HoldAll);
            }
            page.Actions.Save();

            page.Reload();
            foreach (var eventType in allEvents)
            {
                Assert.That(page.GetTaxEvent(eventType).SelectedElectionAsEnum, Is.EqualTo(ElectionMethod.HoldAll));
                Assert.That(page.GetTaxEvent(eventType).SelectedTaxPaymentMethodAsEnum, Is.EqualTo(TaxPaymentMethod.CashCheck));
                Assert.That(page.GetTaxEvent(eventType).SelectedShareElectionAsEnum, Is.EqualTo(ShareElectionMethod.HoldAll));
            }

            foreach (var eventType in releaseEvents)
            {
                page.GetTaxEvent(eventType).SelectElection(ElectionMethod.SellToCover);
                page.GetTaxEvent(eventType).SelectTaxPaymentMethod(TaxPaymentMethod.SellToCover);
                page.GetTaxEvent(eventType).SelectShareElection(ShareElectionMethod.HoldRemaining);
            }
            foreach (var eventType in otherEvents)
            {
                page.GetTaxEvent(eventType).SelectElection(ElectionMethod.HoldAll);
                page.GetTaxEvent(eventType).SelectTaxPaymentMethod(TaxPaymentMethod.PayrollWithholding);
                page.GetTaxEvent(eventType).SelectShareElection(ShareElectionMethod.HoldAll);
            }
            page.Actions.Save();

            page.Reload();
            foreach (var eventType in releaseEvents)
            {
                Assert.That(page.GetTaxEvent(eventType).SelectedElectionAsEnum, Is.EqualTo(ElectionMethod.SellToCover));
                Assert.That(page.GetTaxEvent(eventType).SelectedTaxPaymentMethodAsEnum, Is.EqualTo(TaxPaymentMethod.SellToCover));
                Assert.That(page.GetTaxEvent(eventType).SelectedShareElectionAsEnum, Is.EqualTo(ShareElectionMethod.HoldRemaining));
            }
            foreach (var eventType in otherEvents)
            {
                Assert.That(page.GetTaxEvent(eventType).SelectedElectionAsEnum, Is.EqualTo(ElectionMethod.HoldAll));
                Assert.That(page.GetTaxEvent(eventType).SelectedTaxPaymentMethodAsEnum, Is.EqualTo(TaxPaymentMethod.PayrollWithholding));
                Assert.That(page.GetTaxEvent(eventType).SelectedShareElectionAsEnum, Is.EqualTo(ShareElectionMethod.HoldAll));
            }
        }
    }
}