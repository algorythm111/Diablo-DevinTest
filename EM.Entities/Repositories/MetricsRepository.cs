using System;
using System.Collections.Generic;
using System.Linq;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.PerformanceMonitor;
using NewRelic.Api.Agent;

namespace EM.Entities.Repositories
{
    public class MetricsRepository : SessionInfoRepository, IMetricsRepository
    {
        public MetricsRepository(IOracleContext databaseContext) : base(databaseContext)
        {

        }
        
        [Transaction]
        public List<BdbiCacheLoads> getCacheLoads(int pageNum, DateTime? start, DateTime? end)
        {
            var bdbiCacheLoads = new List<BdbiCacheLoads>();

            var endDateTime = DateTime.Now.Date;
            var startDateTime = DateTime.Now.Date.AddDays(-7 * pageNum);

            if (start != null && end != null)
            {
                startDateTime = start.Value.Date;
                endDateTime = end.Value.Date.AddDays(1);
            }

            var entities = (from mbc in context.METRICS_BDBI_CACHELOADS
                            join c in context.BS__EMS_COMPANIES on mbc.COMPANYID equals c.COMPANYID
                            join cn in context.EMS_CONNECTORS on mbc.CONNECTORID equals cn.CONNECTORID
                            join cm in context.BS__EMS_COMPANIES on cn.COMPANYID equals cm.COMPANYID
                            where (mbc.LOADSTARTTIME >= startDateTime && mbc.LOADSTARTTIME < endDateTime)
                            select new
                            {
                                CONNECTORNAME = cm.COMPANYNAME,
                                COMPANYNAME = c.COMPANYNAME,
                                LOADTIME = mbc.LOADTIME,
                                TABLENAME = mbc.TABLENAME,
                                LOADSTARTTIME = mbc.LOADSTARTTIME,
                                LOADCOMPLETETIME = mbc.LOADCOMPLETETTIME
                            }).ToList();

            entities = entities.OrderBy(x => x.LOADSTARTTIME).ToList();

            foreach (var entity in entities)
            {
                if (entity.LOADSTARTTIME != null && entity.LOADSTARTTIME.DayOfWeek != DayOfWeek.Saturday && entity.LOADSTARTTIME.DayOfWeek != DayOfWeek.Sunday)
                {

                    var cacheLoad = new BdbiCacheLoads();
                    cacheLoad.connectorName = entity.CONNECTORNAME;
                    cacheLoad.companyName = entity.COMPANYNAME;
                    cacheLoad.loadTime = entity.LOADTIME;
                    cacheLoad.tableName = entity.TABLENAME;
                    cacheLoad.loadStartTime = entity.LOADSTARTTIME;
                    cacheLoad.loadCompleteTime = entity.LOADCOMPLETETIME;
                    bdbiCacheLoads.Add(cacheLoad);
                }
            }
            return bdbiCacheLoads.ToList();
        }
        [Transaction]
        public List<BdbiDailyDetail> getDailyDetail(int pageNum, DateTime? start, DateTime? end)
        {

            //var details = (from d in context.METRICS_BDBI_DAILYDETAIL //.Where(x=> x.COMPANYID == 115832 )
            //              group d by new { d.CONNECTORCOMPANYID, d.TIMESEGMENT} into g
            //              select new
            //              {
            //                  g.Key.CONNECTORCOMPANYID,
            //                  g.Key.TIMESEGMENT,
            //                  TotalCount = g.Count()
            //              });

            var bdbiDailyDetail = new List<BdbiDailyDetail>();
            var endDateTime = DateTime.Now.Date;
            var startTime = DateTime.Now.Date.AddDays(-7 * pageNum);
            var skipped = DateTime.Now.Date.AddDays(-7 * (pageNum-1));
            if (start != null && end != null){
                startTime = start.Value.Date;
                endDateTime = end.Value.Date.AddDays(1);
            }

            var entities = (from nc in context.EMS_CONNECTOR_COMPANY
                            join c in context.BS__EMS_COMPANIES on nc.COMPANYID equals c.COMPANYID
                            join n in context.EMS_CONNECTORS on nc.CONNECTORID equals n.CONNECTORID
                            join cn in context.BS__EMS_COMPANIES on n.COMPANYID equals cn.COMPANYID
                            join nt in context.EMS_CONNECTOR_TYPES on n.CONNECTORTYPEID equals nt.CONNECTORTYPEID
                            join ni in context.EMS_CONNECTOR_INTERFACE_TYPES on n.CONNECTORINTERFACETYPEID equals ni.CONNECTORINTERFACETYPEID
                            join mbd in context.METRICS_BDBI_DAILYDETAIL on c.COMPANYID equals mbd.COMPANYID
                            where (mbd.TIMESEGMENT >= startTime && mbd.TIMESEGMENT <= endDateTime && mbd.TIMESEGMENT < skipped)
                            //join d in details on mbd.CONNECTORCOMPANYID equals d.CONNECTORCOMPANYID
                            //where c.COMPANYID == 115832
                            select new
                            {
                                TIMESEGMENT = mbd.TIMESEGMENT,
                                CONNECTORNAME = cn.COMPANYNAME,
                                COMPANYNAME = c.COMPANYNAME,
                                CONNECTORTYPECODE = nt.CONNECTORTYPECODE,
                                TRANSFERTYPECODE = mbd.TRANSFERTYPECODE,
                                STARTTIME = mbd.STARTTIME,
                                ENDTIME = mbd.ENDTIME,
                                PROCESSINGTIME = mbd.PROCESSINGTIME,
                                //PROCESS = mbd.PROCESSINGTIME
                            }).ToList();


            entities = entities.OrderBy(x => x.TIMESEGMENT).ToList();
            // IEnumerable<IGrouping<DateTime?, DateTime?>> queryEntities =
            // entities.GroupBy(x => x.TIMESEGMENT, x => x.STARTTIME);


            foreach (var entity in entities)
            {
                if (entity.TIMESEGMENT != null && entity.TIMESEGMENT.Value.DayOfWeek != DayOfWeek.Saturday && entity.TIMESEGMENT.Value.DayOfWeek != DayOfWeek.Sunday)
                {

                    var dailyDetail = new BdbiDailyDetail();
                    var forGorF = entity.TRANSFERTYPECODE;
                    if (forGorF == "G")
                    {
                        dailyDetail.transferTypeCode = "Import";
                    }
                    else if (forGorF == "P")
                    {
                        dailyDetail.transferTypeCode = "Export";
                    }
                    else
                    {
                        dailyDetail.transferTypeCode = entity.TRANSFERTYPECODE;
                    }
                    dailyDetail.connectorName = entity.CONNECTORNAME;
                    dailyDetail.connectorTypeCode = entity.CONNECTORTYPECODE;
                    dailyDetail.companyName = entity.COMPANYNAME;
                    dailyDetail.timeSegment = entity.TIMESEGMENT;
                    dailyDetail.processingTime = entity.PROCESSINGTIME;
                    dailyDetail.startTime = entity.STARTTIME;
                    dailyDetail.endTime = entity.ENDTIME;
                    // dailyDetail.process = entity.PROCESSINGTIME;
                    bdbiDailyDetail.Add(dailyDetail);
                }
            }
            return bdbiDailyDetail;

        }

