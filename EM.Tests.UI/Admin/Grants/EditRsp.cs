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
    public class EditRsp : BaseDiabloTest
    {
        private readonly GrantStatus grantStatus;

        private GrantDetailsProfile page;
        private EquityHolder equityHolder;
        private RSP award;
        private string futureDate;
        private string pastDate;
        private string today;

        public EditRsp(GrantStatus grantStatus)
        {
            this.grantStatus = grantStatus;
        }

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);

            award = AwardFactory.CreateRSP(equityHolder.Id);
            award.AwardNumber = StaticRandom.GetString();
            award = FixtureTemporaryEntities.CreateAndGetAward(award, grantStatus == GrantStatus.Active);
            page = new GrantDetailsProfile(Driver, award.AwardType, award.Id, SecuredPage);

            // test params
            today = DiabloHelper.Today();
            futureDate = DiabloHelper.Date(DateTime.Today.AddYears(10));
            pastDate = DiabloHelper.Date(DateTime.Today.AddYears(-10));
        }

        [Test]
        [Priority(3)]
        public void GrantRspChangePlan_TC16027_TC24158()
        {
            var plan = TestData.PlanName.AwardPlan;
            page.Load();
            page.SelectPlan(plan);
            GrantDetailsActions.Save();
            page.Load();
            Assert.That(page.Plan, Is.EqualTo(plan));
        }

        [Test]
        [Priority(3)]
        public void GrantRspChangeGrantNumber_TC16028_TC24159()
        {
            var newAwardNumber = GetNextName();

            page.Load();
            page.EnterGrantNumber(newAwardNumber);
            GrantDetailsActions.Save();
            page.Load();
            Assert.That(page.GrantNumber, Is.EqualTo(newAwardNumber));
        }

        [Test]
        [Priority(3)]
        public void GrantRspChangeAccountingMethodVariable_TC16029_TC24160()
        {
            var value = "Variable";

            page.Load();
            page.SelectAccountingMethod(value);
            GrantDetailsActions.Save();
            page.Load();
            Assert.That(page.AccountingMethod, Is.EqualTo(value));
        }

        [Test]
        [Priority(3)]
        public void GrantRspChangeAmortizeExpenseFromToFutureDate_TC16030_TC24161()
        {
            var value = "Vesting Start Date";

            page.Load();
            page.SelectAmortizeExpenseFrom(value);
            page.EnterVestingStartDate(futureDate);
            GrantDetailsActions.Save();
            page.Load();
            Assert.That(page.AmortizeExpenseFrom, Is.EqualTo(value));
            Assert.That(page.VestingStartDate, Is.EqualTo(futureDate));
        }

        [Test]
        [Priority(3)]
        public void GrantRspChangeVestingSchedule_TC16031_TC24162()
        {
            var value = TestData.VestingTemplateName.Cliff5Years;

            page.Load();
            page.SelectVestingTemplate(value);
            GrantDetailsActions.SaveAndConfirm();
            page.Load();
            Assert.That(page.VestingTemplate, Is.EqualTo(value));
        }

        [Test]
        [Priority(3)]
        public void GrantRspChangeVestingStartDateToFutureDate_TC16032_TC24163()
        {
            page.Load();
            page.EnterVestingStartDate(futureDate);
            GrantDetailsActions.Save();
            page.Load();
            Assert.That(page.VestingStartDate, Is.EqualTo(futureDate));
        }

        [Test]
        [Priority(3)]
        public void GrantRspChangeGrantDateToFutureDate_TC16033_TC24164()
        {
            page.Load();
            page.EnterGrantDate(futureDate);
            GrantDetailsActions.Save();
            page.Load();
            Assert.That(page.GrantDate, Is.EqualTo(futureDate));
        }

        [Test]
        [Priority(3)]
        public void GrantRspChangeAccountingCreateDateToFutureDate_TC16034_TC24165()
        {
            page.Load();
            page.EnterAccountingCreateDate(futureDate);
            GrantDetailsActions.Save();
            page.Load();
            Assert.That(page.AccountingCreateDate, Is.EqualTo(futureDate));
        }

        [Test]
        [Priority(3)]
        public void GrantRspChangeVestingStartDateToPastDate_TC16035_TC24166()
        {
            page.Load();
            page.EnterVestingStartDate(pastDate);
            GrantDetailsActions.Save();
            page.Load();
            Assert.That(page.VestingStartDate, Is.EqualTo(pastDate));
        }

        [Test]
        [Priority(3)]
        public void GrantRspChangeGrantDateToPastDate_TC16036_TC24167()
        {
            page.Load();
            page.EnterGrantDate(pastDate);
            GrantDetailsActions.Save();
            page.Load();
            Assert.That(page.GrantDate, Is.EqualTo(pastDate));
        }

        [Test]
        [Priority(3)]
        public void GrantRspChangeAccountingCreateDateToPastDate_TC16037_TC24168()
        {
            page.Load();
            page.EnterAccountingCreateDate(pastDate);
            GrantDetailsActions.Save();
            page.Load();
            Assert.That(page.AccountingCreateDate, Is.EqualTo(pastDate));
        }

        [Test]
        [Priority(3)]
        public void GrantRspChangeRetirementEligibilityDateToToday_TC16038_TC24169()
        {
            page.Load();
            page.EnterRetirementEligibilityDate(today);
            GrantDetailsActions.Save();
            page.Load();
            Assert.That(page.RetirementEligibilityDate, Is.EqualTo(today));
        }

        [Test]
        [Priority(3)]
        public void GrantRspEnterAwardLabel_TC16039_TC24170()
        {
            var label = TestData.GrantLabel.HceLabel;

            page.Load();
            page.SelectLabel(label);
            GrantDetailsActions.Save();
            page.Load();
            Assert.That(page.AwardLabels, Does.Contain(label));
        }

        [TestCase("16041, 24172", "150")]
        [TestCase("16042, 24173", "50")]
        [Priority(3)]
        public void GrantRspEditPurchasePrice150_TC16041(string TC, string value)
        {
            page.Load();
            page.EnterPurchasePrice(value);
            GrantDetailsActions.Save();
            page.Load();
            Assert.That(page.PurchasePrice, Is.EqualTo(value));
        }

        /// <summary>
        /// Open RSU Created, Update several fields, Save Exit, and then Revert these fields to default 
        /// </summary>
        [Test]
        [Priority(3)]
        public void GrantRspChangeAllToDefault_TC16043_TC24174()
        {
            var price = "100";
            var value = "Other";
            var comment = "Lorem Ipsum";

            page.Load();
            page.EnterGrantComment(comment)
                .EnterMarketPrice(price)
                .SelectSuspendVestProcessing(value);
            GrantDetailsActions.Save();

            page.Load();
            Assert.That(page.MarketPriceAtGrant, Is.EqualTo(price));
            Assert.That(page.GrantComment, Is.EqualTo(comment));
            Assert.That(page.SuspendVestProcessing, Is.EqualTo(value));
        }

        [Test]
        [Priority(1)]
        public void OpenRSPActionsMenuContainsNewrRsEvent_TC31550()
        {
            page.Load();
            Assert.True(GrantDetailsActions.Load().NewRsEventDisplayed);
        }
    }
}