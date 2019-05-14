using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Awards.Helpers;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Plans;
using EM.BusinessLogic.Plans.Enums;
using EM.Entities.Equityholders;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.Model.Diablo.Administration.Participants.Tabs;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.Settings.Plans.Tabs;
using EM.Tests.UI.TestBase;
using EM.Utilities.Extensions;
using NUnit.Framework;
using OpenQA.Selenium.Support.UI;
using System;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Enums;
using EM.Tests.Core.Extensions;
using EM.Tests.Core.Factory;
using static EM.Tests.UI.Model.Diablo.Settings.Plans.Tabs.PlanDetailsTermination;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Admin.Participants
{
    public class ParticipantTerminate : BaseDiabloTest
    {
        private StockIncentivePlan plan;
        private EquityHolder equityHolder;
        private ParticipantDetailsProfile participantDetailsProfile;

        [SetUp]
        public void SetUp()
        {
            plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            foreach (var terminationConfigurations in plan.TerminationConfigurations)
                foreach (var terminationConfiguration in terminationConfigurations.TerminationConfigurations)
                {
                    terminationConfiguration.TerminationAction = TerminationAction.Forfeit;
                    terminationConfiguration.TerminationExercisePeriod = TerminationExercisePeriod.Days;
                    terminationConfiguration.TerminationExercisePeriodUnits = 0;
                }
            plan.PlanName = GetNextName();
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            participantDetailsProfile = new ParticipantDetailsProfile(Driver, equityHolder.Id, SecuredPage);
        }

        [TestCase(20481, new[] { AwardType.RSU, AwardType.RSA })]
        [TestCase(20482, new[] { AwardType.RSU, AwardType.RSA, AwardType.ISO, AwardType.NQSO })]
        [Priority(1)]
        public void EmployeeTerminatesCancelsGrantsUnTerminatesGrantsActive(int TC, AwardType[] awardTypes)
        {
            var awards = awardTypes.Select(x => CreateAward(x)).ToList();

            // Terminate participant
            participantDetailsProfile.Load();
            participantDetailsProfile.Terminate();

            foreach (var award in awards)
            {
                var grantDetailsProfile = new GrantDetailsProfile(Driver, award.AwardType, award.Id, SecuredPage);
                grantDetailsProfile.Load();
                Assert.That(grantDetailsProfile.GrantStatusAsEnum, Is.EqualTo(GrantStatus.Inactive), $"{award.AwardType}: Invalid grant status");
                Assert.That(grantDetailsProfile.VestedBalanceAsDecimal, Is.GreaterThan(0), $"{award.AwardType}: Some Shares must be Vested");
            }

            // Unterminate participant
            participantDetailsProfile.Load();
            var historyModal = participantDetailsProfile.OpenStatusHistory();
            foreach (var record in historyModal.Items)
            {
                if (record.DeleteEnabled) record.Delete();
            }
            historyModal.Save();
            ParticipantDetailsActions.Save();

            foreach (var award in awards)
            {
                var grantDetailsProfile = new GrantDetailsProfile(Driver, award.AwardType, award.Id, SecuredPage);
                grantDetailsProfile.Load();
                Assert.That(grantDetailsProfile.GrantStatusAsEnum, Is.EqualTo(GrantStatus.Active), $"{award.AwardType}: Invalid grant status");
            }
        }

        [Test]
        [Priority(1)]
        public void EmployeeTerminatedCancelsGrantsAtDate_TC20483()
        {
            var terminationDate = DateTime.Today.AddDays(-1);

            var awards = new IAward[]
            {
                CreateAward(AwardType.RSU),
                CreateAward(AwardType.RSA),
                CreateAward(AwardType.ISO),
                CreateAward(AwardType.NQSO),
            };

            participantDetailsProfile.Load();
            participantDetailsProfile.Terminate(terminationDate, TermReason.Voluntary);

            foreach (var grant in awards)
            {
                var grantDetailsCancellations = new GrantDetailsCancellations(Driver, grant.AwardType.GetDescription(), grant.Id.ToString(), SecuredPage);
                grantDetailsCancellations.Load();
                Assert.That(grantDetailsCancellations.Items.Select(i => i.CancellationDateAsDateTime), Is.All.EqualTo(terminationDate));
            }
        }

        private IAward CreateAward(AwardType awardType)
        {
            var sharesGranted = 4 * StaticRandom.GetInt(10, 100);
            var grantDate = DateTime.Today.AddYears(-2);
            var vestingTemplate = TestData.VestingTemplateId.FourYear25;

            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, vestingTemplate, null, grantDate);
            award.SetSharesGranted(sharesGranted);
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            return award;
        }

        [Test]
        [Priority(1)]
        public void ParticipantTermination_TC27570()
        {
            var grantDate = DateTime.Now.AddYears(-2).AddDays(-1);
            var securityId = TestData.SecurityId.OptionShares;

            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, securityId);
            plan.PlanName = GetNextName();
            plan.Id = TestTemporaryEntities.CreatePlan(plan);
            var planDetailsTermination = new PlanDetailsTermination(Driver, plan.Id.ToString(), SecuredPage);

            // Plan Provision Overrides Termination Voluntary Term Action Accelerate Months 6. Involuntary 4 months. For Cause 5 days 
            var cfg = planDetailsTermination.Load().GetConfig(AwardType.NQSO);
            cfg.Set(TermReason.Voluntary, TerminationAction.Accelerate);
            var ex = (ExercisableTerminationConfig)cfg;
            ex.EnterVoluntaryPeriodNumber("6").SelectVoluntaryPeriodType("Months");
            PlanDetailsActions.Save();

            // Grant NQSO to this participant, be sure it is in the past and that there are shares vested and exercisable (note the amount exercisable).
            var award = AwardFactory.CreateNQSO(equityHolder.Id, plan.Id, TestData.VestingTemplateId.FourYear25, grantDate);
            award.AwardNumber = GetNextName();
            award.SharesGranted = 1000;
            award.GrantPrice = 1;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            var grantDetailsProfile = new GrantDetailsProfile(Driver, award.AwardType, award.Id, SecuredPage);

            grantDetailsProfile.Load();
            Assert.That(grantDetailsProfile.VestedBalanceAsDecimal, Is.EqualTo(award.SharesGranted / 2));
            Assert.That(grantDetailsProfile.ExercisableSharesAsDecimal, Is.EqualTo(award.SharesGranted / 2));
            Assert.That(grantDetailsProfile.SharesGrantedAsDecimal, Is.EqualTo(award.SharesGranted));

            // Participant > Term the Participant on the Grant Date Term reason Voluntary
            // Grant >Exercise Expiration date should be 6 months from the termination date/grant date.
            // Shares should still show as vested and exercisable. 
            participantDetailsProfile.Load();
            participantDetailsProfile.Terminate(DateTime.Today.AddMonths(-6).AddDays(1), TermReason.Voluntary);
            grantDetailsProfile.Load();
            Assert.That(grantDetailsProfile.VestedBalanceAsDecimal, Is.EqualTo(award.SharesGranted));
            Assert.That(grantDetailsProfile.ExercisableSharesAsDecimal, Is.EqualTo(award.SharesGranted));
            Assert.That(grantDetailsProfile.SharesGrantedAsDecimal, Is.EqualTo(award.SharesGranted));

            // Participant > Delete the termination 
            // Grant Note that Shares Exercisable should return to what they were prior to the termination.
            participantDetailsProfile.Load();
            var historyModal = participantDetailsProfile.OpenStatusHistory();
            foreach (var record in historyModal.Items)
            {
                if (record.DeleteEnabled) record.Delete();
            }
            historyModal.Save();
            grantDetailsProfile.Actions.Save();
            grantDetailsProfile.Reload();
            Assert.That(grantDetailsProfile.VestedBalanceAsDecimal, Is.EqualTo(award.SharesGranted / 2));
            Assert.That(grantDetailsProfile.ExercisableSharesAsDecimal, Is.EqualTo(award.SharesGranted / 2));
            Assert.That(grantDetailsProfile.SharesGrantedAsDecimal, Is.EqualTo(award.SharesGranted));
        }

        [TestCase(TerminationAction.Accelerate)]
        [TestCase(TerminationAction.ContinueVest)]
        [TestCase(TerminationAction.Forfeit)]
        public void TerminationWithDeuOnGrantDate(TerminationAction terminationAction)
        {
            var awardDate = DateTime.SpecifyKind(DateTime.Today.AddYears(-2), DateTimeKind.Unspecified);

            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.PlanName = GetNextName();
            plan.SetDividendEquivalentConfiguration(AwardType.RSU, DividendEquivalentType.EitherCashOrStock, DividendEquivalentVestingMethod.EntireSchedule);
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            var award = AwardFactory.CreateRSU(equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneYear, awardDate);
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            award.SetTerminationOverride(TerminationType.Voluntary, terminationAction, TerminationExercisePeriod.Days, 0);
            ApiClient.UpdateAward(award);

            NewDividend.Load();
            var preview = NewDividend.CreateCashDeu(GetNextName(), awardDate.AddDays(10), awardDate.AddDays(10), 1, false);
            preview.ProcessAward(award.AwardNumber);

            try
            {
                participantDetailsProfile.Load().Terminate(awardDate, TermReason.Voluntary);
            }
            catch (LoadableComponentException)
            {
                if (terminationAction == TerminationAction.Accelerate)
                    Assert.Inconclusive("Bug 36080: Unable to terminate a participant with accelerated DEU on the grant date");
                else
                    throw;
            }
        }

        [Test]
        [Priority(1)]
        public void UpdatingLastmoduseridOnTermination_TC36081()
        {
            var eqhDataBeforeTermination = Db.Database.EMS_EQUITYHOLDER_DATA.Where(d => d.EQUITYHOLDERID == equityHolder.Id).ToList();
            Assert.That(eqhDataBeforeTermination, Is.Not.Empty.And.All.Matches<EMS_EQUITYHOLDER_DATA>(d => d.LASTMODUSERID != null && d.LASTMODUSERID != 0));

            participantDetailsProfile.Load().Terminate();
            var eqhDataAfterTermination = Db.Database.EMS_EQUITYHOLDER_DATA.Where(d => d.EQUITYHOLDERID == equityHolder.Id).ToList();
            Assert.That(eqhDataAfterTermination, Is.Not.Empty.And.All.Matches<EMS_EQUITYHOLDER_DATA>(d => d.LASTMODUSERID != null && d.LASTMODUSERID != 0));
        }

        [TestCase(TermReason.ForCause)]
        [TestCase(TermReason.Voluntary)]
        [TestCase(TermReason.Involuntary)]
        [TestCase(TermReason.DueToDeath)]
        [TestCase(TermReason.DueToDisability)]
        [TestCase(TermReason.DueToRetirement)]
        [Priority(1)]
        public void ParticipantTerminateCheckRecord_TC36081(TermReason termReason)
        {
            var eqhDataBeforeTermination = Db.Database.EMS_EQUITYHOLDER_DATA.Where(x => x.EQUITYHOLDERID == equityHolder.Id).ToList();
            Assert.That(eqhDataBeforeTermination.Select(x => x.LASTMODUSERID), Is.Not.Empty.And.All.Not.Null.And.All.GreaterThan(0));
            Assert.That(eqhDataBeforeTermination.OrderBy(x => x.ASOFDATE).Last().STATUSCODE, Is.EqualTo("A"));

            participantDetailsProfile.Load().Terminate(DateTime.Today, termReason);

            var eqhDataAfterTermination = Db.Database.EMS_EQUITYHOLDER_DATA.Where(x => x.EQUITYHOLDERID == equityHolder.Id).ToList();
            Assert.That(eqhDataAfterTermination.Select(x => x.LASTMODUSERID), Is.Not.Empty.And.All.Not.Null.And.All.GreaterThan(0));
            Assert.That(eqhDataAfterTermination.OrderBy(x => x.ASOFDATE).Last().STATUSCODE, Is.EqualTo("T"));
        }
    }
}
