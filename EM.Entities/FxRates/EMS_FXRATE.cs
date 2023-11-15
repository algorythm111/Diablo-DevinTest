using System;

namespace EM.Entities.FxRates
{
    public class EMS_FXRATE
    {
        public decimal FXRATEID { get; set; }

        public DateTimeOffset CREATEDATE { get; set; }
        
        public DateTime AsOfDate { get; set; }

        public DateTime? STARTDATE { get; set; }

        public DateTime? ENDDATE { get; set; }

        public string CURRENCYCODE { get; set; }

        public string TARGETCURRENCYCODE { get; set; }

        public decimal OPENRATE { get; set; }

        public decimal HIGHRATE { get; set; }

        public decimal LOWRATE { get; set; }

        public decimal CLOSERATE { get; set; }

        public decimal AVERAGERATE { get; set; }

        public decimal PROVIDER { get; set; }
    }
}
