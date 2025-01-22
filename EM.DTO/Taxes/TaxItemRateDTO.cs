using System;

namespace EM.DTO.Taxes
{
    public class TaxItemRateDTO
    {
        public int TaxItemId { get; set; }
        public DateTime EffectiveDate { get; set; }
        public decimal Rate { get; set; }
        public string RateOrAmountCode { get; set; } // enum
        public decimal? AnnualSalaryLimit { get; set; }
        public decimal? TaxItemPaidAmount { get; set; }
        public decimal? TaxItemDueAmount { get; set; }
        public decimal? TaxItemResidualAmount { get; set; }
    }
}
