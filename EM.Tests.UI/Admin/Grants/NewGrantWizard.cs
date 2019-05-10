using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Equityholders;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Administration.Grants.NewGrant;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Admin.Grants
{
    public class NewGrantWizard : BaseDiabloTest
    {
        EquityHolder equityHolder;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);
        }

        [SetUp]
        public void SetUp()
        {
            DashboardPage.Load();
        }

        /// <summary>
        /// NewGrantLinkTest
        /// 
        /// Verify clicking on the New Grant link displays the New Grant wizard 
        /// </summary>
        [Test]
        [Priority(3)]
        public void NewGrantLinkTest_TC18542()
        {
            GrantsList.Load();
            var page = GrantsListActions.Load().NewGrant();
            Assert.True(page.NextEnabled, "Next button must be enabled");
            Assert.False(page.BackEnabled, "Back button must not be enabled");
            // may fail when filter applied
            Assert.True(page.Grid.Count > 0, "No participants on the New Grant / Grantees page");
            Assert.That(page.HeaderText, Is.EqualTo("Participants Selection"));
        }

        /// <summary>
        /// Basic Grant Info Fields Test
        /// 
        /// Open a New Grant and verify the fields displayed in the Basic Grant Info section
        /// </summary>
        [Test]
        [Priority(3)]
        public void BasicGrantInfoFieldsTest_TC18543()
        {
            var newGrantPage = NewGrantParticipant.Load();
            newGrantPage.SelectEmployee();
            var page = newGrantPage.Next();
            Assert.True(page.GrantTypeDisplayed, "GrantTypeDisplayed");
            Assert.True(page.StockIncentivePlanDisplayed, "StockIncentivePlanDisplayed");
            Assert.True(page.GrantDateDisplayed, "GrantDateDisplayed");
            Assert.True(page.VestingTemplateDisplayed, "VestingTemplateDisplayed");
            Assert.True(page.VestingDateDisplayed, "VestingDateDisplayed");
            Assert.True(page.AccountingCreateDateDisplayed, "AccountingCreateDateDisplayed");
        }


        /// <summary>
        /// Required Fields Test
        /// 
        /// Verify an alert is displayed when there are empty required fields when saving a new grant.
        /// </summary>
        [Test]
        [Priority(3)]
        public void RequiredFieldsTest_TC18553()
        {
            var newGrantPage = NewGrantParticipant.Load();
            newGrantPage.SelectEmployee();
            var page = newGrantPage.Next();
            var alert = page.NextExpectingError();

            Assert.True(page.GrantTypeFlagged, "GrantTypeFlagged");
            Assert.True(page.StockIncentivePlanFlagged, "StockIncentivePlanFlagged");
            Assert.True(page.GrantDateFlagged, "GrantDateFlagged");
            Assert.True(page.VestingTemplateFlagged, "VestingTemplateFlagged");
            Assert.True(page.VestingDateFlagged, "GrantTypeFlagged");
            Assert.True(page.AccountingCreateDateFlagged, "AccountingCreateDate");
        }

        [Priority(2)]
        [TestCase(AwardType.CRSU)]
        [TestCase(AwardType.CSAR)]
        [TestCase(AwardType.ISO)]
        [TestCase(AwardType.NQSO)]
        [TestCase(AwardType.RSA)]
        [TestCase(AwardType.RSP)]
        [TestCase(AwardType.RSU)]
        [TestCase(AwardType.SSAR)]
        public void VestStartDateToBeBeforeGrant_TC28071(AwardType grantType)
        {
            var plan = TestData.PlanName.OptionPlan;
            var grantDate = DiabloHelper.Today();
            var vestStart = DiabloHelper.Yesterday();
            var vestTempl = TestData.VestingTemplateName.Cliff5Years;
            var shares = 10;
            var price = 70;

            var basic = NewGrantParticipant.Load().Select(equityHolder.EquityHolderCode).Next();
            var confirm = basic.SelectGrantType(grantType)
                .SelectPlan(plan)
                .EnterGrantDate(grantDate)
                .SelectVestingTemplate(vestTempl)
                .EnterVestingStartDate(vestStart)
                .EnterSharesGranted(shares)
                .EnterPrice(price)
                .Next();

            var record = confirm.Grantees.Single();
            Assert.That(record.GrantDate, Is.EqualTo(grantDate));
            Assert.That(record.VestingStartDate, Is.EqualTo(vestStart));
            Assert.True(confirm.CreateButtonEnabled, "CreateButtonEnabled");
        }

        [Priority(2)]
        [TestCase(AwardType.PSS)]
        [TestCase(AwardType.PSU)]
        [TestCase(AwardType.CPSU)]
        public void VestStartDateToBeBeforePerformanceGrant_TC28071(AwardType grantType)
        {
            var plan = TestData.PlanName.OptionPlan;
            var grantDate = DiabloHelper.Today();
            var vestStart = DiabloHelper.Yesterday();
            var vestTempl = TestData.VestingTemplateName.Cliff5Years;
            var shares = 10;
            var price = 70;
            var perfTreatmentType = PerformanceTreatmentType.Performance;
            var perfAwardType = PerformanceAwardType.Multiplier;
            var metric = "metric";

            var basic = NewGrantParticipant.Load().Select(equityHolder.EquityHolderCode).Next();
            var confirm = basic.SelectGrantType(grantType)
                .SelectPlan(plan)
                .EnterGrantDate(grantDate)
                .SelectVestingTemplate(vestTempl)
                .EnterVestingStartDate(vestStart)
                .EnterSharesGranted(shares)
                .EnterPrice(price)
                .SelectPerformanceThreatmentType(perfTreatmentType)
                .SelectPerformanceAwardType(perfAwardType)
                .EnterMetricName(metric)
                .Next();

            var record = confirm.Grantees.Single();
            Assert.That(record.GrantDate, Is.EqualTo(grantDate));
            Assert.That(record.VestingStartDate, Is.EqualTo(vestStart));
            Assert.True(confirm.CreateButtonEnabled, "CreateButtonEnabled");
        }

        [Priority(2)]
        [TestCase(AwardType.PNQ)]
        public void VestStartDateToBeBeforePnqGrant_TC28071(AwardType grantType)
        {
            var plan = TestData.PlanName.OptionPlan;
            var grantDate = DiabloHelper.Today();
            var vestStart = DiabloHelper.Yesterday();
            var vestTempl = TestData.VestingTemplateName.Cliff5Years;
            var shares = 10;
            var price = 70;
            var perfTreatmentType = PerformanceTreatmentType.Performance;
            var cycle = TestData.PerformanceCycleName.DiabloProject;

            var basic = NewGrantParticipant.Load().Select(equityHolder.EquityHolderCode).Next();
            var confirm = basic.SelectGrantType(grantType)
                .SelectPlan(plan)
                .EnterGrantDate(grantDate)
                .EnterVestingStartDate(vestStart)
                .EnterSharesGranted(shares)
                .EnterPrice(price)
                .SelectPerformanceThreatmentType(perfTreatmentType)
                .SelectPerformanceCycle(cycle)
                .SelectVestingTemplate(vestTempl)
                .Next();

            var record = confirm.Grantees.Single();
            Assert.That(record.GrantDate, Is.EqualTo(grantDate));
            Assert.That(record.VestingStartDate, Is.EqualTo(vestStart));
            Assert.True(confirm.CreateButtonEnabled, "CreateButtonEnabled");
        }

        [Test]
        [Priority(1)]
        public void GrantWizardCalendarFunction_TC30513()
        {
            var awardType = AwardType.RSU;
            var planName = TestData.PlanName.OptionPlan;
            var vestingScheduleName = TestData.VestingTemplateName.OneYear;
            var grantDate = new DateTime(2017, 9, 15);
            var accountingCreateDate = new DateTime(2017, 10, 27);
            var sharesGranted = 10;

            NewGrantParticipant.Load();
            NewGrantParticipant.Select(equityHolder.EquityHolderCode);
            var basic = NewGrantParticipant.Next();
            basic.SelectGrantType(awardType);
            basic.SelectPlan(planName);
            basic.EnterGrantDate(grantDate);
            Assert.That(basic.GrantDateAsDateTime, Is.EqualTo(grantDate));
            Assert.That(basic.VestingStartDateAsDateTime, Is.EqualTo(grantDate));
            Assert.That(basic.AccountingCreateDateAsDateTime, Is.EqualTo(grantDate));
            basic.SelectVestingTemplate(vestingScheduleName);
            basic.EnterAccountingCreateDate(accountingCreateDate);
            basic.EnterMarketPrice(50);
            basic.EnterSharesGranted(sharesGranted);
            var confirm = basic.Next();
            Assert.Multiple(() =>
            {
                Assert.That(confirm.StockIncentivePlan, Is.EqualTo(planName));
                Assert.That(confirm.VestingTemplate, Is.EqualTo(vestingScheduleName));
                Assert.That(confirm.AwardType, Is.EqualTo(awardType));
                var item = confirm.Grantees.Single();
                Assert.That(item.GrantDateAsDateTime, Is.EqualTo(grantDate));
                Assert.That(item.VestingStartDateAsDateTime, Is.EqualTo(grantDate));
                Assert.That(item.SharesGrantedAsDecimal, Is.EqualTo(sharesGranted));
            });
        }
    }
}
