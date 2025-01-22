namespace EM.DTO.Transactions
{
    public class SimpleNewTaxForEventDTO
    {
        public int Id { get; set; }
        public bool IsRate { get; set; }
        public decimal RateOrAmount { get; set; }
        public string TaxItemName { get; set; }
        public string TaxItemCode { get; set; }
        public decimal? AnnualSalaryLimit { get; set; }

        public decimal? TaxItemPaidAmount { get; set; }
        public decimal? TaxItemDueAmount { get; set; }
        public decimal? TaxItemResidualAmount { get; set; }
    }
}
