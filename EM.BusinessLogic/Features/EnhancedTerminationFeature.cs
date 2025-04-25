using System.Collections.Generic;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Lookup;

namespace EM.BusinessLogic.Features
{
    public class EnhancedTerminationFeature : BaseFeature
    {
        private readonly IFeatureRepository _featureRepository;

        public EnhancedTerminationFeature(IFeatureFilterRepository featureFilterRepository, IFeatureRepository featureRepository)
            : base(featureFilterRepository)
        {
            _featureRepository = featureRepository;
        }

        [Trace]
        public override IEnumerable<string> FilterAccessibleMenus(int companyId, IEnumerable<string> accessibleMenus, List<FeatureCode> feaCodes)
        {
            if (feaCodes.Contains(FeatureCode.EnhancedTermination))
            {
                return accessibleMenus;
            }
            return base.FilterAccessibleMenus(FeatureFilterKey.EnhancedTerminationAccessibleMenus, accessibleMenus);
        }

        [Trace]
        public override IEnumerable<LookupCategoryDomain> FilterLookupTableCategories(int companyId, IEnumerable<LookupCategoryDomain> categories)
        {
            if (this.IsFeatureEnabled(companyId))
            {
                return categories;
            }
            return base.FilterLookupTableCategories(FeatureFilterKey.EnhancedTerminationLookupTable, categories);
        }

        [Trace]
        private bool IsFeatureEnabled(decimal companyId)
        {
            IsFeatureEnabledResult featureEnabledResult = _featureRepository.IsFeatureEnabled(FeatureCode.EnhancedTermination, companyId);
            return featureEnabledResult.Enabled;
        }
    }
}
