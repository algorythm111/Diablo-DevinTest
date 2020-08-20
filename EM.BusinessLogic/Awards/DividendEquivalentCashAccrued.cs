using System;

namespace EM.BusinessLogic.Awards
{
    public class DividendEquivalentCashAccrued: PerformanceFactorCash
    {
        public int Id { get; set; }
        public DateTime? RecordDate { get; set; }
        public DateTime? PaymentDate { get; set; }
        public DateTime? VestDate { get; set; }
        public decimal TargetCash { get; set; }
        public decimal ActualPerformanceFactor { get; set; }
    }

    public class PerformanceFactorCash
    {
        public decimal CancelledCash { get; set; }
        public decimal IncrementalCash { get; set; }
        public decimal EarnedCash { get; set; }
    }
}
