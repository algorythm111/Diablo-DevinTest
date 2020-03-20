using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Interfaces;

namespace EM.BusinessLogic.Features
{
    public class Feature : BaseEntity
    {
        public FeatureCode Code { get; set; }
        public string Description { get; set; }
        public bool RequiresDedicatedFixBroker { get; set; }

    }
}
