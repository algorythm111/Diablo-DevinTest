using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Securities.Enums;
using EM.BusinessLogic.Taxes.Enums;
using EM.BusinessLogic.Transactions;
using EM.BusinessLogic.Transactions.Enums;
using EM.Tests.Core;
using EM.Tests.Core.Configuration;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EM.Tests.UI.Api
{
    [Category(TestCategory.Smoke)]
    public class TransactionControllerTest : BaseWebDriverTest
    {
        public TransactionControllerTest()
            : base(EnvironmentManager.Instance.CompanyId)
        {
        }

        [Test]
        public void Api_TransactionController_GetExercisesAndEvents()
        {
            var exercisesAndEvents = ApiClient.GetExercisesAndEvents();
            Assert.That(exercisesAndEvents.Select(x => x.Id), Is.All.GreaterThan(0));
        }

        [Test]
        public void Api_TransactionController_CreateAndDeleteExercise()
        {
            var holderId = TestData.EquityHolderId.Lcalresien;
            var holder = ApiClient.GetEquityHolder(holderId);
            var date = DateTime.Now.AddMonths(-2);
            var nqso = new NQSO
            {
                GrantDate = date,
                VestingStartDate = date,
                AccountingCreateDate = date,
                EquityHolder = holder,
                PlanId = TestData.PlanId.OptionPlan,
                SharesGranted = 200,
                GrantPrice = 100,
                VestingTemplateId = TestData.VestingTemplateId.Cliff
            };
            int nqsoId = ApiClient.CreateAwardWithAutoNumber(nqso).CheckSuccess().CreatedIds.Single();

            var submission = new ExerciseSubmission
            {
                AwardId = nqsoId,
                EquityHolderId = holderId,
                CompanyId = CompanyId,
                ExerciseDate = DateTime.Now,
                SharesToExercise = 11m,
                ExerciseStatus = ExerciseStatus.Transacted,
                AwardPaymentMethod = AwardPaymentMethod.CashCheck,
                TaxPaymentMethod = TaxPaymentMethod.CashCheck,
                FMVforExerciseDate = 12m,
                FMVforSharePayment = 13m,
                OrderActionType = OrderActionType.None,
                ShareElectionMethod = ShareElectionMethod.HoldAll,
                StockSwapMethod = StockSwapMethod.Surrender,
                SurrenderedShares = 15m,
            };

            var filters = new Dictionary<string, List<string>> { { "grantId", new List<string> { nqsoId.ToString() } } };
            Assert.That(ApiClient.GetExercises(filters), Is.Empty);
            Assert.That(ApiClient.GetExercisesForOption(nqsoId), Is.Empty);

            var id = ApiClient.SubmitNewExercise(submission).CheckSuccess().CreatedIds.Single();
            Assert.That(ApiClient.GetExercise(id).AwardId, Is.EqualTo(nqsoId));
            Assert.That(ApiClient.GetExercises(filters).Single().AwardId, Is.EqualTo(nqsoId));
            Assert.That(ApiClient.GetExercisesForOption(nqsoId).Single().AwardId, Is.EqualTo(nqsoId));

            ApiClient.DeleteExercise(id).CheckSuccess();
            Assert.That(ApiClient.GetExercises(filters), Is.Empty);
            Assert.That(ApiClient.GetExercisesForOption(nqsoId), Is.Empty);

            ApiClient.DeleteStockOption(nqsoId);
        }

        [Test]
        public void Api_TransactionController_VestWithRelease()
        {
            var awardDate = DateTime.Today.AddDays(-14);
            var vestingDate = awardDate.AddDays(1);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var rsu = AwardFactory.CreateRSU(equityHolder.Id, TestData.PlanId.OptionPlan, TestData.VestingTemplateId.Cliff, awardDate);
            rsu.AwardNumber = GetNextName();
            TestTemporaryEntities.CreateAndGetAward(rsu, true);

            var vestingProcessResult = ApiClient.ProcessRestrictedAwardEvent(TaxEventType.VestWithRelease, rsu.Id, rsu.AwardNumber, vestingDate);
            vestingProcessResult.CheckSuccess();
        }

        [Test]
        public void Api_TransactionController_PerformanceVestWithReleaseMultiplier()
        {
            var awardDate = DateTime.Today.AddDays(-14);
            var sharesGranted = 250;
            var performanceFactor = 80;
            var expectedSharesEarned = sharesGranted * performanceFactor / 100m;

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            //var entityBin = new EntityBin(FixtureTemporaryEntities, CompanyId, Driver, null);
            //var award = AwardFactory.CreatePSUM(equityHolder.Id, entityBin.Plan.Id, entityBin.VestingTemplateCliff.Id, awardDate);
            var award = AwardFactory.CreatePSUM(equityHolder.Id, TestData.PlanId.OptionPlan, TestData.VestingTemplateId.Cliff, awardDate);
            award.AwardNumber = GetNextName();
            award.SharesGranted = sharesGranted;
            TestTemporaryEntities.CreateAndGetAward(award, true);

            ApiClient.ProcessPerformanceEvent(award.AwardNumber, PerformanceAwardType.Multiplier, PerformanceEventType.VestWithRelease, performanceFactor);

            var receivedAward = ApiClient.GetAward<PSUM>(award.Id);
            Assert.That(receivedAward.TargetSharesGranted, Is.EqualTo(sharesGranted));
            Assert.That(receivedAward.ActualSharesEarned, Is.EqualTo(expectedSharesEarned));
            Assert.That(receivedAward.SharesCancelledDueToPerformance, Is.EqualTo(sharesGranted - expectedSharesEarned));
            Assert.That(receivedAward.PerformanceCycleSegments, Has.One.Items);
            Assert.That(receivedAward.PerformanceCycleSegments.Single().CycleTargetShares, Is.EqualTo(sharesGranted));
            Assert.That(receivedAward.PerformanceCycleSegments.Single().BankedSharesForCycle, Is.EqualTo(expectedSharesEarned));
            Assert.That(receivedAward.PerformanceCycleSegments.Single().CycleSharesCancelled, Is.EqualTo(sharesGranted - expectedSharesEarned));
        }

        [Test]
        public void Api_TransactionController_PerformanceVestWithReleaseBanking()
        {
            var awardDate = DateTime.Today.AddDays(-14);
            var sharesGranted = 250;
            var performanceFactor = 80;
            var expectedSharesEarned = sharesGranted * performanceFactor / 100m;

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var award = AwardFactory.CreatePSUB(equityHolder.Id, TestData.PlanId.OptionPlan, TestData.VestingTemplateId.OneMonth, TestData.PerformanceCycleId.OneMonthCycle, awardDate);
            award.AwardNumber = GetNextName();
            award.SharesGranted = sharesGranted;
            TestTemporaryEntities.CreateAndGetAward(award, true);

            ApiClient.ProcessPerformanceEvent(award.AwardNumber, PerformanceAwardType.Banking, PerformanceEventType.PerformanceBanking, performanceFactor);
            ApiClient.ProcessPerformanceEvent(award.AwardNumber, PerformanceAwardType.Banking, PerformanceEventType.VestWithRelease, performanceFactor);

            var receivedAward = ApiClient.GetAward<PSUM>(award.Id);
            Assert.That(receivedAward.TargetSharesGranted, Is.EqualTo(sharesGranted));
            Assert.That(receivedAward.ActualSharesEarned, Is.EqualTo(expectedSharesEarned));
            Assert.That(receivedAward.SharesCancelledDueToPerformance, Is.EqualTo(sharesGranted - expectedSharesEarned));
            Assert.That(receivedAward.PerformanceCycleSegments, Has.One.Items);
            Assert.That(receivedAward.PerformanceCycleSegments.Single().CycleTargetShares, Is.EqualTo(sharesGranted));
            Assert.That(receivedAward.PerformanceCycleSegments.Single().BankedSharesForCycle, Is.EqualTo(expectedSharesEarned));
            Assert.That(receivedAward.PerformanceCycleSegments.Single().CycleSharesCancelled, Is.EqualTo(sharesGranted - expectedSharesEarned));
        }

        [Test]
        public void Api_TransactionController_DeferredRelease()
        {
            var awardDate = DateTime.Today.AddDays(-14);
            var vestingDate = awardDate.AddDays(1);
            var deferredReleaseDate = DateTime.Today.AddDays(-7);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var rsu = AwardFactory.CreateRSU(equityHolder.Id, TestData.PlanId.OptionPlan, TestData.VestingTemplateId.Cliff, awardDate);
            rsu.AwardNumber = GetNextName();
            rsu.ReleaseDateAfterDeferral = deferredReleaseDate;
            TestTemporaryEntities.CreateAndGetAward(rsu, true);

            var vestingProcessResult = ApiClient.ProcessRestrictedAwardEvent(TaxEventType.VestWithDeferral, rsu.Id, rsu.AwardNumber, vestingDate);
            vestingProcessResult.CheckSuccess();

            var releaseProcessResult = ApiClient.ProcessRestrictedAwardEvent(TaxEventType.DeferredRelease, rsu.Id, rsu.AwardNumber, deferredReleaseDate);
            releaseProcessResult.CheckSuccess();
        }

        [Test]
        public void Api_TransactionController_CreateWarrant()
        {
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var warrant = TransactionFactory.CreateWarrant(equityHolder, TestData.SecurityId.OptionShares, 123);
            warrant.Id = TestTemporaryEntities.CreateWarrant(warrant);
        }

        [Test]
        public void Api_TransactionController_GetOrders()
        {
            ApiClient.GetOrders();
        }

        [Test]
        public void Api_TransactionController_CreateRepurchaseSecurityTransaction()
        {
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var security = SecurityFactory.CreateSecurity(CompanyId, SecurityType.CommonStock);
            security.SecurityName = GetNextName();
            security.Id = TestTemporaryEntities.CreateSecurity(security);

            var securityTransaction = TransactionFactory.CreateSecurityTransaction(equityHolder, security);
            securityTransaction.Id = TestTemporaryEntities.CreateSecurityTransactions(securityTransaction);

            var repurchase = TransactionFactory.CreateRepurchase(securityTransaction);
            ApiClient.RepurchaseSecurityTransaction(securityTransaction.Id, repurchase);
        }

        [Test]
        public void Api_TransactionController_ExerciseApproval()
        {
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var award = (IStockOption)AwardFactory.CreateISO(equityHolder.Id, awardDate: DateTime.Today.AddYears(-1));
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // set the Require Approval flag
            // notice that the flag cannot be set when creating an award, thus calling UpdateAward
            award.AwardNumber = GetNextName();
            award.PlanProvisionOverride.RequireExerciseApproval = true;
            ApiClient.UpdateAward(award);

            var exerciseSubmission = TransactionFactory.CreateExerciseSubmission(award);
            exerciseSubmission.Id = TestTemporaryEntities.CreateExercise(exerciseSubmission);

            var exerciseApproval = new DefaultWait<WebApiClient>(ApiClient) { Timeout = TimeSpan.FromMinutes(3) }.Until(c =>
                 c.GetPendingExerciseApprovals().FirstOrDefault(x => x.GrantNumber == award.AwardNumber));

            var exercise = ApiClient.GetExercise(exerciseApproval.ExerciseId);
            Assert.That(exercise.IsApproved, Is.False);
            Assert.That(exercise.ApprovalDate, Is.Null);

            ApiClient.UpdateExerciseApproval(exerciseApproval.ExerciseId, true);

            var approvedExercise = ApiClient.GetExercise(exerciseApproval.ExerciseId);
            Assert.That(approvedExercise.IsApproved);
            Assert.That(approvedExercise.ApprovalDate, Is.EqualTo(DateTime.Today));
        }
    }
}
