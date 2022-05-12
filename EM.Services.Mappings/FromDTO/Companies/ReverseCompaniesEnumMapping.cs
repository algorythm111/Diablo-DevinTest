using System.Collections.Generic;
using System.Linq;
using EM.BusinessLogic.Companies.Enums;
using EM.BusinessLogic.Enums;
using EM.BusinessLogic.Plans.Enums;
using EM.Utilities.Extensions;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.FromDTO.Companies
{
    /// <summary>
    /// string to enums for automapper
    /// </summary>
    public static class ReverseCompaniesEnumMapping
    {
        /// <summary>
        /// Maps for EstimatedValueMethod
        /// </summary>
        /// <param name="estimatedValueMethod"></param>
        /// <returns></returns>
        [Transaction]
        public static EstimatedValueMethod MapEstimatedValue(string estimatedValueMethod)
        {
            return estimatedValueMethod.GetValueFromDescription<EstimatedValueMethod>();
        }

        /// <summary>
        /// Maps for EstimatedPIUValueMethod
        /// </summary>
        /// <param name="estimatedPIUValueMethod"></param>
        /// <returns></returns>
        [Transaction]
        public static EstimatedPIUValueMethod MapEstimatedPIUValue(string estimatedPIUValueMethod)
        {
            return estimatedPIUValueMethod.GetValueFromDescription<EstimatedPIUValueMethod>();
        }

        /// <summary>
        /// Maps for FMVBasis
        /// </summary>
        /// <param name="fmvBasis"></param>
        /// <returns></returns>
        [Transaction]
        public static FMVBasis MapFMVBasis(string fmvBasis)
        {
            return fmvBasis.GetValueFromDescription<FMVBasis>();
        }

        /// <summary>
        /// Maps for PriceDay
        /// </summary>
        /// <param name="priceDay"></param>
        /// <returns></returns>
        [Transaction]
        public static PriceDay MapPriceDay(string priceDay)
        {
            return priceDay.GetValueFromDescription<PriceDay>();
        }

        /// <summary>
        /// Maps for ExchangeClosedRule
        /// </summary>
        /// <param name="exCloseRule"></param>
        /// <returns></returns>
        [Transaction]
        public static ExchangeClosedRule MapExchangeClosedRule(string exCloseRule)
        {
            return exCloseRule.GetValueFromDescription<ExchangeClosedRule>();
        }

        /// <summary>
        /// Map for FeeDescription
        /// </summary>
        /// <param name="description"></param>
        /// <returns></returns>
        [Transaction]
        public static FeeDescription MapFeeDescription(string description)
        {
            return description.GetValueFromDescription<FeeDescription>();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fees"></param>
        /// <returns></returns>
        [Transaction]
        public static List<FeeDescription> MapFeeDescription(List<string> fees)
        {
            return fees.Select(x => x.GetValueFromDescription<FeeDescription>()).ToList();
        }

        /// <summary>
        /// Maps for MarketPrice
        /// </summary>
        /// <param name="marketPrice"></param>
        /// <returns></returns>
        [Transaction]
        public static MarketPrice MapMarketPrice(string marketPrice)
        {
            return marketPrice.GetValueFromDescription<MarketPrice>();
        }

        /// <summary>
        /// Maps  for FixTickerSymbol
        /// </summary>
        /// <param name="fixSymbol"></param>
        /// <returns></returns>
        [Transaction]
        public static FixTickerSymbol? MapFixTickerSymbol(string fixSymbol)
        {
            return fixSymbol?.GetValueFromDescription<FixTickerSymbol>();
        }

        /// <summary>
        /// Maps for ExerciseRule
        /// </summary>
        /// <param name="exerciseRule"></param>
        /// <returns></returns>
        [Transaction]
        public static ExerciseRule? MapExerciseRule(string exerciseRule)
        {
            return exerciseRule.GetValueFromDescription<ExerciseRule>();
        }

        /// <summary>
        /// Map for DateFormatEnum
        /// </summary>
        /// <param name="dateFormat"></param>
        /// <returns></returns>
        [Transaction]
        public static DateFormatEnum MapDateFormatEnum(string dateFormat)
        {
            return dateFormat.GetValueFromDescription<DateFormatEnum>();
        }

        /// <summary>
        /// Map for TreasuryStockAcctMethod
        /// </summary>
        /// <param name="treasuryStock"></param>
        /// <returns></returns>
        [Transaction]
        public static TreasuryStockAcctMethod MapTreasuryStock(string treasuryStock)
        {
            return treasuryStock.GetValueFromDescription<TreasuryStockAcctMethod>();
        }

        /// <summary>
        /// Map for ParticipantTaxLocation
        /// </summary>
        /// <param name="participantTaxLocation"></param>
        /// <returns></returns>
        [Transaction]
        public static ParticipantTaxLocation MapParticipantTaxLocation(string participantTaxLocation)
        {
            return participantTaxLocation.GetValueFromDescription<ParticipantTaxLocation>();
        }
    }
}