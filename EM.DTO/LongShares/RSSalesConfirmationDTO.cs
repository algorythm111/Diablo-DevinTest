namespace EM.DTO.LongShares
{
    public class RSSalesConfirmationDTO
    {
        public int LotId { get; set; }
        public int SharesSold { get; set; }
        public decimal SalePrice { get; set; }
        public int RemainingSharesToBeSold { get; set; }
        public bool SaleComplete { get; set; }
    }
}
