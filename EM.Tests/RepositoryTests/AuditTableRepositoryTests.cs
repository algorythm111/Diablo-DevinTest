using System.Linq;
using Xunit;

namespace EM.Tests.RepositoryTests
{
    public class AuditTableRepositoryTests : BaseTest
    {
        [Fact]
        public void GetAuditTableLookups001Test()
        {
            var a = AuditTableRepository.GetAuditTableLookups(5, 1);
            Assert.NotNull(a);
        }
        [Fact]
        public void GetAuditTableLookups002Test()
        {
            var a = AuditTableRepository.GetAuditTableLookups(5, 2);
            Assert.NotNull(a);
        }
        [Fact]
        public void GetAuditTableLookupsCountTest()
        {
            var a = AuditTableRepository.GetAuditTableLookupsCount();
            Assert.True(a > 0);
        }

        [Fact]
        public void GetAuditTableRecords001Test()
        {
            var a = AuditTableRepository.GetAuditTableRecords("AH_RS_AWARD_CANCELLATION", 5, 1);
            Assert.NotNull(a);
        }

        [Fact]
        public void GetAuditTableRecords002Test()
        {
            var a = AuditTableRepository.GetAuditTableRecords("AH_RS_AWARD_CANCELLATION", 5, 2);
            Assert.NotNull(a);
        }

        [Fact]
        public void GetAuditTableRecordsCountTest()
        {
            var a = AuditTableRepository.GetAuditTableRecordsCount("AH_RS_AWARD_CANCELLATION");
            Assert.True(a > 0);
        }

        [Fact]
        public void GetAuditTableDetailTest()
        {
            var a = AuditTableRepository.GetAuditTableRecords("AH_RS_AWARD_CANCELLATION", 1, 1).FirstOrDefault();
            if (a != null)
            {
                var detail = AuditTableRepository.GetAuditTableDetail((int)a.AUDID);
                Assert.NotNull(detail);
            }
        }

        [Fact]
        public void GetWebsiteLogRecords001Test()
        {
            var a = AuditTableRepository.GetWebsiteLogRecords(152504, 5, 1);
            Assert.NotNull(a);
        }

        [Fact]
        public void GetWebsiteLogRecords002Test()
        {
            var a = AuditTableRepository.GetWebsiteLogRecords(152504, 5, 2);
            Assert.NotNull(a);
        }

        [Fact]
        public void GetWebsiteLogRecordsCountTest()
        {
            var a = AuditTableRepository.GetWebsiteLogRecordsCount(152504);
            Assert.True(a > 0);
        }

        [Fact]
        public void GetCompaniesTest()
        {
            var c = AuditTableRepository.GetCompanies();
            Assert.NotNull(c);
        }
    }
}