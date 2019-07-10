using System;

namespace EM.BusinessLogic.ESPP
{
    public class ESPPPurchasePeriodRaw
    {
        public decimal? COMPANYSHARELIMIT { get; set; }
        public decimal? FAIRMARKETVALUEATGRANTDATE { get; set; }
        public decimal? FMVONBEGINDATE { get; set; }
        public decimal? FVO { get; set; }
        public decimal? OFFERINGPERIODID { get; set; }
        public DateTime? PERIODBEGINDATE { get; set; }
        public DateTime? PERIODENDDATE { get; set; }
        public DateTime? PPGRANTDATE { get; set; }
        public DateTime? PURCHASEDATE { get; set; }
        public decimal PURCHASEPERIODID { get; set; }
        public decimal? PURCHASEPERIODNUM { get; set; }
        public decimal? PURCHASESHARELIMIT { get; set; }
        public DateTime? RESETDATE { get; set; }
        public DateTime? SETTLEMENTDATE { get; set; }
    }
}
