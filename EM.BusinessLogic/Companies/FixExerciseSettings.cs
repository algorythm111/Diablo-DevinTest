using System;
using EM.BusinessLogic.Companies.Enums;

namespace EM.BusinessLogic.Companies
{
    public class FixExerciseSettings
    {
        public DateTime? CompanyTransAttestationDate { get; set; }
        public bool CompanyAttestation { get; set; }

        public bool AllowElectionSDSFixOrdersWhenExchClosed { get; set; }

        //public bool SetExerciseDateNextToExchangeOpenDate { get; set; } // ExerciseDateNonSaleMarketClosedRule= N
        //public bool AllowExerciseOnCurrentDate { get; set; } // ExerciseDateNonSaleMarketClosedRule= C

        public ExerciseRule ExerciseDateNonSaleMarketClosedRule { get; set; }

        public bool Sale_RequireSOAReleaseForSettlement { get; set; }
        public bool NonSale_RequireSOAReleaseForSettlement { get; set; }
        // Sale
        public decimal Sale_MinTransactionSpreadAmt { get; set; }
        public decimal Sale_MinSaleProceedsAmt { get; set; }
        // Non-sale
        public decimal NonSale_MinTransactionSpreadAmt { get; set; }

        public FixExerciseSettings()
        { }

        public FixExerciseSettings(DateTime? companyTransAttestationDate, bool companyAttestation, bool allowElectionSDSFixOrdersWhenExchClosed, 
                                   ExerciseRule exerciseDateNonSaleMarketClosedRule, bool saleRequireSOAReleaseForSettlement, 
                                   bool nonSaleRequireSOAReleaseForSettlement, decimal saleMinTransactionSpreadAmt, 
                                   decimal saleMinSaleProceedsAmt, decimal nonSaleMinTransactionSpreadAmt)
        {
            CompanyTransAttestationDate = companyTransAttestationDate;
            CompanyAttestation = companyAttestation;
            AllowElectionSDSFixOrdersWhenExchClosed = allowElectionSDSFixOrdersWhenExchClosed;
            ExerciseDateNonSaleMarketClosedRule = exerciseDateNonSaleMarketClosedRule;
            Sale_RequireSOAReleaseForSettlement = saleRequireSOAReleaseForSettlement;
             NonSale_RequireSOAReleaseForSettlement = nonSaleRequireSOAReleaseForSettlement;
            Sale_MinTransactionSpreadAmt = saleMinTransactionSpreadAmt;
            Sale_MinSaleProceedsAmt = saleMinSaleProceedsAmt;
            NonSale_MinTransactionSpreadAmt = nonSaleMinTransactionSpreadAmt;
        }
    }
}
