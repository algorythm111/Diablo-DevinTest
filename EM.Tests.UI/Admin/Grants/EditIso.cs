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
    public class EditIso : BaseDiabloTest
    {
        private readonly GrantStatus grantStatus;
        GrantDetailsProfile page;

        string today;
        string futureDate;
        string pastDate;
        string updatedGrantNumber;

        StockIncentivePlan plan;
        EquityHolder equityHolder;
        IAward award;

        public EditIso(GrantStatus grantStatus)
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

            award = AwardFactory.CreateISO(equityHolder.Id, plan.Id);
            award.AwardNumber = StaticRandom.GetString();
            award = FixtureTemporaryEntities.CreateAndGetAward(award, grantStatus == GrantStatus.Active);
            page = new GrantDetailsProfile(Driver, award.AwardType, award.Id, SecuredPage);

            // test params
            today = DiabloHelper.Today();
            futureDate = DiabloHelper.Date(DateTime.Today.AddYears(10));
            pastDate = DiabloHelper.Date(DateTime.Today.AddYears(-10));
            updatedGrantNumber = StaticRandom.GetString();
        }

        /// <summary>
        /// Test to open an ISO, change the plan and save
        /// </summary>
        [Test]
        [Priority(1)]
        public void GrantIsoChangePlan_TC16444_TC24071()
        {
            var plan = TestData.PlanName.AwardPlan;
            page.Load().SelectPlan(plan);
            GrantDetailsActions.Save();
            page.Load();
            Assert.That(page.Plan, Is.EqualTo(plan));
        }

        /// <summary>
        /// Test to open an ISO, change the grant number and save
        /// </summary>
        [Test]
        [Priority(1)]
        public void GrantIsoChangeNumber_TC16445_TC24072()
        {
            page.Load().EnterGrantNumber(updatedGrantNumber);
            GrantDetailsActions.Save();
            page.Load();
            Assert.That(page.GrantNumber, Is.EqualTo(updatedGrantNumber));
        }

        /// <summary>
        /// Test to open an ISO, change the Accounting Method Variable
        /// </summary>
        [Test]
        [Priority(1)]
        public void GrantIsoChangeAccountingMethodVariable_TC16446_TC24073()
        {
            var value = "Variable";
            page.Load().SelectAccountingMethod(value);
            GrantDetailsActions.Save();
            page.Load();
            Assert.That(page.AccountingMethod, Is.EqualTo(value));
        }

        /// <summary>
        /// Test to open an ISO, change the Amortize Expense from to Future Date
        /// </summary>
        [Test]
        [Priority(1)]
        public void GrantIsoChangeAmortizeExpenseFutureDate_TC16447_TC24074()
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
        /// Test to open an ISO, change vesting schedule to cliff 5 year
        /// </summary>
        [Test]
        [Priority(1)]
        [Category(TestCategory.Bvt)]
        public void GrantIsoChangeVestingSchedule_TC16448_TC15944_TC24075()
        {
            var value = TestData.VestingTemplateName.Cliff5Years;
            page.Load().SelectVestingTemplate(value);
            GrantDetailsActions.SaveAndConfirm();
            //GrantDetailsActions.Save();
            page.Load();
            Assert.That(page.VestingTemplate, Is.EqualTo(value));
        }

        /// <summary>
        /// Test to open an ISO, change vesting start date to future date
        /// </summary>
        [Test]
        [Priority(1)]
        public void GrantIsoChangeVestingStartDateToFutureDate_TC16449_TC24076()
        {
            page.Load().EnterVestingStartDate(futureDate);
            GrantDetailsActions.Save();
            page.Load();
            Assert.That(page.VestingStartDate, Is.EqualTo(futureDate));
        }

        /// <summary>
        /// Test to open an ISO, change grant date to future date
        /// </summary>
        [Test]
        [Priority(1)]
        public void GrantIsoChangeGrantDateToFutureDate_TC16450_TC24077()
        {
            page.Load().EnterGrantDate(futureDate);
            GrantDetailsActions.Save();
            page.Load();
            Assert.That(page.GrantDate, Is.EqualTo(futureDate));
        }

        /// <summary>
        /// Test to open an ISO, change accounting create date to future date
        /// </summary>
        [Test]
        [Priority(1)]
        public void GrantIsoChangeAccountingCreateDateFutureDate_TC16451_TC24078()
        {
            page.Load().EnterAccountingCreateDate(futureDate);
            GrantDetailsActions.Save();
            page.Load();
            Assert.That(page.AccountingCreateDate, Is.EqualTo(futureDate));
        }

        /// <summary>
        /// Test to open an ISO, change vesting start date to a date further in the past
        /// </summary>
        [Test]
        [Priority(1)]
        public void GrantIsoChangeVestingStartDateToPastDate_TC16452_TC24079()
        {
            page.Load().EnterVestingStartDate(pastDate);
            GrantDetailsActions.Save();
            page.Load();
            Assert.That(page.VestingStartDate, Is.EqualTo(pastDate));
        }

        /// <summary>
        /// Test to open an ISO, change grant date to a date further in the past
        /// </summary>
        [Test]
        [Priority(1)]
        public void GrantIsoChangeGrantDateToPastDate_TC16453_TC24080()
        {
            page.Load().EnterGrantDate(pastDate);
            GrantDetailsActions.Save();
            page.Load();
            Assert.That(page.GrantDate, Is.EqualTo(pastDate));
        }

        /// <summary>
        /// Test to open an ISO, change Accounting Create date to a date further in the past
        /// </summary>
        [Test]
        [Priority(1)]
        public void GrantIsoChangeAccountingCreateDateToPastDate_TC16454_TC24081()
        {
            page.Load().EnterGrantDate(pastDate);
            page.EnterAccountingCreateDate(pastDate);
            GrantDetailsActions.Save();
            page.Load();
            Assert.That(page.AccountingCreateDate, Is.EqualTo(pastDate));
        }

        /// <summary>
        /// Test to open an ISO, Enter retirement eligibility date to today       
        /// </summary>
        [Test]
        [Priority(1)]
        public void GrantIsoChangeRetirementEligibilityDateToday_TC16455_TC24082()
        {
            page.Load().EnterRetirementEligibilityDate(today);
            GrantDetailsActions.Save();
            page.Load();
            Assert.That(page.RetirementEligibilityDate, Is.EqualTo(today));
        }


        /// <summary>
        /// Test to open an ISO, Enter Award Label
        /// </summary>
        [Test]
        [Priority(1)]
        public void GrantIsoChangeAwardLabel_TC16456_TC24083()
        {
            var value = TestData.GrantLabel.HceLabel;
            page.Load().SelectLabel(value);
            GrantDetailsActions.Save();
            page.Load();
            Assert.That(page.AwardLabels, Does.Contain(value));
        }

        // 16457 and 16459 cases are in a separate fixture
        [Test]
        [Priority(2)]
        public void GrantIsoCheckBoxIseExerciseTaxesAsNqso_TC24084()
        {
            page.Load().IsoTaxAsNqso.Select();
            GrantDetailsActions.Save();
            page.Load();
            Assert.That(page.IsoTaxAsNqso.Selected);
        }

        [Test]
        [Priority(2)]
        public void GrantIsoUncheckBoxIseExerciseTaxesAsNqso_TC24085()
        {
            page.Load().IsoTaxAsNqso.Deselect();
            GrantDetailsActions.Save();
            page.Load();
            Assert.That(page.IsoTaxAsNqso.Selected, Is.False);
        }


        /// <summary>
        /// Test to open an ISO, change option expiration to today
        /// </summary>
        [Test]
        [Priority(1)]
        [Category(TestCategory.Bvt)]
        public void GrantIsoChangeOptionExpirationToToday_TC16459_TC24086()
        {
            page.Load().EnterOptionExpirationDate(today);
            GrantDetailsActions.Save();
            page.Load();
            Assert.That(page.OptionExpirationDate, Is.EqualTo(today));
        }

        /// <summary>
        /// Open ISO Created, enter Purchase Price $150.
        /// 
        /// Open ISO Created, enter Grant Price $150.
        /// able to modify grant price.
        /// </summary>
        [TestCase("16460, 24087", "150")]
        [TestCase("16461, 24088", "50")]
        [Priority(1)]
        public void GrantIsoChangeGrantPrice(string TC, string value)
        {
            page.Load().EnterGrantPrice(value);
            GrantDetailsActions.Save();
            page.Load();
            Assert.That(page.GrantPrice, Is.EqualTo(value));
        }

        /// <summary>
        /// Open ISO Created change all to default.
        /// </summary>
        [Test]
        [Priority(1)]
        [Category(TestCategory.Bvt)]
        public void GrantIsoChangeAllToDefault_TC16462_TC24089()
        {
            var plan = TestData.PlanName.AwardPlan;
            // var vesting = AdministrationTestData.Cliff;
            var method = "Variable";
            var expense = "Grant Date";

            page.Load().SelectPlan(plan);
            // page.SetVestingTemplate(vesting); // may cause confirmation popup
            page.SelectAccountingMethod(method);
            page.SelectAmortizeExpenseFrom(expense);
            GrantDetailsActions.Save();

            page.Load();
            Assert.That(page.Plan, Is.EqualTo(plan));
            // Assert.AreEqual(vesting, page.VestingTemplate);
            Assert.That(page.AccountingMethod, Is.EqualTo(method));
            Assert.That(page.AmortizeExpenseFrom, Is.EqualTo(expense));
        }
    }
}