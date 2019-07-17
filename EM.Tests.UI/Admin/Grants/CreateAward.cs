using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Plans.Enums;
using EM.Entities.Enums;
using EM.Tests.UI.Flows;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Administration.Grants;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.Model.Diablo.Administration.Grants.NewGrant;
using EM.Tests.UI.Model.Diablo.Administration.Participants.Tabs;
using EM.Tests.UI.Model.Diablo.Administration.Communication.OGC;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.Settings.Plans.Tabs;
using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Tests.UI.TestBase;
using EM.Utilities.Extensions;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using EM.Tests.UI.Model.Components;
using EM.BusinessLogic.Awards.Helpers;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Enums;
using EM.Tests.Core.Factory;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Admin.Grants
{
    [Category(TestCategory.TakesLongTime)]
    public class CreateAward : BaseDiabloTest
    {
        private decimal shares;
        private string price;
        private string grantDate;
        private EquityHolder equityHolder;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.AsOfDate = DateTime.Today.AddYears(-3);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);
        }

        [SetUp]
        public void SetUp()
        {
            shares = StaticRandom.GetInt(10, 1000);
            price = StaticRandom.GetIntAsString(10, 1000);
            grantDate = DiabloHelper.Yesterday();
        }

        [Priority(2)]
        [TestCase(0, AwardType.ISO)]
        [TestCase(0, AwardType.NQSO)]
        [TestCase(0, AwardType.SSAR)]
        [TestCase(0, AwardType.CSAR)]
        [TestCase(0, AwardType.PNQ)]
        [TestCase(0, AwardType.RSU)]
        [TestCase(0, AwardType.RSP)]
        [TestCase(0, AwardType.RSA)]
        [TestCase(0, AwardType.CRSU)]
        [TestCase(0, AwardType.CPSUB)]
        [TestCase(0, AwardType.CPSUM)]
        [TestCase(16147, AwardType.PSSB)]
        [TestCase(16140, AwardType.PSSM)]
        [TestCase(16146, AwardType.PSUB)]
        [TestCase(16139, AwardType.PSUM)]
        public void CreateNewAward(int tc, AwardType awardType)
        {
            const string planName = TestData.PlanName.OptionPlan;
            int sharesGranted = StaticRandom.GetInt(50, 150);
            int grantPrice = StaticRandom.GetInt(1, 9) + 100;
            DateTime grantDate = DateTime.Today.AddYears(-2);
            DateTime vestingStartDate = DateTime.Today.AddYears(-2).AddMonths(3);
            DateTime accountingStartDate = DateTime.Today.AddYears(-2).AddMonths(4);
            const string vestingTemplateName = TestData.VestingTemplateName.OneMonth;
            const string performanceCycleName = TestData.PerformanceCycleName.OneMonthCycle;
            const PerformanceTreatmentType performanceTreatmentType = PerformanceTreatmentType.Performance;
            const GrantActionSetup grantActionSetup = GrantActionSetup.AcceptanceRequested;
            const string grantPackageCode = TestData.GrantPackageCode.Officers;
            const SpecialInstructions specialInstructions = SpecialInstructions.NoReporting;

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var grantManager = new GrantManager(Driver, SecuredPage)
            {
                EquityHolderCode = equityHolder.EquityHolderCode,
                Plan = planName,
                SharesGranted = sharesGranted.ToString(),
                GrantPrice = grantPrice.ToString(),
                GrantDate = DiabloHelper.Date(grantDate),
                VestingStartDate = DiabloHelper.Date(vestingStartDate),
                AccountingStartDate = DiabloHelper.Date(accountingStartDate),
                VestingTemplate = vestingTemplateName,
                PerformanceCycle = performanceCycleName,
                PerformanceTreatmentType = performanceTreatmentType,
                AwardLabels = new List<string> { TestData.GrantLabel.RankAndFileLabel, TestData.GrantLabel.HceLabel },
                GrantActionSetup = grantActionSetup.GetDescription(),
                GrantPackageCode = grantPackageCode,
                SpecialInstructions = specialInstructions.GetDescription(),
            }.Create(awardType);
            var grantListPage = grantManager.FilterGrant();

            grantListPage.Grid.CustomizeColumns().MakeColumnsSelected(
                GrantsList.Column.GrantPackageCode,
                GrantsList.Column.GrantActionSetup,
                GrantsList.Column.SpecialInstructions,
                GrantsList.Column.PerformanceType
            ).Ok();

            Assert.That(grantListPage.Grid.Count, Is.EqualTo(1));
            var row = grantListPage.Grid.GetData().Rows[0];
            Assert.That(row.StringField(GrantsList.Column.ParticipantId), Is.EqualTo(equityHolder.EquityHolderCode));
            Assert.That(row.EnumField<AwardType>(GrantsList.Column.GrantType), Is.EqualTo(awardType));
            Assert.That(row.DateField(GrantsList.Column.GrantDate), Is.EqualTo(grantDate));
            if (awardType != AwardType.ISO)
                Assert.That(row.DecimalField(GrantsList.Column.GrantPrice), Is.EqualTo(grantPrice));
            Assert.That(row.EnumField<GrantStatus>(GrantsList.Column.GrantStatus), Is.EqualTo(GrantStatus.Pending));
            Assert.That(row.DecimalField(GrantsList.Column.SharesGranted), Is.EqualTo(sharesGranted));
            Assert.That(row.StringField(GrantsList.Column.Plan), Is.EqualTo(planName));

            grantListPage.Grid.ScrollToRightmostColumn();
            row = grantListPage.Grid.GetData().Rows[0];
            Assert.That(row.StringField(GrantsList.Column.GrantPackageCode), Is.EqualTo(grantPackageCode));
            Assert.That(row.EnumField<GrantActionSetup>(GrantsList.Column.GrantActionSetup), Is.EqualTo(grantActionSetup));
            Assert.That(row.EnumField<SpecialInstructions>(GrantsList.Column.SpecialInstructions), Is.EqualTo(specialInstructions));
            if (awardType.IsPerformance())
            {
                Assert.That(row.EnumField<PerformanceTreatmentType>(GrantsList.Column.PerformanceType),
                    Is.EqualTo(PerformanceTreatmentType.Performance),
                    "Bug 32688: UX - IS4632 Grants list displays blank Performance Type column");
            }
        }

        /// <summary>
        /// Testing creation of PSU defaults with Cliff
        /// 
        /// Select Employee	
        /// Create of PSU defaults with Cliff
        /// 
        /// Save Saved and shows in list Page
        /// </summary>
        [Test]
        [Category(TestCategory.Bvt)]
        [Priority(2)]
        public void CreatePsuAwardCliff_TC15874()
        {
            var page = NewGrantParticipant.Load();
            page.Select(equityHolder.EquityHolderCode);
            var basic = page.Next();

            basic.SelectPsuGrantType()
                .SetMarketPriceAtGrant(price)
                .EnterSharesGranted(shares)
                .SelectPerformanceTreatmentType(PerformanceTreatmentType.Market)
                .SelectPerformanceAwardType(PerformanceAwardType.Multiplier)
                .SetMetricName("EPS");

            var grants = basic.SelectPlan(TestData.PlanName.OptionPlan)
                .EnterGrantDate(grantDate)
                .SelectVestingTemplate(TestData.VestingTemplateName.Cliff)
                .Next()
                .Create();

            var filters = new Dictionary<string, string[]>()
            {
                { GrantsList.Column.ParticipantId, new [] { equityHolder.EquityHolderCode } },
                { GrantsList.Column.SharesGranted, new [] { shares.ToString() } },
                { GrantsList.Column.GrantPrice, new [] { price } },
            };
            grants.Grid.FilterReset(filters);
            var grant = grants.OpenFirst();
            Assert.That(grant.GrantType, Is.EqualTo("PSUM"));
            Assert.That(grant.MarketPriceAtGrant.Replace(",", "").Replace(".", ""), Is.EqualTo(price));
            Assert.That(grant.SharesGrantedAsDecimal, Is.EqualTo(shares));
            Assert.That(grant.PerformanceType, Is.EqualTo("Market"));
            // Assert.AreEqual(GRANT_DATE, grant.GrantDateValue);
        }


        /// <summary>
        /// Testing creation of RSU defaults with 4 yr 25%
        /// 
        /// Select Employee	
        /// Create of RSU defaults with 4 yr 25%	
        /// 
        /// Save Saved and shows in list Page
        /// </summary>
        [Test]
        [Category(TestCategory.Bvt)]
        [Priority(2)]
        public void CreateRsuAwardFourYear25_TC15871()
        {
            var page = NewGrantParticipant.Load();
            page.Select(equityHolder.EquityHolderCode);
            var basic = page.Next();

            basic.SelectRsuGrantType()
                .SetMarketPriceAtGrant(price)
                .EnterSharesGranted(shares);

            var grants = basic.SelectPlan(TestData.PlanName.OptionPlan)
                .EnterGrantDate(grantDate)
                .SelectVestingTemplate(TestData.VestingTemplateName.FourYear25)
                .Next().Create();

            var filters = new Dictionary<string, string[]>()
            {
                { GrantsList.Column.ParticipantId, new string[] { equityHolder.EquityHolderCode } },
                { GrantsList.Column.SharesGranted, new string[] { shares.ToString() } },
                { GrantsList.Column.GrantPrice, new string[] { price } },
            };
            grants.Grid.FilterReset(filters);
            var grant = grants.OpenFirst();
            Assert.That(grant.GrantType, Is.EqualTo("RSU"));
            Assert.That(grant.MarketPriceAtGrant.Replace(",", "").Replace(".", ""), Is.EqualTo(price));
            Assert.That(grant.SharesGrantedAsDecimal, Is.EqualTo(shares));
            // Assert.AreEqual(GRANT_DATE, grant.GrantDateValue);
        }

        /// <summary>
        /// Testing creation of RSA defaults with 4 yr 25%
        /// 
        /// Select Employee	
        /// Create of RSA defaults with 4 yr 25%	
        /// 
        /// Save Saved and shows in list Page
        /// </summary>
        [Test]
        [Category(TestCategory.Bvt)]
        [Priority(1)]
        public void CreateRsaAwardFourYear25_TC15869()
        {
            var page = NewGrantParticipant.Load();
            page.Select(equityHolder.EquityHolderCode);
            var basic = page.Next();

            basic.SelectRsaGrantType()
                .SetMarketPriceAtGrant(price)
                .EnterSharesGranted(shares);

            var grants = basic.SelectPlan(TestData.PlanName.OptionPlan)
                .EnterGrantDate(grantDate)
                .SelectVestingTemplate(TestData.VestingTemplateName.FourYear25)
                .Next()
                .Create();

            grants.FilterReset();
            grants.FilterByParticipantId(equityHolder.EquityHolderCode);
            grants.FilterBySharesGranted(shares.ToString());
            grants.FilterByGrantPrice(price);

            var grant = grants.OpenFirst();
            Assert.That(grant.GrantType, Is.EqualTo("RSA"));
            Assert.That(grant.MarketPriceAtGrant.Replace(",", "").Replace(".", ""), Is.EqualTo(price));
            Assert.That(grant.SharesGrantedAsDecimal, Is.EqualTo(shares));
            // Assert.AreEqual(GRANT_DATE, grant.GrantDateValue);
        }

        /// <summary>
        /// New Grant/Award should have "Pending" Status
        /// </summary>
        [Test]
        [Priority(3)]
        public void NewAwardShouldHavePendingStatus_TC18559()
        {
            var page = NewGrantParticipant.Load();
            page.Select(equityHolder.EquityHolderCode);
            var basic = page.Next();

            basic.SelectRsaGrantType()
                .SetMarketPriceAtGrant(price)
                .EnterSharesGranted(shares);

            var grants = basic.SelectPlan(TestData.PlanName.OptionPlan)
                .EnterGrantDate(grantDate)
                .SelectVestingTemplate(TestData.VestingTemplateName.FourYear25)
                .Next()
                .Create();

            grants.FilterReset();
            grants.FilterByParticipantId(equityHolder.EquityHolderCode);
            grants.FilterBySharesGranted(shares.ToString());
            grants.FilterByGrantPrice(price);

            var status = grants.OpenFirst().GrantStatus;
            Assert.That(status, Is.EqualTo("Pending"));
        }

        /// <summary>
        /// Activated Grant/Award should have "Active" status
        /// </summary>
        [Test]
        [Priority(3)]
        public void ActivatedAwardShouldHaveActiveStatus_TC18560()
        {
            var page = NewGrantParticipant.Load();
            page.Select(equityHolder.EquityHolderCode);
            var basic = page.Next();

            basic.SelectRsaGrantType()
                .SetMarketPriceAtGrant(price)
                .EnterSharesGranted(shares);

            var grants = basic.SelectPlan(TestData.PlanName.OptionPlan)
                .EnterGrantDate(grantDate)
                .SelectVestingTemplate(TestData.VestingTemplateName.FourYear25)
                .Next()
                .Create();

            grants.FilterReset();
            grants.FilterByParticipantId(equityHolder.EquityHolderCode);
            grants.FilterBySharesGranted(shares.ToString());
            grants.FilterByGrantPrice(price);
            grants.SelectFirst();
            GrantsListActions.ActivateSelectedPendingAndConfirm();

            var alert = new Alert(Driver).Load();
            Assert.True(alert.IsSuccess, "Invalid Alert type");
            Assert.That(alert.MessageText, Does.Contain("Activated"));

            grants.FilterByParticipantId(equityHolder.EquityHolderCode);
            grants.FilterBySharesGranted(shares.ToString());
            grants.FilterByGrantPrice(price);
            var statusInList = grants.Grid.GetRow(0)["GRANT STATUS"];
            Assert.That(statusInList, Is.EqualTo("Active"));

            var grant = grants.OpenFirst();
            Assert.That(grant.GrantStatus, Is.EqualTo("Active"));
        }

        [Test]
        [Priority(3)]
        public void MarketPriceAtGrantMustBeGreaterThan0_TC18580()
        {
            var page = NewGrantParticipant.Load();
            page.Select(equityHolder.EquityHolderCode);
            var basic = page.Next();

            basic.SelectRsaGrantType()
                .SetMarketPriceAtGrant("0")
                .EnterSharesGranted("123");

            var confirmPage = basic.SelectPlan(TestData.PlanName.OptionPlan)
                .EnterGrantDate(grantDate)
                .SelectVestingTemplate(TestData.VestingTemplateName.FourYear25)
                .Next();

            Assert.That(confirmPage.Grantees.Single().MarketPriceAsDecimal, Is.Positive);
        }

        [Test]
        [Priority(2)]
        public void EnterPastRsCancellations_TC29276()
        {
            var grantDate = DateTime.Today.AddYears(-1);
            var grantCancellationDate = DateTime.Today.AddMonths(-6);
            var creator = new GrantManager(Driver, SecuredPage)
            {
                SharesGranted = shares.ToString(),
                GrantPrice = price,
                VestingTemplate = TestData.VestingTemplateName.Cliff5Years,
                GrantDate = DiabloHelper.Date(grantDate),
                GrantActionSetup = "None",
                EquityHolderCode = equityHolder.EquityHolderCode
            }.CreateRsa();

            var page = creator.ActivateAndOpen();
            Assert.That(page.VestedBalanceAsDecimal, Is.EqualTo(shares));

            var cancellationPage = GrantDetailsTabBar.OpenCancellations().NewCancellation();
            cancellationPage.EnterCancellationDate(grantCancellationDate);
            Assert.That(cancellationPage.Items.Single().Unvested, Is.EqualTo(shares));
        }

        /// <summary>
        /// 1. Create an RSA grant for a participant
        /// 2. Activate the grant
        /// 3. Terminate the participant
        /// 4. The cancellation reason on the Grant Details page must be "Termination"
        /// </summary>
        [Test] // Bug 27056:UX - IS3979 Cancellation reason missing from cancellation details RS and Perf RS
        [Priority(2)]
        public void ActivateRSAAndTerminateParticipant_TC30317()
        {
            EquityHolder equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create an RSA grant for the participant.
            var newParticipantPage = NewGrantParticipant.Load();
            newParticipantPage.Select(equityHolder.EquityHolderCode);
            var grantDetailsPage = newParticipantPage.Next();

            grantDetailsPage.SelectRsaGrantType()
                .SetMarketPriceAtGrant(price)
                .EnterSharesGranted(shares);

            var grantListPage = grantDetailsPage.SelectPlan(TestData.PlanName.OptionPlan)
                .EnterGrantDate(grantDate)
                .SelectVestingTemplate(TestData.VestingTemplateName.Cliff5Years)
                .Next()
                .Create();

            // Avtivate the newly created grant.
            GrantsList.FilterByParticipantId(equityHolder.EquityHolderCode);
            GrantsList.FilterBySharesGranted(shares.ToString());
            GrantsList.FilterByGrantPrice(price);

            GrantsList.SelectFirst();
            GrantsListActions.ActivateSelectedPendingAndConfirm();

            // Terminate the participant.
            new ParticipantDetailsProfile(Driver, equityHolder.Id, SecuredPage).Load().Terminate();

            // Open the Cancellations page for the created grant.
            GrantsList.Load();
            GrantsList.OpenByParticipantId(equityHolder.EquityHolderCode);
            GrantDetailsCancellations cancellationsPage = GrantDetailsTabBar.OpenCancellations();

            // Check if the cancellation reason is "Termination" for every cancellation.
            var cancellationLines = cancellationsPage.Items;
            log.Debug($"There are {cancellationLines.Count} cancellation transactions");
            String expectedReason = "Termination";
            foreach (var cancellationLine in cancellationLines)
            {
                var actualReason = cancellationLine.Reason;
                log.Debug($"Actual cancellation date = {actualReason} , expected = {expectedReason}");
                Assert.That(expectedReason, Is.EqualTo(actualReason));
            }
        }

        [Test]
        [Priority(2)]
        public void VestingStartDateCanBeBeforeGrantDate_TC23117()
        {
            var vestingStartDate1 = equityHolder.AsOfDate.AddMonths(1);
            var vestingStartDate2 = equityHolder.AsOfDate.AddMonths(3);
            var grantDate = equityHolder.AsOfDate.AddMonths(6);

            // Create an RSA grant with the vesting start date before the grant date.
            var grant = new GrantManager(Driver, SecuredPage)
            {
                SharesGranted = shares.ToString(),
                GrantPrice = price,
                VestingTemplate = TestData.VestingTemplateName.OneYear,
                GrantDate = DiabloHelper.Date(grantDate),
                VestingStartDate = DiabloHelper.Date(vestingStartDate1),
                GrantActionSetup = "None",
                EquityHolderCode = equityHolder.EquityHolderCode
            }.CreateRsa();

            // Open the grant details page and check the vesting start date.
            var grantDetailsProfile = grant.ActivateAndOpen();
            Assert.That(grantDetailsProfile.ParticipantId, Is.EqualTo(equityHolder.EquityHolderCode));
            Assert.That(grantDetailsProfile.VestingStartDateAsDateTime, Is.EqualTo(vestingStartDate1), "vestingStartDate1");

            // Change the vesting start date to another date before the grant date.
            grantDetailsProfile.EnterVestingStartDate(vestingStartDate2);

            // Save the grant and check the vesting start date on the grant details page.
            grantDetailsProfile.Actions.Save();
            grantDetailsProfile.Reload();
            Assert.That(grantDetailsProfile.ParticipantId, Is.EqualTo(equityHolder.EquityHolderCode));
            Assert.That(grantDetailsProfile.VestingStartDateAsDateTime, Is.EqualTo(vestingStartDate2), "vestingStartDate2");
        }

        [Test]
        [Priority(2)]
        public void VestingStartDateCanBeBeforeHireDate_TC23118()
        {
            // Create an RSA grant with the vesting start date before the hire date.
            var grant = new GrantManager(Driver, SecuredPage)
            {
                SharesGranted = shares.ToString(),
                GrantPrice = price,
                VestingTemplate = TestData.VestingTemplateName.Cliff5Years,
                GrantDate = DiabloHelper.Date(equityHolder.AsOfDate.AddMonths(6)),
                VestingStartDate = DiabloHelper.Date(equityHolder.AsOfDate.AddMonths(-1)),
                GrantActionSetup = "None",
                EquityHolderCode = equityHolder.EquityHolderCode
            }.CreateRsa();

            // Open the grant details page and check the vesting start date.
            var page = grant.ActivateAndOpen();
            Assert.That(page.VestingStartDate, Is.EqualTo(grant.VestingStartDate));

            // Change the vesting start date to another date before the hire date.
            String newVestingStartDate = DiabloHelper.Date(equityHolder.AsOfDate.AddMonths(-3));
            page.EnterVestingStartDate(newVestingStartDate);
            page.EnterGrantNumber(GetNextName());

            // Save the grant and check the vesting start date on the grant details page.
            log.Debug($"Changing Vesting Start Date to {newVestingStartDate}");
            page.SaveAndRefresh();
            Assert.That(page.VestingStartDate, Is.EqualTo(newVestingStartDate));
        }

        [Test]
        [Priority(1)]
        public void ChangingPNQVoluntaryTerminationAction_TC30320()
        {
            // Create a PNQ grant.
            var grant = new GrantManager(Driver, SecuredPage)
            {
                SharesGranted = shares.ToString(),
                GrantPrice = price,
                VestingTemplate = TestData.VestingTemplateName.Cliff5Years,
                GrantDate = DiabloHelper.Date(equityHolder.AsOfDate.AddMonths(3)),
                VestingStartDate = DiabloHelper.Date(equityHolder.AsOfDate.AddMonths(6)),
                //GrantActionSetup = "None",
                EquityHolderCode = equityHolder.EquityHolderCode
            }.CreatePnq();

            // Activate the grant and open the details page.
            var page = grant.ActivateAndOpen();
            page.EnterGrantNumber(GetNextName());

            // Change the voluntary termination action.
            page.SelectTerminationAction(TermReason.Voluntary, TerminationAction.ContinueVest);

            // Save the grant and check the voluntary termination action.
            page.SaveAndRefresh();
            Assert.That(page.TerminationAction(TermReason.Voluntary), Is.EqualTo(TerminationAction.ContinueVest));
        }

        [Test]
        [Priority(2)]
        public void CreatingDeferredPSUAwardWithReleaseAtTermination_TC23717()
        {
            string releaseDateAfterDeferral = DiabloHelper.Tomorrow();

            var createGrantParticipantPage = NewGrantParticipant.Load();
            createGrantParticipantPage.Select(equityHolder.EquityHolderCode);
            var createGrantDetailsPage = createGrantParticipantPage.Next();
            createGrantDetailsPage
                .SelectPlan(TestData.PlanName.AwardPlan)
                .EnterGrantDate(grantDate);

            var createPsuGrantDetailsPage = createGrantDetailsPage.SelectGrantType<NewGrantPsuDetails>();
            createPsuGrantDetailsPage
                .SetMarketPriceAtGrant(price)
                .SelectVestingTemplate(TestData.VestingTemplateName.Cliff)
                .EnterReleaseDateAfterDeferral(releaseDateAfterDeferral)
                .EnterSharesGranted(shares)
                .SelectPerformanceTreatmentType(PerformanceTreatmentType.Market)
                .SelectPerformanceAwardType(PerformanceAwardType.Multiplier)
                .SetMetricName("EPS");

            createGrantDetailsPage.ReleaseAtTermination.Select();
            Driver.ScrollToTop();

            createGrantDetailsPage.Next().Create();

            GrantsList.Load();
            var filter = new Dictionary<string, string[]> {
                { GrantsList.Column.ParticipantId, new[] { equityHolder.EquityHolderCode } },
                { GrantsList.Column.SharesGranted, new[] { shares.ToString() } },
                { GrantsList.Column.GrantPrice, new[] { price } } };
            GrantsList.Grid.FilterReset(filter);
            GrantDetailsProfile grantDetailsPage = GrantsList.OpenFirst();
            Assert.That(grantDetailsPage.ReleaseAtTermination, Is.EqualTo("Yes"));
            Assert.That(grantDetailsPage.ReleaseDateAfterDeferral, Is.EqualTo(releaseDateAfterDeferral));
        }

        [Priority(2)]
        [TestCase(24289, AwardType.PSUM)]
        [TestCase(19630, AwardType.RSA)]
        public void CreatingGrantAfterPlanExpires_TC24289_TC19630(int tc, AwardType awardType)
        {
            Assume.That(false, "Bug 25161:UX - Create award with grant date after expiration date of plan Failed");

            PlanDetailsGeneral planDetailsPage = PlansList.Load().OpenPlan(TestData.PlanName.AwardPlan);
            DateTime effectiveOnDate = DiabloHelper.ParseDate(planDetailsPage.EffectiveOn);
            DateTime expirationDate = effectiveOnDate.AddYears(int.Parse(planDetailsPage.ExpiresInYears));

            string grantDate = DiabloHelper.Date(expirationDate.AddMonths(1));
            var grant = new GrantManager(Driver, SecuredPage)
            {
                EquityHolderCode = equityHolder.EquityHolderCode,
                SharesGranted = shares.ToString(),
                GrantPrice = price,
                GrantDate = grantDate,
                Plan = TestData.PlanName.AwardPlan
            };
            grant.Create(awardType);

            GrantsList grantListPage = grant.FilterGrant();
            grantListPage.SelectFirst();
            GrantsListActions.ActivateSelectedPendingAndConfirm();
            new Alert(Driver).ExpectingError().Load();
        }

        [Test]
        [Priority(1)]
        public void CreateAwardAccountingCreateDateMustNotBePriorToGrantDate_TC31874()
        {
            var grantDate = DateTime.Today;
            var beforeGrantDate = grantDate.AddMonths(-1);
            var plan = TestData.PlanName.AwardPlan;
            var vestingTemplate = TestData.VestingTemplateName.Cliff;

            NewGrantParticipant.Load();
            NewGrantParticipant.Select(equityHolder.EquityHolderCode);
            var createGrantDetailsPage = NewGrantParticipant.Next();
            createGrantDetailsPage.SelectPlan(plan);
            createGrantDetailsPage.EnterGrantDate(grantDate);
            createGrantDetailsPage.EnterAccountingCreateDate(beforeGrantDate);

            var createRsaGrantDetailsPage = createGrantDetailsPage.SelectRsaGrantType();
            createRsaGrantDetailsPage
                .SelectVestingTemplate(vestingTemplate)
                .SetMarketPriceAtGrant(price)
                .EnterSharesGranted(shares);

            var alert = createGrantDetailsPage.NextExpectingError();
            Assert.That(alert.MessageText, Is.EqualTo("Accounting create date cannot be prior to Grant Date."));

            createGrantDetailsPage.EnterAccountingCreateDate(grantDate);
            var list = createGrantDetailsPage.Next().Create();

            var filter = new Dictionary<string, string[]>()
            {
                { GrantsList.Column.ParticipantId, new [] { equityHolder.EquityHolderCode} },
                { GrantsList.Column.SharesGranted, new [] { shares.ToString() } },
                { GrantsList.Column.GrantPrice, new [] { price} },
                { GrantsList.Column.Plan, new [] { plan} },
            };

            var grantDetails = list.OpenFirst(filter);
            grantDetails.EnterAccountingCreateDate(beforeGrantDate);
            GrantDetailsActions.Save();

            grantDetails.Load();
            Assert.That(grantDetails.AccountingCreateDateAsDateTime, Is.EqualTo(beforeGrantDate));
        }

        [TestCase(AwardType.PSSM, PerformanceTreatmentType.Market)]
        [TestCase(AwardType.PSSB, PerformanceTreatmentType.Market)]
        [TestCase(AwardType.PSUM, PerformanceTreatmentType.Market)]
        [TestCase(AwardType.PSUB, PerformanceTreatmentType.Market)]
        [TestCase(AwardType.CPSUM, PerformanceTreatmentType.Market)]
        [TestCase(AwardType.CPSUB, PerformanceTreatmentType.Market)]
        [TestCase(AwardType.PNQ, PerformanceTreatmentType.Market)]
        [TestCase(AwardType.PSSM, PerformanceTreatmentType.Performance)]
        [TestCase(AwardType.PSSB, PerformanceTreatmentType.Performance)]
        [TestCase(AwardType.PSUM, PerformanceTreatmentType.Performance)]
        [TestCase(AwardType.PSUB, PerformanceTreatmentType.Performance)]
        [TestCase(AwardType.CPSUM, PerformanceTreatmentType.Performance)]
        [TestCase(AwardType.CPSUB, PerformanceTreatmentType.Performance)]
        [TestCase(AwardType.PNQ, PerformanceTreatmentType.Performance)]
        [Priority(2)]
        public void CreateAwardWithPerformanceTreatment_TC23718(AwardType awardType, PerformanceTreatmentType performanceTreatment)
        {
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.PlanName = GetNextName();
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            var cycle = PerformanceCycleFactory.PerformanceCycle(plan.Id, plan.PlanName);
            cycle.CycleScheduleName = GetNextName();
            cycle.Id = TestTemporaryEntities.CreatePerformanceCycleParameter(cycle);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var grantManager = new GrantManager(Driver, SecuredPage)
            {
                Plan = plan.PlanName,
                EquityHolderCode = equityHolder.EquityHolderCode,
                VestingTemplate = TestData.VestingTemplateName.OneMonth,
                PerformanceCycle = cycle.CycleScheduleName,
                PerformanceTreatmentType = performanceTreatment
            };
            grantManager.Create(awardType);

            var awardProfile = grantManager.Open();
            //if (awardType == AwardType.PNQ)
            //{
            //    Assume.That(awardProfile.PerformanceTypeAsEnum, Is.EqualTo(performanceTreatment),
            //        "Bug 34428:UX - Unable to change Performance Treatment Type for PNQ grants");
            //}
            Assert.That(awardProfile.PerformanceTypeAsEnum, Is.EqualTo(performanceTreatment));
        }

        [TestCase(AwardType.ISO)]
        [TestCase(AwardType.NQSO)]
        [TestCase(AwardType.CSAR)]
        [TestCase(AwardType.SSAR)]
        [TestCase(AwardType.PNQ)]
        [Priority(2)]
        public void CreateAwardWithPrefixAndSuffixFromPlan_TC22945(AwardType awardType)
        {
            var prefix = StaticRandom.GetString().Substring(0, 5);
            var suffix = StaticRandom.GetString().Substring(0, 5);

            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.PlanName = GetNextName();
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            if (awardType == AwardType.PNQ)
            {
                var cycle = PerformanceCycleFactory.PerformanceCycle(plan.Id, plan.PlanName);
                cycle.CycleScheduleName = GetNextName();
                cycle.Id = TestTemporaryEntities.CreatePerformanceCycleParameter(cycle);
            }

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var planDetailsGeneral = new PlanDetailsGeneral(Driver, plan.Id.ToString(), SecuredPage).Load();
            planDetailsGeneral.EnterPlanPrefix(prefix);
            planDetailsGeneral.EnterPlanSuffix(suffix);
            planDetailsGeneral.Actions.Save();

            var grantManager = new GrantManager(Driver, SecuredPage)
            {
                Plan = plan.PlanName,
                EquityHolderCode = equityHolder.EquityHolderCode,
                VestingTemplate = TestData.VestingTemplateName.OneMonth,
            };
            grantManager.Create(awardType);

            var awardDetails = grantManager.Open();
            Assert.That(awardDetails.Prefix, Is.EqualTo(prefix));
            Assert.That(awardDetails.Suffix, Is.EqualTo(suffix));
        }

        [Test]
        [Priority(1)]
        public void CreateGrantWithMarketPriceFromSecurity_TC29090()
        {
            var awardDate = new DateTime(2017, 2, 1);
            var marketPrice = 50;

            var security = SecurityFactory.CreateSecurity(CompanyId);
            security.AddMarketPrices(awardDate.AddDays(15), 30, marketPrice);
            security.Id = TestTemporaryEntities.CreateSecurity(security);

            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id);
            plan.PlanName = GetNextName();
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var newGrantDetailsPage = NewGrantParticipant.Load()
                .Select(equityHolder.EquityHolderCode)
                .Next()
                .EnterGrantDate(awardDate)
                .SelectPlan(plan.PlanName);
            newGrantDetailsPage.SelectNqsoGrantType().ClickLoadMarketPrice();
            newGrantDetailsPage.EnterSharesGranted(75);
            newGrantDetailsPage.SelectVestingTemplate(TestData.VestingTemplateName.OneMonth);

            var awardListPage = newGrantDetailsPage.Next().Create();
            var detailsPage = awardListPage.FilterReset().OpenByParticipantId(equityHolder.EquityHolderCode);
            Assert.That(detailsPage.GrantPriceAsDecimal, Is.EqualTo(marketPrice));
        }

        [Test]
        [Priority(1)]
        public void CreateGrantWithMarketPriceFromSecurityAndDifferentGrantPrice_TC30514()
        {
            var awardDate = new DateTime(2017, 12, 1);
            var grantPrice = 125;
            var marketPriceAtGrant = 50;

            var security = SecurityFactory.CreateSecurity(CompanyId);
            security.AddMarketPrices(awardDate.AddDays(15), 30, marketPriceAtGrant);
            security.Id = TestTemporaryEntities.CreateSecurity(security);

            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id);
            plan.PlanName = GetNextName();
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var newGrantDetailsPage = NewGrantParticipant.Load()
                .Select(equityHolder.EquityHolderCode)
                .Next()
                .EnterGrantDate(awardDate)
                .SelectPlan(plan.PlanName);

            var newNqsoDetailsPage = newGrantDetailsPage.SelectNqsoGrantType();
            newNqsoDetailsPage.ClickLoadMarketPrice();
            newNqsoDetailsPage.EnterGrantPrice(grantPrice);
            newGrantDetailsPage.EnterSharesGranted(75);
            newGrantDetailsPage.SelectVestingTemplate(TestData.VestingTemplateName.OneMonth);

            var awardListPage = newGrantDetailsPage.Next().Create();
            var detailsPage = awardListPage.FilterReset().OpenByParticipantId(equityHolder.EquityHolderCode);
            Assert.That(detailsPage.GrantPriceAsDecimal, Is.EqualTo(grantPrice));
            Assert.That(detailsPage.MarketPriceAtGrantAsDecimal, Is.EqualTo(marketPriceAtGrant));
        }

        [TestCase(16237, AwardType.NQSO)]
        [TestCase(16238, AwardType.RSA)]
        [TestCase(16239, AwardType.CPSUM)]
        [TestCase(16240, AwardType.PNQ)]
        [Priority(2)]
        public void CreateAwardWithGrantPackageCode(int tc, AwardType awardType)
        {
            var grantPackageCode = GetNextName();

            var lookup = LookupFactory.CreateLookup(LookupCategory.GrantPackageCode, grantPackageCode, grantPackageCode);
            lookup.Id = TestTemporaryEntities.CreateLookup(lookup);

            var grantManager = new GrantManager(Driver, SecuredPage)
            {
                EquityHolderCode = equityHolder.EquityHolderCode,
                GrantPackageCode = grantPackageCode,
                VestingTemplate = TestData.VestingTemplateName.OneMonth,
                PerformanceCycle = TestData.PerformanceCycleName.OneMonthCycle
            };
            grantManager.Create(awardType).Activate();

            var grantsList = grantManager.FilterGrant();
            grantsList.Grid.CustomizeColumns().MakeColumnsSelected(GrantsList.Column.GrantPackageCode).Ok();
            grantsList.Grid.ScrollToColumn(GrantsList.Column.GrantPackageCode);
            Assert.That(grantsList.Grid.GetColumn(GrantsList.Column.GrantPackageCode), Is.EqualTo(new[] { grantPackageCode }));

            OnlineGrantCommunications.Load();
            OnlineGrantCommunications.SelectGrantPackageCode(grantPackageCode);
            OnlineGrantCommunications.Grid.FilterReset();
            Assert.That(OnlineGrantCommunications.Grid.GetColumn(OnlineGrantCommunications.Column.ParticipantId), Is.EqualTo(new[] { equityHolder.EquityHolderCode }));

            var awardProfile = grantManager.Open();
            Assert.That(awardProfile.GrantPackage, Is.EqualTo(grantPackageCode));
        }

        [Test]
        public void CreateAwardForMultipleParticipants()
        {
            var lastNamePrefix = GetNextName();
            var equityHolders = new EquityHolder[3];
            for (int i = 0; i < 3; i++)
            {
                equityHolders[i] = EquityHolderFactory.CreateEquityHolder(CompanyId, lastNamePrefix + "-" + (i + 1));
                equityHolders[i].Id = TestTemporaryEntities.CreateEquityHolder(equityHolders[i]);
            }

            var newGrantParticipantsPage = NewGrantParticipant.Load();
            newGrantParticipantsPage.Select(equityHolders[0].EquityHolderCode);
            newGrantParticipantsPage.Select(equityHolders[1].EquityHolderCode);
            newGrantParticipantsPage.Select(equityHolders[2].EquityHolderCode);

            var newGrantDetailsPage = newGrantParticipantsPage.Next();
            newGrantDetailsPage.SelectRsuGrantType()
                .SetMarketPriceAtGrant(price)
                .EnterSharesGranted(shares);

            var newGrantConfirmationPage = newGrantDetailsPage.SelectPlan(TestData.PlanName.OptionPlan)
                .EnterGrantDate(grantDate)
                .SelectVestingTemplate(TestData.VestingTemplateName.FourYear25)
                .Next();
            Assume.That(newGrantConfirmationPage.Grantees.Select(x => x.Name),
                Is.EquivalentTo(equityHolders.Select(x => x.DisplayName)),
                "Bug 43196: Unable to filter for multiple participants when creating a grant");

            newGrantConfirmationPage.Create();
            GrantsList.Load();
            GrantsList.FilterByParticipantId(lastNamePrefix);
            Assert.That(GrantsList.Grid.GetColumn(GrantsList.Column.ParticipantId),
                Is.EquivalentTo(equityHolders.Select(x => x.EquityHolderCode)));
        }

        [Test]
        public void GrantPackageCodesShouldBeOrderedOnAwardCreationPage_TC42785()
        {
            var equityHolderCode = FixtureEntityBin.EquityHolder.EquityHolderCode;

            var lookup1 = LookupFactory.CreateLookup((int)LookupCategory.GrantPackageCode, GetNextName(), GetNextName());
            lookup1.Id = TestTemporaryEntities.CreateLookup(lookup1);

            var lookup2 = LookupFactory.CreateLookup((int)LookupCategory.GrantPackageCode, GetNextName(), GetNextName());
            lookup2.Id = TestTemporaryEntities.CreateLookup(lookup2);

            var newGrantParticipantsPage = NewGrantParticipant.Reload();
            newGrantParticipantsPage.Select(equityHolderCode);

            var newGrantDetailsPage = newGrantParticipantsPage.Next().SelectRsuGrantType();

            Assert.That(newGrantDetailsPage.GrantPackageCodeOptions.FirstOrDefault(), Is.EqualTo("None"));

            var grantPackages = newGrantDetailsPage.GrantPackageCodeOptions.Skip(1);
            Assert.That(grantPackages, Is.SupersetOf(new[] { lookup1.Value, lookup2.Value }));
            Assert.That(grantPackages, Is.Ordered.Ascending.Using((IComparer<string>)StringComparer.Ordinal));
        }

        [Test]
        public void LoadMarketPriceAfterChangingPlan()
        {
            var awardDate = DateTime.Today.AddYears(-2);
            var marketPrice1 = 50;
            var marketPrice2 = 32;

            var security1 = SecurityFactory.CreateSecurity(CompanyId);
            security1.AddMarketPrices(awardDate.AddDays(15), 30, marketPrice1);
            security1.Id = TestTemporaryEntities.CreateSecurity(security1);

            var security2 = SecurityFactory.CreateSecurity(CompanyId);
            security2.AddMarketPrices(awardDate.AddDays(15), 30, marketPrice2);
            security2.Id = TestTemporaryEntities.CreateSecurity(security2);

            var plan1 = PlanFactory.CreateStockIncentivePlan(CompanyId, security1.Id);
            plan1.PlanName = GetNextName();
            plan1.Id = TestTemporaryEntities.CreatePlan(plan1);

            var plan2 = PlanFactory.CreateStockIncentivePlan(CompanyId, security2.Id);
            plan2.PlanName = GetNextName();
            plan2.Id = TestTemporaryEntities.CreatePlan(plan2);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var newGrantDetailsPage = NewGrantParticipant.Reload()
                .Select(equityHolder.EquityHolderCode)
                .Next()
                .EnterGrantDate(awardDate)
                .SelectPlan(plan1.PlanName);
            var nqsoDetails = newGrantDetailsPage.SelectNqsoGrantType();
            nqsoDetails
                .EnterSharesGranted(100)
                .SelectVestingTemplate(TestData.VestingTemplateName.Cliff);

            nqsoDetails.ClickLoadMarketPrice();
            Assert.That(nqsoDetails.GrantPriceAsDecimal, Is.EqualTo(marketPrice1));

            newGrantDetailsPage.SelectPlan(plan2.PlanName);
            nqsoDetails.ClickLoadMarketPrice();
            Assert.That(nqsoDetails.GrantPriceAsDecimal, Is.EqualTo(marketPrice2));

            var confirmPage = newGrantDetailsPage.Next();
            Assert.That(confirmPage.Grantees.Single().GrantPriceAsDecimal, Is.EqualTo(marketPrice2));
        }

        [Test]
        public void LoadMarketPriceAfterChangingDate()
        {
            var awardDate1 = DateTime.Today.AddYears(-2);
            var awardDate2 = DateTime.Today.AddYears(-1);
            var marketPrice1 = 12;
            var marketPrice2 = 21;

            var security = SecurityFactory.CreateSecurity(CompanyId);
            security.AddMarketPrices(awardDate1.AddDays(15), 30, marketPrice1);
            security.AddMarketPrices(awardDate2.AddDays(15), 30, marketPrice2);
            security.Id = TestTemporaryEntities.CreateSecurity(security);

            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id);
            plan.PlanName = GetNextName();
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var newGrantDetailsPage = NewGrantParticipant.Reload()
                .Select(equityHolder.EquityHolderCode)
                .Next()
                .EnterGrantDate(awardDate1)
                .SelectPlan(plan.PlanName);
            var rsuDetails = newGrantDetailsPage.SelectRsuGrantType();
            rsuDetails
                .EnterSharesGranted(100)
                .SelectVestingTemplate(TestData.VestingTemplateName.Cliff);

            rsuDetails.ClickLoadMarketPrice();
            Assert.That(rsuDetails.MarketPriceAtGrant, Is.EqualTo(marketPrice1));

            newGrantDetailsPage.EnterGrantDate(awardDate2);
            rsuDetails.ClickLoadMarketPrice();
            Assert.That(rsuDetails.MarketPriceAtGrant, Is.EqualTo(marketPrice2));

            var confirmPage = newGrantDetailsPage.Next();
            Assert.That(confirmPage.Grantees.Single().MarketPriceAsDecimal, Is.EqualTo(marketPrice2));
        }
    }
}
