namespace EM.BusinessLogic.Equityholders
{
    public class CompensationEntry
    {
        public int TaxYear { get; set; }
        public decimal Amount { get; set; }
        public decimal SupplementalAmount { get; set; }
        public string CompensationCurrency { get; set; }
    }
}
