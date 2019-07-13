using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Transactions.Enums;
using EM.Tests.UI.Factory;
using EM.Tests.UI.Model.Diablo.Administration.Grants;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;

namespace EM.Tests.UI.Admin.Transactions
{
    /// <summary>
    /// Cover TestCases 16148 - 16153
    /// </summary>
    [Category(TestCategory.ActiveBug)] //("Bug 31716:UX - Error while saving custom vesting schedule")]
    [Priority(2)]
    public class AccelerationFrom1 : BaseDiabloTest
    {
        EquityHolder equityHolder;

        PSSM pssm;
        PSUM psum;

        [SetUp]
        public void SetUp()
        {
            equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);

            var date = DateTime.Today.AddDays(-2);
            var vestingStartDate = date.AddDays(15);
            var planId = TestData.PlanId.OptionPlan;
            var vestingTemplateId = TestData.VestingTemplateId.Cliff;

            // Create PSSM 
            pssm = new PSSM
            {
                GrantDate = date,
                VestingStartDate = vestingStartDate,
                AccountingCreateDate = date,
                EquityHolder = equityHolder,
                PlanId = planId,
                VestingTemplateId = vestingTemplateId,
                PerformanceTreatmentType = PerformanceTreatmentType.Performance,
                PerformanceAwardType = PerformanceAwardType.Multiplier,
                MetricName = "Metric",
                MinimumPerformanceFactor = 0,
                MaximumPerformanceFactor = 200,
                SharesGranted = 100,
                MarketPriceAtAward = 100
            };

            pssm = ApiClient.CreateAndGetAward(pssm, true);

            // Create PSUM 
            psum = new PSUM
            {
                GrantDate = date,
                VestingStartDate = vestingStartDate,
                AccountingCreateDate = date,
                EquityHolder = equityHolder,
                PlanId = planId,
                VestingTemplateId = vestingTemplateId,
                PerformanceTreatmentType = PerformanceTreatmentType.Performance,
                PerformanceAwardType = PerformanceAwardType.Multiplier,
                MetricName = "Metric",
                MinimumPerformanceFactor = 0,
                MaximumPerformanceFactor = 200,
                SharesGranted = 100,
                MarketPriceAtAward = 100
            };

            psum = ApiClient.CreateAndGetAward(psum, true);
        }

        BaseAward GetAward(string TestCase)
        {
            switch (TestCase)
            {
                case "PSSM": return pssm;
                case "PSUM": return psum;
                default: throw new NotSupportedException();
            }
        }

        [TestCase(16148, 100)]
        [TestCase(16149, 60)]
        [TestCase(16150, 140)]
        public void AccelerateToSingle(int TC, int vesting)
        {
            SingleMethod(vesting, "PSUM", false);
            SingleMethod(vesting, "PSSM", false);
        }

        [TestCase(16151, 100)]
        [TestCase(16152, 60)]
        [TestCase(16153, 140)]
        public void AccelerateFirstFromTwo(int TC, int vesting)
        {
            SingleMethod(vesting, "PSUM", true);
            SingleMethod(vesting, "PSSM", true);
        }

        void SingleMethod(int performanceFactor, string type, bool several)
        {
            var date = DateTime.Today;
            var award = GetAward(type);
            var awardNumber = award.AwardNumber;

            ProcessPerformanceEvents.Load().CompleteCycleExpectingNoRecords(PerformanceEventType.VestWithRelease, awardNumber, performanceFactor, true);
            new GrantDetailsVestingSchedule(Driver, output, type, award.Id.ToString(), SecuredPage).Load();
            VestingScheduleMaintenanceActions.NewVestingSchedule().EnterDate(date).Save();

            var modal = VestingScheduleMaintenanceActions.ModifyVestingSchedule();
            modal.Segments[0].EnterVestDate(date);
            if (several)
            {
                modal.AddRows(1);
                modal.Segments[1].EnterVestDate(date.AddDays(14));
                modal.Segments[0].EnterShares("50");
            }
            modal.SaveIgnoringError();

            ProcessPerformanceEvents.Load().VestWithReleaseMultiplier(award.AwardNumber, performanceFactor); //TODO fix  No such grant. Need to change dates?
            var details = new GrantDetailsProfile(Driver, output, type, award.Id.ToString(), SecuredPage).Load();
            var coeff = several ? 0.5 : 1;
            // Assert.Equal(coeff * 100, details.VestedBalanceAsInt); //TODO expected value?
            Assert.AreEqual("0", details.VestedDeferred);
            Assert.AreEqual(coeff * performanceFactor, details.VestedReleasedAsInt);
            Assert.AreEqual(coeff * ((performanceFactor < 100) ? 100 - performanceFactor : 0), details.CancelledSharesAsInt);
        }
    }
}
