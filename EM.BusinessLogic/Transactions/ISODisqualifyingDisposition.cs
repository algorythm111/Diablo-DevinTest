using System;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Transactions.Enums;

namespace EM.BusinessLogic.Transactions
{
    public class ISODisqualifyingDisposition : BaseEntity
    {
        public int DispositionNumber { get; set; }
        public int ExerciseId { get; set; }
        public DateTime DispositionDate { get; set; }
        public decimal MarketPriceOnDispositionDate { get; set; }
        public decimal SharesDisposed { get; set; }
        public int ExerciseSequenceNumber { get; set; }
        public string ClientDispositionNumber { get; set; }
        public DispositionSource Source { get; set; }
        public decimal OrdinaryIncome { get; set; }
        public decimal TransactionAmount { get; set; }
        public DateTime? ExerciseDate { get; set; }
        public decimal FairMarketValueOnExercise { get; set; }
    }
}
