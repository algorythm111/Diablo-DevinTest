using EM.BusinessLogic.Notifications.TypeCodeData;
using EM.Entities.DataAccess.Interfaces;
using EM.Entities.Notifications;
using LinqKit;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;

namespace EM.Entities.DataAccess
{
    public class NotificationQualifierDal : INotificationQualifierDal
    {
        private readonly IOracleContext _context;
        public NotificationQualifierDal(IOracleContext context)
        {
            _context = context;
        }

        public IEnumerable<(decimal EquityHolderId, decimal? TransactionId)> GetEquityHolderIdsFromWorkFlowContainingOptionGrantedNotQueued(decimal companyID, decimal typeTemplateId, string queueStateCode, string grantStatus, string workflowItemCode, DateTime onOrAfter)
        {
            if (string.IsNullOrWhiteSpace(queueStateCode) || string.IsNullOrWhiteSpace(grantStatus) || string.IsNullOrWhiteSpace(workflowItemCode))
            {
                return Enumerable.Empty<(decimal, decimal?)>();
            }

            return _context.EMS_WORKFLOW_QUEUES
                .Where(x => x.COMPANYID == companyID
                    && x.TRANSACTIONID.HasValue
                    && x.EMS_WORKFLOW_ITEM.EMS_WORKFLOW_ITEM_CODE.ITEMCODE == workflowItemCode
                    && x.ASOFDATE >= onOrAfter
                    && x.LASTMODDATETIME >= onOrAfter)
                .Join(
                    _context.BS__EMS_OPTION_GRANTS.Where(x => x.COMPANYID == companyID
                        && x.EQUITYHOLDERID.HasValue
                        && x.STATUS != null
                        && x.STATUS == grantStatus),
                    wq => wq.TRANSACTIONID.Value,
                    g => g.GRANTID,
                    (wq, g) => g)
                .LeftJoin(
                    _context.NOTIFICATION_QUEUE.Where(x => x.TYPETEMPLATEID == typeTemplateId
                        && (x.NOTIFICATION_QUEUE_STATE.QUEUESTATECODE == null || x.NOTIFICATION_QUEUE_STATE.QUEUESTATECODE != queueStateCode)
                        && x.QUEUETIMESTAMP >= onOrAfter
                        && x.TRANSACTIONID.HasValue),
                    g => new { EQUITYHOLDERID = g.EQUITYHOLDERID.Value, g.GRANTID },
                    q => new { q.EQUITYHOLDERID, GRANTID = q.TRANSACTIONID.Value },
                    (g, q) => new { EQUITYHOLDERID = g.EQUITYHOLDERID.Value, g.GRANTID, NOTIFICATION_QUEUE = q })
                .Where(x => x.NOTIFICATION_QUEUE == null)
                .Select(x => new { x.EQUITYHOLDERID, x.GRANTID })
                .Distinct()
                .AsEnumerable()
                .Select(x=> (x.EQUITYHOLDERID, x.GRANTID as decimal?));
        }

