using System.Collections.Generic;
using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using Datadog.Trace.Annotations;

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

        [Trace]
        public override IEnumerable<string> FilterAccessibleMenus(int companyId, IEnumerable<string> accessibleMenus, List<FeatureCode> feaCodes)
        {
            if (this.IsFeatureEnabled(feaCodes))
            {
                return accessibleMenus;
            }
            return base.FilterAccessibleMenus(FeatureFilterKey.ProfitInterestUnitsAccessibleMenus, accessibleMenus);
        }

        [Trace]
        private bool IsFeatureEnabled(List<FeatureCode> feaCodes)
        {
            bool privateMarketFeature = _schemaPropertiesRepository.GetSchemaPropertyValueByName("ENABLE_PRIVATE_MARKET", "OFF") == "ON";
            return privateMarketFeature && feaCodes.Contains(FeatureCode.ProfitInterestUnits);
        }
    }
}