        [Transaction]
        public List<String> getBrokerNames()
        {

            var entities = (from n in context.EMS_CONNECTORS
                            join cn in context.BS__EMS_COMPANIES on n.COMPANYID equals cn.COMPANYID
                            join nt in context.EMS_CONNECTOR_TYPES on n.CONNECTORTYPEID equals nt.CONNECTORTYPEID
                            where nt.CONNECTORTYPECODE == "Broker"
                            select cn.COMPANYNAME).Distinct().ToList();

            return entities;

        }

        [Transaction]
        public List<BdbiBrokerActivityDailyDetail> getBrokerActivityDailyDetail(int pageNum, IEnumerable<String> selectedbrokerNames, IEnumerable<DateTime?> selectedDays)
        {
            var bdbiBrokerActivityDailyDetail = new List<BdbiBrokerActivityDailyDetail>();
            foreach (var selectedDay in selectedDays)
            {
                var startDateTime = DateTime.Now.Date;
                var endDateTime = DateTime.Now.Date.AddDays(+1);
                if (selectedDay != null)
                {
                    startDateTime = selectedDay.Value.Date;
                    endDateTime = selectedDay.Value.Date.AddDays(+1);
                }

                var companyIds = from c in context.BS__EMS_COMPANIES where selectedbrokerNames.Contains(c.COMPANYNAME) select c.COMPANYID;
                var segmentCounts = from c in context.METRICS_BDBI_DAILYDETAIL
                                    where c.COMPANYID != null && companyIds.Contains(c.CONNECTORCOMPANYID.Value)
                                    && c.TIMESEGMENT >= startDateTime && c.TIMESEGMENT <= endDateTime
                                    group c.TIMESEGMENT by c.TIMESEGMENT into g
                                    select new { TimeSegment = g.Key, Count = g.Count() };
                var segments = (from c in context.METRICS_BDBI_DAILYDETAIL
                                where c.TIMESEGMENT >= startDateTime && c.TIMESEGMENT <= endDateTime
                                select c.TIMESEGMENT.Value).ToList().Distinct().ToList();
                var entities = ((from s in segments
                                                 join sc in segmentCounts on s equals sc.TimeSegment into distinctSegmentCounts
                                                 from sc in distinctSegmentCounts.DefaultIfEmpty()
                                                 select new BdbiBrokerActivityDailyDetail { timeSegment = s, queueLength = sc == null ? 0 : sc.Count }).ToList()
                                                 .Where(s => s.timeSegment.Hour >= 14 && s.timeSegment.Hour <= 20 && s.timeSegment.DayOfWeek != DayOfWeek.Saturday 
                                                 && s.timeSegment.DayOfWeek != DayOfWeek.Sunday).OrderBy(x => x.timeSegment));

                bdbiBrokerActivityDailyDetail.AddRange(entities);
                }
            return bdbiBrokerActivityDailyDetail;

        }

