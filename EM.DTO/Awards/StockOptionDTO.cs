using System;
using System.Collections.Generic;

namespace EM.DTO.Awards
{
    public class StockOptionDTO : BaseAwardDTO
    {
        public DateTime OptionExpirationDate { get; set; }
        public DateTime? ExerciseExpirationDate { get; set; }
        public DateTime? ExpirationDate { get; set; }
        public decimal SharesGranted { get; set; }
        public decimal GrantPrice { get; set; }
        public string StockExchangeCurrency { get; set; }
        public CurrencyInputDTO GrantPriceInput { get; set; }
        public decimal ExercisableShares { get; set; }
        public decimal SharesPendingExercise { get; set; }
        public decimal UnvestedShares { get; set; }
        public decimal ExercisedShares { get; set; }
        public decimal VestedAndExercisedShares { get; set; }
        public decimal UnvestedAndExercisedShares { get; set; }
        public List<OptionFairValueOverrideDTO> FairValueOverrides { get; set; }
        public List<StockOptionCancellationDTO> Cancellations { get; set; }
        public bool ReturnExerciseToBroker { get; set; }
        public bool ShowReturnExerciseToBroker { get; set; }
        public decimal? OriginalSharesGranted { get; set; }
        public decimal? MarketPriceAtAward { get; set; }

        public StockOptionDTO()
        {
            FairValueOverrides = new List<OptionFairValueOverrideDTO>();
        }
    }
}
