using System;
using System.Linq;
using EM.Entities.Repositories;
using EM.Tests.DataGeneration;
using Xunit;

namespace EM.Tests.RepositoryTests
{
    public class ESPPEnrollmentRepositoryTests : BaseTest
    {
        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetESPPEnrollmentsByEquityHolderIdTest()
        {
            int companyid = 118777;
            int equityHolderId = 2597364;
            var enrollments = ESPPEnrollmentRepository.GetESPPEnrollmentsByEquityHolderId(companyid, equityHolderId);
            Assert.NotNull(enrollments);
            Assert.True(enrollments.Count > 0);
            var payrollElections = enrollments.Select(x => x.PayrollElections);
            Assert.NotNull(payrollElections);
            Assert.True(payrollElections.Count() > 0);
        }
    }
}
