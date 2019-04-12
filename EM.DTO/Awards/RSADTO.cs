namespace EM.DTO.Awards
{
    public class RSADTO : RestrictedAwardDTO
    {
        public override string AwardType => "RSA"; // enum
        public decimal PurchasePrice { get; set; }
        public decimal Dividend { get; set; }
    }
}
