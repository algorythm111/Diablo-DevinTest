using System;

namespace EM.DTO.ESPP
{
    public class ESPPDispositionShallowDTO
    {
        public int DispositionSequenceNumber { get; set; }
        public string DispositionNumber { get; set; }
        public int EquityHolderId { get; set; }
        public string DispositionType { get; set; }//enum
        public DateTime DispositionDate { get; set; }
        public int Id { get; set; }
        public decimal Shares { get; set; }
        public decimal? DispositionPrice { get; set; }
        public decimal? ShippingAndHandling { get; set; }
        public decimal? BrokerFees { get; set; }
        public decimal? TransactionFees { get; set; }
        public decimal? SecFee { get; set; }
        public decimal? Commission { get; set; }
        public string FeesPaid { get; set; }
        public string DispositionCurrency { get; set; }
    }
}
