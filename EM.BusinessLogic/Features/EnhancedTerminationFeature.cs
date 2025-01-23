using System.Collections.Generic;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Interfaces.Persistence;

namespace EM.BusinessLogic.Features
{
    public class EnhancedTerminationFeature : BaseFeature
    {
        public EnhancedTerminationFeature(IFeatureFilterRepository featureFilterRepository)
            : base(featureFilterRepository)
        {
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
    }
}
