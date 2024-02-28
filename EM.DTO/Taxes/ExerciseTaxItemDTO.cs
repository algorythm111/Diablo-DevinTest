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
        public int SequenceNumber { get; set; }
        public decimal? TaxItemCost { get; set; }
        public decimal? TaxItemFxRate { get; set; }
        public decimal? TaxItemAmount { get; set; }
    }
}
