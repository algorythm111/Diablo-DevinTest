using EM.BusinessLogic.FxRates.Enums;
using System;

namespace EM.Entities.FxRates
{
    public class EMS_FXRATE
    {
        public decimal FXRATEID { get; set; }

        public DateTimeOffset CREATEDATE { get; set; }

        public DateTime ASOFDATE { get; set; }

        public DateTimeOffset STARTDATE { get; set; }

        public DateTimeOffset ENDDATE { get; set; }

        public string CURRENCYCODE { get; set; }

        public string TARGETCURRENCYCODE { get; set; }

        public decimal OPENRATE { get; set; }

        public decimal HIGHRATE { get; set; }

        public decimal LOWRATE { get; set; }

        public decimal CLOSERATE { get; set; }

        public decimal AVERAGERATE { get; set; }

        public FxRateProvider PROVIDER { get; set; }
    }
}