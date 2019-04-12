using System;

namespace EM.DTO.Transactions
{
    public class ISODisqualifyingDispositionDTO
    {
        public int Id { get; set; }
        public int DispositionNumber { get; set; }
        public int ExerciseId { get; set; }
        public DateTime DispositionDate { get; set; }
        public decimal MarketPriceOnDispositionDate { get; set; }
        public decimal SharesDisposed { get; set; }
        public int ExerciseSequenceNumber { get; set; }
        public string ClientDispositionNumber { get; set; }
        public string Source { get; set; } // enum
        public decimal OrdinaryIncome { get; set; }
        public decimal TransactionAmount { get; set; }
        public DateTime? ExerciseDate { get; set; }
        public decimal FairMarketValueOnExercise { get; set; }
    }
}
