using System.Collections.Generic;
using EM.BusinessLogic.Companies.Enums;

namespace EM.BusinessLogic.Companies
{
    public class CurrencySettings
    {
        public bool AllowMultiCurrency { get; set; }
        public ExchangeRateBasis ExchangeRateBasis { get; set; }
        public List<CurrencyInfo> Currencies { get; set; } = new List<CurrencyInfo>();
        public string CompanyCurrency { get; set; }
    }
}
