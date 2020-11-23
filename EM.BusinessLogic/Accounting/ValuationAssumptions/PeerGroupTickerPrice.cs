using System;
using FluentValidation.Results;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.Accounting.ValuationAssumptions
{
    public class PeerGroupTickerPrice
    {
        public string TickerSymbol { get; set; }
        public string TickerName { get; set; }
        public decimal TickerPrice { get; set; }
        public DateTime PriceDate { get; set; }

        [Transaction]
        public ValidationResult Validate()
        {
            throw new NotImplementedException();
        }
    }
}
