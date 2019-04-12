using System.Collections.Generic;
using EM.BusinessLogic.Accounting.ValuationAssumptions;
using EM.BusinessLogic.Interfaces.Results;

namespace EM.Entities.Results
{
    public class StatisticalVolatilityCalculationResult :  SaveResult, ICalculationResult
    {
        public decimal CalculatedValue { get; set; }
        public decimal AveragePrice { get; set; }
        public int NumberOfPricesConsidered { get; set; }
        public List<StatisticalVolatilityRatePricingDetails> PricingDetails { get; set; }
    }
}
