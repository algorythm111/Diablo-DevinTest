using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Awards.Helpers;
using EM.BusinessLogic.Plans.Enums;
using EM.BusinessLogic.Taxes.Enums;
using EM.BusinessLogic.Transactions.Enums;
using EM.Tests.UI.Factory;
using EM.Tests.UI.Model.Diablo.Administration.Grants;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.Model.Diablo.Administration.Participants.Tabs;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.Settings.Plans.Tabs;
using EM.Tests.UI.Model.Extensions;
using EM.Tests.UI.TestBase;
using EM.Utilities.Extensions;
using NUnit.Framework;
using System;
using System.Linq;

namespace EM.Tests.UI.Admin.Grants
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
        private readonly TermReason termReason;

        public TerminationSettings(TermReason termReason)
        {
            this.termReason = termReason;
        }

        [TestCase("20193, 20197, 20201, 20205, 20209, 20213", AwardType.CSAR, TerminationAction.Accelerate, TerminationExercisePeriod.Days, 6)]
        [TestCase("20194, 20198, 20202, 20206, 20210, 20214", AwardType.CSAR, TerminationAction.ContinueVest, TerminationExercisePeriod.Months, 6)]
        //[TestCase("20195, 20199, 20203, 20207, 20211, 20215", AwardType.CSAR, TerminationAction.ProrateWithContinueVest, TerminationExercisePeriod.Months, 7)]
        [TestCase("20196, 20200, 20204, 20208, 20212, 20216", AwardType.CSAR, TerminationAction.Forfeit, TerminationExercisePeriod.Months, 7)]

        [TestCase("20217, 20221, 20225, 20229, 20233, 20237", AwardType.ISO, TerminationAction.Accelerate, TerminationExercisePeriod.Days, 6)]
        [TestCase("20218, 20222, 20226, 20230, 20234, 20238", AwardType.ISO, TerminationAction.ContinueVest, TerminationExercisePeriod.Months, 6)]
        //[TestCase("20219, 20223, 20227, 20231, 20235, 20239", AwardType.ISO, TerminationAction.ProrateWithContinueVest, TerminationExercisePeriod.Months, 7)]
        [TestCase("20220, 20224, 20228, 20232, 20236, 20240", AwardType.ISO, TerminationAction.Forfeit, TerminationExercisePeriod.Months, 7)]

        [TestCase("20241, 20245, 20249, 20253, 20257, 20261", AwardType.NQSO, TerminationAction.Accelerate, TerminationExercisePeriod.Days, 6)]
        [TestCase("20242, 20246, 20250, 20254, 20258, 20262", AwardType.NQSO, TerminationAction.ContinueVest, TerminationExercisePeriod.Months, 6)]
        //[TestCase("20243, 20247, 20251, 20255, 20259, 20263", AwardType.NQSO, TerminationAction.ProrateWithContinueVest, TerminationExercisePeriod.Months, 7)]
        [TestCase("20244, 20248, 20252, 20256, 20260, 20264", AwardType.NQSO, TerminationAction.Forfeit, TerminationExercisePeriod.Months, 7)]

        [TestCase("20265, 20269, 20273, 20277, 20281, 20285", AwardType.PNQ, TerminationAction.Accelerate, TerminationExercisePeriod.Days, 6)]
        [TestCase("20266, 20270, 20274, 20278, 20282, 20286", AwardType.PNQ, TerminationAction.ContinueVest, TerminationExercisePeriod.Months, 6)]
        //[TestCase("20267, 20271, 20275, 20279, 20283, 20287", AwardType.PNQ, TerminationAction.ProrateWithContinueVest, TerminationExercisePeriod.Months, 7)]
        [TestCase("20268, 20272, 20276, 20280, 20284, 20288", AwardType.PNQ, TerminationAction.Forfeit, TerminationExercisePeriod.Months, 7)]

        [TestCase("20289, 20293, 20297, 20301, 20305, 20309", AwardType.SSAR, TerminationAction.Accelerate, TerminationExercisePeriod.Days, 6)]
        [TestCase("20290, 20294, 20298, 20302, 20306, 20310", AwardType.SSAR, TerminationAction.ContinueVest, TerminationExercisePeriod.Months, 6)]
        //[TestCase("20291, 20295, 20299, 20303, 20307, 20311", AwardType.SSAR, TerminationAction.ProrateWithContinueVest, TerminationExercisePeriod.Months, 7)]
        [TestCase("20292, 20296, 20300, 20304, 20308, 20312", AwardType.SSAR, TerminationAction.Forfeit, TerminationExercisePeriod.Months, 7)]

        [TestCase("20313, 20317, 20321, 20325, 20329, 20333", AwardType.RSA, TerminationAction.Accelerate, null, null)]
        [TestCase("20314, 20318, 20322, 20326, 20330, 20334", AwardType.RSA, TerminationAction.ContinueVest, null, null)]
        //[TestCase("20315, 20319, 20323, 20327, 20331, 20335", AwardType.RSA, TerminationAction.ProrateWithContinueVest, null, null)]
        [TestCase("20316, 20320, 20324, 20328, 20332, 20336", AwardType.RSA, TerminationAction.Forfeit, null, null)]

        [TestCase("20337, 20341, 20345, 20349, 20353, 20357", AwardType.RSP, TerminationAction.Accelerate, null, null)]
        [TestCase("20338, 20342, 20346, 20350, 20354, 20358", AwardType.RSP, TerminationAction.ContinueVest, null, null)]
        //[TestCase("20339, 20343, 20347, 20351, 20355, 20359", AwardType.RSP, TerminationAction.ProrateWithContinueVest, null, null)]
        [TestCase("20340, 20344, 20348, 20352, 20356, 20360", AwardType.RSP, TerminationAction.Forfeit, null, null)]

        [TestCase("20361, 20365, 20369, 20373, 20377, 20381", AwardType.RSU, TerminationAction.Accelerate, null, null)]
        [TestCase("20362, 20366, 20370, 20374, 20378, 20382", AwardType.RSU, TerminationAction.ContinueVest, null, null)]
        //[TestCase("20363, 20367, 20371, 20375, 20379, 20383", AwardType.RSU, TerminationAction.ProrateWithContinueVest, null, null)]
        [TestCase("20364, 20368, 20372, 20376, 20380, 20384", AwardType.RSU, TerminationAction.Forfeit, null, null)]

        [TestCase("20385, 20389, 20393, 20397, 20401, 20405", AwardType.PSUM, TerminationAction.Accelerate, null, null)]
        [TestCase("20386, 20390, 20394, 20398, 20402, 20406", AwardType.PSUM, TerminationAction.ContinueVest, null, null)]
        [TestCase("20387, 20391, 20395, 20399, 20403, 20407", AwardType.PSUM, TerminationAction.ProrateWithContinueVest, null, null)]
        [TestCase("20388, 20392, 20396, 20400, 20404, 20408", AwardType.PSUM, TerminationAction.Forfeit, null, null)]

        [TestCase("20409, 20413, 20417, 20421, 20425, 20429", AwardType.PSSM, TerminationAction.Accelerate, null, null)]
        [TestCase("20410, 20414, 20418, 20422, 20426, 20430", AwardType.PSSM, TerminationAction.ContinueVest, null, null)]
        //[TestCase("20411, 20415, 20419, 20423, 20427, 20431", AwardType.PSSM, TerminationAction.ProrateWithContinueVest, null, null)]
        [TestCase("20412, 20416, 20420, 20424, 20428, 20432", AwardType.PSSM, TerminationAction.Forfeit, null, null)]

        [TestCase("20433, 20437, 20441, 20445, 20449, 20453", AwardType.CRSU, TerminationAction.Accelerate, null, null)]
        [TestCase("20434, 20438, 20442, 20446, 20450, 20454", AwardType.CRSU, TerminationAction.ContinueVest, null, null)]
        //[TestCase("20435, 20439, 20443, 20447, 20451, 20455", AwardType.CRSU, TerminationAction.ProrateWithContinueVest, null, null)]
        [TestCase("20436, 20440, 20444, 20448, 20452, 20456", AwardType.CRSU, TerminationAction.Forfeit, null, null)]

        [TestCase("20437, 20441, 20445, 20449, 20453, 20457", AwardType.CRSU, TerminationAction.Accelerate, null, null)]
        [TestCase("20438, 20442, 20446, 20450, 20454, 20458", AwardType.CRSU, TerminationAction.ContinueVest, null, null)]
        //[TestCase("20439, 20443, 20447, 20451, 20455, 20459", AwardType.CRSU, TerminationAction.ProrateWithContinueVest, null, null)]
        [TestCase("20440, 20444, 20448, 20452, 20456, 20460", AwardType.CRSU, TerminationAction.Forfeit, null, null)]

        [TestCase("20457, 20461, 20465, 20469, 20473, 20477", AwardType.CPSUM, TerminationAction.Accelerate, null, null)]
        [TestCase("20458, 20462, 20466, 20470, 20474, 20478", AwardType.CPSUM, TerminationAction.ContinueVest, null, null)]
        //[TestCase("20459, 20463, 20467, 20471, 20475, 20479", AwardType.CPSUM, TerminationAction.ProrateWithContinueVest, null, null)]
        [TestCase("20460, 20464, 20468, 20472, 20476, 20480", AwardType.CPSUM, TerminationAction.Forfeit, null, null)]
        [Priority(1)]
        public void PlanTerminationSettings(string tc, AwardType awardType, TerminationAction terminationAction, TerminationExercisePeriod? period, int? units)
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
            if (award is IStockOption)
                ((IStockOption)award).SharesGranted = sharesGranted;
            else if (award is IRestrictedAward)
                ((IRestrictedAward)award).SharesGranted = sharesGranted;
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
