using EM.Entities.DataAccess.Interfaces;
using EM.Entities.Notifications;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;

namespace EM.Entities.DataAccess
{
    public class NotificationDal : INotificationDal
    {
        private readonly IOracleContext _context;
        public NotificationDal(IOracleContext context)
        {
            _context = context;
        }

        public DateTime? FEmsGetScheduledTime_FirstOrDefault(decimal scheduleId)
        {
            return _context.Database.SqlQuery<DateTime?>("select f_ems_get_scheduled_time(:scheduleId ,sysdate ,'S') from dual", scheduleId).FirstOrDefault();
        }
        
        public NOTIFICATION_AUTOMATION GetNotificationAutomationById(decimal notificationAutomationId)
        {
            return _context.NOTIFICATION_AUTOMATIONS.FirstOrDefault(x => x.NOTIFICATIONAUTOMATIONID == notificationAutomationId);
        }

        public IEnumerable<NOTIFICATION_AUTOMATION> GetNotificationAutomationEnabled()
        {
            return _context.NOTIFICATION_AUTOMATIONS
                .Include(n => n.BS__EMS_COMPANY)
                .Include(n => n.NOTIFICATION_SCHEDULE)
                .Include(n => n.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TYPE.NOTIFICATION_GROUP.EMS_FEATURE)
                .Where(n => n.ENABLED != null && n.ENABLED == "Y")
                .AsNoTracking()
                .AsEnumerable();
        }

        public IEnumerable<decimal> GetNotificationAutomationEnabledCompanies(decimal typeTemplateId)
        {
            return _context.NOTIFICATION_AUTOMATIONS
                .Where(n => n.TYPETEMPLATEID == typeTemplateId
                    && n.ENABLED != null
                    && n.ENABLED == "Y")
                .Select(n => n.COMPANYID);
        }

        public IDictionary<decimal, IEnumerable<decimal>> GetPartnerNotificationSchedulesIdsForTypeTemplateIds(decimal partnerId)
        {
            return _context.PARTINT_NOTIFICATIONS
                .Include(x => x.PARTINT_NOTIFICATION_SCHEDULE)
                .Where(x => x.PARTNERID == partnerId && x.PARTINT_NOTIFICATION_SCHEDULE.Any())
                .AsNoTracking()
                .ToDictionary(x => x.TYPETEMPLATEID, y => y.PARTINT_NOTIFICATION_SCHEDULE.Select(z => z.SCHEDULEID).AsEnumerable());
        }

        public decimal? GetTypeTemplateId(decimal partnerId, string typeCode)
        {
            return _context.PARTINT_NOTIFICATIONS
                .Include(pn => pn.NOTIFICATION_TYPE_TEMPLATE)
                .Include(pn => pn.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TYPE)
                .Where(pn => pn.PARTNERID == partnerId && pn.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TYPE.TYPECODE == typeCode)
                .Select(pn => pn.TYPETEMPLATEID)
                .FirstOrDefault();
        }

        public bool QueueIdExists(decimal id, decimal companyId)
        {
            return _context.NOTIFICATION_QUEUE.Any(x => x.QUEUEID == id
                && x.EMS_EQUITYHOLDER.COMPANYID == companyId);
        }
    }
}
