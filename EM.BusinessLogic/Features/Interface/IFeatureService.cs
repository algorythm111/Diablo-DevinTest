using EM.BusinessLogic.Communications;
using EM.BusinessLogic.Lookup;
using EM.BusinessLogic.Notifications;
using EM.DTO.Users;
using System.Collections.Generic;

namespace EM.BusinessLogic.Features.Interface
{
    public interface IFeatureService
    {
        IList<LookupCategoryDomain> FilterLookupTableCategories(int companyID, IList<LookupCategoryDomain> categories);
        List<string> FilterAccessibleMenus(int id, List<string> accessibleMenus);
        List<NotificationConfiguration> FilterNotifications(decimal companyId, IEnumerable<NotificationConfiguration> notificationConfigurations);
        List<UserProfileFeatures> GetUserProfileFeatures(decimal companyId);
        void HandleNotificationWebhook(INotificationWebHookBodyReader bodyReader);
    }
}
