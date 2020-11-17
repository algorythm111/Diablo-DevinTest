using System;
using EM.BusinessLogic.Plans.Enums;
using NewRelic.Api.Agent;

namespace EM.Entities.Helpers
{
    public static class ExchangeClosedRuleTranslator
    {
        [Transaction]
        public static ExchangeClosedRule TranslateExchangeClosedRule(string exRule, bool useOracleCode = true)
        {
            if (useOracleCode)
            {
                if (exRule.ToUpper().Trim() == "P") return ExchangeClosedRule.FirstBusinessDayPrior;
                if (exRule.ToUpper().Trim() == "N") return ExchangeClosedRule.NextBusinessDayAfter;
                throw new ArgumentException("Cannot translate " + exRule + " to a ExchangeClosedRule enum");        
            }
            else
            {
                if (exRule.Trim() == "First Business Day Prior") return ExchangeClosedRule.FirstBusinessDayPrior;
                if (exRule.Trim() == "Next Business Day After") return ExchangeClosedRule.NextBusinessDayAfter;
                throw new ArgumentException("Cannot translate " + exRule + " to a ExchangeClosedRule enum");
            }
        }

        [Transaction]
        public static string TranslateExchangeClosedRule(ExchangeClosedRule? exRule, bool useOracleCode = true)
        {
            if (useOracleCode)
            {
                if (exRule == ExchangeClosedRule.FirstBusinessDayPrior) return "P";
                if (exRule == ExchangeClosedRule.NextBusinessDayAfter) return "N";
                throw new ArgumentException("Cannot translate " + exRule + " to a ExchangeClosedRule string");
            }
            else
            {
                if (exRule == ExchangeClosedRule.FirstBusinessDayPrior) return "First Business Day Prior";
                if (exRule == ExchangeClosedRule.NextBusinessDayAfter) return "Next Business Day After";
                throw new ArgumentException("Cannot translate " + exRule + " to a ExchangeClosedRule string");
            }
        }
    }
}
