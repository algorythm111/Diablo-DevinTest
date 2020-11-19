using System.Collections.Generic;
using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.Features
{
    public class ProfitInterestFeature : BaseFeature
    {
        private readonly IFeatureRepository _featureRepository;
        private readonly ISchemaPropertiesRepository _schemaPropertiesRepository;
        public ProfitInterestFeature(IFeatureFilterRepository featureFilterRepository, IFeatureRepository featureRepository, ISchemaPropertiesRepository schemaPropertiesRepository) : base(featureFilterRepository)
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
            return base.FilterAccessibleMenus(FeatureFilterKey.ProfitInterestUnitsAccessibleMenus, accessibleMenus);
        }

        [Trace]
        private bool IsFeatureEnabled(int companyId)
        {
            bool privateMarketFeature = _schemaPropertiesRepository.GetSchemaPropertyValueByName("ENABLE_PRIVATE_MARKET", "OFF") == "ON";
            IsFeatureEnabledResult profitInterestFeatureEnabled = _featureRepository.IsFeatureEnabled(FeatureCode.ProfitInterestUnits, companyId);
            return privateMarketFeature && profitInterestFeatureEnabled.Enabled;
        }
    }
}