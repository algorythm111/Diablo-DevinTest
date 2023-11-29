using System;

namespace EM.DTO.FxRates
{
    public class FxRateToCreateDTO : FxRateBase
    {
        public DateTime AsOfDate { get; set; }

        public string FromCurrency { get; set; }

        public string ToCurrency { get; set; }
    }
}
