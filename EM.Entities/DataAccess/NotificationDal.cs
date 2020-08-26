using EM.BusinessLogic.Documents.Enums;
using EM.BusinessLogic.Notifications.Enums;
using EM.Entities.Awards;
using EM.Entities.CompanyContacts;
using EM.Entities.DataAccess.Interfaces;
using EM.Entities.Documents;
using EM.Entities.Equityholders;
using EM.Entities.Exercises;
using EM.Entities.Notifications;
using EM.Entities.Securities;
using LinqKit;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;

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

        public Dictionary<string, string> GetCompanyNotificationConfiguration(decimal companyId)
        {
            return _context.NOTIFICATION_CONFIGS.Where(x => x.COMPANYID == companyId).ToDictionary(x => x.NOTIFICATION_CONFIG_NAME.NAME, x => x.VALUE);
        }

        public IQueryable<decimal> GetCompanyNotificationTypeTemplates(string code, decimal companyId)
        {
            return _context.NOTIFICATION_AUTOMATIONS.Where(x => x.COMPANYID == companyId
                    && x.ENABLED != null
                    && x.ENABLED.ToUpper() == "Y"
                    && x.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TYPE.TYPECODE != null
                    && x.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TYPE.TYPECODE == code)
                .Select(x => x.TYPETEMPLATEID);
        }

        public Dictionary<string, string> GetDefaultNotificationConfiguration()
        {
            return _context.NOTIFICATION_CONFIG_NAMES.ToDictionary(x => x.NAME, x => x.DEFAULTVALUE);
        }

        public IQueryable<decimal> GetDefaultNotificationTypeTemplates(string code)
        {
            return _context.NOTIFICATION_TYPE_TEMPLATES.Where(x => x.TYPEDEFAULT != null
                    && x.TYPEDEFAULT.ToUpper() == "Y"
                    && x.NOTIFICATION_TYPE.TYPECODE != null
                    && x.NOTIFICATION_TYPE.TYPECODE == code)
                .Select(x => x.TYPETEMPLATEID);
        }

        public IQueryable<decimal> GetEntityAssociatedNotificationTypIds(string code, decimal entityId, NotificationQueueType notificationQueueType)
        {
            var queueRecords = _context.NOTIFICATION_QUEUE
                .Where(x => x.NotificationQueueType == notificationQueueType
                    && x.ENTITYID == entityId
                    && x.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TYPE.TYPECODE == code);

            var groupTypeIds = queueRecords
                .SelectMany(x => x.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TYPE.NOTIFICATION_TYPE_GROUPS)
                .Where(x => x.NOTIFICATION_GROUP.NotificationGroupType == NotificationGroupType.Token)
                .SelectMany(x => x.NOTIFICATION_GROUP.NOTIFICATION_TYPE_GROUPS)
                .Select(x => x.NOTIFICATION_TYPE.TYPEID);

            return queueRecords
                .Select(x => x.NOTIFICATION_TYPE_TEMPLATE.TYPEID)
                .Union(groupTypeIds);
        }
        
        public IQueryable<decimal> GetFeatureIdsFromNotificationTypeCode(string code)
        {
            return _context.NOTIFICATION_TYPE_GROUPS.Where(x => x.NOTIFICATION_GROUP.NotificationGroupType == NotificationGroupType.Feature
                    && x.NOTIFICATION_GROUP.ENTITYID.HasValue
                    && x.NOTIFICATION_TYPE.TYPECODE != null
                    && x.NOTIFICATION_TYPE.TYPECODE == code)
                .Select(x => x.NOTIFICATION_GROUP.ENTITYID.Value);
        }

        public IQueryable<T> GetNonDocumentEnvelopeRecipientQueueData<T>(decimal companyId, Expression<Func<NOTIFICATION_QUEUE, EMS_EQUITYHOLDER, T>> equityHolderSelector) where T : class
        {
            return _context.NOTIFICATION_QUEUE
                .LeftJoin(_context.EMS_EQUITYHOLDERS.Where(x => x.COMPANYID == companyId),
                    q => new { Type = q.NotificationQueueType, ID = q.ENTITYID },
                    e => new { Type = NotificationQueueType.EquityHolderId, ID = e.EQUITYHOLDERID },
                    (q, e) => new { q, e = e == null ? null : equityHolderSelector.Invoke(q, e) })
                .LeftJoin(_context.BS__EMS_OPTION_GRANTS.Where(x => x.COMPANYID == companyId),
                    x => new { Type = x.q.NotificationQueueType, ID = x.q.ENTITYID },
                    g => new { Type = NotificationQueueType.GrantId, ID = g.GRANTID },
                    (x, g) => new { x.q, x.e, g = g == null ? null : equityHolderSelector.Invoke(x.q, g.EMS_EQUITYHOLDER) })
                .LeftJoin(_context.EMS_RS_AWARDS.Where(x => x.COMPANYID == companyId),
                    x => new { Type = x.q.NotificationQueueType, ID = x.q.ENTITYID },
                    ra => new { Type = NotificationQueueType.RsAwardId, ID = ra.RSAWARDID },
                    (x, ra) => new { x.q, x.e, x.g, ra = ra == null ? null : equityHolderSelector.Invoke(x.q, ra.EMS_EQUITYHOLDER) })
                .Select(x => x.e ?? x.g ?? x.ra)
                .Where(x => x != null);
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
                .Include(n => n.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TYPE.NOTIFICATION_TYPE_GROUPS)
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

        public IQueryable<decimal> GetNotificationEntityTokens(decimal entityId, NotificationQueueType notificationQueueType, decimal[] typeIdFilter)
        {
            return _context.NOTIFICATION_TOKENS
                .Where(x => x.NOTIFICATION_QUEUE.NotificationQueueType == notificationQueueType
                    && x.NOTIFICATION_QUEUE.ENTITYID == entityId
                    && typeIdFilter.Contains(x.NOTIFICATION_QUEUE.NOTIFICATION_TYPE_TEMPLATE.TYPEID))
                .Select(x => x.TOKENSTOREID);
        }

        public IDictionary<decimal, IEnumerable<decimal>> GetPartnerNotificationSchedulesIdsForTypeTemplateIds(decimal partnerId)
        {
            return _context.PARTINT_NOTIFICATIONS
                .Include(x => x.PARTINT_NOTIFICATION_SCHEDULE)
                .Where(x => x.PARTNERID == partnerId && x.PARTINT_NOTIFICATION_SCHEDULE.Any())
                .AsNoTracking()
                .ToDictionary(x => x.TYPETEMPLATEID, y => y.PARTINT_NOTIFICATION_SCHEDULE.Select(z => z.SCHEDULEID).AsEnumerable());
        }

        public IQueryable<decimal> GetPartnerNotificationTypeTemplates(string code, decimal partnerId)
        {
            return _context.PARTINT_NOTIFICATIONS.Where(x => x.PARTNERID == partnerId
                    && x.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TYPE.TYPECODE != null
                    && x.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TYPE.TYPECODE == code)
                .Select(x => x.TYPETEMPLATEID);
        }

        public T GetQueueData<T>(
            decimal queueId,
            Expression<Func<NOTIFICATION_QUEUE, DOCUMENT_ENVELOPE_RECIPIENT, COMPANY_CONTACT, T>> envelopeRecipientCompanyContactSelector,
            Expression<Func<NOTIFICATION_QUEUE, DOCUMENT_ENVELOPE_RECIPIENT, EMS_EQUITYHOLDER, T>> envelopeRecipientEquityHolderSelector,
            Expression<Func<NOTIFICATION_QUEUE, DOCUMENT_ENVELOPE_RECIPIENT, BS__EMS_STOCK_OPTION_EXERCISE, T>> envelopeRecipientExerciseSelector,
            Expression<Func<NOTIFICATION_QUEUE, DOCUMENT_ENVELOPE_RECIPIENT, EMS_RS_AWARD, T>> envelopeRecipientRsAwardSelector,
            Expression<Func<NOTIFICATION_QUEUE, DOCUMENT_ENVELOPE_RECIPIENT, BS__EMS_SECURITY_ISSUE, T>> envelopeRecipientSecurityIssueSelector,
            Expression<Func<NOTIFICATION_QUEUE, DOCUMENT_ENVELOPE_RECIPIENT, EMS_SEEDCAPITAL_SECURITY_ISSUE, T>> envelopeRecipientSeedIssueSelector,
            Expression<Func<NOTIFICATION_QUEUE, DOCUMENT_ENVELOPE_RECIPIENT, BS__EMS_OPTION_GRANT, T>> envelopeRecipientStockOptionSelector,
            Expression<Func<NOTIFICATION_QUEUE, DOCUMENT_ENVELOPE_RECIPIENT, T>> envelopeRecipientSelector,
            Expression<Func<NOTIFICATION_QUEUE, EMS_EQUITYHOLDER, T>> equityHolderSelector,
            Expression<Func<NOTIFICATION_QUEUE, BS__EMS_OPTION_GRANT, T>> grantSelector,
            Expression<Func<NOTIFICATION_QUEUE, EMS_RS_AWARD, T>> rsAwardSelector) where T : class
        {
            return _context.NOTIFICATION_QUEUE
                .Where(x => x.QUEUEID == queueId)
                .LeftJoin(_context.EMS_EQUITYHOLDERS,
                    q => new { Type = q.NotificationQueueType, Id = q.ENTITYID },
                    e => new { Type = NotificationQueueType.EquityHolderId, Id = e.EQUITYHOLDERID },
                    (q, e) => new { q, e = e == null ? null : equityHolderSelector.Invoke(q, e) })
                .LeftJoin(_context.BS__EMS_OPTION_GRANTS,
                    x => new { Type = x.q.NotificationQueueType, Id = x.q.ENTITYID },
                    g => new { Type = NotificationQueueType.GrantId, Id = g.GRANTID },
                    (x, g) => new { x.q, x.e, g = g == null ? null : grantSelector.Invoke(x.q, g) })
                .LeftJoin(_context.EMS_RS_AWARDS,
                    x => new { Type = x.q.NotificationQueueType, Id = x.q.ENTITYID },
                    ra => new { Type = NotificationQueueType.RsAwardId, Id = ra.RSAWARDID },
                    (x, ra) => new { x.q, x.e, x.g, ra = ra == null ? null : rsAwardSelector.Invoke(x.q, ra) })
                .LeftJoin(_context.DOCUMENT_ENVELOPE_RECIPIENTS,
                    x => new { Type = x.q.NotificationQueueType, Id = x.q.ENTITYID },
                    r => new { Type = NotificationQueueType.DocumentEnvelopeRecipientId, Id = r.DOCUMENTENVELOPERECIPIENTID },
                    (x, r) => new { x.q, x.e, x.g, x.ra, r })
                .LeftJoin(_context.DOCUMENT_ENVELOPE_RCPT_LINKS,
                    x => new { Type = x.q.NotificationQueueType, Id = x.q.ENTITYID },
                    l => new { Type = NotificationQueueType.DocumentEnvelopeRecipientId, Id = l.DOCUMENTENVELOPERECIPIENTID },
                    (x, l) => new { x.q, x.e, x.g, x.ra, x.r, l })
                .LeftJoin(_context.COMPANY_CONTACT,
                    x => new { Type = x.l.RecipientLinkType, Id = x.l.ENTITYLINKID },
                    lc => new { Type = RecipientLinkType.CompanyContact, Id = lc.ID },
                    (x, lc) => new { x.q, x.e, x.g, x.ra, x.r, x.l, lc = lc == null ? null : envelopeRecipientCompanyContactSelector.Invoke(x.q, x.r, lc) })
                .LeftJoin(_context.EMS_EQUITYHOLDERS,
                    x => new { Type = x.l.RecipientLinkType, Id = x.l.ENTITYLINKID },
                    le => new { Type = RecipientLinkType.EquityHolder, Id = le.EQUITYHOLDERID },
                    (x, le) => new { x.q, x.e, x.g, x.ra, x.r, x.l, x.lc, le = le == null ? null : envelopeRecipientEquityHolderSelector.Invoke(x.q, x.r, le) })
                .LeftJoin(_context.BS__EMS_STOCK_OPTION_EXERCISES,
                    x => new { Type = x.l.RecipientLinkType, Id = x.l.ENTITYLINKID },
                    lx => new { Type = RecipientLinkType.Exercise, Id = lx.EXERCISEID },
                    (x, lx) => new { x.q, x.e, x.g, x.ra, x.r, x.l, x.lc, x.le, lx = lx == null ? null : envelopeRecipientExerciseSelector.Invoke(x.q, x.r, lx) })
                .LeftJoin(_context.EMS_RS_AWARDS,
                    x => new { Type = x.l.RecipientLinkType, Id = x.l.ENTITYLINKID },
                    la => new { Type = RecipientLinkType.RsAward, Id = la.RSAWARDID },
                    (x, la) => new { x.q, x.e, x.g, x.ra, x.r, x.l, x.lc, x.le, x.lx, la = la == null ? null : envelopeRecipientRsAwardSelector.Invoke(x.q, x.r, la) })
                .LeftJoin(_context.BS__EMS_SECURITY_ISSUES,
                    x => new { Type = x.l.RecipientLinkType, Id = x.l.ENTITYLINKID },
                    ls => new { Type = RecipientLinkType.SecurityIssue, Id = ls.SECURITYISSUEID },
                    (x, ls) => new { x.q, x.e, x.g, x.ra, x.r, x.l, x.lc, x.le, x.lx, x.la, ls = ls == null ? null : envelopeRecipientSecurityIssueSelector.Invoke(x.q, x.r, ls) })
                .LeftJoin(_context.EMS_SEEDCAPITAL_SEC_ISSUE,
                    x => new { Type = x.l.RecipientLinkType, Id = x.l.ENTITYLINKID },
                    lsc => new { Type = RecipientLinkType.SeedCapitalIssue, Id = lsc.ID },
                    (x, lsc) => new { x.q, x.e, x.g, x.ra, x.r, x.l, x.lc, x.le, x.lx, x.la, x.ls, lsc = lsc == null ? null : envelopeRecipientSeedIssueSelector.Invoke(x.q, x.r, lsc) })
                .LeftJoin(_context.BS__EMS_OPTION_GRANTS,
                    x => new { Type = x.l.RecipientLinkType, Id = x.l.ENTITYLINKID },
                    lg => new { Type = RecipientLinkType.StockOption, Id = lg.GRANTID },
                    (x, lg) => new { x.q, x.e, x.g, x.ra, x.r, x.lc, x.le, x.lx, x.la, x.ls, x.lsc, lg = lg == null ? null : envelopeRecipientStockOptionSelector.Invoke(x.q, x.r, lg) })
                .Select(x => x.e ?? x.g ?? x.ra ?? x.lc ?? x.le ?? x.lx ?? x.la ?? x.ls ?? x.lsc ?? x.lg ?? (x.r == null ? null : envelopeRecipientSelector.Invoke(x.q, x.r)))
                .AsExpandable()
                .FirstOrDefault();

            //The code above only queries the database once but has some overhead the very first time it is called (after which EF caches the query). 
            //The code below results in the same object but requires two to three queries to the database (negligible first call overhead).

            //var queue = _context.NOTIFICATION_QUEUE
            //    .Where(x => x.QUEUEID == queueId)
            //    .Select(x => new { Type = x.NotificationQueueType, Id = x.ENTITYID })
            //    .FirstOrDefault();
            //if (queue == null) return null;
            //switch (queue.Type)
            //{
            //    case NotificationQueueType.DocumentEnvelopeRecipientId:
            //        var link = _context.DOCUMENT_ENVELOPE_RCPT_LINKS
            //            .Where(x => x.DOCUMENTENVELOPERECIPIENTID == queue.Id)
            //            .Select(x => new { Type = x.RecipientLinkType, Id = x.ENTITYLINKID })
            //            .FirstOrDefault();
            //        if (link == null) return null;
            //        var entity = _context.NOTIFICATION_QUEUE
            //            .Where(x => x.QUEUEID == queueId)
            //            .Join(_context.DOCUMENT_ENVELOPE_RECIPIENTS,
            //                q => q.ENTITYID,
            //                r => r.DOCUMENTENVELOPERECIPIENTID,
            //                (q, r) => new { q, r })
            //            .Join(_context.DOCUMENT_ENVELOPE_RCPT_LINKS,
            //                x => x.r.DOCUMENTENVELOPERECIPIENTID,
            //                l => l.DOCUMENTENVELOPERECIPIENTID,
            //                (x, l) => new { x.q, x.r, l });
            //        switch (link.Type)
            //        {
            //            case RecipientLinkType.CompanyContact:
            //                return entity
            //                    .LeftJoin(_context.COMPANY_CONTACT,
            //                        x => x.l.ENTITYLINKID,
            //                        c => c.ID,
            //                        (x, c) => new { x.q, x.r, c })
            //                    .Select(x => x.c == null ? envelopeRecipientSelector.Invoke(x.q, x.r) : envelopeRecipientCompanyContactSelector.Invoke(x.q, x.r, x.c))
            //                    .AsExpandable()
            //                    .FirstOrDefault();
            //            case RecipientLinkType.EquityHolder:
            //                return entity
            //                    .LeftJoin(_context.EMS_EQUITYHOLDERS,
            //                        x => x.l.ENTITYLINKID,
            //                        e => e.EQUITYHOLDERID,
            //                        (x, e) => new { x.q, x.r, e })
            //                    .Select(x => x.e == null ? envelopeRecipientSelector.Invoke(x.q, x.r) : envelopeRecipientEquityHolderSelector.Invoke(x.q, x.r, x.e))
            //                    .AsExpandable()
            //                    .FirstOrDefault();
            //            case RecipientLinkType.Exercise:
            //                return entity
            //                    .LeftJoin(_context.BS__EMS_STOCK_OPTION_EXERCISES,
            //                        x => x.l.ENTITYLINKID,
            //                        ex => ex.EXERCISEID,
            //                        (x, ex) => new { x.q, x.r, ex })
            //                    .Select(x => x.ex == null ? envelopeRecipientSelector.Invoke(x.q, x.r) : envelopeRecipientExerciseSelector.Invoke(x.q, x.r, x.ex))
            //                    .AsExpandable()
            //                    .FirstOrDefault();
            //            case RecipientLinkType.RsAward:
            //                return entity
            //                    .LeftJoin(_context.EMS_RS_AWARDS,
            //                        x => x.l.ENTITYLINKID,
            //                        ra => ra.RSAWARDID,
            //                        (x, ra) => new { x.q, x.r, ra })
            //                    .Select(x => x.ra == null ? envelopeRecipientSelector.Invoke(x.q, x.r) : envelopeRecipientRsAwardSelector.Invoke(x.q, x.r, x.ra))
            //                    .AsExpandable()
            //                    .FirstOrDefault();
            //            case RecipientLinkType.SecurityIssue:
            //                return entity
            //                    .LeftJoin(_context.BS__EMS_SECURITY_ISSUES,
            //                        x => x.l.ENTITYLINKID,
            //                        s => s.SECURITYISSUEID,
            //                        (x, s) => new { x.q, x.r, s })
            //                    .Select(x => x.s == null ? envelopeRecipientSelector.Invoke(x.q, x.r) : envelopeRecipientSecurityIssueSelector.Invoke(x.q, x.r, x.s))
            //                    .AsExpandable()
            //                    .FirstOrDefault();
            //            case RecipientLinkType.SeedCapitalIssue:
            //                return entity
            //                    .LeftJoin(_context.EMS_SEEDCAPITAL_SEC_ISSUE,
            //                        x => x.l.ENTITYLINKID,
            //                        sc => sc.ID,
            //                        (x, sc) => new { x.q, x.r, sc })
            //                    .Select(x => x.sc == null ? envelopeRecipientSelector.Invoke(x.q, x.r) : envelopeRecipientSeedIssueSelector.Invoke(x.q, x.r, x.sc))
            //                    .AsExpandable()
            //                    .FirstOrDefault();
            //            case RecipientLinkType.StockOption:
            //                return entity
            //                    .LeftJoin(_context.BS__EMS_OPTION_GRANTS,
            //                        x => x.l.ENTITYLINKID,
            //                        g => g.GRANTID,
            //                        (x, g) => new { x.q, x.r, g })
            //                    .Select(x => x.g == null ? envelopeRecipientSelector.Invoke(x.q, x.r) : envelopeRecipientStockOptionSelector.Invoke(x.q, x.r, x.g))
            //                    .AsExpandable()
            //                    .FirstOrDefault();
            //            default:
            //                throw new NotImplementedException($"{nameof(RecipientLinkType)} not implemented (Integer Value: {(int)link.Type}).");
            //        }
            //    case NotificationQueueType.EquityHolderId:
            //        return _context.NOTIFICATION_QUEUE
            //            .Where(x => x.QUEUEID == queueId)
            //            .Join(_context.EMS_EQUITYHOLDERS,
            //                q => q.ENTITYID,
            //                e => e.EQUITYHOLDERID,
            //                (q, e) => equityHolderSelector.Invoke(q, e))
            //            .AsExpandable()
            //            .FirstOrDefault();
            //    case NotificationQueueType.GrantId:
            //        return _context.NOTIFICATION_QUEUE
            //            .Where(x => x.QUEUEID == queueId)
            //            .Join(_context.BS__EMS_OPTION_GRANTS,
            //                q => q.ENTITYID,
            //                g => g.GRANTID,
            //                (q, g) => grantSelector.Invoke(q, g))
            //            .AsExpandable()
            //            .FirstOrDefault();
            //    case NotificationQueueType.RsAwardId:
            //        return _context.NOTIFICATION_QUEUE
            //            .Where(x => x.QUEUEID == queueId)
            //            .Join(_context.EMS_RS_AWARDS,
            //                q => q.ENTITYID,
            //                ra => ra.RSAWARDID,
            //                (q, ra) => rsAwardSelector.Invoke(q, ra))
            //            .AsExpandable()
            //            .FirstOrDefault();
            //    default:
            //        throw new NotImplementedException($"{nameof(NotificationQueueType)} not implemented (Integer Value: {(int)queue.Type}).");
            //}
        }

        public IQueryable<decimal> GetQueueRecordFeatureIds(decimal queueId)
        {
            return _context.NOTIFICATION_QUEUE
                .Where(x => x.QUEUEID == queueId)
                .SelectMany(x => x.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TYPE.NOTIFICATION_TYPE_GROUPS)
                .Where(x => x.NOTIFICATION_GROUP.NotificationGroupType == NotificationGroupType.Feature && x.NOTIFICATION_GROUP.ENTITYID.HasValue)
                .Select(x => x.NOTIFICATION_GROUP.ENTITYID.Value);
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
            var entity = _context.NOTIFICATION_QUEUE.Where(x => x.QUEUEID == id).Select(x => new { x.NotificationQueueType, x.ENTITYID }).FirstOrDefault();
            if (entity == null) return false;
            switch (entity.NotificationQueueType)
            {
                case NotificationQueueType.DocumentEnvelopeRecipientId:
                    return _context.DOCUMENT_ENVELOPE_RECIPIENTS.Any(x => x.DOCUMENTENVELOPERECIPIENTID == entity.ENTITYID
                        && x.DOCUMENT_ENVELOPE.DOCUMENT_PACKAGE.COMPANYID == companyId);
                case NotificationQueueType.EquityHolderId:
                    return _context.EMS_EQUITYHOLDERS.Any(x => x.EQUITYHOLDERID == entity.ENTITYID
                        && x.COMPANYID == companyId);
                case NotificationQueueType.GrantId:
                    return _context.BS__EMS_OPTION_GRANTS.Any(x => x.GRANTID == entity.ENTITYID
                        && x.COMPANYID == companyId);
                case NotificationQueueType.RsAwardId:
                    return _context.EMS_RS_AWARDS.Any(x => x.RSAWARDID == entity.ENTITYID
                        && x.COMPANYID == companyId);
                default:
                    throw new NotImplementedException();
            }
        }
    }
}
