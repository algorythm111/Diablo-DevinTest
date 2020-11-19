using EM.BusinessLogic.Analytics.Enums;
using System;
using NewRelic.Api.Agent;

namespace EM.Entities.Helpers
{
    public class AnalyticsEnumTranslator
    {
        /// <summary>
        /// Translate the Carve-Out Basis
        /// A = Fixed Amount ($), R = Fixed Rate (%), M = Variable Amount ($), T = Variable Rates (%)
        /// </summary>
        /// <param name="carveOutBasisCode"></param>
        /// <returns></returns>
        [Transaction]
        public CarveOutBasis TranslateCarveOutBasis(string carveOutBasisCode)
        {
            switch (carveOutBasisCode.ToUpper())
            {
                case "A": return CarveOutBasis.FixedAmount;
                case "R": return CarveOutBasis.FixedRate;
                case "M": return CarveOutBasis.VariableAmount;
                case "T": return CarveOutBasis.VariableRates;
                default: throw new ArgumentException("Cannot translate " + carveOutBasisCode + " to a CarveOutBasis enum");
            }
        }

        /// <summary>
        /// Translate the Carve-Out Basis
        /// A = Fixed Amount ($), R = Fixed Rate (%), M = Variable Amount ($), T = Variable Rates (%)
        /// </summary>
        /// <param name="carveOutBasis"></param>
        /// <returns></returns>
        [Transaction]
        public string TranslateCarveOutBasis(CarveOutBasis carveOutBasis)
        {
            switch (carveOutBasis)
            {
                case CarveOutBasis.FixedAmount: return "A";
                case CarveOutBasis.FixedRate: return "R";
                case CarveOutBasis.VariableAmount: return "M";
                case CarveOutBasis.VariableRates: return "T";
                default: throw new ArgumentException("Could not translate the code to a string");
            }
        }

        /// <summary>
        /// Translate the Payout Basis
        /// E = Enterprise Value, D = Distributable Equity
        /// </summary>
        /// <param name="payoutBasisCode"></param>
        /// <returns></returns>
        [Transaction]
        public PayoutBasis TranslatePayoutBasis(string payoutBasisCode)
        {
            switch (payoutBasisCode.ToUpper())
            {
                case "E": return PayoutBasis.EnterpriseValue;
                case "D": return PayoutBasis.DistributableEquity;
                default: throw new ArgumentException("Cannot translate " + payoutBasisCode + " to a PayoutBasis enum");
            }
        }

        /// <summary>
        /// Translate the Payout Basis
        /// E = Enterprise Value, D = Distributable Equity
        /// </summary>
        /// <param name="payoutBasis"></param>
        /// <returns></returns>
        [Transaction]
        public string TranslatePayoutBasis(PayoutBasis payoutBasis)
        {
            switch (payoutBasis)
            {
                case PayoutBasis.EnterpriseValue: return "E";
                case PayoutBasis.DistributableEquity: return "D";
                default: throw new ArgumentException("Could not translate the code to a string");
            }
        }

        /// <summary>
        /// Translate Outcome Scenario Type
        /// </summary>
        /// <param name="scenarioType"></param>
        /// <returns></returns>
        [Transaction]
        public string TranslateOutcomeScenarioType(OutcomeScenarioType scenarioType)
        {
            switch(scenarioType)
            {
                case OutcomeScenarioType.PIU:
                    return "P";
                case OutcomeScenarioType.Standard:
                default:
                    return "S";
            }
        }

        /// <summary>
        /// Translate Outcome Scenario Type
        /// </summary>
        /// <param name="scenarioTypeCode"></param>
        /// <returns></returns>
        [Transaction]
        public OutcomeScenarioType TranslateOutcomeScenarioType(string scenarioTypeCode)
        {
            switch (scenarioTypeCode)
            {
                case "P":
                    return OutcomeScenarioType.PIU;
                case "S":
                default:
                    return OutcomeScenarioType.Standard;
            }
        }
    }
}
