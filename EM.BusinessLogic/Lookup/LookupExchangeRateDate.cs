using System;
using System.Collections.Generic;
using EM.BusinessLogic.Interfaces;

namespace EM.BusinessLogic.Lookup
{
    public class LookupExchangeRateDate : BaseEntity
    {
        public string DisplayAsOf { get; set; }
        public List<DateTime> DateRange { get; set; }
        public List<LookupExchangeRate> ExchangeRates { get; set; }
    }
}