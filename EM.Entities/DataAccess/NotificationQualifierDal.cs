using EM.BusinessLogic.Notifications.TypeCodeData;
using EM.Entities.DataAccess.Interfaces;
using EM.Entities.Functions;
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

        public decimal GetNotificationQueueSateId(string notificationQueueState)
        {
            if (string.IsNullOrWhiteSpace(notificationQueueState))
            {
                return _context.NOTIFICATION_QUEUE_STATES
                    .Where(n => n.QUEUESTATECODE == null)
                    .Select(x => x.QUEUESTATEID)
                    .FirstOrDefault();
            }
            return _context.NOTIFICATION_QUEUE_STATES
                .Where(n => n.QUEUESTATECODE != null && n.QUEUESTATECODE.Trim().ToUpper() == notificationQueueState.Trim().ToUpper())
                .Select(x => x.QUEUESTATEID)
                .FirstOrDefault();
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

        public IEnumerable<decimal> GetEquityHolderIds_OptionsExpiring(decimal companyId, DateTime dateAfter, DateTime dateBefore, decimal typeTemplateId, decimal queueStateId)
        {
            //removed hardcoding
            //TODO(Dheeraj): add grantid to the resulting set - needs to be qualified against it to check whether it needs to be queued or not
            var equityHolderIds = _context.BS__EMS_OPTION_GRANTS.AsNoTracking().Where(x => x.COMPANYID == companyId &&
            (OracleFunctions.F_BS__EMS_GRANT_SHARE_BALANCE(x.GRANTID, DateTime.Now) > 0) &&
            x.EXPIRATIONDATE > dateAfter && x.EXPIRATIONDATE <= dateBefore && x.EQUITYHOLDERID != null)
            .LeftJoin(_context.NOTIFICATION_QUEUE.Where(n => n.QUEUESTATEID != queueStateId && n.TYPETEMPLATEID == typeTemplateId && n.TRANSACTIONID.HasValue),
            x => x.GRANTID,
            y => y.TRANSACTIONID,
            (x, y) => new { x.GRANTID, x.EQUITYHOLDERID, NOTIFICATIONQUEUE = y })
            .Where(e => e.NOTIFICATIONQUEUE == null).Select(x => x.EQUITYHOLDERID.Value).Distinct().AsEnumerable();

            return equityHolderIds;
        }
    }
}
