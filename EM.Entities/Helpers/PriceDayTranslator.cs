using System;
using EM.BusinessLogic.Plans.Enums;
using NewRelic.Api.Agent;

namespace EM.Entities.Helpers
{
    public static class PriceDayTranslator
    {
        [Transaction]
        public static PriceDay TranslatePriceDay(string priceDay, bool useOracleCode = true)
        {
            if (useOracleCode)
            {
                if (priceDay.ToUpper().Trim() == "P") return PriceDay.PriorDay;
                if (priceDay.ToUpper().Trim() == "C") return PriceDay.TransactionDay;
                throw new ArgumentException("Cannot translate " + priceDay + " to a PriceDay enum");
            }
            else
            {
                if (priceDay.ToLower().Trim() == "pior day") return PriceDay.PriorDay;
                if (priceDay.ToLower().Trim() == "transaction day") return PriceDay.TransactionDay;
                throw new ArgumentException("Cannot translate " + priceDay + " to a PriceDay enum");
            }
        }

        [Transaction]
        public static string TranslatePriceDay(PriceDay? priceDay, bool useOracleCode = true)
        {
            if (useOracleCode)
            {
                if (priceDay == PriceDay.PriorDay) return "P";
                if (priceDay == PriceDay.TransactionDay) return "C";
                throw new ArgumentException("Cannot translate " + priceDay + " to a PriceDay string");
            }
            else
            {
                if (priceDay == PriceDay.PriorDay) return "Prior Day";
                if (priceDay == PriceDay.TransactionDay) return "Transaction Day";
                throw new ArgumentException("Cannot translate " + priceDay + " to a PriceDay string");
            }
        }
    }
}
