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
            public RoundingTreatment id { get; set; }
            public string value { get; set;  }
        }
        public int shareQuantityPrecision { get; set; }
        public RoundingTreatmentValues shareQuantityRoundingTreatment { get; set; }

        public int stockPricePrecision { get; set; }
        public RoundingTreatmentValues stockPriceTreatment { get; set; }

        public int dollarAmountPrecision { get; set; }
        public RoundingTreatmentValues dollarAmountRoundingTreatment { get; set; }
    }
}
