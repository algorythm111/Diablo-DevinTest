namespace EM.DTO.Taxes
{
    public class TaxWithholdingDTO
    {
        public int TaxYear { get; set; }
        public TaxItemDTO TaxItem { get; set; }
        public decimal YTDAmount { get; set; }
    }
}
