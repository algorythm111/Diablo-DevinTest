using System;

namespace EM.Entities.Views
{
    public class V_EMS_FX_RATE
    {
        public decimal FXRATEID { get; set; }
        public decimal COMPANYID { get; set; }
        public DateTime ASOFDATE { get; set; }
        public string CURRENCYCODE { get; set; }
        public string TARGETCURRENCYCODE { get; set; }
        public decimal OPENRATE { get; set; }
        public decimal HIGHRATE { get; set; }
        public decimal LOWRATE { get; set; }
        public decimal CLOSERATE { get; set; }
        public decimal AVERAGERATE { get; set; }
        public decimal? SPECIALRATE { get; set; }
        public string ISOVERRIDERATE { get; set; }
    }
}
