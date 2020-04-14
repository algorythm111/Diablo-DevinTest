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
        private readonly IFeatureRepository _featureRepository;
        private readonly IEnumerable<IFeature> _features;

        public FeatureService(IFeatureRepository featureRepository, IEnumerable<IFeature> features)
        {
            _featureRepository = featureRepository;
            _features = features;
        }

        public IList<LookupCategoryDomain> FilterLookupTableCategories(int companyId, IList<LookupCategoryDomain> categories)
        {
            IsFeatureEnabledResult featureResult = _featureRepository.IsFeatureEnabled(Enums.FeatureCode.DocumentManagement, companyId);
            if (featureResult.Enabled)
            {
                return categories;
            }

            IEnumerable<LookupCategoryDomain> lookups = categories;
            foreach (IFeature feature in _features)
            {
                lookups = feature.FilterLookupTableCategories(lookups);
            }

            return lookups.ToList();
        }
    }

    public interface IFeature
    {
        IEnumerable<LookupCategoryDomain> FilterLookupTableCategories(IEnumerable<LookupCategoryDomain> categories);
    }

    public class DocumentManagementFeature : IFeature
    {
        public IEnumerable<LookupCategoryDomain> FilterLookupTableCategories(IEnumerable<LookupCategoryDomain> categories)
        {
            return categories.Where(c => c.Category != "Distribution Group");
        }
    }
}
