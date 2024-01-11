using System.Collections.Generic;

namespace EM.DTO.Companies
{
    public class CurrencySettingsDTO
    {
        public bool AllowMultiCurrency { get; set; }
        public string ExchangeRateBasis { get; set; }
        public List<CurrencyInfoDTO> Currencies { get; set; } = new List<CurrencyInfoDTO>();
        public string CompanyCurrency { get; set; }

    }
}
