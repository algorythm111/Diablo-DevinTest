using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using System.Collections.Generic;

namespace EM.BusinessLogic.Features
{
    /// <summary>
    /// This class is used to enable or disabled Retirement Eligibility Feature
    /// </summary>
    public class EnableRetirementEligibilityRule : BaseFeature
    {
        private readonly IFeatureRepository _featureRepository;
        public EnableRetirementEligibilityRule(IFeatureFilterRepository featureFilterRepository, IFeatureRepository featureRepository) : base(featureFilterRepository)
        {
            _featureRepository = featureRepository;
        }
        public override IEnumerable<string> FilterAccessibleMenus(int companyId, IEnumerable<string> accessibleMenus, List<FeatureCode> feaCodes)
        {
            if (feaCodes.Contains(FeatureCode.EnableRetirementEligibilityRule))
            {
                return accessibleMenus;
            }
            return base.FilterAccessibleMenus(FeatureFilterKey.RetirementEligibilityRuleAccessibleMenus, accessibleMenus);
        }
    }
}
