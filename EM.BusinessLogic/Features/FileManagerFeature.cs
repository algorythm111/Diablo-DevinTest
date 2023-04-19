using System.Collections.Generic;
using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.Features
{
    public class FileManagerFeature : BaseFeature
    {
        private readonly IFeatureRepository _featureRepository;
        public FileManagerFeature(IFeatureFilterRepository featureFilterRepository, IFeatureRepository featureRepository) : base(featureFilterRepository)
        {
            _featureRepository = featureRepository;
        }

        public override IEnumerable<string> FilterAccessibleMenus(int companyId, IEnumerable<string> accessibleMenus)
        {
            if (this.IsFeatureEnabled(companyId))
            {
                return accessibleMenus;
            }
            return base.FilterAccessibleMenus(FeatureFilterKey.FileManagerAccessibleMenus, accessibleMenus);
        }

        [Trace]
        private bool IsFeatureEnabled(int companyId)
        {
            IsFeatureEnabledResult fileManagerFeatureEnabled = _featureRepository.IsFeatureEnabled(FeatureCode.FileManager, companyId);
            return fileManagerFeatureEnabled.Enabled;
        }
    }
}