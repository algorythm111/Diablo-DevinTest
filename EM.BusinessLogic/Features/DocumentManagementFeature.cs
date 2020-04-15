using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Lookup;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Features
{
    public class DocumentManagementFeature : BaseFeature
    {
        private readonly IFeatureRepository _featureRepository;
        private readonly IFeatureFilterRepository _featureFilterRepository;
        private readonly ISchemaPropertiesRepository _schemaPropertiesRepository;

        public DocumentManagementFeature(IFeatureRepository featureRepository, IFeatureFilterRepository featureFilterRepository, ISchemaPropertiesRepository schemaPropertiesRepository)
        {
            _featureRepository = featureRepository;
            _featureFilterRepository = featureFilterRepository;
            _schemaPropertiesRepository = schemaPropertiesRepository;
        }

        public override IEnumerable<LookupCategoryDomain> FilterLookupTableCategories(int companyId, IEnumerable<LookupCategoryDomain> categories)
        {
            const string off = "OFF";
            bool privateMarketFeature = _schemaPropertiesRepository.GetSchemaPropertyValueByName("ENABLE_PRIVATE_MARKET", off) == "ON";
            IsFeatureEnabledResult documentManagementEnabled = _featureRepository.IsFeatureEnabled(FeatureCode.DocumentManagement, companyId);

            if (privateMarketFeature && documentManagementEnabled.Enabled)
            {
                return categories;
            }

            var filteredLookupTableCategories = new HashSet<string>(_featureFilterRepository.GetFilteredLookupTableCategories(FeatureFilterKey.DocumentManagementLookupTable));
            return categories.Where(c => !filteredLookupTableCategories.Contains(c.Category));
        }
    }
}
