namespace EM.DTO.Companies
{
    public class ExecutiveCompDisclosureInfoDTO
    {
        public bool UseTaxableGainFMVFromTransaction { get; set; }

        public string FMVBasis { get; set; } //enum
        public string PriceDay { get; set; } //enum
        public string ExchangeClosedRule { get; set; } //enum
    }
}
