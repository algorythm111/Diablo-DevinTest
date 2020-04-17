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
        private readonly IReadOnlyList<IFeature> _features;

        public FeatureService(IReadOnlyList<IFeature> features)
        {
            _features = features;
        }

        public IList<LookupCategoryDomain> FilterLookupTableCategories(int companyId, IList<LookupCategoryDomain> categories)
        {
            IEnumerable<LookupCategoryDomain> lookups = categories;
            foreach (IFeature feature in _features)
            {
                lookups = feature.FilterLookupTableCategories(companyId, lookups);
            }

            return lookups.ToList();
        }
    }
}
