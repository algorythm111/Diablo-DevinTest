using System.Collections.Generic;
using EM.BusinessLogic.Communications;
using EM.BusinessLogic.Notifications;
using EM.BusinessLogic.Interfaces.Results;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface ICommunicationRepository
    {
        GrantPackageCodeOption GetOgcOptions(int companyId);
        ISaveResult ReleaseGrantPackageToParticipants(int grantPackageCodeId, int companyId, int userId);
        ISaveResult UnreleaseGrantPackageToParticipants(int grantPackageCodeId, int companyId, int userId);
        ISaveResult SendGrantPackageNotification(int companyId, int grantPackageCodeId, OgcNotification ogcNotification);
        ISaveResult ResetStockOptionStatus(int comapanyId, int userId, int grantId);
        ISaveResult ResetPerformanceStockOptionStatus(int comapanyId, int userId, int grantId);
        ISaveResult ResetRestrictedAwardStatus(int comapanyId, int userId, int awardId);
        ISaveResult ResetPerformanceRestrictedAwardStatus(int comapanyId, int userId, int awardId);
        GrantPackage GetGrantPackageDetails(int companyId, int grantPackageCodeId);
        ISaveResult SaveAndUploadOgcDocument(int companyId, int userId, int documentId, Document document, byte[] fileData = null);
        ISaveResult DeleteOgcDocument(int companyId, int documentId);
        Document GetOgcDocument(int companyId, int documentId, bool viewGrantPackage=false, int? grantId = null, bool? optionType = null);
        DocumentMergeInfo GetDocumentMergeInfo(int documentMergeId);

        Dictionary<string, string> GetDocumentMergeFields(int documentMergeId);

        Document GetMergeTypeDocument(string returnType,string contentType, Document document, string grantType,
            int grantId, int companyId);

        NotificationCenterOption GetNotificationCenterOptions(int companyId);
        NotificationCenterOption GetESPPNotificationCenterOptions(int companyId);
        List<Notification> GetNotifications(int companyId, int pageSize=100, int page=1);
        List<Notification> GetESPPNotifications(int companyId, int pageSize = 100, int page = 1);
        int CountNotifications(int companyId);
        int CountESPPNotifications(int companyId);

        Notification GetNotification(int companyId, int notificationListId);
        IList<NotificationTemplate> GetNotificationTemplates(int companyId);
        ISaveResult UpdateNotificationTemplate(NotificationTemplate notificationTemplate, int companyId, int userId);

        ISaveResult SaveNotification(Notification notification, int companyId, int userId);
        ISaveResult DeleteNotification(int companyId, int notificationListId);
        
        NotificationPreference GetNotificationPreference(int companyId);
        ISaveResult SaveNotificationPreference(NotificationPreference notificationPreference, int companyId, int userId);

        ISaveResult UpdateGrantActionStatusForRs(int awardId, int companyId, int specialInstructionsCode, int statusCode, int userId);
        ISaveResult UpdateGrantActionStatusForOption(int grantId, int companyId, int specialInstructionsCode, int statusCode, int userId);

        GrantPackageResponse GetGrantPackageResponseForOption(int companydId, int grantId);
        GrantPackageResponse GetGrantPackageResponseForRs(int companydId, int awardId);

        ActivationNoticeOptions GetActivationNoticeOptions(int companyId);

        List<ActivationNoticeRecipients> GetActivationNoticeRecipients(int companyId, int roleId, int typeTemplateId);
        void GenerateGrantMergeTable(string returnType, string grantType, int grantId, int companyId);
    }
}