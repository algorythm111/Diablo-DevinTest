using EM.BusinessLogic.Communications;
using EM.BusinessLogic.Features.Interface;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Lookup;
using EM.DTO.Users;
using System.Collections.Generic;
using System.Linq;

namespace EM.BusinessLogic.Features
{
    public abstract class BaseFeature : IFeature
    {
        private readonly IFeatureFilterRepository _featureFilterRepository;
        public BaseFeature(IFeatureFilterRepository featureFilterRepository)
        {
            _featureFilterRepository = featureFilterRepository;
        }

        public virtual IEnumerable<string> FilterAccessibleMenus(int companyId, IEnumerable<string> accessibleMenus)
        {
            return accessibleMenus;
        }

        public virtual IEnumerable<LookupCategoryDomain> FilterLookupTableCategories(int companyId, IEnumerable<LookupCategoryDomain> categories)
        {
            return categories;
        }

        public virtual IEnumerable<NotificationConfiguration> FilterNotifications(decimal companyId, IEnumerable<NotificationConfiguration> notificationConfigurations)
        {
            return notificationConfigurations;
        }

        public virtual IEnumerable<UserProfileFeatures> GetUserProfileFeatures(decimal companyId)
        {
            yield break;
        }

        protected IEnumerable<LookupCategoryDomain> FilterLookupTableCategories(FeatureFilterKey featureFilterKey, IEnumerable<LookupCategoryDomain> categories)
        {
            var filteredLookupTableCategories = new HashSet<string>(_featureFilterRepository.GetFilteredLookupTableCategories(featureFilterKey));
            return categories.Where(c => !filteredLookupTableCategories.Contains(c.Category));
        }

        protected IEnumerable<string> FilterAccessibleMenus(FeatureFilterKey featureFilterKey, IEnumerable<string> accessibleMenus)
        {
            var routesToFilter = new HashSet<string>(_featureFilterRepository.GetFilteredAccessibleMenus(featureFilterKey));
            return accessibleMenus.Where(m => !routesToFilter.Contains(m));
        }
    }
}
