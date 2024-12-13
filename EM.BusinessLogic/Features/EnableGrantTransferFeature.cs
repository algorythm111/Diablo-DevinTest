using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using NewRelic.Api.Agent;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Features
{
    public class EnableGrantTransfers : BaseFeature
    {
        private readonly IFeatureRepository _featureRepository;
        public EnableGrantTransfers(IFeatureFilterRepository featureFilterRepository, IFeatureRepository featureRepository) : base(featureFilterRepository)
        {
            _featureRepository = featureRepository;
        }
        public override IEnumerable<string> FilterAccessibleMenus(int companyId, IEnumerable<string> accessibleMenus, List<FeatureCode> feaCodes)
        {
            if (feaCodes.Contains(FeatureCode.EnableGrantTransfer))
            {
                return accessibleMenus;
            }
            return base.FilterAccessibleMenus(FeatureFilterKey.EnableTransferGrantAccessibleMenus, accessibleMenus);
        }
    }
}
