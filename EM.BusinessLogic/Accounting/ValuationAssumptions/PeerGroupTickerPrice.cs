using System;
using EM.BusinessLogic.Interfaces;
using FluentValidation.Results;

namespace EM.BusinessLogic.Accounting.ValuationAssumptions
{
    public class PeerGroupTickerPrice
    {
        public string TickerSymbol { get; set; }
        public string TickerName { get; set; }
        public decimal TickerPrice { get; set; }
        public DateTime PriceDate { get; set; }
        public ValidationResult Validate()
        {
            throw new NotImplementedException();
        }
    }
}
