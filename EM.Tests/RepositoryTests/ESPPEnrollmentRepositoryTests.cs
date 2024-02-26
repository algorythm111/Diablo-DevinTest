using System.Collections.Generic;
using System.Linq;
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
        public void GetESPPEnrollmentList()
        {
            const int companyid = 139980; // 139980 - "YOUR COMPANY"
            var enrollments = ESPPEnrollmentRepository.GetESPPEnrollmentList(companyid, 100, 1, null);
            Assert.Equal(6, enrollments.Item2.Count);
            Assert.Equal(6, enrollments.Item1);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void PayrollCurrencyTestInMultiCurrency()
        {
            const int companyid = 111751; // 111751 - "YOUR COMPANY"
            Dictionary<string, List<string>> filters = new Dictionary<string, List<string>>();
            filters.Add("equityholdercode", new List<string> { "V-107" });
            filters.Add("opName", new List<string> { "001" });
            filters.Add("enrollmentId", new List<string> { "1609593" });


            var enrollments = ESPPEnrollmentRepository.GetESPPEnrollmentList(companyid, 100, 1, filters);
            Assert.Equal("CNY", enrollments.Item2[0].PayrollCurrency); // Currency should be there for Doller amount
            Assert.DoesNotContain("$",enrollments.Item2[0].PayrollAmount); // Doller sign shoul not be there
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void PayrollCurrencyTestInNonMultiCurrency()
        {
            const int companyid = 140237; // 140237 - "YOUR COMPANY"
            Dictionary<string, List<string>> filters = new Dictionary<string, List<string>>();
            filters.Add("equityholdercode", new List<string> { "Purchase0041" });
            filters.Add("opName", new List<string> { "OP1" });
            filters.Add("enrollmentId", new List<string> { "1609614" });


            var enrollments = ESPPEnrollmentRepository.GetESPPEnrollmentList(companyid, 100, 1, filters);
            Assert.Null(enrollments.Item2[0].PayrollCurrency);//Currency should be null
            Assert.Contains("$", enrollments.Item2[0].PayrollAmount); // Doller sign should be there
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetESPPEnrollmentListTest()
        {
            const int companyid = 664772; // 664772 - "Visa, Inc."
            var enrollments = ESPPEnrollmentRepository.GetESPPEnrollmentList(companyid, 100, 1, null);
            Assert.Equal(100, enrollments.Item2.Count);
            Assert.True(enrollments.Item1 > 100);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetESPPEnrollmentListWithFilterTest()
        {
            const int companyid = 664772; // 664772 - "Visa, Inc."
            const string equityHolderCode = "000025637";
            var filters = new Dictionary<string, List<string>>() { { "equityholdercode", new List<string>() { equityHolderCode } } };
            var enrollments = ESPPEnrollmentRepository.GetESPPEnrollmentList(companyid, 100, 1, filters);
            Assert.True(enrollments.Item2.All(x => x.Equityholdercode.Contains("000025637")));
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetESPPEnrollmentListWithSortTest()
        {
            const int companyid = 664772; // 664772 - "Visa, Inc."
            var enrollments = ESPPEnrollmentRepository.GetESPPEnrollmentList(companyid, 100, 1, null, "terminationDate");
        }
    }
}
