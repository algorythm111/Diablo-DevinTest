using Datadog.Trace.Annotations;
using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using System.Collections.Generic;

namespace EM.BusinessLogic.Features
{
    public class SecurityAdminRestrictionFeature : BaseFeature
    {
        private readonly IFeatureRepository _featureRepository;
        public SecurityAdminRestrictionFeature(IFeatureFilterRepository featureFilterRepository, IFeatureRepository featureRepository) : base(featureFilterRepository)
        {
            _featureRepository = featureRepository;
        }
        public override IEnumerable<string> FilterAccessibleMenus(int companyId, IEnumerable<string> accessibleMenus, List<FeatureCode> feaCodes)
        {
            if (this.IsFeatureEnabled(companyId))
            {
                return accessibleMenus;
            }
            return base.FilterAccessibleMenus(FeatureFilterKey.SecurityAdminAccessibleMenus, accessibleMenus);
        }
        [Trace]
        private bool IsFeatureEnabled(int companyId)
        {
            IsFeatureEnabledResult fileManagerFeatureEnabled = _featureRepository.IsFeatureEnabled(FeatureCode.SecurityAdminRestriction, companyId);
            return fileManagerFeatureEnabled.Enabled;
        }
    }
}
