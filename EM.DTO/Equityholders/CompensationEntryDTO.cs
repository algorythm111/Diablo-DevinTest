namespace EM.DTO.Equityholders
{
    public class CompensationEntryDTO
    {
        public int TaxYear { get; set; }
        public decimal Amount { get; set; }
        public decimal SupplementalAmount { get; set; }
        public string CompensationCurrency { get; set; }
    }
}
