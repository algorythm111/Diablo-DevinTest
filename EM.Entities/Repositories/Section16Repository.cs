using System;
using System.Collections.Generic;
using System.Linq;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Section16;
using EM.Entities.Functions;
using EM.Entities.Helpers;
using EM.Entities.Results;
using EM.Utilities.Extensions;
using NewRelic.Api.Agent;

namespace EM.Entities.Repositories
{
    public class Section16Repository : SessionInfoRepository, ISection16Repository
    {
        private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        public Section16Repository(IOracleContext databaseContext)
            : base(databaseContext)
        {

        }


        [Transaction]
        public List<Section16Event> GetSection16Events(int companyId, int pageSize, int pageNum)
        {
            var entities = context.EMS_SECTION16_EVENT_LOG.Where(x => x.COMPANYID == companyId && x.TRANSACTIONTYPECODE == "o").Select(x => new
            {
                x.SECTION16EVENTLOGID,
                x.FORMTYPE,
                x.TRANSACTIONDATE,
                x.TRANSACTIONTYPE,
                x.TRANSACTIONID,
                x.TRANSACTIONPRICE,
                x.SHARESTRANSACTED,
                x.FILEDDATE,                
                name = OracleFunctions.F_EMS_EQUITYHOLDER_NAME(x.EQUITYHOLDERID,"H",null,null),
                transId = context.BS__EMS_OPTION_GRANTS.Where(y=>y.GRANTID == x.TRANSACTIONID).Max(y=>y.GRANTNUMBER)
            }).Union(context.EMS_SECTION16_EVENT_LOG.Where(x => x.COMPANYID == companyId && x.TRANSACTIONTYPECODE == "r").Select(x => new
            {
                x.SECTION16EVENTLOGID,
                x.FORMTYPE,
                x.TRANSACTIONDATE,
                x.TRANSACTIONTYPE,
                x.TRANSACTIONID,
                x.TRANSACTIONPRICE,
                x.SHARESTRANSACTED,
                x.FILEDDATE,
                name = OracleFunctions.F_EMS_EQUITYHOLDER_NAME(x.EQUITYHOLDERID, "H", null, null),
                transId = context.EMS_RS_AWARDS.Where(y=>y.RSAWARDID == x.TRANSACTIONID).Max(y=>y.AWARDNUMBER)
            })).Union(context.EMS_SECTION16_EVENT_LOG.Where(x => x.COMPANYID == companyId && x.TRANSACTIONTYPECODE == "e").Select(x => new
            {
                x.SECTION16EVENTLOGID,
                x.FORMTYPE,
                x.TRANSACTIONDATE,
                x.TRANSACTIONTYPE,
                x.TRANSACTIONID,
                x.TRANSACTIONPRICE,
                x.SHARESTRANSACTED,
                x.FILEDDATE,
                name = OracleFunctions.F_EMS_EQUITYHOLDER_NAME(x.EQUITYHOLDERID, "H", null, null),
                transId = context.BS__EMS_STOCK_OPTION_EXERCISES.Where(y=>y.EXERCISEID == x.TRANSACTIONID).Max(y=>y.BS__EMS_OPTION_GRANT.GRANTNUMBER)
            })).Union(context.EMS_SECTION16_EVENT_LOG.Where(x => x.COMPANYID == companyId && x.TRANSACTIONTYPECODE == "v").Select(x => new
            {
                x.SECTION16EVENTLOGID,
                x.FORMTYPE,
                x.TRANSACTIONDATE,
                x.TRANSACTIONTYPE,
                x.TRANSACTIONID,
                x.TRANSACTIONPRICE,
                x.SHARESTRANSACTED,
                x.FILEDDATE,
                name = OracleFunctions.F_EMS_EQUITYHOLDER_NAME(x.EQUITYHOLDERID, "H", null, null),
                transId = context.EMS_RS_TAXABLE_EVENTS.Where(y=>y.RSAWARDID==x.TRANSACTIONID).Max(y=>y.EMS_RS_AWARD.AWARDNUMBER)
            })).Union(context.EMS_SECTION16_EVENT_LOG.Where(x => x.COMPANYID == companyId && x.TRANSACTIONTYPECODE == "s").Select(x => new
            {
                x.SECTION16EVENTLOGID,
                x.FORMTYPE,
                x.TRANSACTIONDATE,
                x.TRANSACTIONTYPE,
                x.TRANSACTIONID,
                x.TRANSACTIONPRICE,
                x.SHARESTRANSACTED,
                x.FILEDDATE,
                name = OracleFunctions.F_EMS_EQUITYHOLDER_NAME(x.EQUITYHOLDERID, "H", null, null),
                transId = x.EMS_EQUITYHOLDER.EQUITYHOLDERCODE
            })).Union(context.EMS_SECTION16_EVENT_LOG.Where(x => x.COMPANYID == companyId && (x.TRANSACTIONTYPECODE == "a" || x.TRANSACTIONTYPECODE == "d"))
            .Select(x => new
            {
                x.SECTION16EVENTLOGID,
                x.FORMTYPE,
                x.TRANSACTIONDATE,
                x.TRANSACTIONTYPE,
                x.TRANSACTIONID,
                x.TRANSACTIONPRICE,
                x.SHARESTRANSACTED,
                x.FILEDDATE,
                name = OracleFunctions.F_EMS_EQUITYHOLDER_NAME(x.EQUITYHOLDERID, "H", null, null),
                transId = context.BS__EMS_SECURITY_ISSUES.Where(y=>y.SECURITYISSUEID == x.TRANSACTIONID).Max(y=>y.BS__EMS_SECURITIES.CERTIFICATEPREFIX)
            }))
            .OrderBy(x => x.name).ThenBy(x=>x.FORMTYPE).ThenBy(x => x.TRANSACTIONDATE).ThenBy(x => x.TRANSACTIONTYPE);
            var materializedEntities = entities.Skip(pageSize * (pageNum - 1)).Take(pageSize).ToList(); 

            var events = new List<Section16Event>();
            foreach (var entity in materializedEntities)
            {
                var ev = new Section16Event();
                ev.Id = entity.SECTION16EVENTLOGID.ToInt();
                ev.Participant = entity.name;
                ev.FormType = entity.FORMTYPE;
                ev.TransactionDate = entity.TRANSACTIONDATE;
                ev.TransactionType = entity.TRANSACTIONTYPE;
                ev.TransactionId = entity.transId;
                ev.SharesTransacted = entity.SHARESTRANSACTED?.ToInt() ?? 0;
                ev.TransactionPrice = entity.TRANSACTIONPRICE ?? 0;
                ev.FilingDate = entity.FILEDDATE;
                events.Add(ev);
            }

            return events;
        }

