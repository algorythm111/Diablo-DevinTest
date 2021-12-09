using System;
using System.Collections.Generic;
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


        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetESPPEnrollmentListTest()
        {
            int companyid = 664772; // 664772 - "Visa, Inc."
            var enrollments = ESPPEnrollmentRepository.GetESPPEnrollmentList(companyid, 100, 1, null);
            Assert.Equal(100, enrollments.Item2.Count);
            Assert.True(enrollments.Item1 > 100);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetESPPEnrollmentListWithFilterTest()
        {
            int companyid = 664772; // 664772 - "Visa, Inc."
            var filters = new Dictionary<string, List<string>>() { { "equityholdercode", new List<string>() { "0000256" } } };
            var enrollments = ESPPEnrollmentRepository.GetESPPEnrollmentList(companyid, 100, 1, filters);
            Assert.Equal(100, enrollments.Item2.Count);
            Assert.True(enrollments.Item1 > 100);
            Assert.True(enrollments.Item2.All(x => x.Equityholdercode.Contains("0000256")));
        }
    }
}
