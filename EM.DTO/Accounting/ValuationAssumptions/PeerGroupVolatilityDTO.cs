using System;
using System.Collections.Generic;

namespace EM.DTO.Accounting.ValuationAssumptions
{
    public class PeerGroupVolatilityDTO
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public DateTime CalculationStartDate { get; set; }
        public DateTime CalculationEndDate { get; set; }
        public decimal DurationYears { get; set; }
        public string Frequency { get; set; } //enum
        public decimal WeightedAverageVolatility { get; set; }
        public List<PeerGroupCalcTickerDTO> PeerGroupTickers { get; set; }

        public PeerGroupVolatilityDTO()
        {
            PeerGroupTickers = new List<PeerGroupCalcTickerDTO>();
        }
    }
}
