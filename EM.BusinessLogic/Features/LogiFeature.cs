using System.Collections.Generic;
using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using Datadog.Trace.Annotations;

namespace EM.BusinessLogic.Features
{
    /// <summary>
    /// This class is used to enable or disabled Logi Feature which used Logi Symphony Reporting.
    /// </summary>
    public class LogiFeature : BaseFeature
    {
        private readonly IFeatureRepository _featureRepository;
        public LogiFeature(IFeatureFilterRepository featureFilterRepository, IFeatureRepository featureRepository) : base(featureFilterRepository)
        {
            _featureRepository = featureRepository;
        }

        [Trace]
        public override IEnumerable<string> FilterAccessibleMenus(int companyId, IEnumerable<string> accessibleMenus, List<FeatureCode> feaCodes)
        {
            // Checking if EnableLogiReporting is enabled in ems_feature_company
            if (feaCodes.Contains(FeatureCode.EnableLogiReporting))
            {
                return accessibleMenus;
            }
            return base.FilterAccessibleMenus(FeatureFilterKey.EnableLogiReportingAccessibleMenus, accessibleMenus);
        }
    }
}