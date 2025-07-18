using EM.BusinessLogic.Taxes.Enums;
using EM.BusinessLogic.Transactions.Enums;

namespace EM.BusinessLogic.Taxes
{
    public class ExerciseTaxItem
    {
        public TransactionType TransactionType { get; set; }
        public string TaxItemName { get; set; }
        public TaxAddressApplication ApplyTo { get; set; }
        public decimal Rate { get; set; }
        public bool IsRate { get; set; }
        public decimal? AnnualSalaryLimit { get;set; }

        public decimal? TaxItemPaidAmount { get; set; }
        public decimal? TaxItemDueAmount { get; set; }
        public decimal? TaxItemResidualAmount { get; set; }

        public decimal AdditionalTax { get; set; }
        public decimal Cost { get; set; }
        public int SequenceNumber { get; set; }
        public string TaxGroupName { get; set; }
    }
}
