using EM.BusinessLogic.Securities.Enums;
using System;
using NewRelic.Api.Agent;

namespace EM.Entities.Helpers
{
    public class BlackoutPeriodElectionTranslator
    {
        public BlackoutPeriodElectionTranslator()
        { }

        [Transaction]
        public BlackoutTransactionType TranslateTransactionType(string val)
        {
            string code = string.IsNullOrEmpty(val) ? null : val.Trim().ToUpper();
            if (code == "" || code == "X") return BlackoutTransactionType.Undefined;
            if (code == "CASH") return BlackoutTransactionType.CashCheck;
            if (code == "ACCOUNT") return BlackoutTransactionType.FromAccount;
            if (code == "LOAN") return BlackoutTransactionType.Loan;
            if (code == "PAYROLL") return BlackoutTransactionType.PayrollWithholding;
            if (code == "STC") return BlackoutTransactionType.SellToCover;
            if (code == "STOCKSWAP") return BlackoutTransactionType.StockSwap;
            if (code == "WHTC") return BlackoutTransactionType.WithholdToCover;
            if (code == "SA") return BlackoutTransactionType.SellAll;
            if (code == "SR") return BlackoutTransactionType.SellRemaining;
            if (code == "PROCEEDS") return BlackoutTransactionType.FromSaleProceeds;
            if (code == "LONGSHARES") return BlackoutTransactionType.LongShares;
            throw new ArgumentException("Cannot translate " + code + " to a BlackoutTransactionType enum");
        }

        [Transaction]
        public string TranslateTransactionType(BlackoutTransactionType code)
        {
            if (code == BlackoutTransactionType.CashCheck) return "CASH";
            if (code == BlackoutTransactionType.FromAccount) return "ACCOUNT";
            if (code == BlackoutTransactionType.Loan) return "LOAN";
            if (code == BlackoutTransactionType.PayrollWithholding) return "PAYROLL";
            if (code == BlackoutTransactionType.SellToCover) return "STC";
            if (code == BlackoutTransactionType.StockSwap) return "STOCKSWAP";
            if (code == BlackoutTransactionType.WithholdToCover) return "WHTC";
            if (code == BlackoutTransactionType.SellAll) return "SA";
            if (code == BlackoutTransactionType.SellRemaining) return "SR";
            if (code == BlackoutTransactionType.FromSaleProceeds) return "PROCEEDS";
            if (code == BlackoutTransactionType.Undefined) return "";
            if (code == BlackoutTransactionType.LongShares) return "LONGSHARES";
            throw new ArgumentException("Unsupported value for " + code);
        }
    }
}
