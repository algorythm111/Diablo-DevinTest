namespace EM.DTO.Equityholders
{
    public class CompensationEntryDTO
    {
        [MaskAttribute(PropertyName = MaskableProperty.TaxYear)]
        public int TaxYear { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.YTDAmount)]
        public decimal Amount { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.YTDSupplementalAmount)]
        public decimal SupplementalAmount { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.Currency)]
        public string CompensationCurrency { get; set; }
    }
}
