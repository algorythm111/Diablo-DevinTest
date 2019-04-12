namespace EM.BusinessLogic.Taxes
{
    public class TaxWithholding
    {
        public int TaxYear { get; set; }
        public TaxItem TaxItem { get; set; }
        public decimal YTDAmount { get; set; }

        public TaxWithholding()
        {
            TaxItem = new TaxItem();
        }
    }
}
