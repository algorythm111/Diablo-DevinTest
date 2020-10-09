using EM.BusinessLogic.Communications;
using EM.BusinessLogic.Features.Interface;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Lookup;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Features
{
    public class FeatureService : IFeatureService
    {
        private readonly IEnumerable<IFeature> _features;

        public FeatureService(IEnumerable<IFeature> features)
        {
            _features = features;
        }

        public List<string> FilterAccessibleMenus(int companyId, List<string> accessibleMenus)
        {
            return this.Filter(accessibleMenus, (f, d) => f.FilterAccessibleMenus(companyId, d)).ToList();
        }

        public IList<LookupCategoryDomain> FilterLookupTableCategories(int companyId, IList<LookupCategoryDomain> categories)
        {
            return this.Filter(categories, (f, d) => f.FilterLookupTableCategories(companyId, d)).ToList();
        }

        public List<NotificationConfiguration> FilterNotifications(decimal companyId, IEnumerable<NotificationConfiguration> notificationConfigurations)
        {
            return this.Filter(notificationConfigurations, (f, d) => f.FilterNotifications(companyId, d)).ToList();
        }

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
