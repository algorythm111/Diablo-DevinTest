using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Plans;
using EM.BusinessLogic.Plans.Enums;
using EM.BusinessLogic.Securities;
using EM.Tests.UI.Factory;
using EM.Tests.UI.Flows;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Administration.Participants.Tabs;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.Settings.Plans.Tabs;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;

namespace EM.Tests.UI.Integrations
{
    public class TerminationSettings : BaseDiabloTest
    {
        Security Security;
        StockIncentivePlan Plan;
        PerformanceCycleParameter PerformanceCycleParameter;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            Security = SecurityFactory.CreateSecurity(CompanyId);
            Security.Id = FixtureTemporaryEntities.CreateSecurity(Security);

            Plan = PlanFactory.CreateStockIncentivePlan(CompanyId, Security.Id);
            Plan.Id = FixtureTemporaryEntities.CreatePlan(Plan);

            PerformanceCycleParameter = PlanFactory.PerformanceCycle(Plan.Id, Plan.PlanName);
            PerformanceCycleParameter.Id = FixtureTemporaryEntities.CreatePerformanceCycleParameter(PerformanceCycleParameter);
        }

        // Bug 26919:UX - The 'Accelerate' cancellation action is not working properly for CPSU, PSU and PSS
        // Bug 30710:UX - Vested Shares Change when Terminating and Plan = Continue to Vest
        // Bug 30894:UX - Termination Settings Accelerate method not working properly for CPSU and PSS grants

        [Priority(1)]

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
        [TestCase(26811, AwardType.CPSU, TermReason.ForCause, TerminationAction.Accelerate)]
        [TestCase(26811, AwardType.CPSU, TermReason.Voluntary, TerminationAction.Accelerate)]
        [TestCase(26811, AwardType.CPSU, TermReason.Involuntary, TerminationAction.Accelerate)]
        [TestCase(26811, AwardType.CPSU, TermReason.DueToDeath, TerminationAction.Accelerate)]
        [TestCase(26811, AwardType.CPSU, TermReason.DueToDisability, TerminationAction.Accelerate)]
        [TestCase(26811, AwardType.CPSU, TermReason.DueToRetirement, TerminationAction.Accelerate)]

        [TestCase(26811, AwardType.PSS, TermReason.ForCause, TerminationAction.Accelerate)]
        [TestCase(26811, AwardType.PSS, TermReason.Voluntary, TerminationAction.Accelerate)]
        [TestCase(26811, AwardType.PSS, TermReason.Involuntary, TerminationAction.Accelerate)]
        [TestCase(26811, AwardType.PSS, TermReason.DueToDeath, TerminationAction.Accelerate)]
        [TestCase(26811, AwardType.PSS, TermReason.DueToDisability, TerminationAction.Accelerate)]
        [TestCase(26811, AwardType.PSS, TermReason.DueToRetirement, TerminationAction.Accelerate)]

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
        [TestCase(28955, AwardType.CPSU, TermReason.ForCause, TerminationAction.Accelerate)]
        [TestCase(28955, AwardType.CPSU, TermReason.Voluntary, TerminationAction.Accelerate)]
        [TestCase(28955, AwardType.CPSU, TermReason.Involuntary, TerminationAction.Accelerate)]
        [TestCase(28955, AwardType.CPSU, TermReason.DueToDeath, TerminationAction.Accelerate)]
        [TestCase(28955, AwardType.CPSU, TermReason.DueToDisability, TerminationAction.Accelerate)]
        [TestCase(28955, AwardType.CPSU, TermReason.DueToRetirement, TerminationAction.Accelerate)]

        [TestCase(28955, AwardType.PSS, TermReason.ForCause, TerminationAction.Accelerate)]
        [TestCase(28955, AwardType.PSS, TermReason.Voluntary, TerminationAction.Accelerate)]
        [TestCase(28955, AwardType.PSS, TermReason.Involuntary, TerminationAction.Accelerate)]
        [TestCase(28955, AwardType.PSS, TermReason.DueToDeath, TerminationAction.Accelerate)]
        [TestCase(28955, AwardType.PSS, TermReason.DueToDisability, TerminationAction.Accelerate)]
        [TestCase(28955, AwardType.PSS, TermReason.DueToRetirement, TerminationAction.Accelerate)]

        public void TerminationSettingsTest(int TC, AwardType awardType, TermReason reason, TerminationAction action)
        {
            var grantDate = new DateTime(2015, 8, 1);
            var terminationDate = (action == TerminationAction.ContinueVest) ? new DateTime(2016, 8, 10) : new DateTime(2017, 8, 10);

            // Create participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // define grant
            var grant = new GrantManager(Driver, output, SecuredPage)
            {
                GrantDate = DiabloHelper.Date(grantDate),
                Plan = Plan.PlanName,
                EquityHolderCode = equityHolder.EquityHolderCode,
                VestingTemplate = TestData.VestingTemplateName.FourYear25,
                SharesGranted = (4 * StaticRandom.GetInt(10, 100)).ToString(),
            };

            // define pages
            var participantPage = new ParticipantDetailsProfile(Driver, output, equityHolder.Id.ToString(), SecuredPage);
            var terminationPage = new PlanDetailsTermination(Driver, output, Plan.Id.ToString(), SecuredPage);

            // Edit plan settings
            var cfg = terminationPage.Load().GetConfig(awardType);
            cfg.Set(reason, action);
            PlanDetailsActions.Save();

            // Create and activate grant, terminate participant, open grant
            grant.Create(awardType).ActivateAndOpen();
            participantPage.Load().Terminate(terminationDate, reason);
            var page = grant.Open();

            switch (action)
            {
                case TerminationAction.Accelerate:
                    Assert.AreEqual(grant.SharesGrantedAsInt, page.VestedBalanceAsInt);
                    Assert.AreEqual(0, page.CancelledSharesAsInt);
                    break;
                case TerminationAction.ContinueVest:
                    Assert.AreEqual(grant.SharesGrantedAsInt / 2, page.VestedBalanceAsInt);
                    Assert.AreEqual(0, page.CancelledSharesAsInt);
                    break;
                case TerminationAction.Forfeit:
                    var expected = grant.SharesGrantedAsInt / 2;
                    Assert.AreEqual(expected, page.VestedBalanceAsInt);
                    Assert.AreEqual(expected, page.CancelledSharesAsInt);
                    break;
            }
        }
    }
}