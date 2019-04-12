using System;

namespace EM.DTO.Companies
{
    public class FixExerciseSettingsDTO
    {
        public DateTime? CompanyTransAttestationDate { get; set; }
        public bool CompanyAttestation { get; set; }

        public bool AllowElectionSDSFixOrdersWhenExchClosed { get; set; }

        //public bool SetExerciseDateNextToExchangeOpenDate { get; set; } // ExerciseDateNonSaleMarketClosedRule= N
        //public bool AllowExerciseOnCurrentDate { get; set; } // ExerciseDateNonSaleMarketClosedRule= C

        public string ExerciseDateNonSaleMarketClosedRule { get; set; }

        public bool Sale_RequireSOAReleaseForSettlement { get; set; }
        public bool NonSale_RequireSOAReleaseForSettlement { get; set; }
        // Sale
        public decimal Sale_MinTransactionSpreadAmt { get; set; }
        public decimal Sale_MinSaleProceedsAmt { get; set; }
        // Non-sale
        public decimal NonSale_MinTransactionSpreadAmt { get; set; }
    }
}
