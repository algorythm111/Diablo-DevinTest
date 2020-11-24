using EM.BusinessLogic.Notifications.Enums;
using EM.BusinessLogic.Notifications.TypeCodeData;
using EM.Entities.DataAccess.Interfaces;
using EM.Entities.Functions;
using EM.Entities.Notifications;
using LinqKit;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using NewRelic.Api.Agent;

namespace EM.Entities.DataAccess
{
    public class NotificationQualifierDal : INotificationQualifierDal
    {
        private readonly IOracleContext _context;
        public NotificationQualifierDal(IOracleContext context)
        {
            _context = context;
        }

        [Transaction]
        public IEnumerable<(NotificationQueueType notificationQueueType, decimal entityId)> GetGrantIdsFromWorkFlowContainingOptionGrantedNotQueued(decimal companyID, decimal typeTemplateId, string queueStateCode, string grantStatus, string workflowItemCode, DateTime onOrAfter)
        {
            if (string.IsNullOrWhiteSpace(queueStateCode) || string.IsNullOrWhiteSpace(grantStatus) || string.IsNullOrWhiteSpace(workflowItemCode))
            {
                return Enumerable.Empty<(NotificationQueueType notificationQueueType, decimal entityId)>();
            }

            return _context.EMS_WORKFLOW_QUEUES
                .Where(x => x.COMPANYID == companyID
                    && x.TRANSACTIONID.HasValue
                    && x.EMS_WORKFLOW_ITEM.EMS_WORKFLOW_ITEM_CODE.ITEMCODE == workflowItemCode
                    && (x.ASOFDATE >= onOrAfter || x.LASTMODDATETIME >= onOrAfter))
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
                        && x.NotificationQueueType == NotificationQueueType.GrantId),
                    g => g.GRANTID,
                    q => q.ENTITYID,
                    (g, q) => new { EQUITYHOLDERID = g.EQUITYHOLDERID.Value, g.GRANTID, NOTIFICATION_QUEUE = q })
                .Where(x => x.NOTIFICATION_QUEUE == null)
                .Select(x => new { x.EQUITYHOLDERID, x.GRANTID })
                .Distinct()
                .AsEnumerable()
                .Select(x=> (NotificationQueueType.GrantId, x.GRANTID));
        }

        [Transaction]
        public IEnumerable<(NotificationQueueType notificationQueueType, decimal entityId)> GetRsAwardIdsFromWorkFlowContainingRsAwardGrantedNotQueued(decimal companyID, decimal typeTemplateId, string queueStateCode, string grantStatus, string workflowItemCode, DateTime onOrAfter)
        {
            if (string.IsNullOrWhiteSpace(queueStateCode) || string.IsNullOrWhiteSpace(grantStatus) || string.IsNullOrWhiteSpace(workflowItemCode))
            {
                return Enumerable.Empty<(NotificationQueueType notificationQueueType, decimal entityId)>();
            }

            return _context.EMS_WORKFLOW_QUEUES
                .Where(x => x.COMPANYID == companyID
                    && x.TRANSACTIONID.HasValue
                    && x.EMS_WORKFLOW_ITEM.EMS_WORKFLOW_ITEM_CODE.ITEMCODE == workflowItemCode
                    && (x.ASOFDATE >= onOrAfter || x.LASTMODDATETIME >= onOrAfter))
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
                        && x.NotificationQueueType == NotificationQueueType.RsAwardId),
                    a => a.RSAWARDID,
                    q => q.ENTITYID,
                    (a, q) => new { EQUITYHOLDERID = a.EQUITYHOLDERID.Value, a.RSAWARDID, NOTIFICATION_QUEUE = q })
                .Where(x => x.NOTIFICATION_QUEUE == null)
                .Select(x => new { x.EQUITYHOLDERID, x.RSAWARDID })
                .Distinct()
                .AsEnumerable()
                .Select(x => (NotificationQueueType.RsAwardId, x.RSAWARDID)); ;
        }

        [Transaction]
        public IEnumerable<decimal> GetEquityHolderIdsWithNotificationQueueRecordsNotInGivenState(decimal typeTemplateId, decimal queueStateId, NotificationQueueType notificationQueueType)
        {
            //This method excludes NotificationQueueType.DocumentEnvelopeRecipientId and should not be used for document management notifications.
            //To satisfy the document management requirements, the notification engine will no longer require equity holder.
            //We are keeping certain equity holder methods for backwards compatibility (including this one).
            switch (notificationQueueType)
            {
                case NotificationQueueType.EquityHolderId:
                    return _context.NOTIFICATION_QUEUE.Where(n => n.TYPETEMPLATEID == typeTemplateId
                            && n.QUEUESTATEID != queueStateId
                            && n.NotificationQueueType == NotificationQueueType.EquityHolderId)
                        .Select(x => x.ENTITYID);
                case NotificationQueueType.GrantId:
                    return _context.NOTIFICATION_QUEUE.Where(n => n.TYPETEMPLATEID == typeTemplateId
                            && n.QUEUESTATEID != queueStateId
                            && n.NotificationQueueType == NotificationQueueType.GrantId)
                        .Join(_context.BS__EMS_OPTION_GRANTS.Where(x => x.EQUITYHOLDERID.HasValue), n => n.ENTITYID, g => g.GRANTID, (n, g) => g.EQUITYHOLDERID.Value);
                case NotificationQueueType.RsAwardId:
                    return _context.NOTIFICATION_QUEUE.Where(n => n.TYPETEMPLATEID == typeTemplateId
                            && n.QUEUESTATEID != queueStateId
                            && n.NotificationQueueType == NotificationQueueType.RsAwardId)
                        .Join(_context.EMS_RS_AWARDS.Where(x => x.EQUITYHOLDERID.HasValue), n => n.ENTITYID, a => a.RSAWARDID, (n, a) => a.EQUITYHOLDERID.Value);
                default:
                    throw new NotImplementedException();
            }
        }

        [Transaction]
        public IEnumerable<decimal> GetEquityHolderIds_PkgNotification_SpGetValidData(decimal brokerId, decimal companyId, string notificationTypeCode)
        {
            return _context.Database.SqlQuery<Onboarding>(
                @"begin pkg_notification.sp_get_valid_data(in_brokerId => :BROKERID, in_companyid => :COMPANYID, in_roleid => :ROLEID,  in_typecode => :TYPECODE, out_recordset => :RECORDSET); end;",
                new object[] {
                    new OracleParameter("BROKERID",  brokerId),
                    new OracleParameter("COMPANYID", companyId),
                    new OracleParameter("ROLEID",    null),
                    new OracleParameter("TYPECODE",  notificationTypeCode),
                    new OracleParameter("RECORDSET", OracleDbType.RefCursor, ParameterDirection.Output) })
                .Select(o => o.equityholderid);
        }

        [Transaction]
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

        [Transaction]
        public string GetNotificationTypeTemplateTypeCode(decimal typeTemplateId)
        {
            return _context.NOTIFICATION_TYPE_TEMPLATES
                .Include(x => x.NOTIFICATION_TYPE)
                .Where(x => x.TYPETEMPLATEID == typeTemplateId)
                .Select(x => x.NOTIFICATION_TYPE.TYPECODE)
                .FirstOrDefault();
        }

        [Transaction]
        public IEnumerable<(NotificationQueueType notificationQueueType, decimal entityId)> GetGrantIds_OptionsExpiring(decimal companyId, DateTime dateAfter, DateTime dateBefore, decimal typeTemplateId, decimal queueStateId, string grantStatus)
        {
            if (string.IsNullOrWhiteSpace(grantStatus))
            {
                return Enumerable.Empty<(NotificationQueueType notificationQueueType, decimal entityId)>();
            }
            return _context.BS__EMS_OPTION_GRANTS
                .AsNoTracking()
                .Where(x => x.COMPANYID == companyId
                    && x.EQUITYHOLDERID != null
                    && x.STATUS != null
                    && x.STATUS == grantStatus
                    && x.EXPIRATIONDATE > dateAfter
                    && x.EXPIRATIONDATE <= dateBefore
                    && (OracleFunctions.F_BS__EMS_GRANT_SHARE_BALANCE(x.GRANTID, DateTime.Now) > 0))
                .LeftJoin(_context.NOTIFICATION_QUEUE.Where(n => n.QUEUESTATEID != queueStateId
                        && n.TYPETEMPLATEID == typeTemplateId
                        && n.NotificationQueueType == NotificationQueueType.GrantId),
                    x => x.GRANTID,
                    y => y.ENTITYID,
                    (x, y) => new { x.GRANTID, EQUITYHOLDERID = x.EQUITYHOLDERID.Value, NOTIFICATIONQUEUE = y })
                .Where(e => e.NOTIFICATIONQUEUE == null)
                .Distinct()
                .AsEnumerable()
                .Select(x => (NotificationQueueType.GrantId, x.GRANTID));
        }
    }
}
