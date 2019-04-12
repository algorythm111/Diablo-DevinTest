using System;

namespace EM.BusinessLogic.ESPP
{
    public class ESPPPurchaseRaw
    {
        public decimal? ESPPPLANID { get; set; }
        public decimal? FMVONPURCHDATE { get; set; }
        public decimal? MASTERPURCHASEID { get; set; }
        public DateTime? PURCHASEDATE { get; set; }
        public decimal PURCHASEID { get; set; }
        public decimal? PURCHASEPRICE { get; set; }
        public decimal? SEQUENCENR { get; set; }
        public decimal? TOTALCASHCONTRIBUTION { get; set; }
    }
}
