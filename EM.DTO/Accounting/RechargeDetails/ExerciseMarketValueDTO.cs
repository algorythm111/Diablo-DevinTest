using System;

namespace EM.DTO.Accounting.RechargeDetails
{
    public class ExerciseMarketValueDTO
    {
        public int ExerciseMarketValueId { get; set; }
        public string CountryCode { get; set; }
        public DateTime? EffectiveDate { get; set; }
        public decimal? MarketValue { get; set; }
        public string Description { get; set; }
    }
}
