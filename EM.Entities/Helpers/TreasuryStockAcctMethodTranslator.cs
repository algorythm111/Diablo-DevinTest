using System;
using EM.BusinessLogic.Companies.Enums;
using NewRelic.Api.Agent;

namespace EM.Entities.Helpers
{
    public static class TreasuryStockAcctMethodTranslator
    {
        [Transaction]
        public static TreasuryStockAcctMethod TranslateTreasuryStock(string acctMethod)
        {
            if (acctMethod.ToUpper().Trim() == "C") return TreasuryStockAcctMethod.Cost;
            if (acctMethod.ToUpper().Trim() == "P") return TreasuryStockAcctMethod.ParValue;
            if (acctMethod.ToUpper().Trim() == "R") return TreasuryStockAcctMethod.ConstructiveRetirement;
            throw new ArgumentException("Cannot translate " + acctMethod + " to a TreasuryStockAcctMethod enum");
        }

        [Transaction]
        public static string TranslateTreasuryStock(TreasuryStockAcctMethod acctMethod)
        {
            if (acctMethod == TreasuryStockAcctMethod.Cost) return "C";
            if (acctMethod == TreasuryStockAcctMethod.ParValue) return "P";
            if (acctMethod == TreasuryStockAcctMethod.ConstructiveRetirement) return "R";
            throw new ArgumentException("Cannot translate " + acctMethod + " to a TreasuryStockAcctMethod string");
        }
    }
}
