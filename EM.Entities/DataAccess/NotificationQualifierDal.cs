using EM.BusinessLogic.Notifications.TypeCodeData;
using EM.Entities.DataAccess.Interfaces;
using Oracle.ManagedDataAccess.Client;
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

        public IEnumerable<decimal> GetEquityHolderIds_PkgNotification_SpGetValidParticipants(decimal brokerId, decimal companyId, string notificationTypeCode)
        {
            return _context.Database.SqlQuery<Onboarding>(
                @"begin pkg_notification.sp_get_valid_participants2(in_brokerId => :BROKERID, in_companyid => :COMPANYID, in_roleid => :ROLEID,  in_typecode => :TYPECODE, out_recordset => :RECORDSET); end;",
                new object[] {
                new OracleParameter("BROKERID",  brokerId),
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

        public decimal? GetCompanyDedicatedFixBroker(decimal companyId)
        {
            return _context.BS__EMS_COMPANIES
                .Where(c => c.COMPANYID == companyId)
                .Select(c => c.COMPANYDEDICATEDFIXBROKER)
                .FirstOrDefault();
        }
    }
}
