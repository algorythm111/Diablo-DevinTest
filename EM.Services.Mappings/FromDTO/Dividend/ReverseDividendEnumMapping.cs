using EM.BusinessLogic.Dividends.Enums;
using EM.Utilities.Extensions;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.FromDTO.Dividend
{
    /// <summary>
    /// string to enum mapping
    /// </summary>
    public static class ReverseDividendEnumMapping
    {
        /// <summary>
        /// Maps from DividendOrDividendEquivalent
        /// </summary>
        /// <param name="dividendOrDividendEquivalent"></param>
        /// <returns></returns>
        [Transaction]
        public static DividendOrDividendEquivalent MapDividendOrDividendEquivalent(string dividendOrDividendEquivalent)
        {
            return dividendOrDividendEquivalent.GetValueFromDescription<DividendOrDividendEquivalent>();
        }

        /// <summary>
        /// Maps from DividendAppliesTo
        /// </summary>
        /// <param name="appliesTo"></param>
        /// <returns></returns>
        [Transaction]
        public static DividendAppliesTo MapDividendAppliesTo(string appliesTo)
        {
            return appliesTo.GetValueFromDescription<DividendAppliesTo>();
        }

        /// <summary>
        /// Maps from CalculationMethod
        /// </summary>
        /// <param name="method"></param>
        /// <returns></returns>
        [Transaction]
        public static CalculationMethod? MapCalculationMethod(string method)
        {
            if (!string.IsNullOrEmpty(method)) return method.GetValueFromDescription<CalculationMethod>();
            return null;
        }

        /// <summary>
        /// Maps from Calculation Price
        /// </summary>
        /// <param name="price"></param>
        /// <returns></returns>
        [Transaction]
        public static CalculationPrice? MapCalculationPrice(string price)
        {
            if (!string.IsNullOrEmpty(price)) return price.GetValueFromDescription<CalculationPrice>();
            return null;
        }
    }
}