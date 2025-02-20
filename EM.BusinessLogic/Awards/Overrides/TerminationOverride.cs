using System;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Interfaces;

namespace EM.BusinessLogic.Awards.Overrides
{
    public class TerminationOverride : BaseEntity
    {
        public AwardType AwardType { get; set; }
        public DateTime AsOfDate { get; set; }
        public decimal? SharesToCancel { get; set; }
        public bool AccelerateVesting { get; set; }
        public DateTime? OptionExpirationDate { get; set; }
    }
}
