using System;
using System.Linq;
using EM.BusinessLogic.Interfaces;

namespace EM.BusinessLogic.ESPP
{
    public class ESPPDispositionPurchaseLot : BaseEntity
    {
        public decimal? PlanNumber { get; set; }
        public decimal? PurchaseLotId { get; set; }
        public DateTime PurchaseDate { get; set; }
        public decimal? GrantDateFMV { get; set; }
        public decimal? PurchaseDateFMV { get; set; }
        public decimal? PurchasePrice { get; set; }
        public string TaxTreatment { get; set; }
        public decimal? PurchasedShares { get; set; }
        public decimal? TaxPrice { get; set; }
        public decimal? OrdinaryIncome { get; set; }
        public decimal? CapitalGain { get; set; }
        public decimal? LotShares { get; set; }
        public string Qualified423Plan { get; set; }
        public decimal? SharesAvailableToSell { get; set; }
        public decimal? EmployeeTransactionid { get; set; }
        public DateTime? EnrollmentGrantDate { get; set; }
        public decimal? DiscountRate { get; set; }
        public decimal? InitialSharesAvailableToSell { get; set; }
        public int? ChildPurchaseId { get; set; }
        public int? SharePrecision { get; set; }
        public string PlanSecurityCurrency { get; set; }
        public ESPPDispositionPurchaseLot()
        {
        }
    }
}