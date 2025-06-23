using System;
using System.Collections.Generic;
using System.Text;

namespace EM.DTO.Taxes
{
    public class TaxRateDriverDTO
    {
        public long? TaxRateDriver { get; set; }
        public string TaxRateDriverName { get; set; }
        public Dictionary<long, string> AvailableTaxRateDriver { get; set; }
    }
}
