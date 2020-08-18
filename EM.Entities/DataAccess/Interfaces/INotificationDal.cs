using EM.BusinessLogic.Documents.Enums;
using EM.BusinessLogic.Notifications.Enums;
using EM.Entities.Awards;
using EM.Entities.CompanyContacts;
using EM.Entities.Documents;
using EM.Entities.Equityholders;
using EM.Entities.Exercises;
using EM.Entities.Notifications;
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
        Dictionary<string, string> GetCompanyNotificationConfiguration(decimal companyId);
        IQueryable<decimal> GetCompanyNotificationTypeTemplates(string code, decimal companyId);
        Dictionary<string, string> GetDefaultNotificationConfiguration();
        IQueryable<decimal> GetDefaultNotificationTypeTemplates(string code);
        //(decimal? companyDedicatedFixBroker, decimal companyId, string email, decimal entityLinkId, string firstName, string lastName, RecipientLinkType recipientLinkType, string smsPhone) GetEntityDataForDocumentEnvelopeRecipient(decimal documentEnvelopeRecipientId);
        //(decimal? companyDedicatedFixBroker, decimal companyId, string emailAddress, decimal equityHolderId) GetEntityDataForEquityHolder(decimal equityHolderId);
        //(decimal? companyDedicatedFixBroker, decimal companyId, string emailAddress, decimal equityHolderId, decimal grantId) GetEntityDataForOptionGrant(decimal grantId);
        //(decimal? companyDedicatedFixBroker, decimal companyId, string emailAddress, decimal equityHolderId, decimal rsAwardId) GetEntityDataForRsAward(decimal rsAwardId);
        //(decimal? equityHolderId, decimal grantId) GetEquityHolderAndGrantIdsFromExercise(decimal exerciseId, decimal companyId);
        //decimal? GetEquityHolderIdFromCompanyContact(decimal id, decimal companyId);
        //decimal? GetEquityHolderIdFromOptionGrant(decimal grantId, decimal companyId);
        //decimal? GetEquityHolderIdFromRsAward(decimal rsAwardId, decimal companyId);
        //decimal? GetEquityHolderIdFromSecurityIssue(decimal securityIssueId, decimal companyId);
        //decimal GetEquityHolderIdFromSeedCapitalSecurityIssue(decimal id, decimal companyId);
        IQueryable<decimal> GetNotificationEntityTokens(string code, decimal entityId, NotificationQueueType notificationQueueType);
        IQueryable<decimal> GetFeatureIdsFromNotificationTypeCode(string code);
        NOTIFICATION_AUTOMATION GetNotificationAutomationById(decimal notificationAutomationId);
        IEnumerable<NOTIFICATION_AUTOMATION> GetNotificationAutomationEnabled();
        IEnumerable<decimal> GetNotificationAutomationEnabledCompanies(decimal typeTemplateId);
        IDictionary<decimal, IEnumerable<decimal>> GetPartnerNotificationSchedulesIdsForTypeTemplateIds(decimal partnerId);
        IQueryable<decimal> GetPartnerNotificationTypeTemplates(string code, decimal partnerId);
        IQueryable<T> GetQueueEntityData<T>(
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
            Expression<Func<NOTIFICATION_QUEUE, T>> defaultSelector);
        decimal? GetTypeTemplateId(decimal partnerId, string typeCode);
        bool QueueIdExists(decimal id, decimal companyId);

    }
}
