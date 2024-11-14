namespace EM.DTO.Taxes
{
    public class TaxWithholdingDTO
    {
        [MaskAttribute(PropertyName = MaskableProperty.TaxYearWithHolding)]
        public int TaxYear { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.TaxItem)]
        public TaxItemDTO TaxItem { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.YTDAmountWithHolding)]
        public decimal YTDAmount { get; set; }
    }
}
