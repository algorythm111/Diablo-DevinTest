using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Awards.Helpers;
using EM.BusinessLogic.Plans.Enums;
using EM.BusinessLogic.Taxes.Enums;
using EM.BusinessLogic.Transactions.Enums;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.Model.Diablo.Administration.Participants.Tabs;
using EM.Tests.UI.Model.Diablo.Settings.Plans.Tabs;
using EM.Tests.UI.TestBase;
using EM.Utilities.Extensions;
using NUnit.Framework;
using System;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Enums;
using EM.Tests.Core.Extensions;
using EM.Tests.Core.Factory;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Admin.Grants
{
    //[Category(TestCategory.TakesLongTime)]
    public class TerminationSettings : BaseDiabloTest
    {
        [TestCase(20193, AwardType.CSAR, TermReason.ForCause, TerminationAction.Accelerate, TerminationExercisePeriod.Days, 6)]
        [TestCase(20224, AwardType.ISO, TermReason.Voluntary, TerminationAction.Forfeit, TerminationExercisePeriod.Months, 7)]
        [TestCase(20250, AwardType.NQSO, TermReason.Involuntary, TerminationAction.ContinueVest, TerminationExercisePeriod.Months, 6)]
        [TestCase(20277, AwardType.PNQ, TermReason.DueToDeath, TerminationAction.Accelerate, TerminationExercisePeriod.Days, 6)]
        [TestCase(20282, AwardType.PNQ, TermReason.DueToDisability, TerminationAction.ContinueVest, TerminationExercisePeriod.Months, 6)]
        [TestCase(20288, AwardType.PNQ, TermReason.DueToRetirement, TerminationAction.Forfeit, TerminationExercisePeriod.Months, 7)]
        [TestCase(20292, AwardType.SSAR, TermReason.ForCause, TerminationAction.Forfeit, TerminationExercisePeriod.Months, 7)]
        [TestCase(20317, AwardType.RSA, TermReason.Voluntary, TerminationAction.Accelerate, null, null)]
        [TestCase(20346, AwardType.RSP, TermReason.Involuntary, TerminationAction.ContinueVest, null, null)]
        [TestCase(20376, AwardType.RSU, TermReason.DueToDeath, TerminationAction.Forfeit, null, null)]
        [TestCase(20401, AwardType.PSUM, TermReason.DueToDisability, TerminationAction.Accelerate, null, null)]
        [TestCase(20406, AwardType.PSUM, TermReason.DueToRetirement, TerminationAction.ContinueVest, null, null)]
        [TestCase(20387, AwardType.PSUM, TermReason.ForCause, TerminationAction.ProrateWithContinueVest, null, null)]
        [TestCase(20392, AwardType.PSUM, TermReason.Voluntary, TerminationAction.Forfeit, null, null)]
        [TestCase(20417, AwardType.PSSM, TermReason.Involuntary, TerminationAction.Accelerate, null, null)]
        [TestCase(20446, AwardType.CRSU, TermReason.DueToDeath, TerminationAction.ContinueVest, null, null)]
        [TestCase(20476, AwardType.CPSUM, TermReason.DueToDisability, TerminationAction.Forfeit, null, null)]
        [Priority(1)]
        public void PlanTerminationSettings(int tc, AwardType awardType, TermReason termReason, TerminationAction terminationAction, TerminationExercisePeriod? period, int? units)
        {
            var awardDate = DateTime.SpecifyKind(DateTime.Today.AddDays(-3).AddMonths(-6), DateTimeKind.Unspecified);
            var terminationDate = DateTime.Today.AddDays(-3);
            var sharesGranted = 200;
            var withExercisePeriod = units != null;

            // Create a plan
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.PlanName = GetNextName();
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            // Open the termination tab in plan settings and change the termination action
            new PlanDetailsGeneral(Driver, plan.Id.ToString(), SecuredPage).Load();
            var terminationPage = PlanDetailsTabBar.OpenTermination();
            if (withExercisePeriod)
                terminationPage.GetConfig(awardType.StripPerformanceAwardType()).Set(termReason, terminationAction, period.Value, units.Value);
            else
                terminationPage.GetConfig(awardType.StripPerformanceAwardType()).Set(termReason, terminationAction);
            PlanDetailsActions.Save();

            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create an award
            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneYear, null, awardDate);
            award.AwardNumber = GetNextName();
            award.SetSharesGranted(sharesGranted);
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Terminate the participant
            var participantDetailsPage = new ParticipantDetailsProfile(Driver, equityHolder.Id, SecuredPage).Load();
            participantDetailsPage.Terminate(terminationDate, termReason);

            // Open the award profile page and check the number of vested shares, grant status and expiration date
            var expectedSharesVested = terminationAction == TerminationAction.Accelerate ? sharesGranted : 0;
            var expectedAwardStatus = terminationAction == TerminationAction.ContinueVest || terminationAction == TerminationAction.ProrateWithContinueVest || awardType.IsOptionGrant() && terminationAction == TerminationAction.Accelerate ? GrantStatus.Active : GrantStatus.Inactive;
            var grantDetailsPage = new GrantDetailsProfile(Driver, awardType.GetDescription(), award.Id.ToString(), SecuredPage).Load();
            Assert.That(grantDetailsPage.VestedBalanceAsDecimal, Is.EqualTo(expectedSharesVested));
            Assert.That(grantDetailsPage.GrantStatusAsEnum, Is.EqualTo(expectedAwardStatus));
            DateTime? exerciseExpirationDate = null;
            if (withExercisePeriod)
            {
                if (terminationAction == TerminationAction.ContinueVest)
                {
                    exerciseExpirationDate = period == TerminationExercisePeriod.Days ? award.VestingStopDate.Value.AddDays(units.Value) : award.VestingStopDate.Value.AddMonths(units.Value);
                    Assert.That(grantDetailsPage.ExerciseExpirationDate, Is.Empty);
                }
                else
                {
                    var expectedExerciseExpirationDate = period == TerminationExercisePeriod.Days ? terminationDate.AddDays(units.Value) : terminationDate.AddMonths(units.Value);
                    Assert.That(grantDetailsPage.ExerciseExpirationDateAsDateTime, Is.InRange(expectedExerciseExpirationDate.AddDays(-1), expectedExerciseExpirationDate.AddDays(1)));
                    exerciseExpirationDate = grantDetailsPage.ExerciseExpirationDateAsDateTime;
                    // TODO: Expiration Date is sometimes one day off. For example, 06/30/2018 + 7 months = 01/31/2019.
                }
            }

            // Open the Vesting Schedule tab and check vesting date
            var expectedVestingDate = terminationAction == TerminationAction.Accelerate ? terminationDate : award.VestingStopDate;
            var vestingScheduleTab = GrantDetailsTabBar.OpenVestingSchedule();
            vestingScheduleTab.ClickScheduleDate(vestingScheduleTab.ScheduleDates.Count - 1);
            Assert.That(vestingScheduleTab.GetSegments(), Has.Exactly(1).Items);
            var vestingDate = vestingScheduleTab.GetSegments().Single().Date;
            Assert.That(vestingDate, Is.EqualTo(expectedVestingDate));

            // Open the cancellations tab and check the number of cancelled shares
            var cancellationsTab = GrantDetailsTabBar.OpenCancellations();
            var cancellationLines = cancellationsTab.Items;
            if (terminationAction == TerminationAction.Forfeit || terminationAction == TerminationAction.ProrateWithContinueVest)
            {
                Assert.That(cancellationLines, Has.Exactly(1).Items);
                Assert.That(cancellationLines.Single().Reason, Is.EqualTo("Termination"));
                if (terminationAction == TerminationAction.ProrateWithContinueVest)
                {
                    var expectedSharesCancelled = Math.Floor(sharesGranted * (award.VestingStopDate.Value - terminationDate).TotalDays / ((award.VestingStopDate.Value - awardDate).TotalDays + 1));
                    Assert.That(cancellationLines.Single().SharesCancelled, Is.EqualTo(expectedSharesCancelled));
                }
                else
                {
                    Assert.That(cancellationLines.Single().SharesCancelled, Is.EqualTo(sharesGranted));
                }
                Assert.That(cancellationLines.Single().CancellationDateAsDateTime, Is.EqualTo(terminationDate));
            }
            else
                Assert.That(cancellationLines, Is.Empty);

            // Complete vesting for PNQ
            if (awardType == AwardType.PNQ)
            {
                if (terminationAction == TerminationAction.Forfeit)
                {
                    ProcessPerformanceEvents.Load().CompleteCycleExpectingNoRecords(PerformanceEventType.PerformanceBanking, award.AwardNumber, 100);
                }
                else
                {
                    ProcessPerformanceEvents.Load().PerformanceBanking(award.AwardNumber, 100);
                    ProcessPerformanceEvents.Load().PerformanceNqVesting(award.AwardNumber);
                }
            }

            if (withExercisePeriod)
            {
                NewOptionExercisePage.Load();
                NewOptionExercisePage.SetParticipant(equityHolder.EquityHolderCode);
                NewOptionExercisePage.SelectGrant(award.AwardNumber);
                /*if (terminationAction == TerminationAction.Forfeit)
                {
                    Assert.That(NewOptionExercisePage.GetGrant(award.AwardNumber).SharesExercisableAsDecimal, Is.Zero);
                }
                else*/
                {
                    NewOptionExercisePage.EnterSharesToExercise(5);
                    NewOptionExercisePage.SelectExerciseMode(ExerciseStatus.Transacted);
                    if (NewOptionExercisePage.GrantPricePaymentMethodDisplayed)
                    {
                        if (awardType == AwardType.SSAR)
                            NewOptionExercisePage.SelectGrantPricePaymentMethod("Other");
                        else
                            NewOptionExercisePage.SelectGrantPricePaymentMethod(AwardPaymentMethod.CashCheck);
                    }
                    NewOptionExercisePage.SelectTaxesDuePaymentMethod(TaxPaymentMethod.CashCheck);

                    // Try to complete an exercise on a date after expiration
                    if (terminationAction == TerminationAction.ContinueVest)
                    {
                        NewOptionExercisePage.EnterExerciseDate(exerciseExpirationDate.Value.AddDays(1));
                        NewOptionExercisePage.SaveExerciseExpectingError();
                    }
                    // If the expiration date is in the future and there are shares vested, the option can be exercised even on a date after expiration
                    // Bug 33686:Able to complete an option exercise after expiration date when termination action is Continue to Vest
                    // Bug 33687:Able to complete an option exercise after expiration date in the future when termination action is Accelerate

                    // Try to complete an exercise on a date before expiration
                    NewOptionExercisePage.EnterExerciseDate(exerciseExpirationDate.Value.AddDays(-1));
                    NewOptionExercisePage.EnterSharesToExercise(10);
                    if (terminationAction == TerminationAction.Forfeit)
                        NewOptionExercisePage.SaveExerciseExpectingError();
                    else
                        NewOptionExercisePage.SaveExercise();
                    // Related to bugs 33686 and 33687: If the expiration date is in the past, the option cannot be exercised even on a date before expiration
                }
            }
        }
    }
}
