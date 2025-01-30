using EM.BusinessLogic.Accounting.Enums;
using EM.Utilities.Extensions;
using EM.BusinessLogic.Enums;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Accounting
{
    /// <summary>
    /// string to enum mappings
    /// </summary>
    public static class ReverseAccountingEnumMapping
    {
        /// <summary>
        /// Maps from FiscalPeriodFrequency
        /// </summary>
        /// <param name="fiscalPeriodFrequency"></param>
        /// <returns></returns>
        [Trace]
        public static FiscalPeriodFrequency MapFiscalPeriodFrequency(string fiscalPeriodFrequency)
        {
            return fiscalPeriodFrequency.GetValueFromDescription<FiscalPeriodFrequency>();
        }

        /// <summary>
        /// Maps from TransitionMethod
        /// </summary>
        /// <param name="transitionMethod"></param>
        /// <returns></returns>
        [Trace]
        public static TransitionMethod MapTransitionMethod(string transitionMethod)
        {
            return transitionMethod.GetValueFromDescription<TransitionMethod>();
        }

        /// <summary>
        /// Maps from PreAdoptionExpenseMethod
        /// </summary>
        /// <param name="calculatedValueMethod"></param>
        /// <returns></returns>
        [Trace]
        public static PreAdoptionExpenseMethod? MapPreAdoptionExpenseMethod(string calculatedValueMethod)
        {
            if (!string.IsNullOrEmpty(calculatedValueMethod))
            {
                return calculatedValueMethod.GetValueFromDescription<PreAdoptionExpenseMethod>();
            }
            return null;
        }

        /// <summary>
        /// Maps from Pre123RForfeitureMethod
        /// </summary>
        /// <param name="pre123RForfeitureMethod"></param>
        /// <returns></returns>
        [Trace]
        public static Pre123RForfeitureMethod MapPre123RForfeitureMethod(string pre123RForfeitureMethod)
        {
            return pre123RForfeitureMethod.GetValueFromDescription<Pre123RForfeitureMethod>();
        }

        /// <summary>
        /// Maps APICPoolCalculationMethod
        /// </summary>
        /// <param name="apicPoolCalculationMethod"></param>
        /// <returns></returns>
        [Trace]
        public static APICPoolCalculationMethod MapApicPoolCalculationMethod(string apicPoolCalculationMethod)
        {
            return apicPoolCalculationMethod.GetValueFromDescription<APICPoolCalculationMethod>();
        }

        /// <summary>
        /// Maps DTAReversalCalculation
        /// </summary>
        /// <param name="dtaReversalCalculation"></param>
        /// <returns></returns>
        [Trace]
        public static DTAReversalCalculation MapDTAReversalCalculation(string dtaReversalCalculation)
        {
            return dtaReversalCalculation.GetValueFromDescription<DTAReversalCalculation>();
        }

        /// <summary>
        /// Maps VolatilityCalculationFrequency
        /// </summary>
        /// <param name="volatilityCalculationFrequency"></param>
        /// <returns></returns>
        [Trace]
        public static VolatilityCalculationFrequency MapVolatilityCalculationFrequency(string volatilityCalculationFrequency)
        {
            return volatilityCalculationFrequency.GetValueFromDescription<VolatilityCalculationFrequency>();
        }

        /// <summary>
        /// Maps PerformanceFlagType
        /// </summary>
        /// <param name="performanceFlag"></param>
        /// <returns></returns>
        [Trace]
        public static PerformanceFlagType MapPerformanceFlagType(string performanceFlag)
        {
            return performanceFlag.GetValueFromDescription<PerformanceFlagType>();
        }

        /// <summary>
        /// Maps from TransitionMethod
        /// </summary>
        /// <param name="transitionMethod"></param>
        /// <returns></returns>
        [Trace]
        public static ForfeitureMethod MapForfeitureMethod(string forfeitureMethod)
        {
            return forfeitureMethod.GetValueFromDescription<ForfeitureMethod>();
        }
    }
}