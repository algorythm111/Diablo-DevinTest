using EM.BusinessLogic.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Companies
{
    public class DecimalizationSettings
    {
        public class RoundingTreatmentValues
        {
            public RoundingTreatment Id { get; set; }
            public string DisplayValue { get; set;  }
        }
        public int ShareQuantityPrecision { get; set; }
        public RoundingTreatmentValues ShareQuantityRoundingTreatment { get; set; }

        public int StockPricePrecision { get; set; }
        public RoundingTreatmentValues StockPriceRoundingTreatment { get; set; }

        public int DollarAmountPrecision { get; set; }
        public RoundingTreatmentValues DollarAmountRoundingTreatment { get; set; }
    }
}
