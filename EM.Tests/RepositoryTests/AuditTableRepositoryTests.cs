using System.Collections.Generic;
using System.Linq;
using EM.BusinessLogic.Audits;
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
        public void GetAuditTableRecords003Test()
        {
            var columns = new[] { "companyid", "publiclytraded", "tickersymbol", "fiscalyearend", "status", "companyname", "clientcompanyid"  };
            var a = AuditTableRepository.GetAuditTableRecords("AH_COMPANY", columns, 100, 1, 153561);
            Assert.NotNull(a);
        }

        [Fact]
        public void GetAuditTableRecordsWithUserIncluded003Test()
        {
            var columns = new[] { "companyid", "publiclytraded", "tickersymbol", "fiscalyearend", "status", "companyname", "clientcompanyid"  };
            var a = AuditTableRepository.GetAuditTableRecords("AH_COMPANY", columns, 100, 1, 153561, true);
            Assert.NotNull(a);
        }

        [Fact]
        public void GetAuditTableRecordsWithFiltersAndDataTypes001Test()
        {
            var columns = new[] { "companyid", "publiclytraded", "tickersymbol", "fiscalyearend", "status", "companyname", "clientcompanyid"  };

            var filters = new Dictionary<string, List<string>>();
            var dataTypes = new Dictionary<string, string>();

            filters.Add("companyid", new List<string> { "151617" });

            dataTypes.Add("companyid", "number");

            var a = AuditTableRepository.GetAuditTableRecords("AH_COMPANY", columns, 100, 1, 153561, false, filters, dataTypes);
            Assert.NotNull(a);
        }

        [Fact]
        public void GetAuditTableRecordsWithFiltersAndDataTypesWithUser001Test()
        {
            var columns = new[] { "companyid", "publiclytraded", "tickersymbol", "fiscalyearend", "status", "companyname", "clientcompanyid"  };

            var filters = new Dictionary<string, List<string>>();
            var dataTypes = new Dictionary<string, string>();

            filters.Add("companyid", new List<string> { "151617" });

            dataTypes.Add("companyid", "number");

            var a = AuditTableRepository.GetAuditTableRecords("AH_COMPANY", columns, 100, 1,153561,  true, filters, dataTypes);
            Assert.NotNull(a);
        }

        [Fact]
        public void GetAuditRecordsCountTest001()
        {
            var columns = new[] { "companyid", "publiclytraded", "tickersymbol", "fiscalyearend", "status", "companyname", "clientcompanyid" };
            var a = AuditTableRepository.GetAuditRecordsCount("AH_COMPANY", columns, 153752, true);
            Assert.True(a > 0);
        }

        [Fact]
        public void GetAuditRecordsCountWithFilterTest001()
        {
            var columns = new[] { "rsawardid", "equityholderid", "awarddate", "sharesorunitsissued", "restrictedstocktypecode", "marketpriceataward", "vestingscheduleid", "vestingstartdate", "status" };
            var filters = new Dictionary<string, List<string>>();
            var dataTypes = new Dictionary<string, string>();

            filters.Add("restrictedstocktypecode", new List<string> { "U" });

            dataTypes.Add("restrictedstocktypecode", "varchar2");
            var a = AuditTableRepository.GetAuditRecordsCount("ah_rs_award", columns, 101025, true, filters, dataTypes);
            Assert.True(a > 0);
        }

        [Fact]
        public void GetDeveloperOptionsAuditTableRecordsCountTest()
        {
            var a = AuditTableRepository.GetDeveloperOptionsAuditTableRecordsCount("AH_RS_AWARD_CANCELLATION");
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

        [Fact]
        [Trait("Category", "Unit Test")]
        public void GetColumnsTest()
        {
            var rec = AuditTableRepository.GetColumns("ah_rs_award");
            Assert.NotNull(rec);
        }

        [Fact]
        [Trait("Category", "Unit Test")]
        public void GetAuditTableRecordsWithAuditParam001AwardTest()
        {
            var auditParam = new AuditParam
            {
                TableName = "ah_rs_award",
                IsCompnayfilter = true
            };

            var rec = AuditTableRepository.GetAuditTableRecords(5, 1, auditParam, 153752);
            Assert.NotNull(rec);
        }

        [Fact]
        [Trait("Category", "Unit Test")]
        public void GetAuditTableRecordsVestingScheduleC002Test()
        {
            var auditParam = new AuditParam
            {
                TableName = "ah_bs_vesting_schedule",
                JoinInfoList = new List<AuditJoinInfo>()
            };

            var joinInfo = new AuditJoinInfo
            {
                TableName = "ems_rs_award",
                AuditTableName = "ah_rs_award"
            };

            var rec = AuditTableRepository.GetAuditTableRecords(5, 1, auditParam, 153752);
            Assert.NotNull(rec);
        }

        [Fact]
        [Trait("Category", "Unit Test")]
        public void GetAuditTableRecordsVestingScheduleSegmentChildC002Test()
        {
            var auditParam = new AuditParam
            {
                TableName = "ah_bs_vesting_sched_seg",
                JoinInfoList = new List<AuditJoinInfo>(),
                IsCompnayfilter = false
            };

            var joinInfo = new AuditJoinInfo
            {
                Alias = "bs__ems_vesting_sched_segment",
                TableName = "(select a.vestingscheduleid, b.companyid from bs__ems_vesting_schedule a, ems_rs_award b where a.vestingscheduleid = b.vestingscheduleid)",
                AuditTableName = "ah_bs_vesting_schedule",
                Join = "a.vestingscheduleid = bs__ems_vesting_sched_segment.vestingscheduleid and bs__ems_vesting_sched_segment.companyid = :companyId",
                DefaultSelect = "vestingscheduleid, companyid"
            };

            auditParam.JoinInfoList.Add(joinInfo); 


            var rec = AuditTableRepository.GetAuditTableRecords(5, 1, auditParam,153752);
            Assert.NotNull(rec);
        }

        [Fact]
        [Trait("Category", "Unit Test")]
        public void GetAuditTableRecordsVestingScheduleSegmentChildC003Test()
        {
            var auditParam = new AuditParam
            {
                TableName = "ah_bs_vesting_sched_seg",
                JoinInfoList = new List<AuditJoinInfo>(),
                IsCompnayfilter = false
            };

            var joinInfo = new AuditJoinInfo
            {
                Alias = "bs__ems_vesting_sched_segment",
                TableName = "bs__ems_vesting_schedule",
                AuditTableName = "ah_bs_vesting_schedule",
                Join = "a.vestingscheduleid = bs__ems_vesting_sched_segment.vestingscheduleid",
                DefaultSelect = "vestingscheduleid"
            };

            var joinInfo1 = new AuditJoinInfo
            {
                Alias = "ems_rs_award",
                TableName = "ems_rs_award",
                AuditTableName = "ah_rs_award",
                Join = "bs__ems_vesting_sched_segment.vestingscheduleid = ems_rs_award.vestingscheduleid and ems_rs_award.companyid = :companyId",
                DefaultSelect = "vestingscheduleid, companyid"
            };

            auditParam.JoinInfoList.Add(joinInfo); 
            auditParam.JoinInfoList.Add(joinInfo1); 


            var rec = AuditTableRepository.GetAuditTableRecords(5, 1, auditParam,153752);
            Assert.NotNull(rec);
        }
    }
}