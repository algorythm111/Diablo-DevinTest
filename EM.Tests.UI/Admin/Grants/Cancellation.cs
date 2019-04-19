using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Awards.Helpers;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Plans;
using EM.BusinessLogic.Plans.Enums;
using EM.BusinessLogic.Taxes.Enums;
using EM.BusinessLogic.Transactions.Enums;
using EM.Tests.UI.Factory;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Administration.Grants;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.Model.Diablo.Administration.Participants;
using EM.Tests.UI.Model.Diablo.Administration.Participants.Tabs;
using EM.Tests.UI.Model.Diablo.Administration.Transactions.Tabs;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.Exceptions;
using EM.Tests.UI.Model.Diablo.Settings.Plans.Tabs;
using EM.Tests.UI.Model.Extensions;
using EM.Tests.UI.TestBase;
using EM.Utilities.Extensions;
using NUnit.Framework;
using OpenQA.Selenium;
using System;
using System.Data;
using System.Linq;
using static EM.Tests.UI.Model.Diablo.Administration.Grants.ProcessRsEventsPage;

namespace EM.Tests.UI.Admin.Grants
{
    [Category(TestCategory.TakesLongTime)]
    public class Cancellation : BaseDiabloTest
    {
        private EquityHolder equityHolder;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);
        }

        [TestCase(AwardType.CPSUB)]
        [TestCase(AwardType.PSSM)]
        [TestCase(AwardType.ISO)]
        [TestCase(AwardType.SSAR)]
        [TestCase(AwardType.RSU)]
        [Priority(2)]
        public void ModificationDialogFields_TC15790(AwardType awardType)
        {
            var date = DateTime.SpecifyKind(DateTime.Today.AddMonths(-3), DateTimeKind.Unspecified);
            var numSharesGranted = 390;

            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, TestData.PlanId.OptionPlan, TestData.VestingTemplateId.OneMonth, TestData.PerformanceCycleId.OneMonthCycle, date);
            award.AwardNumber = GetNextName();
            award.SetSharesGranted(numSharesGranted);
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            var awardDetailsPage = new GrantDetailsProfile(Driver, awardType, award.Id, SecuredPage).Load();
            var modificationDialog = awardDetailsPage.Actions.CancelReplaceGrant();
            Assert.That(modificationDialog.EquityHolderCode, Is.EqualTo(equityHolder.EquityHolderCode));
            Assert.That(modificationDialog.DisplayName, Is.EqualTo(equityHolder.DisplayName));
            Assert.That(modificationDialog.AwardNumber, Is.EqualTo(award.AwardNumber));
            Assert.That(modificationDialog.GrantDateAsDateTime, Is.EqualTo(date));
            Assert.That(modificationDialog.SharesOutstandingAsDecimal, Is.EqualTo(awardType.IsOptionGrant() ? numSharesGranted : 0));
            Assert.That(modificationDialog.SharesVestedAsDecimal, Is.EqualTo(numSharesGranted));
            modificationDialog.Exit();
        }

        [Priority(3)]
        [TestCase(16725, AwardType.RSU, "Four Year 25%")]
        [TestCase(16709, AwardType.RSA, "Four Year 25%")]
        [TestCase(16717, AwardType.RSP, "Four Year 25%")]
        [TestCase(16733, AwardType.CRSU, "Four Year 25%")]
        [TestCase(16757, AwardType.CPSUM, "Cliff Vesting After 5")]
        [TestCase(16741, AwardType.PSSM, "Four Year 25%")]
        [TestCase(16749, AwardType.PSUM, "Cliff Vesting After 5")]
        public void TestTerminationCancellationOfNonOptions(int tc, AwardType awardType, string vestingTemplate)
        {
            int numSharesGranted = 96;
            DateTime awardDate = DateTime.Today.AddMonths(-6);
            DateTime terminationDate = DateTime.Today.AddDays(-3);

            // Create a temporary participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            var equityHolderId = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);
            var participantDetailsPage = ParticipantsList.Load().FilterById(equityHolder.EquityHolderCode).OpenFirst(ParticipantsList.Column.ParticipantId, equityHolder.EquityHolderCode);

            // Create a temporary plan with default termination configuration (forfeit in 0 months for every grant type)
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.PlanName = GetNextName();
            var planId = FixtureTemporaryEntities.CreatePlan(plan);

            // Create an award
            int vestingTemplateId = ApiClient.GetVestingTemplates().First(t => t.ScheduleName == vestingTemplate).Id;
            var award = AwardFactory.CreateAward(awardType, equityHolderId, planId, vestingTemplateId, null, awardDate);
            award.AwardNumber = GetNextName();
            if (award is IStockOption)
                ((IStockOption)award).SharesGranted = numSharesGranted;
            else if (award is IRestrictedAward)
                ((IRestrictedAward)award).SharesGranted = numSharesGranted;
            award = FixtureTemporaryEntities.CreateAndGetAward(award, true);

            // Terminate the participant
            participantDetailsPage.Reload().Terminate(terminationDate, TermReason.Involuntary);

            // Open the Details page for the created grant
            var grantDetailsPage = new GrantDetailsProfile(Driver, awardType.GetDescription(), award.Id.ToString(), SecuredPage);
            grantDetailsPage.Load();

            // Check if the grant is cancelled
            Assert.That(grantDetailsPage.GrantStatusAsEnum, Is.EqualTo(GrantStatus.Inactive));

            // Open the Cancellations page for the created grant
            GrantDetailsCancellations cancellationsPage = GrantDetailsTabBar.OpenCancellations();
            var cancellationLines = cancellationsPage.Items;

            // Check if the cancellation reason is "Termination" for every cancellation
            Assert.That(cancellationLines, Is.Not.Empty);
            Assert.That(cancellationLines.Select(x => x.Reason), Is.All.EqualTo("Termination"));

            // Check if the cancellation dates match the termination day
            Assert.That(cancellationLines.Select(item => DiabloHelper.ParseDate(item.CancellationDate)), Is.All.EqualTo(terminationDate));

            // Check if the total number of cancelled shares equal the number of shares granted
            Assert.That(cancellationLines.Sum(item => item.SharesCancelled), Is.EqualTo(numSharesGranted));
        }

        [Priority(3)]
        [TestCase(16677, AwardType.ISO)]
        [TestCase(16685, AwardType.NQSO)]
        [TestCase(16701, AwardType.SSAR)]
        [TestCase(16693, AwardType.CSAR)]
        [TestCase(16765, AwardType.PNQ)]
        public void TestTerminationCancellationOfOptions(int tc, AwardType awardType)
        {
            int numSharesGranted = 96;
            DateTime awardDate = DateTime.Today.AddYears(-2).AddMonths(-6);
            DateTime terminationDate = DateTime.Today.AddDays(-3);

            // Create a temporary participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);
            var participantDetailsPage = new ParticipantDetailsProfile(Driver, equityHolder.Id, SecuredPage);

            // Create a temporary plan with default termination configuration (forfeit in 0 months for every grant type)
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.PlanName = GetNextName();
            var planId = TestTemporaryEntities.CreatePlan(plan);

            // Create an award
            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, planId, TestData.VestingTemplateId.FourYear25, null, awardDate);
            award.AwardNumber = GetNextName();
            award.SetSharesGranted(numSharesGranted);
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Terminate the participant
            participantDetailsPage.Reload().Terminate(terminationDate, TermReason.Involuntary);

            // Open the Details page for the created grant
            var grantDetailsPage = new GrantDetailsProfile(Driver, awardType.GetDescription(), award.Id.ToString(), SecuredPage);
            grantDetailsPage.Load();

            // Check that the grant status is "Inactive" and all shares are cancelled
            Assert.That(grantDetailsPage.GrantStatusAsEnum, Is.EqualTo(GrantStatus.Inactive));
            Assert.That(grantDetailsPage.ExercisableSharesAsDecimal, Is.EqualTo(0));
            Assert.That(grantDetailsPage.CancelledSharesAsDecimal, Is.EqualTo(numSharesGranted));

            // Try to exercise shares from the details page and check that an error message appears
            var alert = grantDetailsPage.Actions.NewOptionExerciseExpectingError();
            Assert.That(alert.MessageText, Does.Contain("expiration date"));

            // Open the Stock Option Exercise page and check that Shares Exercisable is 0
            GrantsList.Load();
            var optionExercisePage = GrantsListActions.NewOptionExercise();
            optionExercisePage.SetParticipant(equityHolder.EquityHolderCode);
            Assert.That(optionExercisePage.Items, Is.Not.Empty, "Bug 27492: UX - IS1088 Updated 10/25/2017: Grant status display is inconsistent across grant types when a person is terminated and grants are cancelled");
            optionExercisePage.SelectGrant(award.AwardNumber);
            Assert.That(optionExercisePage.GetGrant(award.AwardNumber).SharesExercisableAsDecimal, Is.EqualTo(0));

            // Try to exercise a share and check that an error message appears
            optionExercisePage.EnterExerciseDate(DateTime.Today);
            optionExercisePage.EnterSharesToExercise(1);
            optionExercisePage.SelectExerciseMode(ExerciseStatus.Settled);
            if (optionExercisePage.GrantPricePaymentMethodDisplayed)
                optionExercisePage.SelectGrantPricePaymentMethod(AwardPaymentMethod.CashCheck);
            optionExercisePage.SelectTaxesDuePaymentMethod(TaxPaymentMethod.CashCheck);
            alert = optionExercisePage.SaveExerciseExpectingError();
        }

        [Priority(3)]
        [TestCase(16678, AwardType.ISO, TestData.VestingTemplateName.FourYear25)]
        [TestCase(16686, AwardType.NQSO, TestData.VestingTemplateName.FourYear25)]
        [TestCase(16702, AwardType.SSAR, TestData.VestingTemplateName.FourYear25)]
        [TestCase(16694, AwardType.CSAR, TestData.VestingTemplateName.FourYear25)]
        [TestCase(16766, AwardType.PNQ, TestData.VestingTemplateName.FourYear25)]
        public void TestOptionExpiration(int TC, AwardType awardType, string vestingTemplate)
        {
            int numSharesGranted = 96;
            int expirationYears = 6;
            DateTime awardDate = DateTime.Today.AddYears(-12);

            // Create a temporary participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            var equityHolderId = TestTemporaryEntities.CreateEquityHolder(equityHolder);
            var participantDetailsPage = ParticipantsList.Load().FilterById(equityHolder.EquityHolderCode).OpenFirst(ParticipantsList.Column.ParticipantId, equityHolder.EquityHolderCode);

            // Create a temporary plan with all option types set to expire in 6 years
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.PlanName = GetNextName();
            foreach (PlanProvision provision in plan.PlanProvisions)
            {
                provision.ExpirationYears = expirationYears;
                provision.ExpirationMonths = 0;
                provision.ExpirationDays = 0;
            }
            var planId = TestTemporaryEntities.CreatePlan(plan);

            // Create an award
            int vestingTemplateId = ApiClient.GetVestingTemplates().First(t => t.ScheduleName == vestingTemplate).Id;
            var award = AwardFactory.CreateAward(awardType, equityHolderId, planId, vestingTemplateId, null, awardDate);
            award.AwardNumber = GetNextName();
            if (award is IStockOption)
                ((IStockOption)award).SharesGranted = numSharesGranted;
            else if (award is IRestrictedAward)
                ((IRestrictedAward)award).SharesGranted = numSharesGranted;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Open the Details page for the created grant
            var grantDetailsPage = new GrantDetailsProfile(Driver, awardType.GetDescription(), award.Id.ToString(), SecuredPage);
            grantDetailsPage.Load();

            // Check if the grant status is still "Active"
            Assert.That(grantDetailsPage.GrantStatus, Is.EqualTo("Active"));

            // Try to exercise a share and check that an error message appears
            GrantsList.Load();
            var optionExercisePage = GrantsListActions.NewOptionExercise();
            optionExercisePage.SetParticipant(equityHolder.EquityHolderCode);
            optionExercisePage.SelectGrant(award.AwardNumber);
            optionExercisePage.EnterExerciseDate(DateTime.Today);
            optionExercisePage.EnterSharesToExercise(1);
            optionExercisePage.SelectExerciseMode(ExerciseStatus.Settled);
            if (optionExercisePage.GrantPricePaymentMethodDisplayed)
                optionExercisePage.SelectGrantPricePaymentMethod(AwardPaymentMethod.CashCheck);
            optionExercisePage.SelectTaxesDuePaymentMethod(TaxPaymentMethod.CashCheck);
            optionExercisePage.SaveExerciseExpectingError();
        }

        [Priority(3)]
        [TestCase(16726, AwardType.RSU, "Four Year 25%")]
        [TestCase(16710, AwardType.RSA, "Four Year 25%")]
        [TestCase(16718, AwardType.RSP, "Four Year 25%")]
        [TestCase(16734, AwardType.CRSU, "Four Year 25%")]
        [TestCase(16758, AwardType.CPSUM, "Cliff Vesting After 5")]
        [TestCase(16742, AwardType.PSSM, "Four Year 25%")]
        [TestCase(16750, AwardType.PSUM, "Cliff Vesting After 5")]
        public void NonOptionsNeverExpire(int tc, AwardType awardType, string vestingTemplateName)
        {
            int numSharesGranted = 96;
            int expirationYears = 6;
            DateTime awardDate = DateTime.Today.AddYears(-50);
            bool isPerformance = awardType == AwardType.PSSM || awardType == AwardType.CPSUM || awardType == AwardType.PSUM;

            // Create a temporary participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.EquityHolderCompanyInfo.HireDate = new DateTime(1950, 1, 1);
            var equityHolderId = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);
            var participantDetailsPage = ParticipantsList.Load().FilterById(equityHolder.EquityHolderCode).OpenFirst(ParticipantsList.Column.ParticipantId, equityHolder.EquityHolderCode);

            // Create a temporary plan
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.PlanName = GetNextName();
            foreach (PlanProvision provision in plan.PlanProvisions)
            {
                provision.ExpirationYears = expirationYears;
                provision.ExpirationMonths = 0;
                provision.ExpirationDays = 0;
            }
            plan.EffectiveDate = new DateTime(1950, 1, 1);
            plan.ReserveShares.Add(new ReserveShares { Shares = 1000000, AsOfDate = new DateTime(1950, 1, 1), Comment = "" });
            var planId = FixtureTemporaryEntities.CreatePlan(plan);

            // Create an award
            var vestingTemplate = ApiClient.GetVestingTemplates().First(t => t.ScheduleName == vestingTemplateName);
            var award = AwardFactory.CreateAward(awardType, equityHolderId, planId, vestingTemplate.Id, null, awardDate);
            award.AwardNumber = GetNextName();
            ((IRestrictedAward)award).SharesGranted = numSharesGranted;
            award = FixtureTemporaryEntities.CreateAndGetAward(award, true);

            var marketPriceEndDates = award.VestingSchedules.SelectMany(s => s.VestingSegments).Select(s => s.VestDate.AddDays(4));
            ApiClient.CreateMarketPrices(plan.Security.Id, marketPriceEndDates.ToArray());

            // Open the Details page for the created grant
            var grantDetailsPage = new GrantDetailsProfile(Driver, awardType.GetDescription(), award.Id.ToString(), SecuredPage);
            grantDetailsPage.Load();

            // Check if the grant status is still "Active"
            //Assert.AreEqual("Active", grantDetailsPage.GrantStatus);
            Assert.That(grantDetailsPage.VestedBalanceAsDecimal, Is.EqualTo(numSharesGranted));
            Assert.That(grantDetailsPage.CancelledSharesAsDecimal, Is.EqualTo(0));

            // Release shares
            GrantsList.Load();
            GrantsList.Grid.FilterReset();
            GrantsList.FilterByParticipantId(equityHolder.EquityHolderCode);
            GrantsList.SelectFirst();
            if (isPerformance)
            {
                PerformanceEventType eventType = awardType == AwardType.CPSUM ? PerformanceEventType.CpsuPayoutWithRelease : PerformanceEventType.VestWithRelease;
                ProcessPerformanceEvents processPerformanceEventsPage = GrantsListActions.ProcessPerformanceEventsAction();
                processPerformanceEventsPage.SelectEventType(eventType);
                processPerformanceEventsPage.SelectPerformanceModel("Multiplier");
                processPerformanceEventsPage.EnterFromVestBeginDate("1/1/1950");
                processPerformanceEventsPage.CompleteCycle(eventType, award.AwardNumber, 100, true);
            }
            else
            {
                RsEventTypes eventType = awardType == AwardType.CRSU ? RsEventTypes.CrsuPayoutWithRelease : RsEventTypes.VestWithRelease;
                ProcessRsEventsPage processRsEventsPage = GrantsListActions.ProcessRsEventsAction();
                processRsEventsPage.SelectEventType(eventType);
                processRsEventsPage.EnterGrantNumber(award.AwardNumber);
                processRsEventsPage.EnterVestStartDate("1/1/1950");
                processRsEventsPage.ViewRecords();
                processRsEventsPage.Grid.FilterReset();
                processRsEventsPage.Grid.SelectWhere(award.AwardNumber, ProcessRsEventsColumn.GrantNumber, "GRANT NUMBER");
                new ProcessEventsActions(Driver).ProcessSelectedAndConfirm();
            }
        }

        [Priority(3)]
        [Test]
        public void OptionExpirationBeforeExerciseExpiration_TC15809()
        {
            int numSharesGranted = 96;
            var awardType = AwardType.NQSO;
            DateTime awardDate = DateTime.Today.AddMonths(-14);
            DateTime terminationDate = DateTime.Today.AddMonths(-5);

            // Create a temporary participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            var equityHolderId = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);
            var participantDetailsPage = ParticipantsList.Load().FilterById(equityHolder.EquityHolderCode).OpenFirst(ParticipantsList.Column.ParticipantId, equityHolder.EquityHolderCode);

            // Create a temporary plan
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.PlanName = GetNextName();
            var planId = FixtureTemporaryEntities.CreatePlan(plan);

            // Open the plan details page
            PlansList.Load();
            var planDetailsPage = PlansList.OpenPlan(plan.PlanName);

            // Set option expiration term to 1 year
            planDetailsPage.EnterExpiresIn(awardType, 1, 0, 0);

            // Set termination action to "continue to vest for 24 months"
            var planTerminationPage = PlanDetailsTabBar.OpenTermination();
            planTerminationPage.Nqso().Set(TermReason.ForCause, TerminationAction.ContinueVest, TerminationExercisePeriod.Months, 24);
            PlanDetailsActions.SaveAndExit();

            // Create an award
            var award = AwardFactory.CreateISO(equityHolderId, planId, TestData.VestingTemplateId.Cliff, awardDate);
            award.SharesGranted = numSharesGranted;
            award = FixtureTemporaryEntities.CreateAndGetAward(award, true);

            // Terminate the participant
            participantDetailsPage = new ParticipantDetailsProfile(Driver, equityHolderId, SecuredPage);
            participantDetailsPage.Reload().Terminate(terminationDate, TermReason.ForCause);

            // Open the Details page for the created grant
            var grantDetailsPage = new GrantDetailsProfile(Driver, awardType.GetDescription(), award.Id.ToString(), SecuredPage);
            grantDetailsPage.Load();

            // Try to exercise shares from the details page and check that an error message appears
            var alert = GrantsListActions.ClickNewOptionExerciseExpectingError();
            Assert.That(alert.MessageText, Does.Contain("expiration date"));

            // Open the Stock Option Exercise page and check that Shares Exercisable is 0
            GrantsList.Load();
            var optionExercisePage = GrantsListActions.NewOptionExercise();
            optionExercisePage.SetParticipant(equityHolder.EquityHolderCode);
            Assert.That(optionExercisePage.Items, Is.Not.Empty, "Bug 27492: UX - IS1088 Updated 10/25/2017: Grant status display is inconsistent across grant types when a person is terminated and grants are cancelled");
            optionExercisePage.SelectGrant(award.AwardNumber);
            Assert.That(optionExercisePage.GetGrant(award.AwardNumber).SharesExercisableAsDecimal, Is.EqualTo(0));

            // Try to exercise a share and check that an error message appears
            optionExercisePage.EnterExerciseDate(DateTime.Today);
            optionExercisePage.EnterSharesToExercise(1);
            optionExercisePage.SelectExerciseMode(ExerciseStatus.Settled);
            if (optionExercisePage.GrantPricePaymentMethodDisplayed)
                optionExercisePage.SelectGrantPricePaymentMethod(AwardPaymentMethod.CashCheck);
            optionExercisePage.SelectTaxesDuePaymentMethod(TaxPaymentMethod.CashCheck);
            alert = optionExercisePage.SaveExerciseExpectingError();
        }

        [Priority(3)]
        [TestCase(16683, AwardType.ISO)]
        [TestCase(16691, AwardType.NQSO)]
        [TestCase(16707, AwardType.SSAR)]
        [TestCase(16699, AwardType.CSAR)]
        [TestCase(16771, AwardType.PNQ)]
        [TestCase(16732, AwardType.RSU)]
        [TestCase(16716, AwardType.RSA)]
        [TestCase(16724, AwardType.RSP)]
        [TestCase(16740, AwardType.CRSU)]
        [TestCase(16764, AwardType.CPSUM)]
        [TestCase(16748, AwardType.PSSM)]
        [TestCase(16756, AwardType.PSUM)]
        public void TestTerminationCancellationAfterAllSharesAreExercisedOrReleased(int tc, AwardType awardType)
        {
            int numSharesGranted = 96;
            DateTime awardDate = DateTime.Today.AddYears(-6);
            DateTime terminationDate = DateTime.Today.AddDays(3);
            bool isOption = awardType == AwardType.ISO || awardType == AwardType.NQSO || awardType == AwardType.SSAR || awardType == AwardType.CSAR || awardType == AwardType.PNQ;
            bool isPerformance = awardType == AwardType.PSSM || awardType == AwardType.CPSUM || awardType == AwardType.PSUM;
            int vestingTemplateId = awardType == AwardType.PNQ ? TestData.VestingTemplateId.OneMonth : TestData.VestingTemplateId.FourYear25;
            //string expectedStatusAfterTermination = isOption ? "Active" : "Cancelled";

            // Create a temporary participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            var equityHolderId = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);
            var participantDetailsPage = ParticipantsList.Load().FilterById(equityHolder.EquityHolderCode).OpenFirst(ParticipantsList.Column.ParticipantId, equityHolder.EquityHolderCode);

            // Create a temporary plan with default termination configuration (forfeit in 0 months for every grant type)
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.PlanName = GetNextName();
            var planId = FixtureTemporaryEntities.CreatePlan(plan);

            // Create an award
            var award = AwardFactory.CreateAward(awardType, equityHolderId, planId, vestingTemplateId, null, awardDate);
            award.AwardNumber = GetNextName();
            if (award is IStockOption)
                ((IStockOption)award).SharesGranted = numSharesGranted;
            else if (award is IRestrictedAward)
                ((IRestrictedAward)award).SharesGranted = numSharesGranted;
            award = FixtureTemporaryEntities.CreateAndGetAward(award, true);

            // Exercise or release shares
            GrantsList.Load();
            GrantsList.Grid.FilterReset();
            GrantsList.FilterByParticipantId(equityHolder.EquityHolderCode);
            GrantsList.SelectFirst();
            if (awardType == AwardType.PNQ)
            {
                ProcessPerformanceEvents.CompleteCycle(PerformanceEventType.PerformanceBanking, award.AwardNumber, 100);
                ProcessPerformanceEvents.CompleteCycle(PerformanceEventType.PerformanceNqVesting, award.AwardNumber, 100);
            }
            else if (isOption)
            {
                var optionExercisePage = GrantsListActions.NewOptionExercise();
                optionExercisePage.SetParticipant(equityHolder.EquityHolderCode);
                optionExercisePage.EnterExerciseDate(DateTime.Today);
                optionExercisePage.EnterSharesToExercise(numSharesGranted);
                optionExercisePage.SelectExerciseMode(ExerciseStatus.Settled);
                if (optionExercisePage.GrantPricePaymentMethodDisplayed)
                    optionExercisePage.SelectGrantPricePaymentMethod(AwardPaymentMethod.CashCheck);
                optionExercisePage.SelectTaxesDuePaymentMethod(TaxPaymentMethod.CashCheck);
                optionExercisePage.SaveExercise();
            }
            else if (isPerformance)
            {
                PerformanceEventType eventType = awardType == AwardType.CPSUM ? PerformanceEventType.CpsuPayoutWithRelease : PerformanceEventType.VestWithRelease;
                ProcessPerformanceEvents processPerformanceEventsPage = GrantsListActions.ProcessPerformanceEventsAction();
                processPerformanceEventsPage.SelectEventType(eventType);
                processPerformanceEventsPage.SelectPerformanceModel("Multiplier");
                processPerformanceEventsPage.EnterFromVestBeginDate(DateTime.Today.AddYears(-10));
                processPerformanceEventsPage.CompleteCycle(eventType, award.AwardNumber, 100, true);
            }
            else
            {
                RsEventTypes eventType = awardType == AwardType.CRSU ? RsEventTypes.CrsuPayoutWithRelease : RsEventTypes.VestWithRelease;
                ProcessRsEventsPage processRsEventsPage = GrantsListActions.ProcessRsEventsAction();
                processRsEventsPage.SelectEventType(eventType);
                processRsEventsPage.EnterGrantNumber(award.AwardNumber);
                processRsEventsPage.EnterVestStartDate(DateTime.Today.AddYears(-10));
                processRsEventsPage.ViewRecords();
                processRsEventsPage.Grid.FilterReset();
                processRsEventsPage.Grid.SelectWhere(award.AwardNumber, ProcessRsEventsColumn.GrantNumber, "GRANT NUMBER");
                new ProcessEventsActions(Driver).ProcessSelectedAndConfirm();
            }

            // Terminate the participant
            participantDetailsPage = new ParticipantDetailsProfile(Driver, equityHolderId, SecuredPage);
            participantDetailsPage.Reload().Terminate(terminationDate, TermReason.Involuntary);

            // Open the Details page for the created grant
            var grantDetailsPage = new GrantDetailsProfile(Driver, awardType.GetDescription(), award.Id.ToString(), SecuredPage);
            grantDetailsPage.Load();

            // Check if the grant is cancelled
            //Assert.AreEqual(expectedStatusAfterTermination, grantDetailsPage.GrantStatus);

            // Open the Cancellations page for the created grant
            GrantDetailsCancellations cancellationsPage = GrantDetailsTabBar.OpenCancellations();

            // Check if the list of cancellation is empty
            Assert.That(cancellationsPage.Items, Is.Empty);
        }

        [Priority(1)]
        [TestCase(AwardType.NQSO)]
        [TestCase(AwardType.CSAR)]
        [TestCase(AwardType.RSA)]
        [TestCase(AwardType.CRSU)]
        [TestCase(AwardType.CPSUM)]
        [TestCase(AwardType.PSSM)]
        public void TerminationCancellationWithSomeSharesVested_TC16188(AwardType awardType)
        {
            int numSharesGranted = 120;
            int numSharesVestedBeforeTermination = numSharesGranted / 4;
            DateTime awardDate = DateTime.Today.AddMonths(-15);
            DateTime terminationDate = DateTime.Today.AddDays(-3);
            bool isOption = awardType == AwardType.ISO || awardType == AwardType.NQSO || awardType == AwardType.SSAR || awardType == AwardType.CSAR || awardType == AwardType.PNQ;
            bool isPerformance = awardType == AwardType.PSSM || awardType == AwardType.CPSUM || awardType == AwardType.PSUM;

            // Create a temporary participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create a temporary plan
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.PlanName = GetNextName();
            foreach (var terminationConfigurations in plan.TerminationConfigurations)
                foreach (var terminationConfiguration in terminationConfigurations.TerminationConfigurations)
                {
                    terminationConfiguration.TerminationAction = TerminationAction.Forfeit;
                    terminationConfiguration.TerminationExercisePeriod = TerminationExercisePeriod.Months;
                    terminationConfiguration.TerminationExercisePeriodUnits = 1;
                }
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            // Create an award
            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, TestData.VestingTemplateId.FourYear25, null, awardDate);
            award.AwardNumber = GetNextName();
            award.SetSharesGranted(numSharesGranted);
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Terminate the participant
            var participantDetailsPage = new ParticipantDetailsProfile(Driver, equityHolder.Id, SecuredPage);
            participantDetailsPage.Reload().Terminate(terminationDate, TermReason.Involuntary);

            // Open the Details page for the created grant
            var grantDetailsPage = new GrantDetailsProfile(Driver, awardType.GetDescription(), award.Id.ToString(), SecuredPage);
            grantDetailsPage.Load();
            Assert.That(grantDetailsPage.VestedBalanceAsDecimal, Is.EqualTo(numSharesVestedBeforeTermination));
            Assert.That(grantDetailsPage.CancelledSharesAsDecimal, Is.EqualTo(numSharesGranted - numSharesVestedBeforeTermination));
            if (isOption)
                Assert.That(grantDetailsPage.ExercisableSharesAsDecimal, Is.EqualTo(numSharesVestedBeforeTermination));

            // Open the Cancellations page and check the list of cancellations
            GrantDetailsCancellations cancellationsPage = GrantDetailsTabBar.OpenCancellations();
            Assert.That(cancellationsPage.Items.Select(x => x.ReasonAsEnum), Is.All.EqualTo(CancellationReason.Termination));
            Assert.That(cancellationsPage.Items.Select(x => x.CancellationDateAsDateTime), Is.All.EqualTo(terminationDate));

            // Exercise or release shares
            if (awardType.IsPerformance())
            {
                try
                {
                    if (awardType.IsCashSettled())
                        ProcessPerformanceEvents.Load().CpsuPayoutWithReleaseMultiplier(award.AwardNumber, 100);
                    else
                        ProcessPerformanceEvents.Load().VestWithReleaseMultiplier(award.AwardNumber, 100);
                }
                catch (AwardNotFoundException)
                {
                    Assert.Inconclusive("Bug 27215: UX - Vested shares cannot be processed when a performance grant is cancelled");
                }
            }
            else if (!awardType.IsOptionGrant())
            {
                if (awardType.IsCashSettled())
                    ProcessRsEventsPage.Load().Process(award.AwardNumber, RsEventTypes.CrsuPayoutWithRelease);
                else
                    ProcessRsEventsPage.Load().Process(award.AwardNumber, RsEventTypes.VestWithRelease);
            }
            if (awardType.IsOptionGrant())
            {
                NewOptionExercisePage.Load().Process(equityHolder.EquityHolderCode, award.AwardNumber, exerciseMode: ExerciseStatus.Settled);
            }

            // Check the number of shares issued
            SecurityTransactionsList.Load();
            SecurityTransactionsList.FilterByParticipant(equityHolder.EquityHolderCode);
            if (awardType.IsCashSettled())
            {
                Assert.That(SecurityTransactionsList.Grid.Count, Is.EqualTo(0));
            }
            else
            {
                var sharesIssued = SecurityTransactionsList.Grid.GetData().AsEnumerable()
                    .Where(r => r.EnumField<IssueStatus>(SecurityTransactionsList.Column.Status) == IssueStatus.Active &&
                        r.EnumField<IssueType>(SecurityTransactionsList.Column.IssueType) != IssueType.Purchase)
                    .Sum(r => r.DecimalField(SecurityTransactionsList.Column.SharesIssued));
                Assert.That(sharesIssued, Is.EqualTo(numSharesVestedBeforeTermination));
            }
        }

        [Priority(3)]
        [TestCase(16665, AwardType.ISO, "Four Year 25%")]
        [TestCase(16666, AwardType.NQSO, "Four Year 25%")]
        [TestCase(16668, AwardType.SSAR, "Four Year 25%")]
        [TestCase(16667, AwardType.CSAR, "Four Year 25%")]
        [TestCase(16676, AwardType.PNQ, "Four Year 25%")]
        [TestCase(16671, AwardType.RSU, "Four Year 25%")]
        [TestCase(16669, AwardType.RSA, "Four Year 25%")]
        [TestCase(16670, AwardType.RSP, "Four Year 25%")]
        [TestCase(16672, AwardType.CRSU, "Four Year 25%")]
        [TestCase(16675, AwardType.CPSUM, "Cliff Vesting After 5")]
        [TestCase(16673, AwardType.PSSM, "Four Year 25%")]
        [TestCase(16674, AwardType.PSUM, "Cliff Vesting After 5")]
        public void TerminatingParticipantWithPendingAward(int tc, AwardType awardType, string vestingTemplate)
        {
            int numSharesGranted = 96;
            DateTime awardDate = DateTime.Today.AddMonths(-6);
            DateTime terminationDate = DateTime.Today.AddDays(-3);
            bool isOption = awardType == AwardType.ISO || awardType == AwardType.NQSO || awardType == AwardType.SSAR || awardType == AwardType.CSAR || awardType == AwardType.PNQ;
            var expectedStatusAfterTermination = isOption ? GrantStatus.Pending : GrantStatus.Inactive;

            // Create a temporary participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            var equityHolderId = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);
            var participantDetailsPage = ParticipantsList.Load().FilterById(equityHolder.EquityHolderCode).OpenFirst(ParticipantsList.Column.ParticipantId, equityHolder.EquityHolderCode);

            // Create a grant (without activating it)
            int vestingTemplateId = ApiClient.GetVestingTemplates().First(t => t.ScheduleName == vestingTemplate).Id;
            var award = AwardFactory.CreateAward(awardType, equityHolderId, TestData.PlanId.OptionPlan, vestingTemplateId, null, awardDate);
            award.AwardNumber = GetNextName();
            if (award is IStockOption)
                ((IStockOption)award).SharesGranted = numSharesGranted;
            else if (award is IRestrictedAward)
                ((IRestrictedAward)award).SharesGranted = numSharesGranted;
            award = FixtureTemporaryEntities.CreateAndGetAward(award, false);

            // Terminate the participant
            participantDetailsPage = new ParticipantDetailsProfile(Driver, equityHolderId, SecuredPage);
            participantDetailsPage.Reload().Terminate(terminationDate, TermReason.Involuntary);

            // Open the Details page for the created grant
            var grantDetailsPage = new GrantDetailsProfile(Driver, awardType.GetDescription(), award.Id.ToString(), SecuredPage);
            grantDetailsPage.Load();

            // Check the grant status
            Assert.That(grantDetailsPage.GrantStatusAsEnum, Is.EqualTo(expectedStatusAfterTermination));

            // Open the Cancellations page
            GrantDetailsCancellations cancellationsPage = GrantDetailsTabBar.OpenCancellations();
            var cancellationLines = cancellationsPage.Items;

            if (isOption)
            {
                // Check that the cancellation list is empty
                Assert.That(cancellationLines, Is.Empty);
            }
            else
            {
                // Check if the cancellation reason is "Termination" for every cancellation
                Assert.That(cancellationLines, Is.Not.Empty);
                Assert.That(cancellationLines.Select(item => item.Reason), Is.All.EqualTo("Termination"));

                // Check if the cancellation dates match the termination day
                Assert.That(cancellationLines.Select(item => DiabloHelper.ParseDate(item.CancellationDate)), Is.All.EqualTo(terminationDate));

                // Check if the total number of cancelled shares equal the number of shares granted
                Assert.That(cancellationLines.Sum(item => item.SharesCancelled), Is.EqualTo(numSharesGranted));
            }
        }

        [TestCase(TermReason.ForCause, 15)]
        [TestCase(TermReason.Voluntary, 16)]
        [TestCase(TermReason.Involuntary, 17)]
        [TestCase(TermReason.DueToDeath, 18)]
        [TestCase(TermReason.DueToDisability, 19)]
        [TestCase(TermReason.DueToRetirement, 20)]
        [Priority(2)]
        public void ExerciseExpirationAfterTermination_TC23712(TermReason terminationReason, int forfeitInMonths)
        {
            var awardType = AwardType.NQSO;
            DateTime awardDate = DateTime.Today.AddMonths(-6);
            DateTime terminationDate = DateTime.Today.AddDays(-3);
            DateTime expectedExerciseExpirationDate = terminationDate.AddMonths(forfeitInMonths);

            // Create a temporary participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create an award
            var award = (IStockOption)AwardFactory.CreateAward(awardType, equityHolder.Id, TestData.PlanId.OptionPlan, TestData.VestingTemplateId.FourYear25, null, awardDate);
            award.AwardNumber = GetNextName();
            award = FixtureTemporaryEntities.CreateAndGetAward(award, true);

            // Set termination action
            var grantDetailsPage = new GrantDetailsProfile(Driver, awardType.GetDescription(), award.Id.ToString(), SecuredPage);
            grantDetailsPage.Reload();
            Assert.That(grantDetailsPage.OptionExpirationDate, Is.Not.Empty);
            grantDetailsPage.SelectTerminationAction(terminationReason, TerminationAction.Forfeit, TerminationExercisePeriod.Months, forfeitInMonths);
            GrantDetailsActions.Save();

            // Terminate the participant
            new ParticipantDetailsProfile(Driver, equityHolder.Id, SecuredPage).Load().Terminate(terminationDate, terminationReason);

            // Open the Details page for the grant
            grantDetailsPage = new GrantDetailsProfile(Driver, awardType.GetDescription(), award.Id.ToString(), SecuredPage).Load();

            // Check Exercise Expiration Date
            Assert.That(grantDetailsPage.ExerciseExpirationDateAsDateTime, Is.EqualTo(expectedExerciseExpirationDate));
        }

        [TestCase(AwardType.ISO)]
        [TestCase(AwardType.NQSO)]
        [TestCase(AwardType.CSAR)]
        [TestCase(AwardType.SSAR)]
        [Priority(2)]
        public void ExerciseExpirationAfterTerminationAndChangingOverrides_TC22940(AwardType awardType)
        {
            const int planForfeitInMonths = 12;
            const int overrideForfeitInMonths = 3;
            const TermReason terminationReason = TermReason.Involuntary;
            const TerminationType terminationType = TerminationType.Involuntary;
            DateTime awardDate = DateTime.Today.AddMonths(-6);
            DateTime terminationDate = DateTime.Today.AddDays(-3);

            // Discussed this on QA Meeting, Jun 7, 2018. 
            // Exercise Expiration Date shouldn't automatically change after changing termination action
            DateTime expectedExerciseExpirationDate = terminationDate.AddMonths(planForfeitInMonths);

            // Create a temporary plan
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.PlanName = GetNextName();
            var terminationConfiguration = plan.TerminationConfigurations.Single(c => c.AwardType == awardType).TerminationConfigurations.Single(c => c.TerminationType == terminationType);
            terminationConfiguration.TerminationAction = TerminationAction.Forfeit;
            terminationConfiguration.TerminationExercisePeriod = TerminationExercisePeriod.Months;
            terminationConfiguration.TerminationExercisePeriodUnits = planForfeitInMonths;
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            // Create a temporary participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create an award
            var award = (IStockOption)AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, TestData.VestingTemplateId.FourYear25, null, awardDate);
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Terminate the participant
            new ParticipantDetailsProfile(Driver, equityHolder.Id, SecuredPage).Load().Terminate(terminationDate, terminationReason);

            // Open the Details page for the grant
            var grantDetailsPage = new GrantDetailsProfile(Driver, awardType.GetDescription(), award.Id.ToString(), SecuredPage);
            grantDetailsPage.Reload();

            // Set termination action for "Involuntary" to Forfeit in 3 months
            grantDetailsPage.SelectTerminationAction(terminationReason, TerminationAction.Forfeit, TerminationExercisePeriod.Months, overrideForfeitInMonths);
            GrantDetailsActions.Save();

            // Check Exercise Expiration Date
            Assert.That(grantDetailsPage.ExerciseExpirationDateAsDateTime, Is.EqualTo(expectedExerciseExpirationDate));

            // Check Termination Date
            var grantCancellationsPage = GrantDetailsTabBar.OpenCancellations();
            Assert.That(grantCancellationsPage.TerminationDateAsDateTime, Is.EqualTo(terminationDate));
        }

        [Test]
        [Priority(1)]
        public void TerminationDoesntChangeOptionExpirationDate_TC30511_TC30844()
        {
            const int forfeitInMonths = 12;
            const TermReason terminationReason = TermReason.Involuntary;
            var awardType = AwardType.NQSO;
            DateTime awardDate = DateTime.Today.AddMonths(-6);
            DateTime terminationDate = DateTime.Today.AddDays(-3);
            DateTime expectedExerciseExpirationDate = terminationDate.AddMonths(forfeitInMonths);

            // Create a temporary participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create an award
            var award = (IStockOption)AwardFactory.CreateAward(awardType, equityHolder.Id, TestData.PlanId.OptionPlan, TestData.VestingTemplateId.FourYear25, null, awardDate);
            award.AwardNumber = GetNextName();
            award = FixtureTemporaryEntities.CreateAndGetAward(award, true);

            // Set termination action for "Involuntary" to Forfeit in 12 months
            var grantDetailsPage = new GrantDetailsProfile(Driver, awardType.GetDescription(), award.Id.ToString(), SecuredPage);
            grantDetailsPage.Reload();
            Assert.That(grantDetailsPage.OptionExpirationDate, Is.Not.Empty);
            grantDetailsPage.SelectTerminationAction(terminationReason, TerminationAction.Forfeit, TerminationExercisePeriod.Months, forfeitInMonths);
            GrantDetailsActions.Save();

            // Terminate the participant
            new ParticipantDetailsProfile(Driver, equityHolder.Id, SecuredPage).Load().Terminate(terminationDate, terminationReason);

            // Open the Details page for the grant
            grantDetailsPage = new GrantDetailsProfile(Driver, awardType.GetDescription(), award.Id.ToString(), SecuredPage).Load();

            // Check Option Expiration Date and Exercise Expiration Date
            Assert.That(grantDetailsPage.OptionExpirationDateAsDateTime, Is.EqualTo(award.OptionExpirationDate));
            Assert.That(grantDetailsPage.ExerciseExpirationDateAsDateTime, Is.EqualTo(expectedExerciseExpirationDate));
        }

        [Priority(1)]
        [TestCase(AwardType.PNQ)]
        [TestCase(AwardType.PSSB)]
        [TestCase(AwardType.PSSM)]
        [TestCase(AwardType.PSUB)]
        [TestCase(AwardType.PSUM)]
        [TestCase(AwardType.CPSUB)]
        [TestCase(AwardType.CPSUM)]
        public void TestCancellationDueToPerformance_TC30782(AwardType awardType)
        {
            int numSharesGranted = 96;
            DateTime awardDate = DateTime.Today.AddMonths(-2);
            int performanceFactor = 25;
            decimal expectedSharesCancelled = (numSharesGranted * (100 - performanceFactor)) / 100;

            // Create a temporary participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create an award
            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, TestData.PlanId.OptionPlan, TestData.VestingTemplateId.OneMonth, TestData.PerformanceCycleId.OneMonthCycle, awardDate);
            //((IPerformanceAward)award).MinimumPerformanceFactor = 0;
            award.AwardNumber = GetNextName();
            if (award is IStockOption)
                ((IStockOption)award).SharesGranted = numSharesGranted;
            else if (award is IRestrictedAward)
                ((IRestrictedAward)award).SharesGranted = numSharesGranted;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Bank at 25%
            ProcessPerformanceEvents.Load();
            if (awardType == AwardType.CPSUM)
                ProcessPerformanceEvents.CpsuPayoutWithReleaseMultiplier(award.AwardNumber, performanceFactor);
            else if (awardType.IsBankingModel())
                ProcessPerformanceEvents.PerformanceBanking(award.AwardNumber, performanceFactor);
            else
                ProcessPerformanceEvents.VestWithReleaseMultiplier(award.AwardNumber, performanceFactor);

            // Open the Cancellations page for the award
            new GrantDetailsProfile(Driver, awardType.GetDescription(), award.Id.ToString(), SecuredPage).Load();
            var cancellationDialog = GrantDetailsTabBar.OpenCancellations();

            // Verify values in the cancellation table
            Assert.That(cancellationDialog.Items, Has.Exactly(1).Items);
            Assert.That(cancellationDialog.Items.Single().SharesCancelled, Is.EqualTo(expectedSharesCancelled));
            Assert.That(cancellationDialog.Items.Single().Reason, Is.EqualTo("Performance"));
        }

        [TestCase(AwardType.ISO)]
        [TestCase(AwardType.NQSO)]
        [TestCase(AwardType.CSAR)]
        [TestCase(AwardType.SSAR)]
        [Priority(2)]
        public void OptionCancellationReasonAfterTermination_TC22941(AwardType awardType)
        {
            const int forfeitInMonths = 3;
            const TermReason terminationReason = TermReason.Involuntary;
            DateTime awardDate = DateTime.Today.AddYears(-4).AddMonths(-6);
            DateTime terminationDate = DateTime.Today.AddYears(-3);

            // Create a temporary participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create an award
            var award = (IStockOption)AwardFactory.CreateAward(awardType, equityHolder.Id, TestData.PlanId.OptionPlan, TestData.VestingTemplateId.FourYear25, null, awardDate);
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Open the Details page for the grant
            var grantDetailsPage = new GrantDetailsProfile(Driver, awardType.GetDescription(), award.Id.ToString(), SecuredPage);
            grantDetailsPage.Reload();

            // Set termination action for "Involuntary" to Forfeit in 3 months
            grantDetailsPage.SelectTerminationAction(terminationReason, TerminationAction.Forfeit, TerminationExercisePeriod.Months, forfeitInMonths);
            grantDetailsPage.EnterOptionExpirationDate(DateTime.Today.AddYears(10));
            GrantDetailsActions.Save();

            // Terminate the participant
            new ParticipantDetailsProfile(Driver, equityHolder.Id, SecuredPage).Load().Terminate(terminationDate, terminationReason);

            // Open the cancellations page and check cancellation reasons
            new GrantDetailsProfile(Driver, awardType.GetDescription(), award.Id.ToString(), SecuredPage).Load();
            var grantCancellationsPage = GrantDetailsTabBar.OpenCancellations();
            var cancellationReasons = grantCancellationsPage.Items.Select(c => c.ReasonAsEnum);
            // The tranche vested before termination is expired, the 3 unvested tranches are cancelled due to termination
            var expectedCancellationReasons = new[] {
                CancellationReason.Expiration, CancellationReason.Termination,
                CancellationReason.Termination, CancellationReason.Termination
            };
            Assert.That(cancellationReasons, Is.EquivalentTo(expectedCancellationReasons));
        }

        [Test]
        [Priority(2)]
        public void ExerciseExpirationDateBasedOnPlanProvisionOverrides_TC29092()
        {
            var forfeitInMonths = 36;
            var terminationType = TerminationType.Involuntary;
            var awardDate = new DateTime(2017, 1, 1);
            var terminationDate = new DateTime(2017, 5, 23);
            var awardType = AwardType.NQSO;
            var expectedExpirationDate = terminationDate.AddMonths(forfeitInMonths);

            // Create a temporary participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create an award
            var award = (IStockOption)AwardFactory.CreateAward(awardType, equityHolder.Id, TestData.PlanId.OptionPlan, TestData.VestingTemplateId.FourYear25, null, awardDate);
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            var terminationConfiguration = award.PlanProvisionOverride.TerminationOverrides.Single(o => o.TerminationType == terminationType);
            terminationConfiguration.TerminationAction = TerminationAction.Forfeit;
            terminationConfiguration.TerminationExercisePeriod = TerminationExercisePeriod.Months;
            terminationConfiguration.TerminationExercisePeriodUnits = forfeitInMonths;
            ApiClient.UpdateAward(award);

            // Terminate the participant
            new ParticipantDetailsProfile(Driver, equityHolder.Id, SecuredPage).Reload().Terminate(terminationDate, terminationType.ToTermReason());

            // Open the award list and check the expiration date
            GrantsList.Load();
            GrantsList.Grid.CustomizeColumns().Add(GrantsList.Column.ExpirationDate).Ok();
            GrantsList.FilterReset().FilterByGrantNumber(award.AwardNumber);
            Assert.That(GrantsList.Grid.Count, Is.EqualTo(1));
            GrantsList.Grid.ScrollToColumn(GrantsList.Column.ExpirationDate);
            var expirationDate = DiabloHelper.ParseDate(GrantsList.Grid.GetColumn(GrantsList.Column.ExpirationDate).Single());
            Assert.That(expirationDate, Is.EqualTo(expectedExpirationDate));

            // Open the details page for the grant and check the expiration date
            var grantDetailsPage = new GrantDetailsProfile(Driver, awardType.GetDescription(), award.Id.ToString(), SecuredPage).Load();
            Assert.That(grantDetailsPage.ExerciseExpirationDateAsDateTime, Is.EqualTo(expectedExpirationDate));
        }

        [Test]
        [Priority(2)]
        public void CancellationBlankEffectiveDate_TC31293()
        {
            var awardType = AwardType.SSAR;

            var award = (IStockOption)AwardFactory.CreateAward(awardType, equityHolder.Id, TestData.PlanId.OptionPlan, TestData.VestingTemplateId.Cliff, null, DateTime.Today.AddYears(-1));
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            ApiClient.CancelStockOption(award.Id, DateTime.Today).CheckSuccess();

            Db.Database.EMS_OPTION_CANCELLATIONS.Single(r => r.GRANTID == award.Id).ENTRYDATE = null;
            Db.Database.SaveChanges();

            var cancellationsPage = new GrantDetailsCancellations(Driver, awardType, award.Id, SecuredPage).Load();
            Assert.That(cancellationsPage.Items, Has.One.Items);
            Assert.That(cancellationsPage.Items.Single().EffectiveDate, Is.Empty);
        }

        [TestCase(AwardType.ISO)]
        [TestCase(AwardType.NQSO)]
        [TestCase(AwardType.SSAR)]
        [TestCase(AwardType.CSAR)]
        [TestCase(AwardType.PNQ)]
        public void OptionExerciseBeforeTerminationInPast_TC39411(AwardType awardType)
        {
            int sharesGranted = 180;
            int sharesToExercise = sharesGranted / 2;
            DateTime awardDate = DateTime.Today.AddYears(-2).AddMonths(-6);
            DateTime terminationDate = DateTime.Today.AddDays(-3);
            DateTime exerciseDate = DateTime.Today.AddDays(-10);

            // Create a temporary participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create a temporary plan with default termination configuration (forfeit immediately)
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.PlanName = GetNextName();
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            // Create an award
            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, TestData.VestingTemplateId.FourYear25, null, awardDate);
            award.AwardNumber = GetNextName();
            award.SetSharesGranted(sharesGranted);
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Process NQ Vesting
            if (awardType == AwardType.PNQ)
            {
                ProcessPerformanceEvents.CompleteCycle(PerformanceEventType.PerformanceBanking, award.AwardNumber, 100);
                ProcessPerformanceEvents.CompleteCycle(PerformanceEventType.PerformanceNqVesting, award.AwardNumber, 100);
            }

            // Terminate the participant
            new ParticipantDetailsProfile(Driver, equityHolder.Id, SecuredPage).Load().Terminate(terminationDate, TermReason.Involuntary);

            // Open the Stock Option Exercise page and check that Shares Exercisable is 0
            GrantsList.Load();
            var optionExercisePage = GrantsListActions.NewOptionExercise();
            optionExercisePage.SetParticipant(equityHolder.EquityHolderCode);
            Assert.That(optionExercisePage.Items, Is.Not.Empty, "Bug 27492: UX - IS1088 Updated 10/25/2017: Grant status display is inconsistent across grant types when a person is terminated and grants are cancelled");
            optionExercisePage.SelectGrant(award.AwardNumber);

            // Exercise shares on a date before the termination
            optionExercisePage.EnterExerciseDate(exerciseDate);
            optionExercisePage.EnterSharesToExercise(sharesToExercise);
            optionExercisePage.SelectExerciseMode(ExerciseStatus.Settled);
            if (optionExercisePage.GrantPricePaymentMethodDisplayed)
                optionExercisePage.SelectGrantPricePaymentMethod(AwardPaymentMethod.CashCheck);
            optionExercisePage.SelectTaxesDuePaymentMethod(TaxPaymentMethod.CashCheck);
            var transactionPage = optionExercisePage.SaveExercise();

            // Check values in the grant profile
            var grantProfile = transactionPage.Actions.ViewGrantRecord();
            Assert.That(grantProfile.TotalExercisedAsDecimal, Is.EqualTo(sharesToExercise));
            Assert.That(grantProfile.VestedBalanceAsDecimal, Is.EqualTo(sharesToExercise));
            Assert.That(grantProfile.CancelledSharesAsDecimal, Is.EqualTo(sharesGranted - sharesToExercise));
        }

        [TestCase(AwardType.CPSUM)]
        [TestCase(AwardType.PSUB)]
        [TestCase(AwardType.PSUM)]
        [TestCase(AwardType.PNQ)]
        public void DontAllowToDeleteCancellationDueToPerformance(AwardType awardType)
        {
            int numSharesGranted = 250;
            DateTime awardDate = DateTime.Today.AddMonths(-2);
            int performanceFactor = 80;

            // Create a temporary participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create an award
            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, TestData.PlanId.OptionPlan, TestData.VestingTemplateId.OneMonth, TestData.PerformanceCycleId.OneMonthCycle, awardDate);
            award.AwardNumber = GetNextName();
            award.SetSharesGranted(numSharesGranted);
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Bank at 80%
            ProcessPerformanceEvents.Load();
            if (awardType == AwardType.CPSUM)
                ProcessPerformanceEvents.CpsuPayoutWithReleaseMultiplier(award.AwardNumber, performanceFactor);
            else if (awardType.IsBankingModel())
                ProcessPerformanceEvents.PerformanceBanking(award.AwardNumber, performanceFactor);
            else
                ProcessPerformanceEvents.VestWithReleaseMultiplier(award.AwardNumber, performanceFactor);

            // Open the Cancellations page for the award
            new GrantDetailsProfile(Driver, awardType.GetDescription(), award.Id.ToString(), SecuredPage).Load();
            var cancellationsPage = GrantDetailsTabBar.OpenCancellations();

            // Verify values in the cancellation table
            Assert.That(cancellationsPage.Items, Has.Exactly(1).Items);
            Assert.That(cancellationsPage.Items.Single().Reason, Is.EqualTo("Performance"));
            Assert.That(cancellationsPage.Items.Single().DeleteCancellationEnabled, Is.False);
        }

        [TestCase(AwardType.CPSUB)]
        [TestCase(AwardType.PSSM)]
        [TestCase(AwardType.RSA)]
        [TestCase(AwardType.CSAR)]
        [TestCase(AwardType.ISO)]
        public void DeleteCancellationDueToTermination(AwardType awardType)
        {
            DateTime awardDate = DateTime.Today.AddMonths(-2);
            DateTime terminationDate = DateTime.Today.AddMonths(-1).AddDays(-10);

            // Create a plan
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.PlanName = GetNextName();
            var terminationConfigurations = plan.TerminationConfigurations.Single(tc => tc.AwardType == awardType.StripPerformanceAwardType());
            foreach (var terminationConfiguration in terminationConfigurations.TerminationConfigurations)
            {
                terminationConfiguration.TerminationAction = TerminationAction.Forfeit;
                terminationConfiguration.TerminationExercisePeriod = TerminationExercisePeriod.Days;
                terminationConfiguration.TerminationExercisePeriodUnits = 1;
            }
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            // Create a temporary participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create an award
            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneMonth, TestData.PerformanceCycleId.OneMonthCycle, awardDate);
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Terminate the participant
            new ParticipantDetailsProfile(Driver, equityHolder.Id, SecuredPage).Load().Terminate(terminationDate, TermReason.Involuntary);

            // Open the Cancellations page for the award
            new GrantDetailsProfile(Driver, awardType.GetDescription(), award.Id.ToString(), SecuredPage).Load();
            var cancellationsPage = GrantDetailsTabBar.OpenCancellations();

            // Verify values in the cancellation table
            Assert.That(cancellationsPage.CancelledAsDecimal, Is.EqualTo(award.GetSharesGranted()));
            Assert.That(cancellationsPage.Items, Has.Exactly(1).Items);
            Assert.That(cancellationsPage.Items.Single().SharesCancelled, Is.EqualTo(award.GetSharesGranted()));
            Assert.That(cancellationsPage.Items.Single().Reason, Is.EqualTo("Termination"));

            // The delete button should be enabled unless the award is an option grant
            if (awardType.IsOptionGrant())
            {
                Assert.That(cancellationsPage.Items.Single().DeleteCancellationEnabled, Is.False);
            }
            else
            {
                Assert.That(cancellationsPage.Items.Single().DeleteCancellationEnabled, Is.True);

                // Delete the cancellation and save
                cancellationsPage.Items.Single().DeleteCancellation();
                cancellationsPage.Actions.Save();
                Assert.That(cancellationsPage.CancelledAsDecimal, Is.Zero);

                // The number of cancelled shares should return to zero
                var profilePage = GrantDetailsTabBar.OpenProfile();
                Assert.That(profilePage.CancelledSharesAsDecimal, Is.Zero);
            }
        }

        [TestCase(AwardType.PSUB)]
        [TestCase(AwardType.RSU)]
        [TestCase(AwardType.CSAR)]
        [TestCase(AwardType.ISO)]
        [TestCase(AwardType.PNQ)]
        public void DeleteManualCancellation(AwardType awardType)
        {
            DateTime awardDate = DateTime.Today.AddMonths(-2);
            DateTime cancellationDate = DateTime.Today.AddMonths(-1).AddDays(-10);

            // Create a temporary participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create an award
            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, TestData.PlanId.OptionPlan, TestData.VestingTemplateId.OneMonth, TestData.PerformanceCycleId.OneMonthCycle, awardDate);
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Process a cancellation
            var grantDetailsPage = new GrantDetailsProfile(Driver, awardType, award.Id, SecuredPage).Load();
            var cancellationPage = GrantDetailsTabBar.OpenCancellations().NewCancellation();
            cancellationPage.ApplyPercentage(cancellationDate, cancellationDate, 100);
            cancellationPage.CancellationActions.ProcessCancellations();

            // Open the Cancellations page for the award and verify values in the cancellation table
            grantDetailsPage.Reload();
            var cancellationsPage = GrantDetailsTabBar.OpenCancellations();
            Assert.That(cancellationsPage.CancelledAsDecimal, Is.EqualTo(award.GetSharesGranted()));
            Assert.That(cancellationsPage.Items, Has.Exactly(1).Items);
            Assert.That(cancellationsPage.Items.Single().SharesCancelled, Is.EqualTo(award.GetSharesGranted()));
            Assert.That(cancellationsPage.Items.Single().Reason, Is.EqualTo("Termination"));

            // The delete button should be enabled unless the award is an option grant
            if (awardType.IsOptionGrant())
            {
                Assert.That(cancellationsPage.Items.Single().DeleteCancellationEnabled, Is.False);
            }
            else
            {
                Assert.That(cancellationsPage.Items.Single().DeleteCancellationEnabled, Is.True);

                // Delete the cancellation and save
                cancellationsPage.Items.Single().DeleteCancellation();
                cancellationsPage.Actions.Save();
                Assert.That(cancellationsPage.CancelledAsDecimal, Is.Zero);

                // The number of cancelled shares should return to zero
                var profilePage = GrantDetailsTabBar.OpenProfile();
                Assert.That(profilePage.CancelledSharesAsDecimal, Is.Zero);
            }
        }

        public enum SharesVestedAtCancellation
        {
            None,
            Some,
            All
        }
    }
}
