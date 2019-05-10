using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Plans;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Securities.Enums;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Administration.Grants;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.TestBase;
using EM.Utilities.Extensions;
using NUnit.Framework;
using System;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Admin.Transactions
{
    public class Acceleration2To1 : BaseDiabloTest
    {
        private Security security;
        private StockIncentivePlan plan;
        private EquityHolder equityHolder;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            security = SecurityFactory.CreateSecurity(CompanyId, SecurityType.CommonStock);
            security.AddMarketPrices(DateTime.Today.AddMonths(1), 100);
            security.Id = FixtureTemporaryEntities.CreateSecurity(security);

            plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id);
            plan.PlanName = security.SecurityName;
            plan.AddAllAllowedPaymentAndShareElectionMethods();
            plan.AddAllTaxPaymentMethods();
            plan.Id = FixtureTemporaryEntities.CreatePlan(plan);

            equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);
        }

        [Priority(2)]
        [TestCase(16154, AwardType.PSSM, 100)]
        [TestCase(16155, AwardType.PSSM, 60)]
        [TestCase(16156, AwardType.PSSM, 140)]
        [TestCase(16154, AwardType.PSUM, 100)]
        [TestCase(16155, AwardType.PSUM, 60)]
        [TestCase(16156, AwardType.PSUM, 140)]
        public void AccelerateToSingle(int TC, AwardType awardType, int performanceFactor)
        {
            var award = CreateAward(awardType);

            var grantDetailsVestingSchedule = new GrantDetailsVestingSchedule(Driver, award.AwardType.GetDescription(), award.Id.ToString(), SecuredPage).Load();
            grantDetailsVestingSchedule.MaintenanceActions.NewVestingSchedule().EnterDate(DiabloHelper.Today()).Save();
            var modal = grantDetailsVestingSchedule.MaintenanceActions.ModifyVestingSchedule();
            modal.Segments[0].EnterVestDate(DateTime.Now).EnterShares(award.SharesGranted);
            modal.Save();

            ProcessPerformanceEvents.Load();
            ProcessPerformanceEvents.VestWithReleaseMultiplier(award.AwardNumber, performanceFactor);

            var grantDetailsProfile = new GrantDetailsProfile(Driver, award.AwardType, award.Id, SecuredPage).Load();

            Assert.Multiple(() =>
            {
                Assert.That(grantDetailsProfile.VestedDeferredAsDecimal, Is.EqualTo(0), "VestedDeferred");
                Assert.That(grantDetailsProfile.VestedReleasedAsDecimal, Is.EqualTo(performanceFactor), "VestedReleased");
                var expectedCancelled = performanceFactor < 100 ? award.SharesGranted * (1 - performanceFactor / 100m) : 0;
                Assert.That(grantDetailsProfile.CancelledSharesAsDecimal, Is.EqualTo(expectedCancelled), "CancelledShares");
                //Assert.That(grantDetailsProfile.VestedBalanceAsDecimal, Is.EqualTo(award.SharesGranted - expectedCancelled), "VestedBalance");
                //Assert.That(grantDetailsProfile.VestedBalanceAsDecimal, Is.EqualTo(award.SharesGranted), "VestedBalance");
                Assert.That(grantDetailsProfile.VestedBalanceAsDecimal, Is.EqualTo(award.SharesGranted * performanceFactor / 100m), "VestedBalance");
            });
        }

        private PerformanceRestrictedAward CreateAward(AwardType awardType)
        {
            var date = DateTime.Today.AddDays(-14);
            var vestingTemlate = TestData.VestingTemplateId.TwoMonth50;

            var award = (PerformanceRestrictedAward)AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, vestingTemlate, null, date);
            award.AwardNumber = GetNextName();
            award.PerformanceTreatmentType = PerformanceTreatmentType.Performance;
            award.MinimumPerformanceFactor = 0;
            award.MaximumPerformanceFactor = 200;
            award.SharesGranted = 100;
            award.MarketPriceAtAward = 100;

            return TestTemporaryEntities.CreateAndGetAward(award, true);
        }
    }
}
