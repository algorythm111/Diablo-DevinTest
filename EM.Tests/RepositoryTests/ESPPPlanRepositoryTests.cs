using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using EM.BusinessLogic.ESPP;
using EM.BusinessLogic.ESPP.Enums;
using EM.Tests.Helpers;
using Xunit;

namespace EM.Tests.RepositoryTests
{
    public class EsppPlanRepositoryTests : BaseTest    
    {
        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetEsppPlansList()
        {
            int companyid = 106371;

            var esppPlans = ESPPPlansRepository.GetEsppPlans(companyid);

            Assert.Equal(true, esppPlans.Any(x => x.PlanName == "2017 Plan"));
            Assert.Equal(true, esppPlans.Any(x => x.PlanName == "2016 Test Plan"));
            Assert.Equal(false, esppPlans.Any(x => x.PlanName == "Employee Plan"));

        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetEsppPlansListOpDuration()
        {
            int companyid = 106371;

            var esppPlans = ESPPPlansRepository.GetEsppPlans(companyid);

            Assert.Equal(true, esppPlans.Any(x => x.OfferingPeriodDurationMonths == 24));
            Assert.Equal(true, esppPlans.Any(x => x.OfferingPeriodDurationMonths == 12));
            Assert.Equal(false, esppPlans.Any(x => x.OfferingPeriodDurationMonths == 10));

        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetEsppPlansListReserveShares()
        {
            int companyid = 106371;

            var esppPlans = ESPPPlansRepository.GetEsppPlans(companyid);

            Assert.Equal(true, esppPlans.Any(x => x.ReserveShares == 2000000));
            Assert.Equal(true, esppPlans.Any(x => x.ReserveShares == 100000000));
            Assert.Equal(false, esppPlans.Any(x => x.ReserveShares == 10));

        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetEsppPlan()
        {
            int PlanId = 32682;
            var esppPlan = ESPPPlansRepository.GetEsppPlan(PlanId);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void DeleteEsppPlan()
        {
            int planId = 54844;
            ESPPPlansRepository.DeleteEsppPlan(planId);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void SaveEsppPlan()
        {
            int PlanId = 32682;
            var esppPlan = ESPPPlansRepository.GetEsppPlan(PlanId);
            esppPlan.ParticipantWdContribSuspendOption = ESPPPlanParticpantWdSuspendRefund.withdrawsuspend;
            ESPPPlansRepository.SaveEsppPlan(0, esppPlan);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetEsppOfferingPeriodsListByEquityHolderIdTest()
        {
            int companyId = 108151;
            int equityHolderId = 652372;
            var plans = ESPPPlansRepository.GetEsppPlansByEquityHolderId(companyId, equityHolderId);
            Assert.NotNull(plans);
            Assert.True(plans.Count > 0);
        }
    }
}
