using System;
using System.Linq;
using EM.Entities.Repositories;
using EM.Tests.DataGeneration;
using Xunit;

namespace EM.Tests.RepositoryTests
{
    public class ESPPEnrollmentPeriodRepositoryTests : BaseTest
    {
        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetESPPEnrollmentPeriodsByEquityHolderIdTest()
        {
            int companyid = 118777;
            int equityHolderId = 2597364;
            var enrollmentPeriods = ESPPEnrollmentPeriodRepository.GetESPPEnrollmentPeriodsByEquityHolderId(companyid, equityHolderId);
            Assert.NotNull(enrollmentPeriods);
            Assert.True(enrollmentPeriods.Count > 0);
        }
    }
}
