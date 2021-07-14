using System;
using EM.BusinessLogic.Awards.Enums;

namespace EM.BusinessLogic.Awards
{
    public class CancellationSegment
    {
        public int SegmentNumber { get; set; }
        public decimal Shares { get; set; }
        public decimal CashDeu { get; set; }
        public decimal CashDeuInterest { get; set; }
        public DateTime VestDate { get; set; }
        public bool Processed { get; set; }
        public decimal Vested { get; set; }
        public decimal VestedCash { get; set; }
        public decimal CancelledShares { get; set; }  //previously
        public decimal? DeuCancelledShares { get; set; }  //previously
        public decimal CancelledCash { get; set; }  //previously
        public decimal CancelledCashInterest { get; set; }  //previously
        public decimal Unvested { get; set; }

        public bool Disabled { get; set; }

        public decimal CancelShares { get; set; }
        public decimal CancelCash { get; set; }
        public decimal CancelCashInterest { get; set; }
        public decimal ContinueToVest { get; set; }
        public CancellationReason? CancellationReason { get; set; }
        public ExpenseTreatment? ExpenseTreatment { get; set; }
    }
}