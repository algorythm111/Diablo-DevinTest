namespace EM.DTO.Taxes
{
    public class ExerciseTaxItemDTO
    {
        public string TransactionType { get; set; } // enum
        public string TaxItemName { get; set; }
        public string ApplyTo { get; set; } // enum
        public decimal Rate { get; set; }
        public bool IsRate { get; set; }
        public decimal? AnnualSalaryLimit { get; set; }
        public decimal AdditionalTax { get; set; }
        public decimal Cost { get; set; }
        public decimal? TaxItemPaidAmount { get; set; }
        public decimal? TaxItemDueAmount { get; set; }
        public decimal? TaxItemResidualAmount { get; set; }
        public int SequenceNumber { get; set; }
        public string TaxGroupName { get; set; }
    }
}
