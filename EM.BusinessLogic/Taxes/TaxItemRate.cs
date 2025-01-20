using System;
using EM.BusinessLogic.Taxes.Enums;

namespace EM.BusinessLogic.Taxes
{
    public class TaxItemRate
    {
        public int TaxItemId { get; set; }
        public DateTime EffectiveDate { get; set; }
        public decimal Rate { get; set; }
        public TaxItemType RateOrAmountCode{ get; set; }
        public decimal? AnnualSalaryLimit { get; set; }
        public decimal? TaxItemPaidAmount { get; set; }
        public decimal? TaxItemDueAmount { get; set; }
        public decimal? TaxItemResidualAmount { get; set; }
    }
}
