using System;

namespace EM.DTO.FxRates
{
    public class FxRateToUpdateDTO : FxRateBase
    {
        public decimal Id { get; set; }
        public DateTime AsOfDate { get; set; }

        public string FromCurrency { get; set; }

        public string ToCurrency { get; set; }
    }
}
