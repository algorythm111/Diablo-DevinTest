using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Features
{
    public class IsFeatureEnabledResult
    {
        public bool Enabled { get; private set; }
        public List<int> PartnerIds { get; private set; }
        public Feature Feature { get; private set; }
        public bool IsPartnerFeature { get; private set; }

        public IsFeatureEnabledResult()
        {
            Feature = null;
            Enabled = false;
            PartnerIds = null;
            IsPartnerFeature = false;
        }

        public IsFeatureEnabledResult(Feature feature, bool enabled, bool isPartnerFeature, List<int> partnerIds) : this()
        {
            Feature = feature;
            Enabled = enabled;
            PartnerIds = partnerIds;
            IsPartnerFeature = isPartnerFeature;
        }
    }
}
