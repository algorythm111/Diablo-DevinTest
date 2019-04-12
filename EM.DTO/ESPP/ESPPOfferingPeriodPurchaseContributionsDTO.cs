
namespace EM.DTO.ESPP
{
    public class ESPPOfferingPeriodPurchaseContributionsDTO
    {
        public decimal? DiscountRate { get; set; }
        public string TerminationContributionTreatment { get; set; } // enum
        public decimal? OfferingShareLimit { get; set; }
        public decimal? PurchaseShareLimit { get; set; }
        public decimal? PurchaseTotalCashLimit { get; set; }
        public decimal? SingleCashContributionLimit { get; set; }
        public decimal? AggregateShareLimit { get; set; }
        public int? AnnualSharesLimit { get; set; }
        public decimal? AnnualCashContributionLimit { get; set; }
        public string CalendarFiscalYear { get; set; }
    }
}
