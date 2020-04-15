namespace EM.BusinessLogic.LongShares
{
    public class RSSalesConfirmation
    {
        public int LotId { get; set; }
        public int SharesSold { get; set; }
        public decimal SalePrice { get; set; }
        public int RemainingSharesToBeSold { get; set; }
        public bool SaleComplete { get; set; }
    }
}
