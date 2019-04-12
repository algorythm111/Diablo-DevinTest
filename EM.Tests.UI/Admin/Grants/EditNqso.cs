using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Equityholders;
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
    public class EditNqso : BaseDiabloTest
    {
        private string today;
        private string futureDate;
        private string pastDate;

        private GrantDetailsProfile page;
        private EquityHolder equityHolder;
        private NQSO award;
        private GrantStatus grantStatus;

        public EditNqso(GrantStatus grantStatus)
        {
            this.grantStatus = grantStatus;
        }

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);

            award = AwardFactory.CreateNQSO(equityHolder.Id);
            award.AwardNumber = StaticRandom.GetString();
            award = FixtureTemporaryEntities.CreateAndGetAward(award, grantStatus == GrantStatus.Active);
            page = new GrantDetailsProfile(Driver, award.AwardType, award.Id, SecuredPage);

            // test params
            today = DiabloHelper.Today();
            futureDate = DiabloHelper.Date(DateTime.Today.AddYears(10));
            pastDate = DiabloHelper.Date(DateTime.Today.AddYears(-10));
        }

        /// <summary>
        /// Test to open an NQSO, change the plan and save
        /// </summary>
        [Test]
        [Priority(1)]
        // BUG: Updates not being saved to Grants due to MarketPrice at Date issue
        public void GrantNqsoChangePlanAndSave_TC16464_TC24090()
        {
            page.Load();
            page.SelectPlan(TestData.PlanName.AwardPlan);
            GrantDetailsActions.Save();
            page.Load();
            Assert.AreEqual(TestData.PlanName.AwardPlan, page.Plan);
        }

        /// <summary>
        /// Test to open an NQSO, change the grant number and save
        /// </summary>
        [Test]
        [Priority(1)]
        public void GrantNqsoChangeNumberAndSave_TC16465_TC24091()
        {
            var newGrantNum = GetNextName();

            page.Load();
            page.EnterGrantNumber(newGrantNum);
            GrantDetailsActions.Save();
            page.Load();
            Assert.AreEqual(newGrantNum, page.GrantNumber);
        }

        /// <summary>
        /// Test to open an NQSO, change the Accounting Method and save
        /// </summary>
        [Test]
        [Priority(1)]
        public void GrantNqsoChangeAccountingMethodAndSave_TC16466_TC24092()
        {
            var value = "Variable";
            page.Load();
            page.SelectAccountingMethod(value);
            GrantDetailsActions.Save();
            page.Load();
            Assert.AreEqual(value, page.AccountingMethod);
        }

        /// <summary>
        /// Test to open an NQSO, change the Amortize Expense to a future date and save
        /// </summary>
        [Test]
        [Priority(1)]
        // may fail due to dates/timezone bug in easiadmin
        public void GrantNqsoChangeAmortizeExpenseAndSave_TC16467_TC24093()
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
        /// Test to open an NQSO, change the Vesting Schedule and save
        /// </summary>
        [Test]
        [Priority(1)]
        public void GrantNqsoChangeVestingSchedule_TC16468_TC24094()
        {
            var value = TestData.VestingTemplateName.Cliff5Years;
            page.Load();
            page.SelectVestingTemplate(value);
            GrantDetailsActions.SaveAndConfirm();
            // GrantDetailsActions.Save();
            page.Load();
            Assert.AreEqual(value, page.VestingTemplate);
        }

        /// <summary>
        /// Test to open an NQSO, change the Vesting Start Date to a Future Date and save
        /// </summary>
        [Test]
        [Priority(1)]
        // may fail due to dates/timezone bug in easiadmin
        public void GrantNqsoChangeVestingStartDateToFuture_TC16469_TC24095()
        {
            page.Load();
            page.EnterVestingStartDate(futureDate);
            GrantDetailsActions.Save();
            page.Load();
            Assert.AreEqual(futureDate, page.VestingStartDate);
        }

        /// <summary>
        /// Test to open an NQSO, change the Grant Date to a Future Date and save
        /// </summary>
        [Test]
        [Priority(1)]
        // may fail due to dates/timezone bug in easiadmin
        public void GrantNqsoChangeGrantDateToFutureDate_TC16470_TC24096()
        {
            page.Load();
            page.EnterGrantDate(futureDate);
            GrantDetailsActions.Save();
            page.Load();
            Assert.AreEqual(futureDate, page.GrantDate);
        }

        /// <summary>
        /// Test to open an NQSO, change the Accounting Create Date to a Future Date and save
        /// </summary>
        [Test]
        [Priority(1)]
        // may fail due to dates/timezone bug in easiadmin
        public void GrantNqsoChangeAccountingCreateDateToFutureDate_TC16471_TC24097()
        {
            page.Load();
            page.EnterAccountingCreateDate(futureDate);
            GrantDetailsActions.Save();
            page.Load();
            Assert.AreEqual(futureDate, page.AccountingCreateDate);
        }

        /// <summary>
        /// Test to open an NQSO, change the Vesting Start Date to a Past Date and save
        /// </summary>
        [Test]
        [Priority(1)]
        // may fail due to dates/timezone bug in easiadmin
        public void GrantNqsoChangeVestingStartDateToPast_TC16472_TC24098()
        {
            page.Load();
            page.EnterVestingStartDate(pastDate);
            GrantDetailsActions.Save();
            page.Load();
            Assert.AreEqual(pastDate, page.VestingStartDate);
        }

        /// <summary>
        /// Test to open an NQSO, change the Grant Date to a past Date and save
        /// </summary>
        [Test]
        [Priority(1)]
        // may fail due to dates/timezone bug in easiadmin
        public void GrantNqsoChangeGrantDateToPastDate_TC16473_TC24099()
        {
            page.Load();
            page.EnterGrantDate(pastDate);
            GrantDetailsActions.Save();
            page.Load();
            Assert.AreEqual(pastDate, page.GrantDate);
        }

        /// <summary>
        /// Test to open an NQSO, change the Accounting Create Date to a past Date and save
        /// </summary>
        [Test]
        [Priority(1)]
        // may fail due to dates/timezone bug in easiadmin
        public void GrantNqsoChangeAccountingCreateDateToPastDate_TC16474_TC24100()
        {
            page.Load();
            page.EnterAccountingCreateDate(pastDate);
            GrantDetailsActions.Save();
            page.Load();
            Assert.AreEqual(pastDate, page.AccountingCreateDate);
        }

        /// <summary>
        /// open NQSO created, enter retirement eligibility date to today.
        /// </summary>
        [Test]
        [Priority(1)]
        // may fail due to dates/timezone bug in easiadmin
        public void GrantNqsoChangeRetirementEligibilityDateToToday_TC16475_TC24101()
        {
            page.Load();
            page.EnterRetirementEligibilityDate(today);
            GrantDetailsActions.Save();
            page.Load();
            Assert.AreEqual(today, page.RetirementEligibilityDate);
        }

        /// <summary>
        /// Test to edit an NQSO by adding an Award Label
        /// </summary>
        [Test]
        [Priority(1)]
        public void GrantNqsoEnterAwardLabel_TC16476_TC24102()
        {
            page.Load();
            page.SelectLabel(TestData.GrantLabel.HceLabel);
            GrantDetailsActions.Save();
            page.Load();
            Assert.That(page.AwardLabels, Does.Contain(TestData.GrantLabel.HceLabel));
        }

        /// <summary>
        /// Test to open an NQSO, change the Option Expiration Date to today and save
        /// </summary>
        [Test]
        [Priority(1)]
        public void GrantNqsoChangeOptionExpirationDateToToday_TC16477_TC24103()
        {
            page.Load();
            page.EnterOptionExpirationDate(today);
            GrantDetailsActions.Save();
            page.Load();
            Assert.AreEqual(today, page.OptionExpirationDate);
        }

        /// <summary>
        /// Test to open an NQSO, change the Grant Price to $150 and save
        /// </summary>
        [TestCase("16478, 24104", "150")]
        [TestCase("15974, 16479, 24105", "50", Category = TestCategory.Bvt)]
        [Priority(1)]
        public void GrantNqsoChangeGrantPrice(string TC, string value)
        {
            page.Load();
            page.EnterGrantPrice(value);
            GrantDetailsActions.Save();
            page.Load();
            Assert.AreEqual(value, page.GrantPrice);
        }

        /// <summary>
        /// Change drop down values back to default value
        /// </summary>
        [Test]
        [Priority(1)]
        public void GrantNqsoChangeValuesToDefault_TC16480_TC24106()
        {
            var plan = TestData.PlanName.OptionPlan;
            var method = "Variable";
            var expense = "Grant Date";

            page.Load();
            page.SelectPlan(plan);
            page.SelectAccountingMethod(method);
            page.SelectAmortizeExpenseFrom(expense);
            GrantDetailsActions.Save();

            page.Load();
            Assert.AreEqual(plan, page.Plan);
            Assert.AreEqual(method, page.AccountingMethod);
            Assert.AreEqual(expense, page.AmortizeExpenseFrom);
        }
    }
}