        [Transaction]
        public List<BdbiHrpcActivity> getHrpcActivity(int pageNum, DateTime? start, DateTime? end)
        {
            var bdbiHrpcActivity = new List<BdbiHrpcActivity>();
            var endDateTime = DateTime.Now.Date;
            var startTime = DateTime.Now.Date.AddDays(-7 * pageNum);
            if (start != null && end != null)
            {
                startTime = start.Value.Date;
                endDateTime = end.Value.Date.AddDays(1);
            }

            var segmentCounts = (from c in context.METRICS_BDBI_DAILYDETAIL
                                    where c.COMPANYID != null && c.CONNECTORTYPEID == 2
                                    && c.TIMESEGMENT >= startTime && c.TIMESEGMENT <= endDateTime
                                    group c.TIMESEGMENT by c.TIMESEGMENT into g
                                    select new { TimeSegment = g.Key, Count = g.Count() }).OrderBy(x => x.TimeSegment);

             var segments = (from c in context.METRICS_BDBI_DAILYDETAIL
                                where c.TIMESEGMENT >= startTime && c.TIMESEGMENT <= endDateTime orderby c.TIMESEGMENT
                             select c.TIMESEGMENT.Value).ToList().Distinct().ToList();

            var entities = ((from s in segments
                                 join sc in segmentCounts on s equals sc.TimeSegment into distinctSegmentCounts
                                 from sc in distinctSegmentCounts.DefaultIfEmpty()
                                 select new BdbiHrpcActivity { timeSegment = s, queueLength = sc == null ? 0 : sc.Count }).ToList()
                                                 .Where(s => s.timeSegment.Hour >= 12 && s.timeSegment.Hour <= 20 && s.timeSegment.DayOfWeek != DayOfWeek.Saturday
                                                 && s.timeSegment.DayOfWeek != DayOfWeek.Sunday).OrderBy(x => x.timeSegment));

            bdbiHrpcActivity.AddRange(entities);

            return bdbiHrpcActivity;

        }

