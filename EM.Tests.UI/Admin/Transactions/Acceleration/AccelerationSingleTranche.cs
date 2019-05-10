using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Equityholders;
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
    public class AccelerationSingleTranche : BaseDiabloTest
    {
        private Security security;
        private StockIncentivePlan plan;
        private EquityHolder equityHolder;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            security = SecurityFactory.CreateSecurity(CompanyId, SecurityType.CommonStock);
            security.MarketPrices = SecurityFactory.CreateRandomMarketPrices(DateTime.Today.AddYears(-1), DateTime.Today.AddYears(2)); // TODO optimize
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
        [TestCase(16148, AwardType.PSUM, 100, false)]
        [TestCase(16148, AwardType.PSSM, 100, false)]
        [TestCase(16149, AwardType.PSUM, 60, false)]
        [TestCase(16149, AwardType.PSSM, 60, false)]
        [TestCase(16150, AwardType.PSUM, 140, false)]
        [TestCase(16150, AwardType.PSSM, 140, false)]
        [TestCase(16151, AwardType.PSUM, 100, true)]
        [TestCase(16151, AwardType.PSSM, 100, true)]
        [TestCase(16152, AwardType.PSUM, 60, true)]
        [TestCase(16152, AwardType.PSSM, 60, true)]
        [TestCase(16153, AwardType.PSUM, 140, true)]
        [TestCase(16153, AwardType.PSSM, 140, true)]
        public void AcceleratePerformanceAwardSingleTranche(int TC, AwardType awardType, int performanceFactor, bool multipleTranche)
        {
            var awardDate = DateTime.Today.AddMonths(-6);
            var vestingTemplateId = TestData.VestingTemplateId.OneYear;
            var newAsOfDate = DateTime.Today.AddMonths(-3);
            var newVestDate = newAsOfDate;

            var award = (PerformanceRestrictedAward)AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, vestingTemplateId, null, awardDate);
            award.MinimumPerformanceFactor = 0;
            award.MaximumPerformanceFactor = 200;
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            var grantDetailsVestingSchedule = new GrantDetailsVestingSchedule(Driver, award.AwardType.GetDescription(), award.Id.ToString(), SecuredPage);
            var grantDetailsProfile = new GrantDetailsProfile(Driver, award.AwardType, award.Id, SecuredPage);

            grantDetailsVestingSchedule.Load();
            VestingScheduleMaintenanceActions.NewVestingSchedule().EnterDate(newAsOfDate).Save();

            var modal = VestingScheduleMaintenanceActions.ModifyVestingSchedule();
            modal.Segments[0].EnterVestDate(newVestDate);
            if (multipleTranche)
            {
                modal.AddRows(1);
                modal.Segments[1].EnterVestDate(newVestDate.AddDays(14));
                modal.Segments[0].EnterShares("50");
            }
            modal.Save();

            ProcessPerformanceEvents.Load().VestWithReleaseMultiplier(award.AwardNumber, performanceFactor);
            grantDetailsProfile.Load();

            Assert.Multiple(() =>
            {
                Assert.That(grantDetailsProfile.GrantNumber, Is.EqualTo(award.AwardNumber), "AwardNumber");
                Assert.That(grantDetailsProfile.VestedDeferredAsDecimal, Is.Zero, "VestedDeferred");
                Assert.That(grantDetailsProfile.VestedReleasedAsDecimal, Is.EqualTo(award.SharesGranted * performanceFactor * .01m), "VestedReleased");
                decimal expectedCancelledShares = performanceFactor > 100 ? 0 : award.SharesGranted * (100 - performanceFactor) * .01m;
                Assert.That(grantDetailsProfile.CancelledSharesAsDecimal, Is.EqualTo(expectedCancelledShares), "CancelledShares");
                //Assert.That(grantDetailsProfile.VestedBalanceAsDecimal, Is.EqualTo(award.SharesGranted - expectedCancelledShares), "VestedBalance");
                //Assert.That(grantDetailsProfile.VestedBalanceAsDecimal, Is.EqualTo(award.SharesGranted), "VestedBalance");
                Assert.That(grantDetailsProfile.VestedBalanceAsDecimal, Is.EqualTo(award.SharesGranted * performanceFactor / 100m), "VestedBalance");
            });
        }
    }
}
