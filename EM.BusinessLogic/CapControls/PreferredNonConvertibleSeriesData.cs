using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.CapControls
{
    public class PreferredNonConvertibleSeriesData
    {
        public string ExternalSecuritySeriesKey
        {
            get { return EasiSecuritySecuritiesKey.ToString(); }
        }
        public int EasiSecuritySecuritiesKey { get; set; }
        public string SeriesName { get; set; }

        public DateTime ClosedDate { get; set; }
        public decimal PricePerShare { get; set; }
        public int Seniority { get; set; }
        public decimal OriginalPrice { get; set; }
        public decimal ConversionPrice { get; set; }
        public int ConversionRatio { get; set; }
        public int LiquidationPrefMultiplier { get; set; }
        public string DividendCompounding { get; set; }
        public decimal DividendYield { get; set; }
        public string Frequency { get; set; }
        public string DividendsPaidConvertible { get; set; }
        public string DividendsPaidNonConvertible { get; set; }
        public string Participation { get; set; }
        public decimal ParticipationCapMultiple { get; set; }
        public int AuthShares { get; set; }
    }
}
