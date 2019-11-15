using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.BusinessLogic.Companies.Enums;

namespace EM.BusinessLogic.Companies
{
    public class DecimalizationSettings
    {
        [JsonProperty("shareQuantityPrecision")]
        public int? ShareQuantityPrecision { get; set; }

        [JsonProperty("shareQuantityRoundingTreatment")]
        public RoundingTreatment? ShareQuantityRoundingTreatment { get; set; }

        [JsonProperty("stockPricePrecision")]
        public int? StockPricePrecision { get; set; }

        [JsonProperty("stockPriceRoundingTreatment")]
        public RoundingTreatment? StockPriceRoundingTreatment { get; set; }

        [JsonProperty("dollarAmountPrecision")]
        public int? DollarAmountPrecision { get; set; }

        [JsonProperty("dollarAmountRoundingTreatment")]
        public RoundingTreatment? DollarAmountRoundingTreatment { get; set; }
    }
}
