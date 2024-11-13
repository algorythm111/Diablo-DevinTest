using System;

namespace EM.DTO.Plans
{
    public class ReserveSharesParameterDTO
    {
        public int Id { get; set; }
        public string AwardType { get; set; } // enum
        public DateTime AsOfDate { get; set; }
        public decimal ReserveFactor { get; set; }
        public string RoundingRule { get; set; } // enum
        public bool ApplyMaximumPerformanceFactor { get; set; }
        public bool ReturnPerformanceCancellations { get; set; }
        public bool DoNotDrawSharesFromReservePool { get; set; }
    }
}
