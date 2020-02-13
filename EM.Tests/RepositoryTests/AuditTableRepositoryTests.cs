using System.Collections.Generic;
using System.Linq;
using EM.BusinessLogic.Audits;
using Xunit;

namespace EM.Tests.RepositoryTests
{
    public class AuditTableRepositoryTests : BaseTest
    {
        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetAuditTableLookups001Test()
        {
            var a = AuditTableRepository.GetDeveloperOperationsAuditTableLookups(5, 1);
            Assert.NotNull(a);
        }
        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetAuditTableLookups002Test()
        {
            var a = AuditTableRepository.GetDeveloperOperationsAuditTableLookups(5, 2);
            Assert.NotNull(a);
        }
        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetAuditTableLookupsCountTest()
        {
            var a = AuditTableRepository.GetDeveloperOperationsAuditTableLookupsCount();
            Assert.True(a > 0);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetAuditTableRecords001Test()
        {
            var a = AuditTableRepository.GetDeveloperOperationsAuditTableRecords("AH_RS_AWARD_CANCELLATION", 5, 1);
            Assert.NotNull(a);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetAuditTableRecords002Test()
        {
            var a = AuditTableRepository.GetDeveloperOperationsAuditTableRecords("AH_RS_AWARD_CANCELLATION", 5, 2);
            Assert.NotNull(a);
        }


        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetDeveloperOptionsAuditTableRecordsCountTest()
        {
            var a = AuditTableRepository.GetDeveloperOperationsAuditTableRecordsCount("AH_RS_AWARD_CANCELLATION");
            Assert.True(a > 0);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetAuditTableDetailTest()
        {
            var a = AuditTableRepository.GetDeveloperOperationsAuditTableRecords("AH_RS_AWARD_CANCELLATION", 1, 1).FirstOrDefault();
            if (a != null)
            {
                var detail = AuditTableRepository.GetDeveloperOperationsAuditTableDetail((int)a.AUDID);
                Assert.NotNull(detail);
            }
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetWebsiteLogRecords001Test()
        {
            var a = AuditTableRepository.GetDeveloperOperationsWebsiteLogRecords(152504, 5, 1);
            Assert.NotNull(a);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetWebsiteLogRecords002Test()
        {
            var a = AuditTableRepository.GetDeveloperOperationsWebsiteLogRecords(152504, 5, 2);
            Assert.NotNull(a);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetWebsiteLogRecordsCountTest()
        {
            var a = AuditTableRepository.GetDeveloperOperationsWebsiteLogRecordsCount(152504);
            Assert.True(a > 0);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetCompaniesTest()
        {
            var c = AuditTableRepository.GetCompanies();
            Assert.NotNull(c);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetColumnsTest()
        {
            var rec = AuditTableRepository.GetColumns("ah_rs_award");
            Assert.NotNull(rec);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetAuditTableRecordsCountTest001()
        {
            var rec = AuditTableRepository.GetAuditTableRecordsCount(2, 2, 153752);
            Assert.True(rec > 0);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetAuditTableRecordsCountTest002()
        {
            var filters = new Dictionary<string, List<string>>();
            filters.Add("ahloginid", new List<string> {"verylongloginidwhichcannotbefoundanywhereamirightandthisisanegativetest"});
            filters.Add("ahcompanyname", new List<string> {"verylongcompanynamewhichcannotbefoundanywhereamirightandthisisanegativetest"});

            var rec = AuditTableRepository.GetAuditTableRecordsCount(2, 2, 153752, filters);
            Assert.True(rec == 0);
        }



        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetAuditTableRecordsTest001()
        {

            var rec = AuditTableRepository.GetAuditTableRecords(5, 1, 1, 1,153752);
            Assert.NotNull(rec);
            Assert.True(rec.Count == 5);

        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetAuditTableRecordsFilterTest002()
        {
            var filters = new Dictionary<string, List<string>>();
            filters.Add("equityholdercode", new List<string> {"IS4210"});
            var rec = AuditTableRepository.GetAuditTableRecords(5, 1, 1, 1,153752, filters);
            Assert.NotNull(rec);
            Assert.True(rec.Count > 0);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetAuditTableRecordTest003()
        {

            var rec = AuditTableRepository.GetAuditTableRecords(5, 1, 2, 2, 153752);
            Assert.NotNull(rec);
            Assert.True(rec.Count == 5);

        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetAuditTableRecordsWithFilterTest004()
        {

            var filters = new Dictionary<string, List<string>>();
            filters.Add("awardnumber", new List<string> {"rsu"});
            
            var rec = AuditTableRepository.GetAuditTableRecords(5, 1, 2, 2, 153752, filters);
            Assert.NotNull(rec);
            Assert.True(rec.Count > 0);

        }


        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetAuditTableRecordsJoinTest005()
        {
            var rec = AuditTableRepository.GetAuditTableRecords(5, 1, 7, 7, 153752);
            Assert.NotNull(rec);
            Assert.True(rec.Count == 5);

        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetAuditTableRecordsJoinTestFilter006()
        {

            var filters = new Dictionary<string, List<string>>();
            filters.Add("vestingscheduleid", new List<string> {"13692403"});
            filters.Add("segmentid", new List<string> {"1"});

            var rec = AuditTableRepository.GetAuditTableRecords(5, 1, 7, 7, 153752, filters);
            Assert.NotNull(rec);
            Assert.True(rec.Count > 0);

        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetOpenTabCountTestAwards007()
        {
            var data = AuditTableRepository.GetOpenTabCount(2, 153752);
            Assert.NotNull(data);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetOpenTabCountGrantsTest008()
        {
            var data = AuditTableRepository.GetOpenTabCount(8, 153752);
            Assert.NotNull(data);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetOpenTabCountAllTest009()
        {
            var data = AuditTableRepository.GetOpenTabCount(1, 153752);
            Assert.NotNull(data);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetOpenTabCountTestWithFilters010()
        {

            var filters = new Dictionary<string, List<string>>();
            filters.Add("ahloginid", new List<string> {"tl"});
            
            var data = AuditTableRepository.GetOpenTabCount(2, 153752, filters);
            Assert.NotNull(data);
        }

    }
}