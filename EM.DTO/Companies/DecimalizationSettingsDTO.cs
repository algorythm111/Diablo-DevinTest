using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.DTO.Companies
{
    public class DecimalizationSettingsDTO
    {
        public class RoundingTreatmentValues
        {
            public RoundingTreatment Id { get; set; }
            public string DisplayValue { get; set; }
        }
        public int ShareQuantityPrecision { get; set; }
        public RoundingTreatmentValues ShareQuantityRoundingTreatment { get; set; }

        public int stockPricePrecision { get; set; }
        public RoundingTreatmentValues StockPriceRoundingTreatment { get; set; }

        public int dollarAmountPrecision { get; set; }
        public RoundingTreatmentValues DollarAmountRoundingTreatment { get; set; }
    }
}
