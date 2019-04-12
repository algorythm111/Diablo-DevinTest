namespace EM.DTO.Awards
{
    public class RSPDTO : RestrictedAwardDTO
    {
        public override string AwardType => "RSP"; // enum
        public decimal PurchasePrice { get; set; }
        /// <summary>
        /// Not in the business object. Used to auto create security issue (yes or no)
        /// </summary>
        public bool DeferCertificateUntilPurchase { get; set; } 
        /// <summary>
        /// Unsupported field currently. Do not use.
        /// </summary>
        public decimal Dividend { get; set; }
    }
}
