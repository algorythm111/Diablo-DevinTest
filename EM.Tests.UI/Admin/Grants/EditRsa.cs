using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Plans.Enums;
using EM.Tests.UI.Factory;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;

namespace EM.Tests.UI.Admin.Grants
{
    [TestFixture(GrantStatus.Active)]
    [TestFixture(GrantStatus.Pending)]
    public class EditRsa : BaseDiabloTest
    {
        private readonly GrantStatus grantStatus;

        private GrantDetailsProfile page;
        private RSA Award;
        private string futureDate;
        private string pastDate;
        private string today;

        public EditRsa(GrantStatus grantStatus)
        {
            this.grantStatus = grantStatus;
        }

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            var id = FixtureTemporaryEntities.CreateEquityHolder(EquityHolderFactory.CreateEquityHolder(CompanyId));
            var award = AwardFactory.CreateRSA(id);
            award.AwardNumber = "EdRsa_" + StaticRandom.GetString();
            Award = FixtureTemporaryEntities.CreateAndGetAward(award, grantStatus == GrantStatus.Active);
            page = new GrantDetailsProfile(Driver, Award.AwardType, Award.Id, SecuredPage);

            today = DiabloHelper.Today();
            futureDate = DiabloHelper.Date(DateTime.Today.AddYears(10));
            pastDate = DiabloHelper.Date(DateTime.Today.AddYears(-10));
        }

        /// <summary>
        /// Open RSA created, Change Plan from "Option Plan" to "Award Plan"
        /// 
        /// Open RSA created, Change Plan to Award Plan Save	
        /// For completing this test case you win a Lotto Ticket
        /// </summary>
        [Test]
        [Priority(1)]
        public void GrantRsaChangePlan_TC16518_TC24141()
        {
            page.Load();
            page.SelectPlan(TestData.PlanName.AwardPlan);
            GrantDetailsActions.Save();
            page.Load();
            Assert.AreEqual(TestData.PlanName.AwardPlan, page.Plan);
        }

        /// <summary>
        /// Open RSA Created, change Grant Number to "2042"
        /// </summary>
        [Test]
        [Priority(1)]
        [Category(TestCategory.Bvt)]
        public void GrantRsaChangeGrantNumber_TC16519_TC16011_TC24142()
        {
            var newGrantNum = GetNextName();

            page.Load();
            page.EnterGrantNumber(newGrantNum);
            GrantDetailsActions.Save();
            page.Load();
            Assert.AreEqual(newGrantNum, page.GrantNumber);
        }


        /// <summary>
        /// Open RSA Created, Change Accounting Method from "Fixed" to "Variable"
        /// </summary>
        [Test]
        [Priority(1)]
        public void GrantRsaChangeAccountingMethodFromFixedToVariable_TC16520_TC24143()
        {
            var value = "Variable";
            page.Load();
            page.SelectAccountingMethod(value);
            GrantDetailsActions.Save();
            page.Load();
            Assert.AreEqual(value, page.AccountingMethod);
        }

        /// <summary>
        /// Open RSA Created, change Amortize Expense to Vesting Start Date that is a future date (2026)
        /// 
        /// Open RSA Created, change Amortize Expense from to Future Date	
        /// Open RSA with Grant Number = 54	
        /// Set Grant Date = 02/01/2016 (in order to workaround the Market Price issue)	
        /// Set Vesting Start Date = 02 / 01 / 2017(in order to set to a future date)
        /// </summary>
        [Test]
        [Priority(1)]
        public void GrantRsaChangeAmortizeExpenseToVestingStartDateWithFutureDate_TC16521_TC24144()
        {
            var value = "Vesting Start Date";
            page.Load();
            page.SelectAmortizeExpenseFrom(value);
            page.EnterVestingStartDate(futureDate);
            GrantDetailsActions.Save();
            page.Load();
            Assert.AreEqual(value, page.AmortizeExpenseFrom);
            Assert.AreEqual(futureDate, page.VestingStartDate);
        }

        /// <summary>
        /// Open RSA Created, Change Vesting Schedule to "Cliff Vesting After 5 Years"
        /// </summary>
        [Test]
        [Priority(1)]
        public void GrantRsaChangeVestingScheduleToCliff5Year_TC16522_TC24145()
        {
            var value = TestData.VestingTemplateName.Cliff5Years;
            page.Load();
            page.SelectVestingTemplate(value);
            GrantDetailsActions.SaveAndConfirm();
            //GrantDetailsActions.Save();
            page.Load();
            Assert.AreEqual(value, page.VestingTemplate);
        }

        /// <summary>
        /// Open RSA Created, change Vesting Start Date to future date
        /// </summary>
        [Test]
        [Priority(1)]
        public void GrantRsaChangeVestingStartDateToFutureDate_TC16523_TC24146()
        {
            page.Load();
            page.EnterVestingStartDate(futureDate);
            GrantDetailsActions.Save();
            page.Load();
            Assert.AreEqual(futureDate, page.VestingStartDate);
        }


        /// <summary>
        /// open RSA Created, change Grant Date to future date (2026)
        /// </summary>
        [Test]
        [Priority(1)]
        public void GrantRsaChangeGrantDateToFutureDate_TC16524_TC24147()
        {
            page.Load();
            page.EnterGrantDate(futureDate);
            GrantDetailsActions.Save();
            page.Load();
            Assert.AreEqual(futureDate, page.GrantDate);
        }

