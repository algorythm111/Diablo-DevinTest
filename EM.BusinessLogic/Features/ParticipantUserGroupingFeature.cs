using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using System.Collections.Generic;
using NewRelic.Api.Agent;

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

        [Transaction]
        public override IEnumerable<string> FilterAccessibleMenus(int companyId, IEnumerable<string> accessibleMenus)
        {
            if (this.IsFeatureEnabled(companyId))
            {
                return accessibleMenus;
            }

            return this.FilterAccessibleMenus(FeatureFilterKey.ParticipantUserGroupingAccessibleMenus, accessibleMenus);
        }

        [Trace]
        private bool IsFeatureEnabled(int companyId)
        {
            bool privateMarketFeature = _schemaPropertiesRepository.GetSchemaPropertyValueByName("ENABLE_PRIVATE_MARKET", "OFF") == "ON";
            IsFeatureEnabledResult participantUserGroupingEnabled = _featureRepository.IsFeatureEnabled(FeatureCode.ParticipantUserGrouping, companyId);
            return privateMarketFeature && participantUserGroupingEnabled.Enabled;
        }
    }
}
