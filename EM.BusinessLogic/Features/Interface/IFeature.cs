using EM.BusinessLogic.Communications;
using EM.BusinessLogic.Lookup;
using EM.BusinessLogic.Notifications;
using EM.DTO.Users;
using System.Collections.Generic;

namespace EM.BusinessLogic.Features.Interface
{
    public interface IFeature
    {
        IEnumerable<LookupCategoryDomain> FilterLookupTableCategories(int companyId, IEnumerable<LookupCategoryDomain> categories);
        IEnumerable<string> FilterAccessibleMenus(int companyId, IEnumerable<string> accessibleMenus);
        IEnumerable<NotificationConfiguration> FilterNotifications(decimal companyId, IEnumerable<NotificationConfiguration> notificationConfigurations);
        IEnumerable<UserProfileFeatures> FilterUserProfileFeatures(decimal companyId, IEnumerable<UserProfileFeatures> features);
        bool CanHandleNotificationWebhook(INotificationWebHookBodyReader bodyReader);
        void HandleNotificationWebhook(INotificationWebHookBodyReader bodyReader);
    }

}