        /// <summary>
        /// open RSA Created, change Accounting Create Date to future date (2026)
        /// </summary>
        [Test]
        [Priority(1)]
        public void GrantRsaChangeAccountingCreateDateToFutureDate_TC16525_TC24148()
        {
            page.Load();
            page.EnterAccountingCreateDate(futureDate);
            GrantDetailsActions.Save();
            page.Load();
            Assert.AreEqual(futureDate, page.AccountingCreateDate);
        }

        /// <summary>
        /// Open RSA Created, change Vesting Start Date to date further in the past (2010)
        /// </summary>
        [Test]
        [Priority(1)]
        public void OpenRsaCreatedChangeVestingStartDateToPastDate_TC16526_TC24149()
        {
            page.Load();
            page.EnterVestingStartDate(pastDate);
            GrantDetailsActions.Save();
            page.Load();
            Assert.AreEqual(pastDate, page.VestingStartDate);
        }

        /// <summary>
        /// open RSA Created, change Grant Date to date further in the past (2010)
        /// </summary>
        [Test]
        [Priority(1)]
        public void GrantRsaChangeGrantDateToPastDate_TC16527_TC24150()
        {
            page.Load();
            page.EnterGrantDate(pastDate);
            GrantDetailsActions.Save();
            page.Load();
            Assert.AreEqual(pastDate, page.GrantDate);
        }

        /// <summary>
        /// open RSA Created, change Accounting Create Date to date further in the past (2010)
        /// </summary>
        [Test]
        [Priority(1)]
        public void GrantRsaChangeAccountingCreateDateToPastDate_TC16528_TC24151()
        {
            page.Load();
            page.EnterAccountingCreateDate(pastDate);
            GrantDetailsActions.Save();
            page.Load();
            Assert.AreEqual(pastDate, page.AccountingCreateDate);
        }

        /// <summary>
        /// open RSA created, enter Retirement Eligibility Date to Today
        /// </summary>
        [Test]
        [Priority(1)]
        public void GrantRsaChangeRetirementEligibilityDateToToday_TC16529_TC24152()
        {
            page.Load();
            page.EnterRetirementEligibilityDate(today);
            GrantDetailsActions.Save();
            page.Load();
            Assert.AreEqual(today, page.RetirementEligibilityDate);
        }

        /// <summary>
        /// open RSA Created, enter Award Label
        /// </summary>
        [Test]
        [Priority(1)]
        public void GrantRsaChangeAwardLabel_TC16530_TC24153()
        {
            var label = TestData.GrantLabel.HceLabel;
            page.Load();
            page.SelectLabel(label);
            GrantDetailsActions.Save();
            page.Load();
            Assert.That(page.AwardLabels, Does.Contain(label));
        }


        /// <summary>
        /// Open RSA Created, enter Purchase Price $150, Save, and then Change to $50
        /// </summary>
        [TestCase("16532, 24155", "150")]
        [TestCase("24156", "50")]
        [Priority(1)]
        public void GrantRsaChangePurchasePrice(string TC, string value1)
        {
            page.Load();
            page.EnterMarketPrice(value1);
            page.Actions.Save();

            page.Reload();
            Assert.AreEqual(value1, page.MarketPriceAtGrant);
        }

        /// <summary>
        /// Open RSA Created, Update several fields, Save Exit, 
        /// and then Revert these fields back to default 
        /// 
        /// Open RSA Created change all to default.	
        /// </summary>
        [Test]
        [Priority(1)]
        public void GrantRsaChangeSeveralFields_TC16534_TC24157()
        {
            var newGrantNum = GetNextName();

            page.Load();
            page.EnterGrantNumber(newGrantNum);
            page.EnterGrantDate(today);
            //page.SetPurchasePrice("123");
            var alert = GrantDetailsActions.Save();
        }

        /*
        /// <summary>
        /// Validate Message "Accounting create date must not be prior to grant date"
        /// </summary>
        [Test]
        [ActiveBug("Bug 26441:UX - Grants - Accounting create date must not be prior to grant date")]
        public void GrantRsaAccountingCreateDateMustNotBePriorToGrantDate_TC18575()
        {
            var message = "Accounting create date must not be prior to grant date";
            var grantDate = DiabloHelper.ParseDate(page.GrantDate);
            var priorDate = grantDate.AddDays(-10);
            page.SetAccountingCreateDate(DiabloHelper.Date(priorDate));
            var alert = GrantDetailsActions.SaveExpectingError();
            Assert.AreEqual(message, alert.MessageText);
        }*/

        [Test]
        [Priority(2)]
        public void GrantRsaAccountingCreateDateCanBePriorToGrantDate_TC15798()
        {
            page.Load();
            var grantDate = page.GrantDateAsDateTime;
            var priorDate = grantDate.AddDays(-10);
            page.EnterAccountingCreateDate(priorDate);
            page.SelectAmortizeExpenseFrom(ExpenseStartType.GrantDate);
            GrantDetailsActions.Save();
            page.Load();
            Assert.AreEqual(priorDate, page.AccountingCreateDateAsDateTime);
        }

        /// <summary>
        /// Validate Message "Grant updated successfully" when saving changes to RSA
        /// </summary>
        [Test]
        [Priority(1)]
        public void GrantRsaValidateMessageGrantUpdatedSuccessfully_TC18595()
        {
            var message = "Grant updated successfully.";
            page.Load();
            page.EnterGrantComment("Lorem Ipsum");
            var alert = GrantDetailsActions.Save();
            Assert.AreEqual(message, alert.MessageText);
        }
    }
}

