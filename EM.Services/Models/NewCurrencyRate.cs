using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EM.Services.Models
{
    public class NewCurrencyRate
    {
        public DateTime AsOfDate { get; set; }
        public string FromCurrency { get; set; }
        public string ToCurrency { get; set; }
        public decimal HighRate { get; set; }
        public decimal LowRate { get; set; }
        public decimal AverageRate { get; set; }
        public decimal OpeningRate { get; set; }
        public decimal ClosingRate { get; set; }
        public decimal? SpecialRate { get; set; }
    }
}