using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Transactions.Enums;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;
using static EM.Tests.UI.Model.Diablo.Administration.Status.ExerciseApprovals;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Admin.Status
{
    public class ExerciseApprovals : BaseDiabloTest
    {
        [Test]
        [Priority(2)]
        public void ExerciseApprovalsSorting_TC18047()
        {
            var awardType = AwardType.CSAR;
            var awardDate = DateTime.Today.AddDays(-7);

            // In order to sort the table, we need to populate it with at least two different 
            // pending approvals. So we create two temporary grants and process two exercises for them.

            // Create a plan
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            // Create two awards
            var award1 = (IStockOption)AwardFactory.CreateAward(awardType, TestData.EquityHolderId.Aveers, plan.Id, awardDate: awardDate);
            award1.AwardNumber = GetNextName();
            award1.SharesGranted = 100;
            award1 = TestTemporaryEntities.CreateAndGetAward(award1, true);
            award1.PlanProvisionOverride.RequireExerciseApproval = true;
            ApiClient.UpdateAward(award1);

            var award2 = (IStockOption)AwardFactory.CreateAward(awardType, TestData.EquityHolderId.Bmann, plan.Id, awardDate: awardDate);
            award2.AwardNumber = GetNextName();
            award2.SharesGranted = 20;
            award2 = TestTemporaryEntities.CreateAndGetAward(award2, true);
            award2.PlanProvisionOverride.RequireExerciseApproval = true;
            ApiClient.UpdateAward(award2);

            // Process two exercises requiring approval
            var exerciseSubmission1 = TransactionFactory.CreateExerciseSubmission(award1);
            exerciseSubmission1.ExerciseStatus = ExerciseStatus.Elected;
            exerciseSubmission1.ExerciseDate = DateTime.Today;
            ApiClient.SubmitNewExercise(exerciseSubmission1);

            var exerciseSubmission2 = TransactionFactory.CreateExerciseSubmission(award2);
            exerciseSubmission2.ExerciseStatus = ExerciseStatus.Elected;
            exerciseSubmission2.ExerciseDate = DateTime.Today.AddYears(1).AddMonths(-1).AddDays(-1);
            ApiClient.SubmitNewExercise(exerciseSubmission2);

            // Open the approval list page and sort it in different ways
            ExerciseApprovals.Reload();
            ExerciseApprovals.Grid.SortBy(Column.Participant, UiGrid.SortMode.Ascending);
            Assert.That(ExerciseApprovals.Grid.GetColumn(Column.Participant), Is.Ordered.Ascending);
            ExerciseApprovals.Grid.SortBy(Column.Participant, UiGrid.SortMode.Descending);
            Assert.That(ExerciseApprovals.Grid.GetColumn(Column.Participant), Is.Ordered.Descending);

            ExerciseApprovals.Grid.SortBy(Column.GrantNumber, UiGrid.SortMode.Ascending);
            Assert.That(ExerciseApprovals.Grid.GetColumn(Column.GrantNumber), Is.Ordered.Ascending);
            ExerciseApprovals.Grid.SortBy(Column.GrantNumber, UiGrid.SortMode.Descending);
            Assert.That(ExerciseApprovals.Grid.GetColumn(Column.GrantNumber), Is.Ordered.Descending);

            ExerciseApprovals.Grid.SortBy(Column.ExerciseDate, UiGrid.SortMode.Ascending);
            Assert.That(ExerciseApprovals.Grid.GetColumn(Column.ExerciseDate).Select(x => DiabloHelper.ParseDate(x)), Is.Ordered.Ascending);
            ExerciseApprovals.Grid.SortBy(Column.ExerciseDate, UiGrid.SortMode.Descending);
            Assert.That(ExerciseApprovals.Grid.GetColumn(Column.ExerciseDate).Select(x => DiabloHelper.ParseDate(x)), Is.Ordered.Descending);

            ExerciseApprovals.Grid.SortBy(Column.SharesExercised, UiGrid.SortMode.Ascending);
            Assert.That(ExerciseApprovals.Grid.GetColumn(Column.SharesExercised).Select(x => decimal.Parse(x)), Is.Ordered.Ascending);
            ExerciseApprovals.Grid.SortBy(Column.SharesExercised, UiGrid.SortMode.Descending);
            Assert.That(ExerciseApprovals.Grid.GetColumn(Column.SharesExercised).Select(x => decimal.Parse(x)), Is.Ordered.Descending);
        }

        [TestCase(AwardType.CSAR, 100.556789)]
        [TestCase(AwardType.CSAR, 0.001)]
        public void ExerciseApprovalsFractionalShares(AwardType awardType, decimal sharesGranted)
        {
            var awardDate = DateTime.Today.AddDays(-7);

            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.SharePrecision = 6;
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            var award = (IStockOption)AwardFactory.CreateAward(awardType, TestData.EquityHolderId.Aveers, plan.Id, awardDate: awardDate);
            award.AwardNumber = GetNextName();
            award.SharesGranted = sharesGranted;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            award.PlanProvisionOverride.RequireExerciseApproval = true;
            ApiClient.UpdateAward(award).CheckSuccess();

            var exercise = TransactionFactory.CreateExerciseSubmission(award);
            exercise.ExerciseStatus = ExerciseStatus.Elected;
            exercise.ExerciseDate = DateTime.Today;
            exercise.Id = TestTemporaryEntities.CreateExercise(exercise);

            ExerciseApprovals.Reload();
            ExerciseApprovals.Grid.FilterReset(Column.GrantNumber, award.AwardNumber);
            Assert.That(ExerciseApprovals.Grid.Count, Is.EqualTo(1));
            Assert.That(ExerciseApprovals.Grid.GetColumnOfDecimals(Column.SharesExercised).Single(), Is.EqualTo(sharesGranted));
        }
    }
}
