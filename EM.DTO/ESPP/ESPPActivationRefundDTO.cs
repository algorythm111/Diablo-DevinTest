using System;
using EM.DTO.Securities;
using System.Collections.Generic;

namespace EM.DTO.ESPP
{
    public class ESPPActivationRefundDTO
    {
        public string Name { get; set; }
        public string EquityholderCode { get; set; }
        public decimal? ResidualAmt { get; set; }
    }
}
