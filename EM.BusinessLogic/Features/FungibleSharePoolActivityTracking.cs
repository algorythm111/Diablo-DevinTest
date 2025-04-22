using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using System.Collections.Generic;

namespace EM.BusinessLogic.Features
{
    /// <summary>
    /// This class is used to enable or disable Fungible Share Pool Activity Tracking Feature
    /// </summary>
    public class FungibleSharePoolActivityTracking : BaseFeature
    {
        private readonly IFeatureRepository _featureRepository;

        public FungibleSharePoolActivityTracking(
            IFeatureFilterRepository featureFilterRepository,
            IFeatureRepository featureRepository)
            : base(featureFilterRepository)
        {
            _featureRepository = featureRepository;
        }

        public override IEnumerable<string> FilterAccessibleMenus(
            int companyId,
            IEnumerable<string> accessibleMenus,
            List<FeatureCode> feaCodes)
        {
            if (feaCodes.Contains(FeatureCode.FungibleSharePoolActivityTracking))
            {
                return accessibleMenus;
            }

            return base.FilterAccessibleMenus(
                FeatureFilterKey.FungibleSharePoolActivityTrackingAccessibleMenus,
                accessibleMenus);
        }
    }
}
