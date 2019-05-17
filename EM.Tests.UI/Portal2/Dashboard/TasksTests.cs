using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Plans.Enums;
using EM.BusinessLogic.Taxes.Enums;
using EM.BusinessLogic.Transactions.Enums;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Linq;
using EM.Tests.Core.Factory;

namespace EM.Tests.UI.Portal2.Dashboard
{
    public class TasksTests : BasePortal2Test
    {
        // Execute these tests on a temporary company
        //public TasksTests() : base(nameof(TasksTests)) { }


        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            var company = ApiClient.GetCompany(CompanyId);
            if (!company.ParticipantPortalConfiguration.DashboardSettings.ShowActionsWidget)
            {
                company.ParticipantPortalConfiguration.DashboardSettings.ShowActionsWidget = true;
                company.ParticipantPortalConfiguration.TabsSettings.ShowPortfolioTab = true;
                ApiClient.UpdateCompany(company);
            }
        }

        [Test]
        public void TasksExercise()
        {
            // You have shares available to exercise | Exercise

            var award = AwardFactory.CreateNQSO(EquityHolder.Id, awardDate: DateTime.Today.AddMonths(-1));
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            Page.Dashboard.Reload();
            Assert.That(Page.Dashboard.Tasks, Has.Exactly(1).Items);
            var task = Page.Dashboard.Tasks.Single();
            Assert.That(task.Description, Is.EqualTo("You have shares available to exercise"));
            Assert.That(task.ActionText, Is.EqualTo("Exercise"));

            // TODO Click on Exercise button
        }

        [Test]
        public void TasksAccept()
        {
            // You have not accepted Grant No. | Accept

            var plan = TestEntity.Plan.BusinessObject;
            var vestingSchedule = TestEntity.VestingTemplateCliff.BusinessObject;
            var grantPackageCode = TestEntity.GrantPackageCode.BusinessObject;

            var award = AwardFactory.CreateISO(EquityHolder.Id, plan.Id, vestingSchedule.Id);
            award.AwardNumber = GetNextName();
            award.GrantPackageCode = grantPackageCode.Value;
            award.GrantActionSetup = GrantActionSetup.AcceptanceRequired;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            var grantPackageCodeId = ApiClient.GetGrantPackageCodes().GrantPackageCodes.Single(x => x.Value == award.GrantPackageCode).Key;
            ApiClient.ReleaseGrantPackageToParticipants(grantPackageCodeId);

            Page.Dashboard.Reload();
            Assert.That(Page.Dashboard.Tasks, Has.Exactly(1).Items);
            var task = Page.Dashboard.Tasks.Single();
            Assert.That(task.Description, Is.EqualTo($"You have not accepted Grant No. {award.AwardNumber}"));
            Assert.That(task.ActionText, Is.EqualTo("Accept"));

            // TODO Click on Accept button
        }

        [Test]
        public void TasksFundExercise()
        {
            // TODO You have not funded Exercise # ${1534} for Grant No. ${1039} | Pay Info

            var award = AwardFactory.CreateNQSO(EquityHolder.Id, awardDate: DateTime.Today.AddMonths(-1));
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            var exercise = TransactionFactory.CreateExerciseSubmission(award);
            exercise.ExerciseStatus = ExerciseStatus.Transacted;
            exercise.AwardPaymentMethod = AwardPaymentMethod.CashCheck;
            exercise.TaxPaymentMethod = TaxPaymentMethod.CashCheck;
            exercise.Id = TestTemporaryEntities.CreateExercise(exercise);

            var e = ApiClient.GetExercisesForOption(award.Id).Single();

            Page.Dashboard.Reload();
            Assert.That(Page.Dashboard.Tasks, Has.Exactly(1).Items);
            var task = Page.Dashboard.Tasks.Single();
            Assert.That(task.Description, Is.EqualTo($"You have not funded Exercise # {e.SequenceNumber} for Grant No. {award.AwardNumber}"));
            Assert.That(task.ActionText, Is.EqualTo("Pay Info"));

            // TODO Click on Pay Info button
        }

        [Test]
        public void TasksEnroll()
        {
            // TODO You are eligible to enroll in an ESPP offering
        }
    }
}
