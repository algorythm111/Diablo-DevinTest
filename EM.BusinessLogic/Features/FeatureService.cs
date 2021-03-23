using EM.BusinessLogic.Communications;
using EM.BusinessLogic.Features.Interface;
using EM.BusinessLogic.Lookup;
using EM.BusinessLogic.Notifications;
using EM.DTO.Users;
using Microsoft.Extensions.Logging;
using NewRelic.Api.Agent;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EM.BusinessLogic.Features
{
    public class FeatureService : IFeatureService
    {
        private readonly IEnumerable<IFeature> _features;
        private readonly ILogger<IFeatureService> _logger;

        public FeatureService(IEnumerable<IFeature> features,
            ILogger<IFeatureService> logger)
        {
            _features = features;
            _logger = logger;
        }

        [Transaction]
        public List<string> FilterAccessibleMenus(int companyId, List<string> accessibleMenus)
        {
            return this.Filter(accessibleMenus, (f, d) => f.FilterAccessibleMenus(companyId, d)).ToList();
        }

        [Transaction]
        public IList<LookupCategoryDomain> FilterLookupTableCategories(int companyId, IList<LookupCategoryDomain> categories)
        {
            return this.Filter(categories, (f, d) => f.FilterLookupTableCategories(companyId, d)).ToList();
        }

        [Transaction]
        public List<NotificationConfiguration> FilterNotifications(decimal companyId, IEnumerable<NotificationConfiguration> notificationConfigurations)
        {
            return this.Filter(notificationConfigurations, (f, d) => f.FilterNotifications(companyId, d)).ToList();
        }

        [Transaction]
        public List<UserProfileFeatures> GetUserProfileFeatures(decimal companyId)
        {
            var userProfileFeatures = Enum.GetValues(typeof(UserProfileFeatures)).OfType<UserProfileFeatures>();

            foreach (var feature in _features)
            {
                userProfileFeatures = feature.FilterUserProfileFeatures(companyId, userProfileFeatures);
            }

            return userProfileFeatures.ToList();
        }

        [Transaction]
        public void HandleNotificationWebhook(INotificationWebHookBodyReader bodyReader)
        {
            var handlers = _features.Where(x => x.CanHandleNotificationWebhook(bodyReader)).ToList();
            if (!handlers.Any())
            {
                _logger.LogWarning("No handlers for notification webhook");
            }

            handlers.ForEach(x => x.HandleNotificationWebhook(bodyReader));
        }

        [Trace]
        private IEnumerable<T> Filter<T>(IEnumerable<T> source, Func<IFeature, IEnumerable<T>, IEnumerable<T>> filter)
        {
            IEnumerable<T> filtered = source;
            foreach (IFeature feature in _features)
            {
                filtered = filter(feature, filtered);
            }
            return filtered;
        }
    }
}
