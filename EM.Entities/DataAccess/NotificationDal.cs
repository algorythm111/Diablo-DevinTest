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

        public virtual IEnumerable<NOTIFICATION_AUTOMATION> GetNotificationAutomationEnabled()
        {
            return _context.NOTIFICATION_AUTOMATIONS
                .Include(n => n.BS__EMS_COMPANY)
                .Include(n => n.NOTIFICATION_SCHEDULE)
                .Include(n => n.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TYPE.NOTIFICATION_GROUP.EMS_FEATURE)
                .Where(n => n.ENABLED != null && n.ENABLED == "Y")
                .AsNoTracking()
                .AsEnumerable();
        }

        public virtual IDictionary<decimal, IEnumerable<decimal>> GetPartnerNotificationSchedulesIdsForTypeTemplateIds(decimal partnerId)
        {
            return _context.PARTINT_NOTIFICATIONS
                .Include(x => x.PARTINT_NOTIFICATION_SCHEDULE)
                .Where(x => x.PARTNERID == partnerId && x.PARTINT_NOTIFICATION_SCHEDULE.Any())
                .AsNoTracking()
                .ToDictionary(x => x.TYPETEMPLATEID, y => y.PARTINT_NOTIFICATION_SCHEDULE.Select(z => z.SCHEDULEID).AsEnumerable());
        }

        public virtual DateTime? FEmsGetScheduledTime_FirstOrDefault(decimal scheduleId)
        {
            return _context.Database.SqlQuery<DateTime?>("select f_ems_get_scheduled_time(:scheduleId ,sysdate ,'S') from dual", scheduleId).FirstOrDefault();
        }

        public virtual (decimal? partnerId, decimal? companyId, decimal? equityHolderId) GetLotInfo(decimal lotId)
        {
            var entity = _context.EMS_LONG_SHARES_LOTS
                .Join(_context.PARTINT_ISSUERS,
                      lot => lot.COMPANYID,
                      pi => pi.COMPANYID,
                      (lot, pi) => new
                      {
                          lotId = lot.LOTID,
                          partnerId = pi.PARTNERID,
                          companyId = pi.COMPANYID,
                          equityholderId = lot.EQUITYHOLDERID
                      })
                .Where(lot => lot.lotId == lotId)
                .FirstOrDefault();

            return (entity.partnerId, entity.companyId, entity.equityholderId);
        }

        public virtual decimal GetTypeTemplateId(decimal partnerId, string typeCode)
        {
            return _context.PARTINT_NOTIFICATIONS
                .Include(pn => pn.NOTIFICATION_TYPE_TEMPLATE)
                .Include(pn => pn.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TYPE)
                .Where(pn => pn.PARTNERID == partnerId && pn.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TYPE.TYPECODE == typeCode)
                .Select(pn => pn.TYPETEMPLATEID)
                .FirstOrDefault();
        }
    }
}
