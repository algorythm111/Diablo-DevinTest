using System.Collections.Generic;
using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using Datadog.Trace.Annotations;

namespace EM.BusinessLogic.Features
{
    public class FileManagerFeature : BaseFeature
    {
        private readonly IFeatureRepository _featureRepository;
        public FileManagerFeature(IFeatureFilterRepository featureFilterRepository, IFeatureRepository featureRepository) : base(featureFilterRepository)
        {
            _featureRepository = featureRepository;
        }

        public override IEnumerable<string> FilterAccessibleMenus(int companyId, IEnumerable<string> accessibleMenus, List<FeatureCode> feaCodes)
        {
            if (feaCodes.Contains(FeatureCode.FileManager))
            {
                return accessibleMenus;
            }
            return base.FilterAccessibleMenus(FeatureFilterKey.FileManagerAccessibleMenus, accessibleMenus);
        }
    }
}