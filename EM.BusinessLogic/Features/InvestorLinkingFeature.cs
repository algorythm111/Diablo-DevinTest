using System.Collections.Generic;
using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.Features
{
    public class InvestorLinkingFeature : BaseFeature
    {
        private readonly IFeatureRepository _featureRepository;

        public InvestorLinkingFeature(IFeatureFilterRepository featureFilterRepository,
            IFeatureRepository featureRepository) : base(featureFilterRepository)
        {
            _featureRepository = featureRepository;
        }

        [Transaction]
        public override IEnumerable<string> FilterAccessibleMenus(int companyId, IEnumerable<string> accessibleMenus)
        {
            var result = IsFeatureEnabled(companyId);
            return result.Enabled
                ? accessibleMenus
                : FilterAccessibleMenus(FeatureFilterKey.InvestorViewAccessibleMenus, accessibleMenus);
        }

        private IsFeatureEnabledResult IsFeatureEnabled(int companyId)
        {
            return _featureRepository.IsFeatureEnabled(FeatureCode.InvestorFirmsEnabled, companyId);
        }
    }
}