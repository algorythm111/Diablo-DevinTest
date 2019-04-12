namespace EM.DTO.Taxes
{
    public class TaxEntityDTO
    {
        public int Id { get; set; }
        public int companyId { get; set; }
        public string TaxEntityCode { get; set; }
        public string TaxEntityDescription { get; set; }
        public bool CorporateDefault { get; set; }
    }
}
