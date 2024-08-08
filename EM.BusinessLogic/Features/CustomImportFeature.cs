using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using System.Collections.Generic;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.Features
{
    public class CustomImportFeature : BaseFeature
    {
        private readonly IFeatureRepository _featureRepository;
        private readonly ISchemaPropertiesRepository _schemaPropertiesRepository;

        public CustomImportFeature(IFeatureFilterRepository featureFilterRepository, IFeatureRepository featureRepository, ISchemaPropertiesRepository schemaPropertiesRepository)
            : base(featureFilterRepository)
        {
            _featureRepository = featureRepository;
            _schemaPropertiesRepository = schemaPropertiesRepository;
        }

        [Transaction]
        public override IEnumerable<string> FilterAccessibleMenus(int companyId, IEnumerable<string> accessibleMenus, List<FeatureCode> feaCodes)
        {
            if (this.IsFeatureEnabled(feaCodes))
            {
                return accessibleMenus;
            }

            return this.FilterAccessibleMenus(FeatureFilterKey.EnableCustomImport, accessibleMenus);
        }

        [Trace]
        private bool IsFeatureEnabled(List<FeatureCode> feaCodes)
        {
            return  feaCodes.Contains(FeatureCode.EnableCustomImport);
        }
    }
}