        [Transaction]
        public List<BdbiDailySummary> getDailySummary(int pageNum)
        {
            var bdbiDailySummary = new List<BdbiDailySummary>();
            var endDateTime = DateTime.Now.Date.AddDays(-7 * pageNum);
            var skipped = DateTime.Now.Date.AddDays(-7 * (pageNum - 1));

            var entities = (from mbd in context.METRICS_BDBI_DAILYSUMMARY
                            where (mbd.TIMESEGMENT >= endDateTime && mbd.TIMESEGMENT < skipped)
                            select new
                            {
                                TIMESEGMENT = mbd.TIMESEGMENT,
                                QUEUELENGTH = mbd.QUEUELENGTH
                            }).ToList();

            entities = entities.OrderBy(x => x.TIMESEGMENT).ToList();

            foreach (var entity in entities)
            {
                if (entity.TIMESEGMENT != null && entity.TIMESEGMENT.DayOfWeek != DayOfWeek.Saturday && entity.TIMESEGMENT.DayOfWeek != DayOfWeek.Sunday)
                {

                    var dailySummary = new BdbiDailySummary();
                    dailySummary.timeSegment = entity.TIMESEGMENT;
                    dailySummary.queueLength = entity.QUEUELENGTH;
                    bdbiDailySummary.Add(dailySummary);
                }
            }
            return bdbiDailySummary;
        }

        [Transaction]
        public List<BdbiFileTransfers> getFileTransfers(int pageNum)
        {
            var bdbiFileTransfers = new List<BdbiFileTransfers>();
            var endDateTime = DateTime.Now.Date.AddDays(-7 * pageNum);
            var skipped = DateTime.Now.Date.AddDays(-7 * (pageNum - 1));

            var entities = (from nc in context.EMS_CONNECTOR_COMPANY
                            join c in context.BS__EMS_COMPANIES on nc.COMPANYID equals c.COMPANYID
                            join n in context.EMS_CONNECTORS on nc.CONNECTORID equals n.CONNECTORID
                            join cn in context.BS__EMS_COMPANIES on n.COMPANYID equals cn.COMPANYID
                            join nt in context.EMS_CONNECTOR_TYPES on n.CONNECTORTYPEID equals nt.CONNECTORTYPEID
                            join ni in context.EMS_CONNECTOR_INTERFACE_TYPES on n.CONNECTORINTERFACETYPEID equals ni.CONNECTORINTERFACETYPEID
                            join mbf in context.METRICS_BDBI_FILETRANSFERS on c.COMPANYID equals mbf.COMPANYID
                            where (mbf.STARTTIME >= endDateTime && mbf.STARTTIME < skipped)
                            select new
                            {
                                CONNECTORNAME = cn.COMPANYNAME,
                                COMPANYNAME = c.COMPANYNAME,
                                CONNECTORTYPECODE = nt.CONNECTORTYPECODE,
                                TRANSFERTYPECODE = mbf.TRANSFERTYPECODE,
                                STARTTIME = mbf.STARTTIME,
                                ENDTIME = mbf.ENDTIME,
                                PROCESSINGTIME = mbf.PROCESSINGTIME
                            }).ToList();

            entities = entities.OrderBy(x => x.STARTTIME).ToList();

            foreach (var entity in entities)
            {
                if (entity.STARTTIME != null && entity.STARTTIME.DayOfWeek != DayOfWeek.Saturday && entity.STARTTIME.DayOfWeek != DayOfWeek.Sunday)
                {

                    var fileTransfers = new BdbiFileTransfers();
                    var forGorF = entity.TRANSFERTYPECODE;
                    if (forGorF == "G")
                    {
                        fileTransfers.transferTypeCode = "Import";
                    }
                    else if (forGorF == "P")
                    {
                        fileTransfers.transferTypeCode = "Export";
                    }
                    else
                    {
                        fileTransfers.transferTypeCode = entity.TRANSFERTYPECODE;
                    }
                    fileTransfers.connectorName = entity.CONNECTORNAME;
                    fileTransfers.connectorTypeCode = entity.CONNECTORTYPECODE;
                    fileTransfers.companyName = entity.COMPANYNAME;
                    fileTransfers.processingTime = (decimal?)entity.PROCESSINGTIME;
                    fileTransfers.startTime = entity.STARTTIME;
                    fileTransfers.endTime = entity.ENDTIME;
                    bdbiFileTransfers.Add(fileTransfers);
                }
            }
            return bdbiFileTransfers;
        }

