using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Plans;
using EM.BusinessLogic.Plans.Enums;
using EM.BusinessLogic.Securities;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.Model.Diablo.Administration.Participants.Tabs;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.Settings.Plans.Tabs;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using EM.Tests.Core;
using EM.Tests.Core.Enums;
using EM.Tests.Core.Factory;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Settings.Plans
{
    [TestFixture(TermReason.ForCause)]
    [TestFixture(TermReason.Voluntary)]
    [TestFixture(TermReason.Involuntary)]
    [TestFixture(TermReason.DueToDeath)]
    [TestFixture(TermReason.DueToDisability)]
    [TestFixture(TermReason.DueToRetirement)]
    [Category(TestCategory.TakesLongTime)]
    public class TerminationSettings : BaseDiabloTest
    {
        private Security security;
        private StockIncentivePlan plan;
        private PerformanceCycleParameter performanceCycleParameter;
        private PlanDetailsTermination planDetailsTermination;
        private readonly TermReason reason;

        public TerminationSettings(TermReason reason)
        {
            this.reason = reason;
        }

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            security = SecurityFactory.CreateSecurity(CompanyId);
            security.Id = FixtureTemporaryEntities.CreateSecurity(security);

            plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id);
            plan.Id = FixtureTemporaryEntities.CreatePlan(plan);

            performanceCycleParameter = PerformanceCycleFactory.PerformanceCycle(plan.Id, plan.PlanName);
            performanceCycleParameter.Id = FixtureTemporaryEntities.CreatePerformanceCycleParameter(performanceCycleParameter);

            planDetailsTermination = new PlanDetailsTermination(Driver, plan.Id.ToString(), SecuredPage);
        }

        // Bug 26919:UX - The 'Accelerate' cancellation action is not working properly for CPSU, PSU and PSS
        // Bug 30710:UX - Vested Shares Change when Terminating and Plan = Continue to Vest
        // Bug 30894:UX - Termination Settings Accelerate method not working properly for CPSU and PSS grants

        [Priority(1)]
        /*
        // Forfeit
        [TestCase(26810, AwardType.RSA, TermReason.ForCause, TerminationAction.Forfeit)]
        [TestCase(26810, AwardType.RSA, TermReason.Voluntary, TerminationAction.Forfeit)]
        [TestCase(26810, AwardType.RSA, TermReason.Involuntary, TerminationAction.Forfeit)]
        [TestCase(26810, AwardType.RSA, TermReason.DueToDeath, TerminationAction.Forfeit)]
        [TestCase(26810, AwardType.RSA, TermReason.DueToDisability, TerminationAction.Forfeit)]
        [TestCase(26810, AwardType.RSA, TermReason.DueToRetirement, TerminationAction.Forfeit)]

        [TestCase(26810, AwardType.CPSUM, TermReason.ForCause, TerminationAction.Forfeit)]
        [TestCase(26810, AwardType.CPSUM, TermReason.Voluntary, TerminationAction.Forfeit)]
        [TestCase(26810, AwardType.CPSUM, TermReason.Involuntary, TerminationAction.Forfeit)]
        [TestCase(26810, AwardType.CPSUM, TermReason.DueToDeath, TerminationAction.Forfeit)]
        [TestCase(26810, AwardType.CPSUM, TermReason.DueToDisability, TerminationAction.Forfeit)]
        [TestCase(26810, AwardType.CPSUM, TermReason.DueToRetirement, TerminationAction.Forfeit)]

        [TestCase(26810, AwardType.CRSU, TermReason.ForCause, TerminationAction.Forfeit)]
        [TestCase(26810, AwardType.CRSU, TermReason.Voluntary, TerminationAction.Forfeit)]
        [TestCase(26810, AwardType.CRSU, TermReason.Involuntary, TerminationAction.Forfeit)]
        [TestCase(26810, AwardType.CRSU, TermReason.DueToDeath, TerminationAction.Forfeit)]
        [TestCase(26810, AwardType.CRSU, TermReason.DueToDisability, TerminationAction.Forfeit)]
        [TestCase(26810, AwardType.CRSU, TermReason.DueToRetirement, TerminationAction.Forfeit)]

        [TestCase(26810, AwardType.RSP, TermReason.ForCause, TerminationAction.Forfeit)]
        [TestCase(26810, AwardType.RSP, TermReason.Voluntary, TerminationAction.Forfeit)]
        [TestCase(26810, AwardType.RSP, TermReason.Involuntary, TerminationAction.Forfeit)]
        [TestCase(26810, AwardType.RSP, TermReason.DueToDeath, TerminationAction.Forfeit)]
        [TestCase(26810, AwardType.RSP, TermReason.DueToDisability, TerminationAction.Forfeit)]
        [TestCase(26810, AwardType.RSP, TermReason.DueToRetirement, TerminationAction.Forfeit)]

        [TestCase(26810, AwardType.PSSM, TermReason.ForCause, TerminationAction.Forfeit)]
        [TestCase(26810, AwardType.PSSM, TermReason.Voluntary, TerminationAction.Forfeit)]
        [TestCase(26810, AwardType.PSSM, TermReason.Involuntary, TerminationAction.Forfeit)]
        [TestCase(26810, AwardType.PSSM, TermReason.DueToDeath, TerminationAction.Forfeit)]
        [TestCase(26810, AwardType.PSSM, TermReason.DueToDisability, TerminationAction.Forfeit)]
        [TestCase(26810, AwardType.PSSM, TermReason.DueToRetirement, TerminationAction.Forfeit)]

        [TestCase(26810, AwardType.PSUM, TermReason.ForCause, TerminationAction.Forfeit)]
        [TestCase(26810, AwardType.PSUM, TermReason.Voluntary, TerminationAction.Forfeit)]
        [TestCase(26810, AwardType.PSUM, TermReason.Involuntary, TerminationAction.Forfeit)]
        [TestCase(26810, AwardType.PSUM, TermReason.DueToDeath, TerminationAction.Forfeit)]
        [TestCase(26810, AwardType.PSUM, TermReason.DueToDisability, TerminationAction.Forfeit)]
        [TestCase(26810, AwardType.PSUM, TermReason.DueToRetirement, TerminationAction.Forfeit)]

        [TestCase(26810, AwardType.RSU, TermReason.ForCause, TerminationAction.Forfeit)]
        [TestCase(26810, AwardType.RSU, TermReason.Voluntary, TerminationAction.Forfeit)]
        [TestCase(26810, AwardType.RSU, TermReason.Involuntary, TerminationAction.Forfeit)]
        [TestCase(26810, AwardType.RSU, TermReason.DueToDeath, TerminationAction.Forfeit)]
        [TestCase(26810, AwardType.RSU, TermReason.DueToDisability, TerminationAction.Forfeit)]
        [TestCase(26810, AwardType.RSU, TermReason.DueToRetirement, TerminationAction.Forfeit)]

        // Accelerate
        [TestCase(26811, AwardType.CPSUM, TermReason.ForCause, TerminationAction.Accelerate)]
        [TestCase(26811, AwardType.CPSUM, TermReason.Voluntary, TerminationAction.Accelerate)]
        [TestCase(26811, AwardType.CPSUM, TermReason.Involuntary, TerminationAction.Accelerate)]
        [TestCase(26811, AwardType.CPSUM, TermReason.DueToDeath, TerminationAction.Accelerate)]
        [TestCase(26811, AwardType.CPSUM, TermReason.DueToDisability, TerminationAction.Accelerate)]
        [TestCase(26811, AwardType.CPSUM, TermReason.DueToRetirement, TerminationAction.Accelerate)]

        [TestCase(26811, AwardType.PSSM, TermReason.ForCause, TerminationAction.Accelerate)]
        [TestCase(26811, AwardType.PSSM, TermReason.Voluntary, TerminationAction.Accelerate)]
        [TestCase(26811, AwardType.PSSM, TermReason.Involuntary, TerminationAction.Accelerate)]
        [TestCase(26811, AwardType.PSSM, TermReason.DueToDeath, TerminationAction.Accelerate)]
        [TestCase(26811, AwardType.PSSM, TermReason.DueToDisability, TerminationAction.Accelerate)]
        [TestCase(26811, AwardType.PSSM, TermReason.DueToRetirement, TerminationAction.Accelerate)]

        [TestCase(26811, AwardType.RSA, TermReason.ForCause, TerminationAction.Accelerate)]
        [TestCase(26811, AwardType.RSA, TermReason.Voluntary, TerminationAction.Accelerate)]
        [TestCase(26811, AwardType.RSA, TermReason.Involuntary, TerminationAction.Accelerate)]
        [TestCase(26811, AwardType.RSA, TermReason.DueToDeath, TerminationAction.Accelerate)]
        [TestCase(26811, AwardType.RSA, TermReason.DueToDisability, TerminationAction.Accelerate)]
        [TestCase(26811, AwardType.RSA, TermReason.DueToRetirement, TerminationAction.Accelerate)]

        [TestCase(26811, AwardType.CRSU, TermReason.ForCause, TerminationAction.Accelerate)]
        [TestCase(26811, AwardType.CRSU, TermReason.Voluntary, TerminationAction.Accelerate)]
        [TestCase(26811, AwardType.CRSU, TermReason.Involuntary, TerminationAction.Accelerate)]
        [TestCase(26811, AwardType.CRSU, TermReason.DueToDeath, TerminationAction.Accelerate)]
        [TestCase(26811, AwardType.CRSU, TermReason.DueToDisability, TerminationAction.Accelerate)]
        [TestCase(26811, AwardType.CRSU, TermReason.DueToRetirement, TerminationAction.Accelerate)]

        [TestCase(26811, AwardType.RSP, TermReason.ForCause, TerminationAction.Accelerate)]
        [TestCase(26811, AwardType.RSP, TermReason.Voluntary, TerminationAction.Accelerate)]
        [TestCase(26811, AwardType.RSP, TermReason.Involuntary, TerminationAction.Accelerate)]
        [TestCase(26811, AwardType.RSP, TermReason.DueToDeath, TerminationAction.Accelerate)]
        [TestCase(26811, AwardType.RSP, TermReason.DueToDisability, TerminationAction.Accelerate)]
        [TestCase(26811, AwardType.RSP, TermReason.DueToRetirement, TerminationAction.Accelerate)]

        [TestCase(26811, AwardType.RSU, TermReason.ForCause, TerminationAction.Accelerate)]
        [TestCase(26811, AwardType.RSU, TermReason.Voluntary, TerminationAction.Accelerate)]
        [TestCase(26811, AwardType.RSU, TermReason.Involuntary, TerminationAction.Accelerate)]
        [TestCase(26811, AwardType.RSU, TermReason.DueToDeath, TerminationAction.Accelerate)]
        [TestCase(26811, AwardType.RSU, TermReason.DueToDisability, TerminationAction.Accelerate)]
        [TestCase(26811, AwardType.RSU, TermReason.DueToRetirement, TerminationAction.Accelerate)]

        // ContinueVest
        [TestCase(26812, AwardType.RSA, TermReason.ForCause, TerminationAction.ContinueVest)]
        [TestCase(26812, AwardType.RSA, TermReason.Voluntary, TerminationAction.ContinueVest)]
        [TestCase(26812, AwardType.RSA, TermReason.Involuntary, TerminationAction.ContinueVest)]
        [TestCase(26812, AwardType.RSA, TermReason.DueToDeath, TerminationAction.ContinueVest)]
        [TestCase(26812, AwardType.RSA, TermReason.DueToDisability, TerminationAction.ContinueVest)]
        [TestCase(26812, AwardType.RSA, TermReason.DueToRetirement, TerminationAction.ContinueVest)]

        [TestCase(26812, AwardType.CRSU, TermReason.ForCause, TerminationAction.ContinueVest)]
        [TestCase(26812, AwardType.CRSU, TermReason.Voluntary, TerminationAction.ContinueVest)]
        [TestCase(26812, AwardType.CRSU, TermReason.Involuntary, TerminationAction.ContinueVest)]
        [TestCase(26812, AwardType.CRSU, TermReason.DueToDeath, TerminationAction.ContinueVest)]
        [TestCase(26812, AwardType.CRSU, TermReason.DueToDisability, TerminationAction.ContinueVest)]
        [TestCase(26812, AwardType.CRSU, TermReason.DueToRetirement, TerminationAction.ContinueVest)]

        [TestCase(26812, AwardType.RSP, TermReason.ForCause, TerminationAction.ContinueVest)]
        [TestCase(26812, AwardType.RSP, TermReason.Voluntary, TerminationAction.ContinueVest)]
        [TestCase(26812, AwardType.RSP, TermReason.Involuntary, TerminationAction.ContinueVest)]
        [TestCase(26812, AwardType.RSP, TermReason.DueToDeath, TerminationAction.ContinueVest)]
        [TestCase(26812, AwardType.RSP, TermReason.DueToDisability, TerminationAction.ContinueVest)]
        [TestCase(26812, AwardType.RSP, TermReason.DueToRetirement, TerminationAction.ContinueVest)]

        [TestCase(26812, AwardType.RSU, TermReason.ForCause, TerminationAction.ContinueVest)]
        [TestCase(26812, AwardType.RSU, TermReason.Voluntary, TerminationAction.ContinueVest)]
        [TestCase(26812, AwardType.RSU, TermReason.Involuntary, TerminationAction.ContinueVest)]
        [TestCase(26812, AwardType.RSU, TermReason.DueToDeath, TerminationAction.ContinueVest)]
        [TestCase(26812, AwardType.RSU, TermReason.DueToDisability, TerminationAction.ContinueVest)]
        [TestCase(26812, AwardType.RSU, TermReason.DueToRetirement, TerminationAction.ContinueVest)]

        // Accelerate performance
        [TestCase(28955, AwardType.PSUM, TermReason.ForCause, TerminationAction.Accelerate)]
        [TestCase(28955, AwardType.PSUM, TermReason.Voluntary, TerminationAction.Accelerate)]
        [TestCase(28955, AwardType.PSUM, TermReason.Involuntary, TerminationAction.Accelerate)]
        [TestCase(28955, AwardType.PSUM, TermReason.DueToDeath, TerminationAction.Accelerate)]
        [TestCase(28955, AwardType.PSUM, TermReason.DueToDisability, TerminationAction.Accelerate)]
        [TestCase(28955, AwardType.PSUM, TermReason.DueToRetirement, TerminationAction.Accelerate)]

        // Accelerate performance
        [TestCase(28955, AwardType.CPSUM, TermReason.ForCause, TerminationAction.Accelerate)]
        [TestCase(28955, AwardType.CPSUM, TermReason.Voluntary, TerminationAction.Accelerate)]
        [TestCase(28955, AwardType.CPSUM, TermReason.Involuntary, TerminationAction.Accelerate)]
        [TestCase(28955, AwardType.CPSUM, TermReason.DueToDeath, TerminationAction.Accelerate)]
        [TestCase(28955, AwardType.CPSUM, TermReason.DueToDisability, TerminationAction.Accelerate)]
        [TestCase(28955, AwardType.CPSUM, TermReason.DueToRetirement, TerminationAction.Accelerate)]

        [TestCase(28955, AwardType.PSSM, TermReason.ForCause, TerminationAction.Accelerate)]
        [TestCase(28955, AwardType.PSSM, TermReason.Voluntary, TerminationAction.Accelerate)]
        [TestCase(28955, AwardType.PSSM, TermReason.Involuntary, TerminationAction.Accelerate)]
        [TestCase(28955, AwardType.PSSM, TermReason.DueToDeath, TerminationAction.Accelerate)]
        [TestCase(28955, AwardType.PSSM, TermReason.DueToDisability, TerminationAction.Accelerate)]
        [TestCase(28955, AwardType.PSSM, TermReason.DueToRetirement, TerminationAction.Accelerate)]
        */

        [TestCase(26810, AwardType.RSA, TerminationAction.Forfeit)]
        [TestCase(26810, AwardType.CPSUM, TerminationAction.Forfeit)]
        [TestCase(26810, AwardType.CRSU, TerminationAction.Forfeit)]
        [TestCase(26810, AwardType.RSP, TerminationAction.Forfeit)]
        [TestCase(26810, AwardType.PSSM, TerminationAction.Forfeit)]
        [TestCase(26810, AwardType.PSUM, TerminationAction.Forfeit)]
        [TestCase(26810, AwardType.RSU, TerminationAction.Forfeit)]
        [TestCase(26811, AwardType.CPSUM, TerminationAction.Accelerate)]
        [TestCase(26811, AwardType.PSSM, TerminationAction.Accelerate)]
        [TestCase(26811, AwardType.RSA, TerminationAction.Accelerate)]
        [TestCase(26811, AwardType.CRSU, TerminationAction.Accelerate)]
        [TestCase(26811, AwardType.RSP, TerminationAction.Accelerate)]
        [TestCase(26811, AwardType.RSU, TerminationAction.Accelerate)]
        [TestCase(26812, AwardType.RSA, TerminationAction.ContinueVest)]
        [TestCase(26812, AwardType.CRSU, TerminationAction.ContinueVest)]
        [TestCase(26812, AwardType.RSP, TerminationAction.ContinueVest)]
        [TestCase(26812, AwardType.RSU, TerminationAction.ContinueVest)]
        [TestCase(28955, AwardType.PSUM, TerminationAction.Accelerate)]
        [TestCase(28955, AwardType.CPSUM, TerminationAction.Accelerate)]
        [TestCase(28955, AwardType.PSSM, TerminationAction.Accelerate)]
        public void TerminationSettingsTest(int TC, AwardType awardType, TerminationAction action)
        {
            var grantDate = DateTime.Today.AddYears(-2).AddMonths(-1);
            var shares = 4 * StaticRandom.GetInt(10, 100);
            var terminationDate = DateTime.Today;

            // Create participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Edit plan settings
            var cfg = planDetailsTermination.Load().GetConfig(awardType);
            cfg.Set(reason, action);
            PlanDetailsActions.Save();

            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, TestData.VestingTemplateId.FourYear25, performanceCycleParameter.Id, grantDate);
            award.SetSharesGranted(shares);
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            var participantDetailsProfile = new ParticipantDetailsProfile(Driver, equityHolder.Id, SecuredPage);
            var grantDetailsProfile = new GrantDetailsProfile(Driver, award.AwardType, award.Id, SecuredPage);

            participantDetailsProfile.Load();
            participantDetailsProfile.Terminate(terminationDate, reason);
            grantDetailsProfile.Load();

            switch (action)
            {
                case TerminationAction.Accelerate:
                    Assert.That(grantDetailsProfile.VestedBalanceAsDecimal, Is.EqualTo(shares));
                    Assert.That(grantDetailsProfile.CancelledSharesAsDecimal, Is.Zero);
                    break;
                case TerminationAction.ContinueVest:
                    Assert.That(grantDetailsProfile.VestedBalanceAsDecimal, Is.EqualTo(shares / 2));
                    Assert.That(grantDetailsProfile.CancelledSharesAsDecimal, Is.Zero);
                    break;
                case TerminationAction.Forfeit:
                    var expected = shares / 2;
                    Assert.That(grantDetailsProfile.VestedBalanceAsDecimal, Is.EqualTo(expected));
                    Assert.That(grantDetailsProfile.CancelledSharesAsDecimal, Is.EqualTo(expected));
                    break;
                default: throw new InvalidOperationException();
            }
        }
    }
}