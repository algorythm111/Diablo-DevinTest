using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.Tests.UI.Model.Diablo.Administration.Grants;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.Model.Diablo.Administration.Transactions.Tabs;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Admin.Transactions
{
    public class Ps150Banking : BaseDiabloTest
    {
        private IRestrictedAward CreateAward(AwardType awardType)
        {
            var perfCycle = ApiClient.GetPerformanceCycleParameters().Single(x => x.CycleScheduleName == TestData.PerformanceCycleName.OneMonthCycle).Id;
            var vestingTemlate = ApiClient.GetVestingTemplates().Single(x => x.ScheduleName == TestData.VestingTemplateName.OneMonth).Id;
            var date = DateTime.Today.AddMonths(-2); //DateTime.Today.AddMonths(-1).AddDays(-7);

            var holder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            holder.Id = TestTemporaryEntities.CreateEquityHolder(holder);

            switch (awardType)
            {
                case AwardType.PSSB:
                    var pssb = new PSSB
                    {
                        AwardNumber = GetNextName(),
                        GrantDate = date,
                        VestingStartDate = date,
                        AccountingCreateDate = date,
                        EquityHolder = holder,
                        PlanId = TestData.PlanId.OptionPlan,
                        VestingTemplateId = vestingTemlate,
                        PerformanceTreatmentType = PerformanceTreatmentType.Performance,
                        PerformanceAwardType = PerformanceAwardType.Banking,
                        PerformanceScheduleId = perfCycle,
                        SharesGranted = 100,
                        MarketPriceAtAward = 100
                    };
                    return TestTemporaryEntities.CreateAndGetAward(pssb, true);

                case AwardType.PSUB:
                    var psub = new PSUB
                    {
                        AwardNumber = GetNextName(),
                        GrantDate = date,
                        VestingStartDate = date,
                        AccountingCreateDate = date,
                        EquityHolder = holder,
                        PlanId = TestData.PlanId.OptionPlan,
                        VestingTemplateId = vestingTemlate,
                        PerformanceTreatmentType = PerformanceTreatmentType.Performance,
                        PerformanceAwardType = PerformanceAwardType.Banking,
                        PerformanceScheduleId = perfCycle,
                        SharesGranted = 100,
                        MarketPriceAtAward = 100
                    };
                    return TestTemporaryEntities.CreateAndGetAward(psub, true);

                case AwardType.PSSM:
                    var pssm = new PSSM
                    {
                        AwardNumber = GetNextName(),
                        GrantDate = date,
                        VestingStartDate = date,
                        AccountingCreateDate = date,
                        EquityHolder = holder,
                        PlanId = TestData.PlanId.OptionPlan,
                        VestingTemplateId = vestingTemlate,
                        PerformanceTreatmentType = PerformanceTreatmentType.Performance,
                        PerformanceAwardType = PerformanceAwardType.Multiplier,
                        MetricName = "Metric",
                        MinimumPerformanceFactor = 0,
                        MaximumPerformanceFactor = 150,
                        SharesGranted = 100,
                        MarketPriceAtAward = 100
                    };
                    return TestTemporaryEntities.CreateAndGetAward(pssm, true);

                case AwardType.PSUM:
                    var psum = new PSUM
                    {
                        AwardNumber = GetNextName(),
                        GrantDate = date,
                        VestingStartDate = date,
                        AccountingCreateDate = date,
                        EquityHolder = holder,
                        PlanId = TestData.PlanId.OptionPlan,
                        VestingTemplateId = vestingTemlate,
                        PerformanceTreatmentType = PerformanceTreatmentType.Performance,
                        PerformanceAwardType = PerformanceAwardType.Multiplier,
                        MetricName = "Metric",
                        MinimumPerformanceFactor = 0,
                        MaximumPerformanceFactor = 150,
                        SharesGranted = 100,
                        MarketPriceAtAward = 100
                    };
                    return TestTemporaryEntities.CreateAndGetAward(psum, true);

                default:
                    throw new InvalidOperationException();
            }
        }

        [Priority(1)]
        [TestCase(AwardType.PSSB, 21048)]
        [TestCase(AwardType.PSUB, 23036)]
        public void DeleteAfterBanking(AwardType type, int TC)
        {
            IRestrictedAward award = CreateAward(type);

            ProcessPerformanceEvents.Load().PerformanceBanking(award.AwardNumber, 150);

            var page = new GrantDetailsPerformance(Driver, type, award.Id, SecuredPage).Load();
            Assert.That(page.TargetSharesGrantedAsDecimal, Is.EqualTo(100));
            Assert.That(page.IncrementalSharesAsDecimal, Is.EqualTo(50));
            Assert.That(page.ActualSharesEarnedAsDecimal, Is.EqualTo(150));
            Assert.That(page.CancelledSharesAsDecimal, Is.EqualTo(0));

            int numDeleted = BankingCycleEvents.Load().Delete(award.AwardNumber);
            Assert.That(numDeleted, Is.EqualTo(1), "Deleted banking events");

            page.Load();
            Assert.That(page.TargetSharesGrantedAsDecimal, Is.EqualTo(100));
            Assert.That(page.IncrementalSharesAsDecimal, Is.EqualTo(0));
            Assert.That(page.ActualSharesEarnedAsDecimal, Is.EqualTo(0));
            Assert.That(page.CancelledSharesAsDecimal, Is.EqualTo(0));
        }

        [Priority(1)]
        [TestCase(AwardType.PSSM, 21047)]
        [TestCase(AwardType.PSUM, 23038)]
        public void DeleteAfterMultiplier(AwardType type, int TC)
        {
            IRestrictedAward award = CreateAward(type);

            ProcessPerformanceEvents.Load().VestWithReleaseMultiplier(award.AwardNumber, 150);

            var page = new GrantDetailsPerformance(Driver, type, award.Id, SecuredPage).Load();
            Assert.That(page.TargetSharesGrantedAsDecimal, Is.EqualTo(100));
            Assert.That(page.IncrementalSharesAsDecimal, Is.EqualTo(50));
            Assert.That(page.ActualSharesEarnedAsDecimal, Is.EqualTo(150));
            Assert.That(page.CancelledSharesAsDecimal, Is.EqualTo(0));

            int numDeleted = EquityTransactionsList.Load().Delete(award.AwardNumber);
            Assert.That(numDeleted, Is.EqualTo(1), "Deleted release events");

            page.Load();
            Assert.That(page.TargetSharesGrantedAsDecimal, Is.EqualTo(100));
            Assert.That(page.IncrementalSharesAsDecimal, Is.EqualTo(0));
            Assert.That(page.ActualSharesEarnedAsDecimal, Is.EqualTo(0));
            Assert.That(page.CancelledSharesAsDecimal, Is.EqualTo(0));
        }

        [Priority(1)]
        [TestCase(AwardType.PSSB, 21050)]
        [TestCase(AwardType.PSUB, 23037)]
        public void DeleteAfterRelease(AwardType type, int TC)
        {
            IRestrictedAward award = CreateAward(type);

            ProcessPerformanceEvents.Load().PerformanceBanking(award.AwardNumber, 150);
            ProcessPerformanceEvents.Load().VestWithReleaseBanking(award.AwardNumber);

            var page = new GrantDetailsProfile(Driver, type, award.Id, SecuredPage).Load();
            // Assert.AreEqual(100, page.OutstandingSharesAsDecimal);  // TODO should be 100 or 150?
            Assert.That(page.VestedDeferredAsDecimal, Is.EqualTo(0));
            Assert.That(page.VestedReleasedAsDecimal, Is.EqualTo(150));
            Assert.That(page.CancelledSharesAsDecimal, Is.EqualTo(0));

            // Delete the release event
            EquityTransactionsList.Load().Delete(award.AwardNumber);

            //delete banking event
            BankingCycleEvents.Load().Delete(award.AwardNumber);

            page.Load();
            Assert.That(page.VestedBalanceAsDecimal, Is.EqualTo(100));
            Assert.That(page.VestedDeferredAsDecimal, Is.EqualTo(0));
            Assert.That(page.VestedReleasedAsDecimal, Is.EqualTo(0));
            Assert.That(page.CancelledSharesAsDecimal, Is.EqualTo(0));
        }

        [Priority(1)]
        [TestCase(AwardType.PSSM, 21049)]
        [TestCase(AwardType.PSUM, 23039)]
        public void DeleteAfterMultiRelease(AwardType type, int TC)
        {
            IRestrictedAward award = CreateAward(type);

            ProcessPerformanceEvents.Load().VestWithReleaseMultiplier(award.AwardNumber, 150);

            var details = new GrantDetailsProfile(Driver, type, award.Id, SecuredPage).Load();
            //Assert.AreEqual(100, details.OutstandingSharesAsDecimal); // TODO should be 100 or 150?
            Assert.That(details.VestedDeferredAsDecimal, Is.EqualTo(0));
            Assert.That(details.VestedReleasedAsDecimal, Is.EqualTo(150));
            Assert.That(details.CancelledSharesAsDecimal, Is.EqualTo(0));

            EquityTransactionsList.Load().Delete(award.AwardNumber);

            details.Load();
            Assert.That(details.VestedBalanceAsDecimal, Is.EqualTo(100));
            Assert.That(details.VestedDeferredAsDecimal, Is.EqualTo(0));
            Assert.That(details.VestedReleasedAsDecimal, Is.EqualTo(0));
            Assert.That(details.CancelledSharesAsDecimal, Is.EqualTo(0));
        }
    }
}