        [Transaction]
        public List<String> getCompanyNames(int connectorTypeId)
        {
            var entities = (from n in context.EMS_CONNECTORS
                            join cn in context.BS__EMS_COMPANIES on n.COMPANYID equals cn.COMPANYID
                            join nt in context.EMS_CONNECTOR_TYPES on n.CONNECTORTYPEID equals nt.CONNECTORTYPEID
                            where nt.CONNECTORTYPEID.Equals(connectorTypeId)
                            select cn.COMPANYNAME).Distinct().ToList();
            return entities;
        }

        [Transaction]
        public List<BdbiDailyDetailForCompanies> getDailyDetailForCompaniesOnSelectedDays(int pageNum, int timeFrom, int timeTo, IEnumerable<String> selectedCompanyNames, IEnumerable<DateTime?> selectedDays, DateTime? endDay)
        {
            var bdbiDailyDetailForCompanies = new List<BdbiDailyDetailForCompanies>();
            foreach (var selectedDay in selectedDays)
            {
                var startDateTime = DateTime.Now.Date;
                var endDateTime = DateTime.Now.Date.AddDays(1);
                if (selectedDay != null && endDay != null)
                {
                    startDateTime = selectedDay.Value.Date;
                    endDateTime = endDay.Value.Date.AddDays(+1);
                }
                else if (selectedDay != null)
                {
                    startDateTime = selectedDay.Value.Date;
                    endDateTime = selectedDay.Value.Date.AddDays(+1);
                }

                var companyIds = from c in context.BS__EMS_COMPANIES where selectedCompanyNames.Contains(c.COMPANYNAME) select c.COMPANYID;
                var segmentCounts = from c in context.METRICS_BDBI_DAILYDETAIL
                                    join cn in context.BS__EMS_COMPANIES on c.CONNECTORCOMPANYID equals cn.COMPANYID
                                    where c.CONNECTORCOMPANYID != null && companyIds.Contains(c.CONNECTORCOMPANYID.Value)
                                    && c.TIMESEGMENT >= startDateTime && c.TIMESEGMENT <= endDateTime
                                    group c by new { c.TIMESEGMENT, cn.COMPANYNAME } into g
                                    select new { TimeSegment = g.Key.TIMESEGMENT, CompanyName = g.Key.COMPANYNAME , Count = g.Count() };
                var segments = (from c in context.METRICS_BDBI_DAILYDETAIL
                                where c.TIMESEGMENT >= startDateTime && c.TIMESEGMENT <= endDateTime
                                select c.TIMESEGMENT.Value).ToList().Distinct().ToList();

                var test_segment = (from s in segments
                                   join sc in segmentCounts on s equals sc.TimeSegment
                                    select new { s, sc.CompanyName, sc.Count }).ToList();

                var entities = ((from ts in test_segment 
                                 select new BdbiDailyDetailForCompanies { timeSegment = ts.s, companyName = ts.CompanyName , queueLength = ts.Count.ToString() == null ? 0 : ts.Count }).ToList()
                                                 .Where(s => s.timeSegment.Hour >= timeFrom && s.timeSegment.Hour <= timeTo && s.timeSegment.DayOfWeek != DayOfWeek.Saturday
                                                 && s.timeSegment.DayOfWeek != DayOfWeek.Sunday).OrderBy(x => x.timeSegment));

                bdbiDailyDetailForCompanies.AddRange(entities);
            }
            return bdbiDailyDetailForCompanies;
        }

    }
}
