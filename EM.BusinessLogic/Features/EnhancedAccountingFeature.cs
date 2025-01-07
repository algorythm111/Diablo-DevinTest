using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using System.Collections.Generic;

namespace EM.BusinessLogic.Features
{
    /// <summary>
    /// This feature will be available for 'enhanced accounting' capability.
    /// </summary>
    public class EnhancedAccountingFeature : BaseFeature
    {
        private readonly IFeatureRepository _featureRepository;
        public EnhancedAccountingFeature(IFeatureFilterRepository featureFilterRepository, IFeatureRepository featureRepository) : base(featureFilterRepository)
        {
            _featureRepository = featureRepository;
        }
        public override IEnumerable<string> FilterAccessibleMenus(int companyId, IEnumerable<string> accessibleMenus, List<FeatureCode> feaCodes)
        {
            if (feaCodes.Contains(FeatureCode.CancellationExpenseTreatment))
            {
                return accessibleMenus;
            }
            return base.FilterAccessibleMenus(FeatureFilterKey.EnhancedAccountingAccessibleMenus, accessibleMenus);
        }
    }
}
