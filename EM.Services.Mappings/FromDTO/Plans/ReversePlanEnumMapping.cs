using System;
using System.Linq;
using EM.BusinessLogic.Plans.Enums;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Plans
{
    /// <summary>
    /// Converts strings to enums for Automapper
    /// </summary>
    public static class ReversePlanEnumMapping
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="fmvBasis"></param>
        /// <returns></returns>
        [Trace]
        public static FMVBasis MapFMVBasis(string fmvBasis)
        {
            return fmvBasis.GetValueFromDescription<FMVBasis>();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="priceDay"></param>
        /// <returns></returns>
        [Trace]
        public static PriceDay MapPriceDay(string priceDay)
        {
            return priceDay.GetValueFromDescription<PriceDay>();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="exchangeClosedRule"></param>
        /// <returns></returns>
        [Trace]
        public static ExchangeClosedRule MapExchangeClosedRule(string exchangeClosedRule)
        {
            return exchangeClosedRule.GetValueFromDescription<ExchangeClosedRule>();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fairMarketValueCategory"></param>
        /// <returns></returns>
        [Trace]
        public static FairMarketValueCategory MapFairMarketValueCategory(string fairMarketValueCategory)
        {
            return fairMarketValueCategory.GetValueFromDescription<FairMarketValueCategory>();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="releaseTermType"></param>
        /// <returns></returns>
        [Trace]
        public static ReleaseTermType MapReleaseTermType(string releaseTermType)
        {
            return releaseTermType.GetValueFromDescription<ReleaseTermType>();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="roundingRule">Basic string of what the rule is</param>
        /// <param name="displayName">Display name that combines multiple segments of a rule</param>
        /// <returns></returns>
        [Trace]
        public static RoundingRule MapRoundingRule(string roundingRule, string displayName = "")
        {
            // if we don't have a rule, default the value
            if (roundingRule == null) return RoundingRule.Down;
            var rule = roundingRule.GetValueFromDescription<RoundingRule>();
            if (displayName.Trim().Contains(" ") && displayName != "Standard 5/4")
            {
                var split = displayName.Split(' ');
                rule = split[1].GetValueFromDescription<RoundingRule>();
            }
            return rule;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="roundingCategory"></param>
        /// <returns></returns>
        [Trace]
        public static RoundingCategory MapRoundingCategory(string roundingCategory)
        {
            return roundingCategory.GetValueFromDescription<RoundingCategory>();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="roundingResidualTreatment"></param>
        /// <param name="displayName">Display name that combines multiple segments of a rule</param>
        /// <returns></returns>
        [Trace]
        public static RoundingResidualTreatment MapRoundingResidualTreatment(string roundingResidualTreatment, string displayName = "")
        {
            var treatment = roundingResidualTreatment.GetValueFromDescription<RoundingResidualTreatment>();
            if (displayName.Trim().Contains(" ") && displayName != "Standard 5/4")
            {
                var split = displayName.Split(new string[] { "and" }, StringSplitOptions.None);
                treatment = split.Last().Trim().GetValueFromDescription<RoundingResidualTreatment>();
            }
            return treatment;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="terminationType"></param>
        /// <returns></returns>
        [Trace]
        public static TerminationType MapTerminationType(string terminationType)
        {
            return terminationType.GetValueFromDescription<TerminationType>();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="terminationAction"></param>
        /// <returns></returns>
        [Trace]
        public static TerminationAction MapTerminationAction(string terminationAction)
        {
            return terminationAction.GetValueFromDescription<TerminationAction>();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="terminationExercisePeriod"></param>
        /// <returns></returns>
        [Trace]
        public static TerminationExercisePeriod MapTerminationExercisePeriod(string terminationExercisePeriod)
        {
            return terminationExercisePeriod.GetValueFromDescription<TerminationExercisePeriod>();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="pricingModel"></param>
        /// <returns></returns>
        [Trace]
        public static PricingModel MapPricingModel(string pricingModel)
        {
            return pricingModel.GetValueFromDescription<PricingModel>();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expenseAllocation"></param>
        /// <returns></returns>
        [Trace]
        public static ExpenseAllocation MapExpenseAllocation(string expenseAllocation)
        {
            return expenseAllocation.GetValueFromDescription<ExpenseAllocation>();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="grantLifeModel"></param>
        /// <returns></returns>
        [Trace]
        public static GrantLifeModel MapGrantLifeModel(string grantLifeModel)
        {
            return grantLifeModel.GetValueFromDescription<GrantLifeModel>();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="straightLineExpensingMethod"></param>
        /// <returns></returns>
        [Trace]
        public static StraightLineExpensingMethod MapStraightLineExpensingMethod(string straightLineExpensingMethod)
        {
            return straightLineExpensingMethod.GetValueFromDescription<StraightLineExpensingMethod>();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="grantNumberLevel"></param>
        /// <returns></returns>
        [Trace]
        public static GrantNumberLevel MapGrantNumberLevel(string grantNumberLevel)
        {
            return grantNumberLevel.GetValueFromDescription<GrantNumberLevel>();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expenseStartType"></param>
        /// <returns></returns>
        [Trace]
        public static ExpenseStartType MapExpenseStartType(string expenseStartType)
        {
            return expenseStartType.GetValueFromDescription<ExpenseStartType>();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="grantDateMarketPriceType"></param>
        /// <returns></returns>
        [Trace]
        public static GrantDateMarketPriceType MapGrantDateMarketPriceType(string grantDateMarketPriceType)
        {
            return grantDateMarketPriceType.GetValueFromDescription<GrantDateMarketPriceType>();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="grantActionSetup"></param>
        /// <returns></returns>
        [Trace]
        public static GrantActionSetup MapGrantActionSetup(string grantActionSetup)
        {
            return grantActionSetup.GetValueFromDescription<GrantActionSetup>();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="rsTaxPaymentMethodTiming"></param>
        /// <returns></returns>
        [Trace]
        public static RSTaxPaymentMethodTiming MapRSTaxPaymentMethodTiming(string rsTaxPaymentMethodTiming)
        {
            return rsTaxPaymentMethodTiming.GetValueFromDescription<RSTaxPaymentMethodTiming>();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="piuVestingMethod"></param>
        /// <returns></returns>
        [Trace]
        public static PiuVestingType MapPiuVestingMethod(string piuVestingMethod)
        {
            return piuVestingMethod.GetValueFromDescription<PiuVestingType>();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="piuDistributionMethod"></param>
        /// <returns></returns>
        [Trace]
        public static PiuDistributionMethod MapPiuDistributionMethod(string piuDistributionMethod)
        {
            try
            {
                return piuDistributionMethod.GetValueFromDescription<PiuDistributionMethod>();
            }
            catch
            {
                return PiuDistributionMethod.Unspecified;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="piuDistAccountingType"></param>
        /// <returns></returns>
        [Trace]
        public static PiuDistributionAccountingType MapPiuDistributionAccountingType(string piuDistAccountingType)
        {
            return piuDistAccountingType.GetValueFromDescription<PiuDistributionAccountingType>();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="piuCashDistAccountingMethod"></param>
        /// <returns></returns>
        [Trace]
        public static PiuDistributionAccountingMethod MapPiuDistributionAccountingMethod(string piuDistAccountingMethod)
        {
            return piuDistAccountingMethod.GetValueFromDescription<PiuDistributionAccountingMethod>();
        }
        /// <summary>
        /// Maps the string to the TranchesProRate enum.
        /// </summary>
        /// <param name="tranchesProRate"></param>
        /// <returns></returns>

        [Trace]
        public static TranchesProRate MapTranchesProRate(string tranchesProRate)
        {
            return tranchesProRate.GetValueFromDescription<TranchesProRate>();
        }

        /// <summary>
        /// Maps the string to the ProrationType enum.
        /// </summary>
        /// <param name="prorationType"></param>
        /// <returns></returns>

        [Trace]
        public static ProrationType MapProrationType(string prorationType)
        {
            return prorationType.GetValueFromDescription<ProrationType>();
        }
    }
}