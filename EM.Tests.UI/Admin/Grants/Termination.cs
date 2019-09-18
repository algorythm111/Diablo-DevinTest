using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Awards.Helpers;
using EM.BusinessLogic.Plans;
using EM.BusinessLogic.Plans.Enums;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Transactions.Enums;
using EM.Tests.UI.Flows;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Administration.Grants;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.Model.Diablo.Administration.Participants.Tabs;
using EM.Tests.UI.Model.Diablo.Administration.Transactions.Tabs;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.Settings.Plans.Tabs;
using EM.Tests.UI.TestBase;
using EM.Utilities.Extensions;
using NUnit.Framework;
using System;
using System.Data;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Enums;
using EM.Tests.Core.Extensions;
using EM.Tests.Core.Factory;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Admin.Grants
{
    [Category(TestCategory.TakesLongTime)]
    public class Termination : BaseDiabloTest
    {
        private Security security;
        private StockIncentivePlan plan;
        private PerformanceCycleParameter performanceCycleParameter;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            security = SecurityFactory.CreateSecurity(CompanyId);
            security.MarketPrices = SecurityFactory.CreateRandomMarketPrices(DateTime.Today.AddYears(-2), DateTime.Today.AddYears(2));
            security.Id = FixtureTemporaryEntities.CreateSecurity(security);

            plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id);
            plan.Id = FixtureTemporaryEntities.CreatePlan(plan);

            performanceCycleParameter = PerformanceCycleFactory.PerformanceCycle(plan.Id, plan.PlanName);
            performanceCycleParameter.Id = FixtureTemporaryEntities.CreatePerformanceCycleParameter(performanceCycleParameter);
        }

        [Priority(1)]
        [TestCase(16186, AwardType.PSUM, 100, TerminationAction.Accelerate)]
        [TestCase(16186, AwardType.PSUM, 75, TerminationAction.Accelerate)]
        [TestCase(16186, AwardType.PSUM, 125, TerminationAction.Accelerate)]
        [TestCase(16186, AwardType.PSUM, 0, TerminationAction.Accelerate)]

        [TestCase(16186, AwardType.PSUB, 100, TerminationAction.Accelerate)]
        [TestCase(16186, AwardType.PSUB, 75, TerminationAction.Accelerate)]
        [TestCase(16186, AwardType.PSUB, 125, TerminationAction.Accelerate)]
        [TestCase(16186, AwardType.PSUB, 0, TerminationAction.Accelerate)]


        [TestCase(16187, AwardType.PSUM, 100, TerminationAction.ContinueVest)]
        [TestCase(16187, AwardType.PSUM, 75, TerminationAction.ContinueVest)]
        [TestCase(16187, AwardType.PSUM, 125, TerminationAction.ContinueVest)]
        [TestCase(16187, AwardType.PSUM, 0, TerminationAction.ContinueVest)]

        [TestCase(16187, AwardType.PSUB, 100, TerminationAction.ContinueVest)]
        [TestCase(16187, AwardType.PSUB, 75, TerminationAction.ContinueVest)]
        [TestCase(16187, AwardType.PSUB, 125, TerminationAction.ContinueVest)]
        [TestCase(16187, AwardType.PSUB, 0, TerminationAction.ContinueVest)]

        [TestCase(16187, AwardType.PSSM, 100, TerminationAction.ContinueVest)]
        [TestCase(16187, AwardType.PSSM, 75, TerminationAction.ContinueVest)]
        [TestCase(16187, AwardType.PSSM, 125, TerminationAction.ContinueVest)]
        [TestCase(16187, AwardType.PSSM, 0, TerminationAction.ContinueVest)]

        [TestCase(16187, AwardType.PSSB, 100, TerminationAction.ContinueVest)]
        [TestCase(16187, AwardType.PSSB, 75, TerminationAction.ContinueVest)]
        [TestCase(16187, AwardType.PSSB, 125, TerminationAction.ContinueVest)]
        [TestCase(16187, AwardType.PSSB, 0, TerminationAction.ContinueVest)]

        //[TestCase(16188, AwardType.PSUM, 100, TerminationAction.Forfeit/*, Ignore = "Bug 27215:UX - Vested shares cannot be processed when a performance grant is cancelled"*/)]
        //[TestCase(16188, AwardType.PSUB, 100, TerminationAction.Forfeit, Ignore = "Bug 27215:UX - Vested shares cannot be processed when a performance grant is cancelled")]
        //[TestCase(16188, AwardType.PSSM, 100, TerminationAction.Forfeit, Ignore = "Bug 27215:UX - Vested shares cannot be processed when a performance grant is cancelled")]
        //[TestCase(16188, AwardType.PSSB, 100, TerminationAction.Forfeit, Ignore = "Bug 27215:UX - Vested shares cannot be processed when a performance grant is cancelled")]

        public void TerminationTest(int TC, AwardType grantType, decimal factor, TerminationAction termAction)
        {
            var grantNumber = GetNextName();
            var grantDate = DateTime.Today.AddMonths(-2);//DateTime.Now.AddYears(-5);
            var termDate = grantDate.AddDays(-2); // grantDate.AddYears(1);
            var termReason = TermReason.Voluntary;

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var grant = new GrantManager(Driver, SecuredPage)
            {
                EquityHolderCode = equityHolder.EquityHolderCode,
                SharesGranted = "280",
                VestingTemplate = TestData.VestingTemplateName.OneMonth, // setup.VestingTemplateName,
                GrantDate = DiabloHelper.Date(grantDate),
                PerformanceCycle = performanceCycleParameter.CycleScheduleName,
                Plan = plan.PlanName,
            };

            // Create grant, activate it, select termination reason
            grant.Create(grantType);
            var profile = grant.ActivateAndOpen();
            profile.EnterGrantNumber(grantNumber);
            profile.SelectTerminationAction(termReason, termAction);
            GrantDetailsActions.Save();

            // Terminate participant
            var participantProfile = new ParticipantDetailsProfile(Driver, equityHolder.Id, SecuredPage);
            participantProfile.Load().Terminate(termDate, termReason);

            profile = grant.Open();
            Assert.That(profile.GrantNumber, Is.EqualTo(grantNumber));
            var expectedCanceled = termAction == TerminationAction.Forfeit ? profile.SharesGrantedAsDecimal : 0;
            Assert.That(profile.CancelledSharesAsDecimal, Is.EqualTo(expectedCanceled));

            if (grantType.IsBankingModel())
            {
                ProcessPerformanceEvents.Load().PerformanceBanking(grantNumber, factor);

                if (factor != 0)
                {
                    ProcessPerformanceEvents.Load().VestWithReleaseBanking(grantNumber);
                }
            }
            else
            {
                ProcessPerformanceEvents.Load().VestWithReleaseMultiplier(grantNumber, factor);
            }

            grant.Open();
            Assert.That(profile.GrantNumber, Is.EqualTo(grantNumber));
            var expectedReleased = profile.SharesGrantedAsDecimal * factor / 100m;
            var actualReleased = profile.VestedReleasedAsDecimal;
            Assert.That(actualReleased, Is.EqualTo(expectedReleased), $"Invalid Vested Released. Expected: {expectedReleased}, But was: {actualReleased}");

            EquityTransactionsList.Load();
            EquityTransactionsList.FilterByGrantNumber(grantNumber);
            if (factor == 0 && grantType.IsBankingModel())
            {
                Assert.That(EquityTransactionsList.Grid.Count, Is.Zero);
            }
            else
            {
                Assert.That(EquityTransactionsList.Grid.Count, Is.EqualTo(1));
                var eventShares = decimal.Parse(EquityTransactionsList.Grid.GetColumn(EquityTransactionsList.Column.EventShares).Single());
                Assert.That(eventShares, Is.EqualTo(expectedReleased));
            }

            SecurityTransactionsList.Load();
            SecurityTransactionsList.FilterByParticipant(equityHolder.EquityHolderCode);
            var securityTransactionRows = SecurityTransactionsList.Grid.GetData().AsEnumerable();
            var sharesInActiveCertificates = securityTransactionRows
                .Where(r => r.EnumField<IssueStatus>(SecurityTransactionsList.Column.Status) == IssueStatus.Active
                && r.EnumField<IssueType>(SecurityTransactionsList.Column.IssueType) != IssueType.Purchase)
                .Sum(r => r.DecimalField(SecurityTransactionsList.Column.SharesIssued));

            if (factor == 0 && grantType == AwardType.PSSB)
            {
                Assume.That(sharesInActiveCertificates, Is.EqualTo(expectedReleased), "TODO: Why are PSSB shares not repurchased after banking at 0%?");
            }
            Assert.That(sharesInActiveCertificates, Is.EqualTo(expectedReleased));

            // TODO check termination reason when this bug is fixed:
            // Bug 27214:UX - Grant details Cancellations tab does not show termination reason
        }

        [TestCase(AwardType.PSUM)]
        [TestCase(AwardType.PSUB)]
        [Priority(1)]
        public void PlanTerminationSettingsForPsu_TC30790(AwardType awardType)
        {
            var awardDate = DateTime.Today.AddDays(-15);
            var terminationDate = DateTime.Today.AddDays(-5);

            // Create a plan
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares, GetNextName());
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            // Open the termination tab in plan settings and change termination actions for PSU
            new PlanDetailsGeneral(Driver, plan.Id.ToString(), SecuredPage).Load();
            var terminationPage = PlanDetailsTabBar.OpenTermination();
            terminationPage.Psu().Set(TermReason.ForCause, TerminationAction.Forfeit);
            terminationPage.Psu().Set(TermReason.Voluntary, TerminationAction.Forfeit);
            terminationPage.Psu().Set(TermReason.Involuntary, TerminationAction.Forfeit);
            terminationPage.Psu().Set(TermReason.DueToDeath, TerminationAction.Accelerate);
            terminationPage.Psu().Set(TermReason.DueToDisability, TerminationAction.Accelerate);
            terminationPage.Psu().Set(TermReason.DueToRetirement, TerminationAction.Accelerate);
            PlanDetailsActions.Save();

            // Create 3 participants
            var equityHolder1 = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder1.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder1);
            var equityHolder2 = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder2.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder2);
            var equityHolder3 = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder3.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder3);

            // Create an award for each participant
            var award1 = (IRestrictedAward)AwardFactory.CreateAward(awardType, equityHolder1.Id, plan.Id, TestData.VestingTemplateId.OneMonth, TestData.PerformanceCycleId.OneMonthCycle, awardDate);
            award1.AwardNumber = GetNextName();
            award1 = TestTemporaryEntities.CreateAndGetAward(award1, true);
            var award2 = (IRestrictedAward)AwardFactory.CreateAward(awardType, equityHolder2.Id, plan.Id, TestData.VestingTemplateId.OneMonth, TestData.PerformanceCycleId.OneMonthCycle, awardDate);
            award2.AwardNumber = GetNextName();
            award2 = TestTemporaryEntities.CreateAndGetAward(award2, true);
            var award3 = (IRestrictedAward)AwardFactory.CreateAward(awardType, equityHolder3.Id, plan.Id, TestData.VestingTemplateId.OneMonth, TestData.PerformanceCycleId.OneMonthCycle, awardDate);
            award3.AwardNumber = GetNextName();
            award3 = TestTemporaryEntities.CreateAndGetAward(award3, true);

            // Open the profile page for each award and check termination action values
            foreach (IAward award in new[] { award1, award2, award3 })
            {
                var grantPage = new GrantDetailsProfile(Driver, awardType, award.Id, SecuredPage).Load();
                Assert.That(grantPage.TerminationAction(TermReason.ForCause), Is.EqualTo(TerminationAction.Forfeit));
                Assert.That(grantPage.TerminationAction(TermReason.Voluntary), Is.EqualTo(TerminationAction.Forfeit));
                Assert.That(grantPage.TerminationAction(TermReason.Involuntary), Is.EqualTo(TerminationAction.Forfeit));
                Assert.That(grantPage.TerminationAction(TermReason.DueToDeath), Is.EqualTo(TerminationAction.Accelerate));
                Assert.That(grantPage.TerminationAction(TermReason.DueToDisability), Is.EqualTo(TerminationAction.Accelerate));
                Assert.That(grantPage.TerminationAction(TermReason.DueToRetirement), Is.EqualTo(TerminationAction.Accelerate));
            }

            // Terminate the participants: one for cause, one involuntary, and one due to retirement
            var participantDetailsPage = new ParticipantDetailsProfile(Driver, equityHolder1.Id, SecuredPage).Load();
            participantDetailsPage.Terminate(terminationDate, TermReason.ForCause);
            participantDetailsPage = new ParticipantDetailsProfile(Driver, equityHolder2.Id, SecuredPage).Load();
            participantDetailsPage.Terminate(terminationDate, TermReason.Involuntary);
            participantDetailsPage = new ParticipantDetailsProfile(Driver, equityHolder3.Id, SecuredPage).Load();
            participantDetailsPage.Terminate(terminationDate, TermReason.DueToRetirement);

            // The award given to the first participant must be cancelled
            var grantDetailsPage = new GrantDetailsProfile(Driver, awardType, award1.Id, SecuredPage).Load();
            Assert.That(grantDetailsPage.VestedBalanceAsDecimal, Is.EqualTo(0));
            Assert.That(grantDetailsPage.CancelledSharesAsDecimal, Is.EqualTo(award1.SharesGranted));
            Assert.That(grantDetailsPage.GrantStatusAsEnum, Is.EqualTo(GrantStatus.Inactive));

            // The award given to the second participant must be cancelled
            grantDetailsPage = new GrantDetailsProfile(Driver, awardType, award2.Id, SecuredPage).Load();
            Assert.That(grantDetailsPage.VestedBalanceAsDecimal, Is.EqualTo(0));
            Assert.That(grantDetailsPage.CancelledSharesAsDecimal, Is.EqualTo(award2.SharesGranted));
            Assert.That(grantDetailsPage.GrantStatusAsEnum, Is.EqualTo(GrantStatus.Inactive));

            // The award given to the third participant must be accelerated
            grantDetailsPage = new GrantDetailsProfile(Driver, awardType, award3.Id, SecuredPage).Load();
            Assert.That(grantDetailsPage.VestedBalanceAsDecimal, Is.EqualTo(award3.SharesGranted));
            Assert.That(grantDetailsPage.CancelledSharesAsDecimal, Is.EqualTo(0));
            Assert.That(grantDetailsPage.GrantStatusAsEnum, Is.EqualTo(GrantStatus.Inactive));
        }

        [Test]
        [Priority(1)]
        public void PsumReleaseAtTermination_TC31096()
        {
            var awardType = AwardType.PSUM;
            var awardDate = DateTime.Today.AddMonths(-2);
            var terminationDate = DateTime.Today.AddDays(-15);
            var deferralDate = DateTime.Today.AddDays(15);

            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create an award
            var award = (IPerformanceRestrictedAward)AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneMonth, TestData.PerformanceCycleId.OneMonthCycle, awardDate);
            award.AwardNumber = GetNextName();
            award.ReleaseDateAfterDeferral = deferralDate;
            award.ReleaseAtTermination = true;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Complete Vest with Deferral
            ProcessPerformanceEvents.Reload().VestWithDeferralMultiplier(award.AwardNumber, 100);

            // Terminate the participant
            var participantDetailsPage = new ParticipantDetailsProfile(Driver, equityHolder.Id, SecuredPage).Load();
            participantDetailsPage.Terminate(terminationDate, TermReason.ForCause);

            // Complete Deferred Release
            ProcessPerformanceEvents.Load().DeferredRelease(award.AwardNumber);
        }


        [TestCase(AwardType.ISO, TermReason.ForCause, TerminationAction.Forfeit)]
        [TestCase(AwardType.ISO, TermReason.ForCause, TerminationAction.Accelerate)]
        [TestCase(AwardType.ISO, TermReason.ForCause, TerminationAction.ContinueVest)]
        [TestCase(AwardType.PNQ, TermReason.ForCause, TerminationAction.Forfeit)]
        [TestCase(AwardType.PNQ, TermReason.ForCause, TerminationAction.Accelerate)]
        [TestCase(AwardType.PNQ, TermReason.ForCause, TerminationAction.ContinueVest)]
        [TestCase(AwardType.CRSU, TermReason.ForCause, TerminationAction.Forfeit)]
        [TestCase(AwardType.CRSU, TermReason.ForCause, TerminationAction.Accelerate)]
        [TestCase(AwardType.CRSU, TermReason.ForCause, TerminationAction.ContinueVest)]
        [Priority(2)]
        public void OverrideTerminationAction_TC15807(AwardType awardType, TermReason termReason, TerminationAction terminationAction)
        {
            var awardDate = DateTime.SpecifyKind(DateTime.Today.AddDays(-3).AddMonths(-6), DateTimeKind.Unspecified);
            var terminationDate = DateTime.Today.AddDays(-3);
            var sharesGranted = 200;

            // Create a plan
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares, GetNextName());
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create an award
            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneYear, null, awardDate);
            award.AwardNumber = GetNextName();
            award.SetSharesGranted(sharesGranted);
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Open the award profile page and change the termination action
            var grantDetailsPage = new GrantDetailsProfile(Driver, awardType, award.Id, SecuredPage).Reload();
            grantDetailsPage.SelectTerminationAction(termReason, terminationAction);
            grantDetailsPage.Actions.Save();

            // Terminate the participant
            var participantDetailsPage = new ParticipantDetailsProfile(Driver, equityHolder.Id, SecuredPage).Load();
            participantDetailsPage.Terminate(terminationDate, termReason);

            // Open the award profile page and check the number of vested shares, grant status and expiration date
            var expectedSharesVested = terminationAction == TerminationAction.Accelerate ? sharesGranted : 0;
            var expectedSharesOutstanding = terminationAction == TerminationAction.ContinueVest ? sharesGranted : 0;
            var expectedAwardStatus = terminationAction == TerminationAction.ContinueVest ? GrantStatus.Active : GrantStatus.Inactive;
            grantDetailsPage = new GrantDetailsProfile(Driver, awardType, award.Id, SecuredPage).Load();
            Assert.That(grantDetailsPage.TerminationAction(termReason), Is.EqualTo(terminationAction));
            Assert.That(grantDetailsPage.VestedBalanceAsDecimal, Is.EqualTo(expectedSharesVested));
            Assert.That(grantDetailsPage.GrantStatusAsEnum, Is.EqualTo(expectedAwardStatus));
            Assert.That(grantDetailsPage.OutstandingSharesAsDecimal, Is.EqualTo(expectedSharesOutstanding));
        }

        [TestCase(16186, AwardType.PSUM, TerminationAction.ProrateWithContinueVest, 0)]
        [TestCase(16186, AwardType.PSUM, TerminationAction.ProrateWithContinueVest, 75)]
        [TestCase(16186, AwardType.PSUM, TerminationAction.ProrateWithContinueVest, 100)]
        [TestCase(16186, AwardType.PSUM, TerminationAction.ProrateWithContinueVest, 125)]
        [TestCase(16186, AwardType.PSUB, TerminationAction.ProrateWithContinueVest, 0)]
        [TestCase(16186, AwardType.PSUB, TerminationAction.ProrateWithContinueVest, 75)]
        [TestCase(16186, AwardType.PSUB, TerminationAction.ProrateWithContinueVest, 100)]
        [TestCase(16186, AwardType.PSUB, TerminationAction.ProrateWithContinueVest, 125)]
        [TestCase(16187, AwardType.PSUM, TerminationAction.ContinueVest, 0)]
        [TestCase(16187, AwardType.PSUM, TerminationAction.ContinueVest, 75)]
        [TestCase(16187, AwardType.PSUM, TerminationAction.ContinueVest, 100)]
        [TestCase(16187, AwardType.PSUM, TerminationAction.ContinueVest, 125)]
        [TestCase(16187, AwardType.PSUB, TerminationAction.ContinueVest, 0)]
        [TestCase(16187, AwardType.PSUB, TerminationAction.ContinueVest, 75)]
        [TestCase(16187, AwardType.PSUB, TerminationAction.ContinueVest, 100)]
        [TestCase(16187, AwardType.PSUB, TerminationAction.ContinueVest, 125)]
        [TestCase(16187, AwardType.PSSM, TerminationAction.ContinueVest, 0)]
        [TestCase(16187, AwardType.PSSM, TerminationAction.ContinueVest, 75)]
        [TestCase(16187, AwardType.PSSM, TerminationAction.ContinueVest, 100)]
        [TestCase(16187, AwardType.PSSM, TerminationAction.ContinueVest, 125)]
        [TestCase(16187, AwardType.PSSB, TerminationAction.ContinueVest, 0)]
        [TestCase(16187, AwardType.PSSB, TerminationAction.ContinueVest, 75)]
        [TestCase(16187, AwardType.PSSB, TerminationAction.ContinueVest, 100)]
        [TestCase(16187, AwardType.PSSB, TerminationAction.ContinueVest, 125)]
        [Priority(1)]
        public void PerformanceAwardTerminationWithContinueToVest(int tc, AwardType awardType, TerminationAction terminationAction, decimal performanceFactor)
        {
            var awardDate = DateTime.SpecifyKind(DateTime.Today.AddMonths(-18), DateTimeKind.Unspecified);
            var terminationDate = awardDate.AddMonths(3);
            var sharesGranted = 200;

            // Create a performance cycle
            var cycle = PerformanceCycleFactory.PerformanceCycle(plan.Id, plan.PlanName);
            cycle.CycleScheduleName = GetNextName();
            cycle.PerformanceCycleSegments.Single().Time = 1;
            cycle.PerformanceCycleSegments.Single().Unit = "Year(s)";
            cycle.Id = TestTemporaryEntities.CreatePerformanceCycleParameter(cycle);

            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create an award
            var award = (IRestrictedAward)AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneYear, cycle.Id, awardDate);
            award.AwardNumber = GetNextName();
            award.SharesGranted = sharesGranted;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            var expectedSharesCancelled = terminationAction == TerminationAction.ContinueVest ? 0 : (int)Math.Floor(sharesGranted * (award.VestingStopDate.Value - terminationDate).TotalDays / (award.VestingStopDate.Value.AddDays(1) - awardDate).TotalDays);
            var expectedSharesVested = sharesGranted - expectedSharesCancelled;
            var expectedSharesReleased = DiabloHelper.ApplyPerformanceRounding(expectedSharesVested, performanceFactor, RoundingRule.Down, RoundingRule.Down);

            // Set the termination action to Continue to Vest
            award.SetTerminationOverride(TerminationType.Voluntary, terminationAction, TerminationExercisePeriod.Days, 1);
            ApiClient.UpdateAward(award);

            // Terminate the participant
            var participantDetailsPage = new ParticipantDetailsProfile(Driver, equityHolder.Id, SecuredPage).Load();
            participantDetailsPage.Terminate(terminationDate, TermReason.Voluntary);

            // Open the award profile page and check the number of vested shares and cancelled shares
            var grantDetailsPage = new GrantDetailsProfile(Driver, awardType, award.Id, SecuredPage).Load();
            Assert.That(grantDetailsPage.VestedBalanceAsDecimal, Is.EqualTo(expectedSharesVested));
            Assert.That(grantDetailsPage.CancelledSharesAsDecimal, Is.EqualTo(expectedSharesCancelled));
            Assert.That(grantDetailsPage.OutstandingSharesAsDecimal, Is.EqualTo(0));

            // Complete Vest With Release
            if (awardType.IsMultiplierModel())
            {
                ProcessPerformanceEvents.Load().VestWithReleaseMultiplier(award.AwardNumber, performanceFactor);
            }
            else
            {
                ProcessPerformanceEvents.Load().PerformanceBanking(award.AwardNumber, performanceFactor);
                if (performanceFactor != 0)
                {
                    ProcessPerformanceEvents.Load().VestWithReleaseBanking(award.AwardNumber);
                }
            }

            if (performanceFactor == 0 && awardType.IsBankingModel())
            {
                // After banking at 0%, there is no release transaction for the award
                EquityTransactionsList.Load().FilterByGrantNumber(award.AwardNumber);
                Assert.That(EquityTransactionsList.Grid.Count, Is.Zero);
            }
            else
            {
                // Find the release transaction and verify the number of shares released
                var transactionDetailsPage = EquityTransactionsList.Load().OpenTransaction(award.AwardNumber);

                if (awardType == AwardType.PSUB && terminationAction == TerminationAction.ProrateWithContinueVest)
                {
                    Assume.That(transactionDetailsPage.VestedReleasedAsDecimal, Is.Not.EqualTo(DiabloHelper.ApplyPerformanceRounding(sharesGranted, performanceFactor, RoundingRule.Down, RoundingRule.Down)),
                        "Bug 34910:Wrong number of PSUB shares is released after termination using Prorate With Continue To Vest");
                }

                Assert.That(transactionDetailsPage.VestedReleasedAsDecimal, Is.EqualTo(expectedSharesReleased));
                Assert.That(transactionDetailsPage.NetSharesIssuedAsDecimal, Is.EqualTo(expectedSharesReleased));
            }

            // Find the security transactions
            SecurityTransactionsList.Load().FilterByParticipantAndTypeAndStatus(equityHolder.EquityHolderCode, IssueType.RestrictedStock, IssueStatus.Active);
            if (performanceFactor != 0)
            {
                if ((awardType == AwardType.PSSM || awardType == AwardType.PSSB) && expectedSharesReleased > sharesGranted)
                {
                    // After releasing PSS at more than 100%, two security transactions are created: 
                    // one for the original number of shares, and one for the incremental shares
                    Assert.That(SecurityTransactionsList.Grid.Count, Is.EqualTo(2));
                    SecurityTransactionsList.Grid.FilterBy(SecurityTransactionsList.Column.SharesIssued, sharesGranted.ToString());
                    var transactionDetails = SecurityTransactionsList.Open(0);
                    Assert.That(transactionDetails.SharesIssued, Is.EqualTo(sharesGranted));
                    SecurityTransactionsList.Load().FilterByParticipantAndTypeAndStatus(equityHolder.EquityHolderCode, IssueType.RestrictedStock, IssueStatus.Active);
                    SecurityTransactionsList.Grid.FilterBy(SecurityTransactionsList.Column.SharesIssued, (expectedSharesReleased - sharesGranted).ToString());
                    transactionDetails = SecurityTransactionsList.Open(0);
                    Assert.That(transactionDetails.SharesIssued, Is.EqualTo(expectedSharesReleased - sharesGranted));
                }
                else
                {
                    // Open the transaction and verify the number of shares issued
                    Assert.That(SecurityTransactionsList.Grid.Count, Is.EqualTo(1));
                    var transactionDetails = SecurityTransactionsList.Open(0);
                    Assert.That(transactionDetails.SharesIssued, Is.EqualTo(expectedSharesReleased));
                }
            }
            else
            {
                if (awardType == AwardType.PSSB && performanceFactor == 0)
                {
                    Assume.That(SecurityTransactionsList.Grid.Count, Is.Zero,
                        "TODO: Why are PSSB shares not repurchased after banking at 0%?");
                }

                // If the performance factor is 0, there shouldn't be a security transaction
                Assert.That(SecurityTransactionsList.Grid.Count, Is.Zero);
            }
        }

        [TestCase(false)]
        [TestCase(true)]
        [Priority(1)]
        public void AccelerateVestingCalendarYear_TC20480(bool isAccelerateVestingChecked)
        {
            var awardType = AwardType.RSU;
            var awardDate = DateTime.Today.AddMonths(-6);
            var terminationDate = DateTime.Today.AddDays(-5);
            var sharesPerTranche = 25;

            // Create a plan
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares, GetNextName());
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            // Change the termination settings in the plan profile
            new PlanDetailsGeneral(Driver, plan.Id.ToString(), SecuredPage).Load();
            var terminationPage = PlanDetailsTabBar.OpenTermination();
            terminationPage.Rsu().Set(TermReason.DueToDeath, TerminationAction.Accelerate);
            terminationPage.TerminationShouldAccelerateVesting.SetSelect(isAccelerateVestingChecked);
            terminationPage.SetAccelerateVestingCalendarYears(1);
            PlanDetailsActions.Save();

            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create an award
            var award = (IRestrictedAward)AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, TestData.VestingTemplateId.FourYear25, null, awardDate);
            award.AwardNumber = GetNextName();
            award.SharesGranted = sharesPerTranche * 4;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Terminate the participant
            var participantDetailsPage = new ParticipantDetailsProfile(Driver, equityHolder.Id, SecuredPage).Load();
            participantDetailsPage.Terminate(terminationDate, TermReason.DueToDeath);

            // Open the award profile
            var grantDetailsPage = new GrantDetailsProfile(Driver, awardType, award.Id, SecuredPage).Load();
            Assert.That(grantDetailsPage.GrantStatusAsEnum, Is.EqualTo(GrantStatus.Inactive));
            if (isAccelerateVestingChecked)
            {
                // If the "Accelerate Vesting Calendar Year" option is active, only one tranche must be accelerated. 
                Assume.That(grantDetailsPage.VestedBalanceAsDecimal, Is.Not.EqualTo(sharesPerTranche * 4),
                    "Bug 34526:UX - The \"Accelerate vesting calendar year + \" option in plan settings has no effect on acceleration");
                Assert.That(grantDetailsPage.VestedBalanceAsDecimal, Is.EqualTo(sharesPerTranche));
                //Assert.That(grantDetailsPage.GrantStatusAsEnum, Is.EqualTo(GrantStatus.Cancelled));
            }
            else
            {
                Assert.That(grantDetailsPage.VestedBalanceAsDecimal, Is.EqualTo(sharesPerTranche * 4));
                //Assert.That(grantDetailsPage.GrantStatusAsEnum, Is.EqualTo(GrantStatus.Active));
            }
        }

        [TestCase(AwardType.ISO, TermReason.Voluntary)]
        [TestCase(AwardType.NQSO, TermReason.Involuntary)]
        [TestCase(AwardType.SSAR, TermReason.ForCause)]
        [TestCase(AwardType.CSAR, TermReason.DueToRetirement)]
        [Priority(1)]
        public void ExerciseAfterTermination_TC30410(AwardType awardType, TermReason termReason)
        {
            var awardDate = DateTime.Today.AddMonths(-6);
            var terminationDate = DateTime.Today.AddDays(-3);
            var exerciseDate = DateTime.Today;

            // Create a plan
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.AddAllAllowedPaymentAndShareElectionMethods();
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create an award
            var award = (IStockOption)AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneMonth, null, awardDate);
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Open the award profile page and set the exercise expiration period to 12 months
            var awardProfilePage = new GrantDetailsProfile(Driver, awardType, award.Id, SecuredPage).Load();
            awardProfilePage.SelectTerminationAction(termReason, TerminationAction.Forfeit, TerminationExercisePeriod.Months, 12);
            awardProfilePage.Actions.Save();

            // Terminate the participant
            var participantDetailsPage = new ParticipantDetailsProfile(Driver, equityHolder.Id, SecuredPage).Load();
            participantDetailsPage.Terminate(terminationDate, termReason);

            // Complete an exercise
            NewOptionExercisePage.Load().Process(equityHolder.EquityHolderCode, award.AwardNumber);
        }

        [TestCase(AwardType.ISO)]
        [TestCase(AwardType.CSAR)]
        [TestCase(AwardType.PNQ)]
        [TestCase(AwardType.PSUB)]
        [Priority(2)]
        public void AwardStatusAfterTerminationBeforeVesting_TC38325(AwardType awardType)
        {
            var awardDate = DateTime.Today.AddDays(-15);
            var terminationDate = DateTime.Today.AddDays(-3);

            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneMonth, TestData.PerformanceCycleId.OneMonthCycle, awardDate);
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            new ParticipantDetailsProfile(Driver, equityHolder.Id, SecuredPage).Load().Terminate(terminationDate, TermReason.ForCause);

            var awardProfilePage = new GrantDetailsProfile(Driver, awardType, award.Id, SecuredPage).Load();
            Assert.That(awardProfilePage.GrantStatusAsEnum, Is.EqualTo(GrantStatus.Inactive));

            GrantsList.Load();
            GrantsList.FilterReset().FilterByGrantNumber(award.AwardNumber);
            Assert.That(GrantsList.Grid.GetColumnOfEnums<GrantStatus>(GrantsList.Column.GrantStatus).Single(), Is.EqualTo(GrantStatus.Inactive));
        }

        [TestCase(AwardType.ISO, true)]
        [TestCase(AwardType.CSAR, true)]
        [TestCase(AwardType.PNQ, true)]
        [TestCase(AwardType.NQSO, false)]
        [TestCase(AwardType.SSAR, false)]
        [TestCase(AwardType.PNQ, false)]
        [TestCase(AwardType.CPSUM, false)]
        [TestCase(AwardType.RSA, false)]
        [Priority(2)]
        public void AwardStatusAfterVestingAndTermination_TC38325(AwardType awardType, bool exerciseAllShares)
        {
            var awardDate = DateTime.Today.AddDays(-45);
            var terminationDate = DateTime.Today.AddDays(-3);

            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.SetTerminationConfigurationForAllGrantTypesAndAllReasons(TerminationAction.Forfeit, TerminationExercisePeriod.Months, 3);
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneMonth, TestData.PerformanceCycleId.OneMonthCycle, awardDate);
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            if (awardType == AwardType.PNQ)
            {
                ApiClient.ProcessPerformanceEvent(award.AwardNumber, PerformanceAwardType.Banking, PerformanceEventType.PerformanceBanking, 100);
                ApiClient.ProcessPerformanceEvent(award.AwardNumber, PerformanceAwardType.Banking, PerformanceEventType.PerformanceNqVesting, 100);
            }

            if (exerciseAllShares)
            {
                var exerciseSubmission = TransactionFactory.CreateExerciseSubmission((IStockOption)award);
                exerciseSubmission.SharesToExercise = award.GetSharesGranted();
                exerciseSubmission.ExerciseStatus = ExerciseStatus.Settled;
                exerciseSubmission.ExerciseDate = terminationDate.AddDays(-3);
                ApiClient.SubmitNewExercise(exerciseSubmission);
            }

            new ParticipantDetailsProfile(Driver, equityHolder.Id, SecuredPage).Load().Terminate(terminationDate, TermReason.ForCause);

            var expectedStatus = awardType.IsOptionGrant() && !exerciseAllShares ? GrantStatus.Active : GrantStatus.Inactive;

            var awardProfilePage = new GrantDetailsProfile(Driver, awardType, award.Id, SecuredPage).Load();
            Assert.That(awardProfilePage.GrantStatusAsEnum, Is.EqualTo(expectedStatus));

            GrantsList.Load();
            GrantsList.FilterReset().FilterByGrantNumber(award.AwardNumber);
            Assert.That(GrantsList.Grid.GetColumnOfEnums<GrantStatus>(GrantsList.Column.GrantStatus).Single(), Is.EqualTo(expectedStatus));
        }

        [TestCase(AwardType.NQSO)]
        [TestCase(AwardType.CSAR)]
        [TestCase(AwardType.PNQ)]
        [TestCase(AwardType.CPSUM)]
        [TestCase(AwardType.RSU)]
        [Priority(2)]
        public void AwardStatusAfterExpiration_TC38325(AwardType awardType)
        {
            var awardDate = DateTime.Today.AddMonths(-4).AddDays(-15);
            var terminationDate = DateTime.Today.AddMonths(-3).AddDays(-3);

            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.SetTerminationConfigurationForAllGrantTypesAndAllReasons(TerminationAction.Forfeit, TerminationExercisePeriod.Months, 3);
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneMonth, TestData.PerformanceCycleId.OneMonthCycle, awardDate);
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            new ParticipantDetailsProfile(Driver, equityHolder.Id, SecuredPage).Load().Terminate(terminationDate, TermReason.ForCause);

            var awardProfilePage = new GrantDetailsProfile(Driver, awardType, award.Id, SecuredPage).Load();
            Assert.That(awardProfilePage.GrantStatusAsEnum, Is.EqualTo(GrantStatus.Inactive));

            GrantsList.Load();
            GrantsList.FilterReset().FilterByGrantNumber(award.AwardNumber);
            Assert.That(GrantsList.Grid.GetColumnOfEnums<GrantStatus>(GrantsList.Column.GrantStatus).Single(), Is.EqualTo(GrantStatus.Inactive));
        }

        [TestCase(AwardType.RSU, TermReason.Voluntary)]
        [TestCase(AwardType.CPSUM, TermReason.ForCause)]
        [TestCase(AwardType.NQSO, TermReason.DueToDeath)]
        [TestCase(AwardType.RSA, TermReason.DueToDisability)]
        [Priority(2)]
        public void MultiTrancheAccelerationOnTermination_TC45321(AwardType awardType, TermReason termReason)
        {
            var awardDate = DateTime.Today.AddMonths(-30);
            var terminationDate = DateTime.Today.AddMonths(-1);
            var sharesGranted = StaticRandom.GetInt(300, 1000);
            var terminationAction = TerminationAction.Accelerate;

            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create an award
            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, FixtureEntityBin.Plan.Id, TestData.VestingTemplateId.FourYear25, null, awardDate);
            award.AwardNumber = GetNextName();
            award.SetSharesGranted(sharesGranted);
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Open the award profile page and change the termination action to Accelerate
            var grantDetailsPage = new GrantDetailsProfile(Driver, awardType, award.Id, SecuredPage).Reload();
            grantDetailsPage.SelectTerminationAction(termReason, terminationAction);
            grantDetailsPage.Actions.Save();

            // Terminate the participant
            var participantDetailsPage = new ParticipantDetailsProfile(Driver, equityHolder.Id, SecuredPage).Load();
            participantDetailsPage.Terminate(terminationDate, termReason);

            // Open the award profile page and check the number of vested shares
            grantDetailsPage = new GrantDetailsProfile(Driver, awardType, award.Id, SecuredPage).Load();
            Assert.That(grantDetailsPage.SharesGrantedAsDecimal, Is.EqualTo(sharesGranted));
            Assert.That(grantDetailsPage.VestedBalanceAsDecimal, Is.EqualTo(sharesGranted));
            Assert.That(grantDetailsPage.OutstandingSharesAsDecimal, Is.EqualTo(0));
            Assert.That(grantDetailsPage.GrantStatusAsEnum, Is.EqualTo(GrantStatus.Inactive));
        }
    }
}
