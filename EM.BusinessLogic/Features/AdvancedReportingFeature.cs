using System.Collections.Generic;
using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.Features
{
    /// <summary>
    /// This class is used to enable or disabled Advanced Reporting Feature which used Logi Symphony Reporting.
    /// </summary>
    public class AdvancedReportingFeature : BaseFeature
    {
        private readonly IFeatureRepository _featureRepository;
        public AdvancedReportingFeature(IFeatureFilterRepository featureFilterRepository, IFeatureRepository featureRepository) : base(featureFilterRepository)
        {
            _featureRepository = featureRepository;
        }

        [Transaction]
        public override IEnumerable<string> FilterAccessibleMenus(int companyId, IEnumerable<string> accessibleMenus, List<FeatureCode> feaCodes)
        {
            // Checking if EnableAdvanceCustomReporting is enabled in ems_feature_company
            if (feaCodes.Contains(FeatureCode.EnableAdvanceCustomReporting))
            {
                return accessibleMenus;
            }
            return base.FilterAccessibleMenus(FeatureFilterKey.EnableAdvanceCustomReportingAccessibleMenus, accessibleMenus);
        }
    }
}