using System;

namespace EM.BusinessLogic.Awards
{
    public class DividentEquivalentCashAccrued
    {
        public int Id { get; set; }
        public DateTime? RecordDate { get; set; }
        public DateTime? PaymentDate { get; set; }
        public DateTime? VestDate { get; set; }
        public decimal TargetCash { get; set; }
        public decimal ActualPerfomanceFactor { get; set; }
        public decimal CancelledCash { get; set; }
        public decimal IncrementalCash { get; set; }
        public decimal EarnedCash { get; set; }
    }

    public class PerfomanceFactorInfo
    {
        public decimal CancelledCash { get; set; }
        public decimal IncrementalCash { get; set; }
        public decimal EarnedCash { get; set; }
        public decimal PerfomanceFactor { get; set; }
    }
}
