using System;
using EM.BusinessLogic.Interfaces;

namespace EM.BusinessLogic.Lookup
{
    public class LookupExchangeRateDetail : BaseEntity
    {
        public DateTime AsOf { get; set; }
        public decimal? ExchangeRate { get; set; }
    }
}