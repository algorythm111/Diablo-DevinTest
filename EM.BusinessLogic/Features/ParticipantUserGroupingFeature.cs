using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using System.Collections.Generic;
using Datadog.Trace.Annotations;

namespace EM.BusinessLogic.Features
{
    public class ParticipantUserGroupingFeature : BaseFeature
    {
        private readonly IFeatureRepository _featureRepository;
        private readonly ISchemaPropertiesRepository _schemaPropertiesRepository;

        public ParticipantUserGroupingFeature(IFeatureFilterRepository featureFilterRepository, IFeatureRepository featureRepository, ISchemaPropertiesRepository schemaPropertiesRepository)
            : base(featureFilterRepository)
        {
            _featureRepository = featureRepository;
            _schemaPropertiesRepository = schemaPropertiesRepository;
        }

        [Trace]
        public override IEnumerable<string> FilterAccessibleMenus(int companyId, IEnumerable<string> accessibleMenus, List<FeatureCode> feaCodes)
        {
            if (this.IsFeatureEnabled(feaCodes))
            {
                return accessibleMenus;
            }

            return this.FilterAccessibleMenus(FeatureFilterKey.ParticipantUserGroupingAccessibleMenus, accessibleMenus);
        }

        [Trace]
        private bool IsFeatureEnabled(List<FeatureCode> feaCodes)
        {
            bool privateMarketFeature = _schemaPropertiesRepository.GetSchemaPropertyValueByName("ENABLE_PRIVATE_MARKET", "OFF") == "ON";
            return privateMarketFeature && feaCodes.Contains(FeatureCode.ParticipantUserGrouping);
        }
    }
}
