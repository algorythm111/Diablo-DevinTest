using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EM.Services.Models
{
    public class CurrencyRate
    {
        public decimal Id { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime AsOfDate { get; set; }
        public decimal OpenRate { get; set; }
        public decimal HighRate { get; set; }
        public decimal LowRate { get; set; }
        public decimal CloseRate { get; set; }
        public decimal AverageRate { get; set; }
        public string CurrencySymbol { get; set; }
        public string CurrencyName { get; set; }
        public decimal SpecialRate { get; set; }
        public decimal DefaultRate { get; set; }
    }
}