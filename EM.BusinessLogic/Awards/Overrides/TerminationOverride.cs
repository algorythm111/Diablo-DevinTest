using System;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Plans.Enums;

namespace EM.BusinessLogic.Awards.Overrides
{
    public class TerminationOverride : BaseEntity
    {
        public AwardType AwardType { get; set; }
        public DateTime AsOfDate { get; set; }
        public decimal? SharesToCancel { get; set; }
        public TerminationAction? TerminationAction { get; set; }
        public DateTime? OptionExpirationDate { get; set; }
    }
}
