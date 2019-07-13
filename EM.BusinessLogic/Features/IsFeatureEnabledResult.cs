using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Features
{
    public class IsFeatureEnabledResult
    {
        public bool Enabled { get; }
        public List<int> PartnerIds { get; }
        public Feature Feature { get; }
        public bool IsPartnerFeature { get; }

        public IsFeatureEnabledResult(Feature feature, bool enabled, bool isPartnerFeature = false, List<int> partnerIds = null)
        {
            Feature = feature;
            Enabled = enabled;
            PartnerIds = partnerIds;
            IsPartnerFeature = isPartnerFeature;
        }
    }
}
