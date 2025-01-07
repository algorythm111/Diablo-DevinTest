using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using System.Collections.Generic;

namespace EM.BusinessLogic.Features
{
    public class CancellationExpenseTreatmentFeature : BaseFeature
    {
        private readonly IFeatureRepository _featureRepository;
        public CancellationExpenseTreatmentFeature(IFeatureFilterRepository featureFilterRepository, IFeatureRepository featureRepository) : base(featureFilterRepository)
        {
            _featureRepository = featureRepository;
        }
        public override IEnumerable<string> FilterAccessibleMenus(int companyId, IEnumerable<string> accessibleMenus, List<FeatureCode> feaCodes)
        {
            if (feaCodes.Contains(FeatureCode.CancellationExpenseTreatment))
            {
                return accessibleMenus;
            }
            return base.FilterAccessibleMenus(FeatureFilterKey.CancellationExpenseTreatmentAccessibleMenus, accessibleMenus);
        }
    }
}