        [Transaction]
        public ISaveResult UpdateFilingDate(int companyId, int section16EventId, DateTime filingDate)
        {
            var ev = context.EMS_SECTION16_EVENT_LOG.FirstOrDefault(x=>x.COMPANYID == companyId && x.SECTION16EVENTLOGID == section16EventId);
            if (ev == null)
            {
                var errResult = new ErrorResult();
                errResult.Errors.Add("Could not locate event");
                return errResult;
            }

            var result = new SaveResult();
            try
            {
                ev.FILEDDATE = filingDate.Date;
                result.RecordsChanged += context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error("Unable to update filing date",ex);
                result.AddError("Unable to update filing date");
            }
            return result;
        }

        [Transaction]
        public ISaveResult DeleteSection16Event(int companyId, int section16EventId)
        {
            var ev = context.EMS_SECTION16_EVENT_LOG.FirstOrDefault(x => x.COMPANYID == companyId && x.SECTION16EVENTLOGID == section16EventId);
            if (ev == null)
            {
                var errResult = new ErrorResult();
                errResult.Errors.Add("Could not locate event");
                return errResult;
            }

            var result = new SaveResult();
            try
            {
                context.EMS_SECTION16_EVENT_LOG.Remove(ev);
                result.RecordsChanged += context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error("Unable to delete event", ex);
                result.AddError("Unable to delete event");
            }
            return result;
        }
    }
}
