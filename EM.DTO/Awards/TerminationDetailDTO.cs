using System;
using EM.DTO.Lookup;

namespace EM.DTO.Awards
{
    public class TerminationDetailDTO
    {
        public DateTime TerminationDate { get; set; }
        public string TerminationAction { get; set; }
        public LookupValueDTO TerminationReason { get; set; }
        public LookupValueDTO FlipTerminationReason { get; set; }
        public decimal? GracePeriod { get; set; }
        public string GracePeriodUnit { get; set; }
        public decimal? Expiration { get; set; }
        public string ExpirationUnit { get; set; }
    }
}
