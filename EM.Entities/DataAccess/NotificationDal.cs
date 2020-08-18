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

        //public (decimal? companyDedicatedFixBroker, decimal companyId, string email, decimal entityLinkId, string firstName, string lastName, RecipientLinkType recipientLinkType, string smsPhone) GetEntityDataForDocumentEnvelopeRecipient(decimal documentEnvelopeRecipientId)
        //{

        //    var entity = _context.DOCUMENT_ENVELOPE_RECIPIENTS
        //        .Where(x => x.DOCUMENTENVELOPERECIPIENTID == documentEnvelopeRecipientId)
        //        .Join(_context.DOCUMENT_ENVELOPE_RCPT_LINKS,
        //            r => r.DOCUMENTENVELOPERECIPIENTID,
        //            l => l.DOCUMENTENVELOPERECIPIENTID,
        //            (r, l) => new
        //            {
        //                r.DOCUMENT_ENVELOPE.DOCUMENT_PACKAGE.BS__EMS_COMPANY.COMPANYDEDICATEDFIXBROKER,
        //                r.DOCUMENT_ENVELOPE.DOCUMENT_PACKAGE.BS__EMS_COMPANY.COMPANYID,
        //                r.EMAIL,
        //                l.ENTITYLINKID,
        //                r.FIRSTNAME,
        //                r.LASTNAME,
        //                r.SMSPHONE,
        //                l.RecipientLinkType
        //            })
        //        .Single();
        //    return (entity.COMPANYDEDICATEDFIXBROKER, entity.COMPANYID, entity.EMAIL, entity.ENTITYLINKID, entity.FIRSTNAME, entity.LASTNAME, entity.RecipientLinkType, entity.SMSPHONE);
        //}

        //public (decimal? companyDedicatedFixBroker, decimal companyId, string emailAddress, decimal equityHolderId) GetEntityDataForEquityHolder(decimal equityHolderId)
        //{
        //    var entity = _context.EMS_EQUITYHOLDERS
        //        .Where(x => x.EQUITYHOLDERID == equityHolderId && x.COMPANYID.HasValue)
        //        .Select(x => new { x.BS__EMS_COMPANY.COMPANYDEDICATEDFIXBROKER, x.BS__EMS_COMPANY.COMPANYID, x.EMAILADDRESS, x.EQUITYHOLDERID })
        //        .Single();
        //    return (entity.COMPANYDEDICATEDFIXBROKER, entity.COMPANYID, entity.EMAILADDRESS, entity.EQUITYHOLDERID);
        //}

        //public (decimal? companyDedicatedFixBroker, decimal companyId, string emailAddress, decimal equityHolderId, decimal grantId) GetEntityDataForOptionGrant(decimal grantId)
        //{
        //    var entity = _context.BS__EMS_OPTION_GRANTS
        //        .Where(x => x.GRANTID == grantId && x.EQUITYHOLDERID.HasValue && x.COMPANYID.HasValue)
        //        .Select(x => new { x.BS__EMS_COMPANY.COMPANYDEDICATEDFIXBROKER, x.BS__EMS_COMPANY.COMPANYID, x.EMS_EQUITYHOLDER.EMAILADDRESS, x.EMS_EQUITYHOLDER.EQUITYHOLDERID, x.GRANTID })
        //        .Single();
        //    return (entity.COMPANYDEDICATEDFIXBROKER, entity.COMPANYID, entity.EMAILADDRESS, entity.EQUITYHOLDERID, entity.GRANTID);
        //}

        //public (decimal? companyDedicatedFixBroker, decimal companyId, string emailAddress, decimal equityHolderId, decimal rsAwardId) GetEntityDataForRsAward(decimal rsAwardId)
        //{
        //    var entity = _context.EMS_RS_AWARDS
        //        .Where(x => x.RSAWARDID == rsAwardId && x.EQUITYHOLDERID.HasValue && x.COMPANYID.HasValue)
        //        .Select(x => new { x.BS__EMS_COMPANY.COMPANYDEDICATEDFIXBROKER, x.BS__EMS_COMPANY.COMPANYID, x.EMS_EQUITYHOLDER.EMAILADDRESS, x.EMS_EQUITYHOLDER.EQUITYHOLDERID, x.RSAWARDID })
        //        .Single();
        //    return (entity.COMPANYDEDICATEDFIXBROKER, entity.COMPANYID, entity.EMAILADDRESS, entity.EQUITYHOLDERID, entity.RSAWARDID);
        //}

        //public (decimal? equityHolderId, decimal grantId) GetEquityHolderAndGrantIdsFromExercise(decimal exerciseId, decimal companyId)
        //{
        //    var entity = _context.BS__EMS_STOCK_OPTION_EXERCISES
        //        .Where(x => x.EXERCISEID == exerciseId
        //            && x.BS__EMS_OPTION_GRANT != null
        //            && x.BS__EMS_OPTION_GRANT.COMPANYID.HasValue
        //            && x.BS__EMS_OPTION_GRANT.COMPANYID.Value == companyId)
        //        .Select(x => new { x.BS__EMS_OPTION_GRANT.EQUITYHOLDERID, x.BS__EMS_OPTION_GRANT.GRANTID })
        //        .Single();
        //    return (entity.EQUITYHOLDERID, entity.GRANTID);
        //}

        //public decimal? GetEquityHolderIdFromCompanyContact(decimal id, decimal companyId)
        //{
        //    return _context.COMPANY_CONTACT.Where(x => x.ID == id && x.COMPANYID == companyId).Select(x => x.EQUITYHOLDERID).Single();
        //}

        //public decimal? GetEquityHolderIdFromOptionGrant(decimal grantId, decimal companyId)
        //{
        //    return _context.BS__EMS_OPTION_GRANTS
        //        .Where(x => x.GRANTID == grantId && x.COMPANYID.HasValue && x.COMPANYID.Value == companyId)
        //        .Select(x => x.EQUITYHOLDERID)
        //        .Single();
        //}

        //public decimal? GetEquityHolderIdFromRsAward(decimal rsAwardId, decimal companyId)
        //{
        //    return _context.EMS_RS_AWARDS
        //        .Where(x => x.RSAWARDID == rsAwardId && x.COMPANYID.HasValue && x.COMPANYID.Value == companyId)
        //        .Select(x => x.EQUITYHOLDERID)
        //        .Single();
        //}

        //public decimal? GetEquityHolderIdFromSecurityIssue(decimal securityIssueId, decimal companyId)
        //{
        //    return _context.BS__EMS_SECURITY_ISSUES
        //        .Where(x => x.SECURITYISSUEID == securityIssueId && x.COMPANYID == companyId)
        //        .Select(x => x.EQUITYHOLDERID)
        //        .Single();
        //}

        //public decimal GetEquityHolderIdFromSeedCapitalSecurityIssue(decimal id, decimal companyId)
        //{
        //    return _context.EMS_SEEDCAPITAL_SEC_ISSUE
        //        .Where(x => x.ID == id && x.COMPANYID == companyId)
        //        .Select(x => x.EQUITYHOLDERID)
        //        .Single();
        //}

        public IQueryable<decimal> GetNotificationEntityTokens(string code, decimal entityId, NotificationQueueType notificationQueueType)
        {
            return _context.NOTIFICATION_TOKENS.Where(x => x.NOTIFICATION_QUEUE.NotificationQueueType == notificationQueueType
                    && x.NOTIFICATION_QUEUE.ENTITYID == entityId
                    && x.NOTIFICATION_QUEUE.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TYPE.TYPECODE != null
                    && x.NOTIFICATION_QUEUE.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TYPE.TYPECODE == code)
                .Select(x => x.TOKENSTOREID)
                .Union(_context.NOTIFICATION_TYPE_GROUPS.Where(x => x.NOTIFICATION_GROUP.NotificationGroupType == NotificationGroupType.Token
                        && x.NOTIFICATION_TYPE.TYPECODE != null
                        && x.NOTIFICATION_TYPE.TYPECODE == code)
                    .Select(x => x.NOTIFICATION_TYPE)
                    .Join(_context.NOTIFICATION_TOKENS.Where(x => x.NOTIFICATION_QUEUE.NotificationQueueType == notificationQueueType
                            && x.NOTIFICATION_QUEUE.ENTITYID == entityId),
                        x => x.TYPEID,
                        y => y.NOTIFICATION_QUEUE.NOTIFICATION_TYPE_TEMPLATE.TYPEID,
                        (x, y) => y.TOKENSTOREID));
        }

        public IQueryable<decimal> GetFeatureIdsFromNotificationTypeCode(string code)
        {
            return _context.NOTIFICATION_TYPE_GROUPS.Where(x => x.NOTIFICATION_GROUP.NotificationGroupType == NotificationGroupType.Feature
                    && x.NOTIFICATION_GROUP.ENTITYID.HasValue
                    && x.NOTIFICATION_TYPE.TYPECODE != null
                    && x.NOTIFICATION_TYPE.TYPECODE == code)
                .Select(x => x.NOTIFICATION_GROUP.ENTITYID.Value);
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

        public IQueryable<T> GetQueueEntityData<T>(
            decimal queueId,
            Expression<Func<NOTIFICATION_QUEUE, DOCUMENT_ENVELOPE_RECIPIENT, COMPANY_CONTACT, T>> envelopeRecipientCompanyContactSelector,
            Expression<Func<NOTIFICATION_QUEUE, DOCUMENT_ENVELOPE_RECIPIENT, EMS_EQUITYHOLDER, T>> envelopeRecipientEquityHolderSelector,
            Expression<Func<NOTIFICATION_QUEUE, DOCUMENT_ENVELOPE_RECIPIENT, BS__EMS_STOCK_OPTION_EXERCISE, T>> envelopeRecipientExerciseSelector,
            Expression<Func<NOTIFICATION_QUEUE, DOCUMENT_ENVELOPE_RECIPIENT, EMS_RS_AWARD, T>> envelopeRecipientRsAwardSelector,
            Expression<Func<NOTIFICATION_QUEUE, DOCUMENT_ENVELOPE_RECIPIENT, BS__EMS_SECURITY_ISSUE, T>> envelopeRecipientSecurityIssueSelector,
            Expression<Func<NOTIFICATION_QUEUE, DOCUMENT_ENVELOPE_RECIPIENT, EMS_SEEDCAPITAL_SECURITY_ISSUE, T>> envelopeRecipientSeedIssueSelector,
            Expression<Func<NOTIFICATION_QUEUE, DOCUMENT_ENVELOPE_RECIPIENT, BS__EMS_OPTION_GRANT, T>> envelopeRecipientStockOptionSelector,
            Expression<Func<NOTIFICATION_QUEUE, DOCUMENT_ENVELOPE_RECIPIENT, T>> envelopeRecipientDefaultSelector,
            Expression<Func<NOTIFICATION_QUEUE, EMS_EQUITYHOLDER, T>> equityHolderSelector,
            Expression<Func<NOTIFICATION_QUEUE, BS__EMS_OPTION_GRANT, T>> grantSelector,
            Expression<Func<NOTIFICATION_QUEUE, EMS_RS_AWARD, T>> rsAwardSelector,
            Expression<Func<NOTIFICATION_QUEUE, T>> defaultSelector)
        {
            return _context.NOTIFICATION_QUEUE
                .Where(x => x.QUEUEID == queueId)
                .Select(q =>
                    q.NotificationQueueType == NotificationQueueType.DocumentEnvelopeRecipientId ?
                        _context.DOCUMENT_ENVELOPE_RECIPIENTS
                            .Where(y => y.DOCUMENTENVELOPERECIPIENTID == q.ENTITYID)
                            .Join(_context.DOCUMENT_ENVELOPE_RCPT_LINKS,
                                r => r.DOCUMENTENVELOPERECIPIENTID,
                                l => l.DOCUMENTENVELOPERECIPIENTID,
                                (r, l) =>
                                    l.RecipientLinkType == RecipientLinkType.CompanyContact ?
                                        envelopeRecipientCompanyContactSelector.Invoke(q, r, _context.COMPANY_CONTACT.Single(cc => cc.ID == l.ENTITYLINKID)) :
                                    (l.RecipientLinkType == RecipientLinkType.EquityHolder ?
                                        envelopeRecipientEquityHolderSelector.Invoke(q, r, _context.EMS_EQUITYHOLDERS.Single(e => e.EQUITYHOLDERID == l.ENTITYLINKID)) :
                                    (l.RecipientLinkType == RecipientLinkType.Exercise ?
                                        envelopeRecipientExerciseSelector.Invoke(q, r, _context.BS__EMS_STOCK_OPTION_EXERCISES.Single(x => x.EXERCISEID == l.ENTITYLINKID)) :
                                    (l.RecipientLinkType == RecipientLinkType.RsAward ?
                                        envelopeRecipientRsAwardSelector.Invoke(q, r, _context.EMS_RS_AWARDS.Single(a => a.RSAWARDID == l.ENTITYLINKID)) :
                                    (l.RecipientLinkType == RecipientLinkType.SecurityIssue ?
                                        envelopeRecipientSecurityIssueSelector.Invoke(q, r, _context.BS__EMS_SECURITY_ISSUES.Single(s => s.SECURITYISSUEID == l.ENTITYLINKID)) :
                                    (l.RecipientLinkType == RecipientLinkType.SeedCapitalIssue ?
                                        envelopeRecipientSeedIssueSelector.Invoke(q, r, _context.EMS_SEEDCAPITAL_SEC_ISSUE.Single(s => s.ID == l.ENTITYLINKID)) :
                                    (l.RecipientLinkType == RecipientLinkType.StockOption ?
                                        envelopeRecipientStockOptionSelector.Invoke(q, r, _context.BS__EMS_OPTION_GRANTS.Single(g => g.GRANTID == l.ENTITYLINKID)) :
                                    envelopeRecipientDefaultSelector.Invoke(q, r))))))))
                            .Single() :
                    (q.NotificationQueueType == NotificationQueueType.EquityHolderId ?
                        equityHolderSelector.Invoke(q, _context.EMS_EQUITYHOLDERS.Single(e => e.EQUITYHOLDERID == q.ENTITYID)) :
                    (q.NotificationQueueType == NotificationQueueType.GrantId ?
                        grantSelector.Invoke(q, _context.BS__EMS_OPTION_GRANTS.Single(g => g.GRANTID == q.ENTITYID)) :
                    (q.NotificationQueueType == NotificationQueueType.RsAwardId ?
                        rsAwardSelector.Invoke(q, _context.EMS_RS_AWARDS.Single(a => a.RSAWARDID == q.ENTITYID)) :
                    defaultSelector.Invoke(q)))));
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
            var entity = _context.NOTIFICATION_QUEUE.FirstOrDefault(x => x.QUEUEID == id);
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
