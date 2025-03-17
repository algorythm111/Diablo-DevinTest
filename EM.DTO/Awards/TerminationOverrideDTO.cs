using System;

namespace EM.DTO.Awards
{
    public class TerminationOverrideDTO
    {
        public int? Id { get; set; }
        public string AwardType { get; set; }
        public DateTime AsOfDate { get; set; }
        public decimal? SharesToCancel { get; set; }
        public string TerminationAction { get; set; }
        public DateTime? OptionExpirationDate { get; set; }
    }
}
