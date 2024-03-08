using System;
using System.Collections.Generic;
using EM.BusinessLogic.ESPP;
using EM.DTO.Equityholders;

namespace EM.DTO.ESPP
{
    public class ESPPDispositionDTO
    {
        public int Id { get; set; }
        public int DispositionId { get; set; }
        public int DispositionSequenceNumber { get; set; }
        public string DispositionNumber { get; set; }
        public EquityHolderDTO EquityHolder { get; set; }
        public string DispositionType { get; set; }
        public DateTime DispositionDate { get; set; }
        public decimal Shares { get; set; }
        public decimal? DispositionPrice { get; set; }
        public decimal? ShippingAndHandling { get; set; }
        public decimal? BrokerFees { get; set; }
        public decimal? TransactionFees { get; set; }
        public decimal? SecFee { get; set; }
        public decimal? Commission { get; set; }
        public string FeesPaid { get; set; }
        public decimal? TotalFees { get; set; }
        public decimal? TotalLotShares { get; set; }
        public decimal? TotalOrdinaryIncome { get; set; }
        public decimal? TotalCapitalGains { get; set; }
        public string DispositionCurrency { get; set; }

        public List<ESPPDispositionPurchaseLotDTO> DispositionPurchaseLots { get; set; }
    }
}
