using System.Collections.Generic;
using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using Datadog.Trace.Annotations;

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

        [Trace]
        public override IEnumerable<string> FilterAccessibleMenus(int companyId, IEnumerable<string> accessibleMenus, List<FeatureCode> feaCodes)
        {
            var result = feaCodes.Contains(FeatureCode.InvestorFirmsEnabled);
            return result
                ? accessibleMenus
                : FilterAccessibleMenus(FeatureFilterKey.InvestorViewAccessibleMenus, accessibleMenus);
        }
    }
}