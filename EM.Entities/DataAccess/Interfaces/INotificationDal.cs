using EM.BusinessLogic.Notifications.Enums;
using EM.Entities.Awards;
using EM.Entities.CompanyContacts;
using EM.Entities.Documents;
using EM.Entities.Equityholders;
using EM.Entities.Exercises;
using EM.Entities.Notifications;
using EM.Entities.Preclearance;
using EM.Entities.Securities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace EM.Entities.DataAccess.Interfaces
{
    public interface INotificationDal
    {
        DateTime? FEmsGetScheduledTime_FirstOrDefault(decimal scheduleId);
        IQueryable<NOTIFICATION_CONFIG> GetCompanyNotificationConfiguration(decimal companyId);
        IQueryable<decimal> GetCompanyNotificationTypeTemplates(string code, decimal companyId);
        IQueryable<NOTIFICATION_CONFIG_NAME> GetDefaultNotificationConfiguration();
        IQueryable<decimal> GetDefaultNotificationTypeTemplateIds(string code);
        IQueryable<NOTIFICATION_QUEUE> GetNotificationQueueByNotificationId(string notificationId);
        IQueryable<NOTIFICATION_TYPE_TEMPLATE> GetDefaultNotificationTypeTemplates(string code);
        IQueryable<decimal> GetEntityAssociatedNotificationTypIds(string code, decimal entityId, NotificationQueueType notificationQueueType);
        IQueryable<decimal> GetFeatureIdsFromNotificationTypeCode(string code);
        IQueryable<T> GetNonDocumentEnvelopeRecipientQueueData<T>(decimal companyId, Expression<Func<NOTIFICATION_QUEUE, EMS_EQUITYHOLDER, T>> equityHolderSelector) where T : class;
        NOTIFICATION_AUTOMATION GetNotificationAutomationById(decimal notificationAutomationId);
        IEnumerable<NOTIFICATION_AUTOMATION> GetNotificationAutomationEnabled();
        IQueryable<NOTIFICATION_AUTOMATION> GetNotificationAutomations(decimal companyId, string typeCode);
        IEnumerable<decimal> GetNotificationAutomationEnabledCompanies(decimal typeTemplateId);
        IQueryable<decimal> GetNotificationEntityTokens(decimal entityId, NotificationQueueType notificationQueueType, decimal[] typeIdFilter);
        IDictionary<decimal, IEnumerable<decimal>> GetPartnerNotificationSchedulesIdsForTypeTemplateIds(decimal partnerId);
        IQueryable<decimal> GetPartnerNotificationTypeTemplates(string code, decimal partnerId);
        T GetQueueData<T>(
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
            Expression<Func<NOTIFICATION_QUEUE, EMS_RS_AWARD, T>> rsAwardSelector,
            Expression<Func<NOTIFICATION_QUEUE, PRECLEARANCE_REQUEST, T>> preclearanceSelector) where T : class;
        IQueryable<decimal> GetTypeTemplateFeatureIds(decimal typeTemplateId);
        decimal? GetTypeTemplateId(decimal partnerId, string typeCode);
        bool QueueIdExists(decimal id, decimal companyId);

    }
}
