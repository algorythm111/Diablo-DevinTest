using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Plans;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Securities.Enums;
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
    public class Acceleration4To2 : BaseDiabloTest
    {
        private Security security;
        private StockIncentivePlan plan;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            security = SecurityFactory.CreateSecurity(CompanyId, SecurityType.CommonStock);
            security.AddMarketPrices(DateTime.Today.AddDays(1), 7);
            security.Id = FixtureTemporaryEntities.CreateSecurity(security);

            plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id);
            plan.PlanName = security.SecurityName;
            plan.AddAllAllowedPaymentAndShareElectionMethods();
            plan.AddAllTaxPaymentMethods();
            plan.Id = FixtureTemporaryEntities.CreatePlan(plan);
        }

        [Priority(2)]
        [TestCase(16158, 100)]
        [TestCase(16159, 60)]
        [TestCase(16160, 140)]
        public void AccelerateFour(int TC, int performanceFactor)
        {
            var awardDate = DateTime.Today.AddYears(-1).AddDays(-1);
            var vestingTemplateId = TestData.VestingTemplateId.FourYear25;

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var psum = AwardFactory.CreatePSUM(equityHolder.Id, plan.Id, vestingTemplateId, awardDate);
            psum.AwardNumber = GetNextName();
            psum.SharesGranted = 400;
            psum.MarketPriceAtAward = 100;
            psum = TestTemporaryEntities.CreateAndGetAward(psum, true);

            var pssm = AwardFactory.CreatePSSM(equityHolder.Id, plan.Id, vestingTemplateId, awardDate);
            pssm.AwardNumber = GetNextName();
            pssm.SharesGranted = 400;
            pssm.MarketPriceAtAward = 100;
            pssm = TestTemporaryEntities.CreateAndGetAward(pssm, true);

            SingleMethod(performanceFactor, psum);
            SingleMethod(performanceFactor, pssm);
        }

        private void SingleMethod(int performanceFactor, PerformanceRestrictedAward award)
        {
            var grantDetailsVestingSchedule = new GrantDetailsVestingSchedule(Driver, award.AwardType.GetDescription(), award.Id.ToString(), SecuredPage);
            var grantDetailsProfile = new GrantDetailsProfile(Driver, award.AwardType, award.Id, SecuredPage);

            ProcessPerformanceEvents.Load();
            ProcessPerformanceEvents.VestWithReleaseMultiplier(award.AwardNumber, performanceFactor, null, DateTime.Today);
            //ProcessPerformanceEvents.Load().CompleteCycleExpectingNoRecords(PerformanceEventType.VestWithRelease, award.AwardNumber, performanceFactor, true);

            grantDetailsVestingSchedule.Load();
            VestingScheduleMaintenanceActions.NewVestingSchedule().EnterDate(DateTime.Today).Save();

            var modal = VestingScheduleMaintenanceActions.ModifyVestingSchedule();
            modal.Segments[2].EnterShares(0);
            modal.Segments[1].EnterShares(300).EnterVestDate(DateTime.Today);
            modal.Save();

            ProcessPerformanceEvents.Load();
            ProcessPerformanceEvents.VestWithReleaseMultiplier(award.AwardNumber, performanceFactor);
            grantDetailsProfile.Load();

            Assert.Multiple(() =>
            {
                // Assert.That(details.OutstandingSharesAsDecimal, Is.EqualTo(400)); //TODO expected value?
                Assert.That(grantDetailsProfile.VestedDeferredAsDecimal, Is.Zero);
                Assert.That(grantDetailsProfile.VestedReleasedAsDecimal, Is.EqualTo(4 * performanceFactor));
                Assert.That(grantDetailsProfile.CancelledSharesAsDecimal, Is.EqualTo((performanceFactor < 100) ? 400 - 4 * performanceFactor : 0));
            });
        }
    }
}
