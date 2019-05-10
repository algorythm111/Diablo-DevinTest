using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Common.Enums;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Plans;
using EM.BusinessLogic.Securities.Enums;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.TestBase;
using EM.Utilities.Extensions;
using NUnit.Framework;
using System;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Settings.Utilities
{
    [TestFixture(AwardType.PNQ)]
    [TestFixture(AwardType.PSUB)]
    [TestFixture(AwardType.PSSB)]
    [TestFixture(AwardType.CPSUB)]
    [Category(TestCategory.TakesLongTime)]
    public class PerformanceCycleMeasurement : BaseDiabloTest
    {
        private static readonly DateTime date = DateTime.Now.AddYears(-4).AddDays(-7);

        private readonly AwardType awardType;
        private PerformanceCycleParameter performanceCycleGrantDate;
        private PerformanceCycleParameter performanceCycleOwnDate;
        private EquityHolder equityHolder;
        private VestingTemplate vestingTemplate;
        private StockIncentivePlan plan;

        public PerformanceCycleMeasurement(AwardType awardType)
        {
            this.awardType = awardType;
        }

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            string uniqueNamePart = StaticRandom.GetString();

            equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, uniqueNamePart);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);

            vestingTemplate = VestingTemplateFactory.CreateSingleSegment(CommonDateType.Years, 4, VestFrequency.OnceAtEnd, uniqueNamePart);
            vestingTemplate.Id = FixtureTemporaryEntities.CreateVestingTemplate(vestingTemplate);

            var security = SecurityFactory.CreateSecurity(CompanyId, SecurityType.CommonStock);
            security.AddMarketPrices(DateTime.Today, 31);
            security.Id = FixtureTemporaryEntities.CreateSecurity(security);

            plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id);
            plan.Id = FixtureTemporaryEntities.CreatePlan(plan);

            performanceCycleGrantDate = PerformanceCycleFactory.CreatePerformanceCycleFourQuartersTwoMetrics(plan, null, "GrantDate_" + uniqueNamePart);
            performanceCycleOwnDate = PerformanceCycleFactory.CreatePerformanceCycleFourQuartersTwoMetrics(plan, date, "CycleDate_" + uniqueNamePart);

            performanceCycleGrantDate.Id = FixtureTemporaryEntities.CreatePerformanceCycleParameter(performanceCycleGrantDate);
            performanceCycleOwnDate.Id = FixtureTemporaryEntities.CreatePerformanceCycleParameter(performanceCycleOwnDate);
        }

        [TestCase("20115, 20121, 20127, 20133", 50, true)]
        [TestCase("20116, 20122, 20128, 20134", 50, false)]
        [TestCase("20117, 20123, 20129, 20135", 100, true)]
        [TestCase("20118, 20124, 20130, 20136", 100, false)]
        [TestCase("20119, 20125, 20131, 20137", 200, true)]
        [TestCase("20120, 20126, 20132, 20138", 200, false)]
        [Priority(1)]
        public void PerformanceCycleMeasurementTest(string TC, int factor, bool useGrantDateForCycleStart)
        {
            var performanceCycleId = useGrantDateForCycleStart ? performanceCycleGrantDate.Id : performanceCycleOwnDate.Id;

            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, vestingTemplate.Id, performanceCycleId, date);
            award.AwardNumber = GetNextName();
            award.SetSharesGranted(400);
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            var grantDetailsProfile = new GrantDetailsProfile(Driver, award.AwardType, award.Id, SecuredPage);
            var grantDetailsPerformance = new GrantDetailsPerformance(Driver, award.AwardType.GetDescription(), award.Id.ToString(), SecuredPage);

            ProcessPerformanceEvents.Reload().PerformanceBanking(award.AwardNumber, factor);
            ProcessPerformanceEvents.Load().PerformanceBanking(award.AwardNumber, factor);
            ProcessPerformanceEvents.Load().PerformanceBanking(award.AwardNumber, factor);

            if (awardType == AwardType.CPSUB && !useGrantDateForCycleStart)
            {
                Assume.That(() =>
                    ProcessPerformanceEvents.Load().PerformanceBanking(award.AwardNumber, factor)
                , Throws.Nothing, "Bug 33609:UX - Unable to complete the last Banking Cycle when using Performance Cycle Start Date");
            }
            else
            {
                ProcessPerformanceEvents.Load().PerformanceBanking(award.AwardNumber, factor);
            }

            ProcessPerformanceEvents.Load();
            if (awardType == AwardType.PSUB || awardType == AwardType.PSSB)
            {
                ProcessPerformanceEvents.VestWithReleaseBanking(award.AwardNumber);
                grantDetailsProfile.Load();
                Assert.That(grantDetailsProfile.VestedReleasedAsDecimal, Is.EqualTo(award.GetSharesGranted() * factor * 0.01m));
            }
            else if (awardType == AwardType.PNQ)
            {
                ProcessPerformanceEvents.PerformanceNqVesting(award.AwardNumber);
                grantDetailsProfile.Load();
                Assert.That(grantDetailsProfile.ExercisableSharesAsDecimal, Is.EqualTo(award.GetSharesGranted() * factor * 0.01m));
            }
            else if (awardType == AwardType.CPSUB)
            {
                ProcessPerformanceEvents.CpsuPayoutWithReleaseBanking(award.AwardNumber);
                grantDetailsPerformance.Load();
                Assert.That(grantDetailsPerformance.ActualSharesEarnedAsDecimal, Is.EqualTo(award.GetSharesGranted() * factor * 0.01m));
            }
        }
    }
}
