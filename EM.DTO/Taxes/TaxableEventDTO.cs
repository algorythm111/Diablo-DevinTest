using System;

namespace EM.DTO.Taxes
{
    public class TaxableEventDTO
    {
        public int Id { get; set; }
        public string TaxEventType { get; set; } // enum
        public DateTime ProcessedEventDate { get; set; }
        public DateTime ScheduledDate { get; set; }
        public decimal SharesTaxed { get; set; }
        public decimal DEUSharesTaxed { get; set; }
        public decimal FairMarketValueAtEvent { get; set; }
        public decimal TradePrice { get; set; }
        public decimal PurchasePrice { get; set; }
        public decimal WithheldSharesForTaxes { get; set; }
        public decimal TaxableGain { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal AdditionalTax { get; set; }
        public decimal BrokerFees { get; set; }
        public decimal SharesSold { get; set; }
        public decimal ResidualCashPaid { get; set; }
        //public string ShareElectionMethod { get; set; } // enum
        public string TaxPaymentMethod { get; set; } // enum
        public bool HasLongSharesLots { get; set; }
    }
}
