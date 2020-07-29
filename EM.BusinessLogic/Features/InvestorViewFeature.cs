using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Lookup;
using System.Collections.Generic;

namespace EM.BusinessLogic.Features
{
    public class InvestorViewFeature : BaseFeature
    {
        private readonly IFeatureRepository _featureRepository;
        private readonly ISchemaPropertiesRepository _schemaPropertiesRepository;

        public InvestorViewFeature(IFeatureFilterRepository featureFilterRepository, IFeatureRepository featureRepository, ISchemaPropertiesRepository schemaPropertiesRepository)
            : base(featureFilterRepository)
        {
            _featureRepository = featureRepository;
            _schemaPropertiesRepository = schemaPropertiesRepository;
        }

        public override IEnumerable<string> FilterAccessibleMenus(int companyId, IEnumerable<string> accessibleMenus)
        {
            if (this.IsFeatureEnabled(companyId))
            {
                return accessibleMenus;
            }

            return this.FilterAccessibleMenus(FeatureFilterKey.InvestorViewAccessibleMenus, accessibleMenus);
        }

        public override IEnumerable<LookupCategoryDomain> FilterLookupTableCategories(int companyId, IEnumerable<LookupCategoryDomain> categories)
        {
            if (this.IsFeatureEnabled(companyId))
            {
                return categories;
            }

            return this.FilterLookupTableCategories(FeatureFilterKey.InvestorViewLookupTable, categories);
        }

        private bool IsFeatureEnabled(int companyId)
        {
            bool privateMarketFeature = _schemaPropertiesRepository.GetSchemaPropertyValueByName("ENABLE_PRIVATE_MARKET", "OFF") == "ON";
            IsFeatureEnabledResult investorViewFeatureEnabled = _featureRepository.IsFeatureEnabled(FeatureCode.InvestorView, companyId);
            return privateMarketFeature && investorViewFeatureEnabled.Enabled;
        }
    }
}