        public IEnumerable<(decimal EquityHolderId, decimal? TransactionId)> GetEquityHolderIdsFromWorkFlowContainingRsAwardGrantedNotQueued(decimal companyID, decimal typeTemplateId, string queueStateCode, string grantStatus, string workflowItemCode, DateTime onOrAfter)
        {
            if (string.IsNullOrWhiteSpace(queueStateCode) || string.IsNullOrWhiteSpace(grantStatus) || string.IsNullOrWhiteSpace(workflowItemCode))
            {
                return Enumerable.Empty<(decimal, decimal?)>();
            }

            return _context.EMS_WORKFLOW_QUEUES
                .Where(x => x.COMPANYID == companyID
                    && x.TRANSACTIONID.HasValue
                    && x.EMS_WORKFLOW_ITEM.EMS_WORKFLOW_ITEM_CODE.ITEMCODE == workflowItemCode
                    && x.ASOFDATE >= onOrAfter
                    && x.LASTMODDATETIME >= onOrAfter)
                .Join(
                    _context.EMS_RS_AWARDS.Where(x => x.COMPANYID == companyID
                        && x.EQUITYHOLDERID.HasValue
                        && x.STATUS != null
                        && x.STATUS == grantStatus),
                    wq => wq.TRANSACTIONID.Value,
                    a => a.RSAWARDID,
                    (wq, a) => a)
                .LeftJoin(
                    _context.NOTIFICATION_QUEUE.Where(x => x.TYPETEMPLATEID == typeTemplateId
                        && (x.NOTIFICATION_QUEUE_STATE.QUEUESTATECODE == null || x.NOTIFICATION_QUEUE_STATE.QUEUESTATECODE != queueStateCode)
                        && x.QUEUETIMESTAMP >= onOrAfter
                        && x.TRANSACTIONID.HasValue),
                    a => new { EQUITYHOLDERID = a.EQUITYHOLDERID.Value, a.RSAWARDID },
                    q => new { q.EQUITYHOLDERID, RSAWARDID = q.TRANSACTIONID.Value },
                    (a, q) => new { EQUITYHOLDERID = a.EQUITYHOLDERID.Value, a.RSAWARDID, NOTIFICATION_QUEUE = q })
                .Where(x => x.NOTIFICATION_QUEUE == null)
                .Select(x => new { x.EQUITYHOLDERID, x.RSAWARDID })
                .Distinct()
                .AsEnumerable()
                .Select(x => (x.EQUITYHOLDERID, x.RSAWARDID as decimal?)); ;
        }

        public IEnumerable<decimal> GetEquityHolderIdsWithNotificationQueueRecordsNotInGivenState(decimal typeTemplateId, decimal queueStateId)
        {
            return _context.NOTIFICATION_QUEUE
                    .Where(n => n.TYPETEMPLATEID == typeTemplateId && n.QUEUESTATEID != queueStateId)
                    .Select(n => n.EQUITYHOLDERID)
                    .ToArray();
        }

        public IEnumerable<decimal> GetEquityHolderIds_PkgNotification_SpGetValidParticipants(decimal companyId, string notificationTypeCode)
        {
            return _context.Database.SqlQuery<Onboarding>(
                @"begin pkg_notification.sp_get_valid_participants(in_companyid => :COMPANYID, in_roleid => :ROLEID,  in_typecode => :TYPECODE, out_recordset => :RECORDSET); end;",
                new object[] {
                new OracleParameter("COMPANYID", companyId),
                new OracleParameter("ROLEID",    null),
                new OracleParameter("TYPECODE",  notificationTypeCode),
                new OracleParameter("RECORDSET", OracleDbType.RefCursor, ParameterDirection.Output) }).Select(o => o.equityholderid);
        }

        public decimal? GetNotificationQueueSateId(string notificationQueueState)
        {
            NOTIFICATION_QUEUE_STATE entity = null;
            if (string.IsNullOrWhiteSpace(notificationQueueState))
            {
                entity = _context.NOTIFICATION_QUEUE_STATES.AsNoTracking().Where(n => n.QUEUESTATECODE == null).FirstOrDefault();
            }
            else
            {
                entity = _context.NOTIFICATION_QUEUE_STATES
                    .AsNoTracking()
                    .Where(n => n.QUEUESTATECODE != null && n.QUEUESTATECODE.Trim().ToUpper() == notificationQueueState.Trim().ToUpper())
                    .FirstOrDefault();
            }
            return entity?.QUEUESTATEID;
        }

        public string GetNotificationTypeTemplateTypeCode(decimal typeTemplateId)
        {
            return _context.NOTIFICATION_TYPE_TEMPLATES
                .Include(x => x.NOTIFICATION_TYPE)
                .Where(x => x.TYPETEMPLATEID == typeTemplateId)
                .Select(x => x.NOTIFICATION_TYPE.TYPECODE)
                .FirstOrDefault();
        }

        public byte[] GetParticipantAdvisorAccountNumber(decimal equityHolderId, decimal brokerId)
        {
            return _context.EMS_PARTICIPANT_ADVISORS
                .Where(p => p.EQUITYHOLDERID == equityHolderId && p.BROKERID == brokerId)
                .Select(x => x.ACCOUNTNUMBER)
                .FirstOrDefault();
        }
    }
}
