using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Plans.Enums
{
    public enum RoundingPurposeCodes
    {
        OptionGrantPricePaymentWithholdToCover = 1, // UP
        OptionGrantPricePaymentStockSwap = 2,
        RestrictedAwardsTaxPaymentWithholdToCover = 3,
        PerformanceCancelledShares = 5,
        PerformanceIncrementalShares = 6,
        DividendEquivalentShares = 7,
        Vesting = 8,
        OptionSARsTaxPaymentWithholdToCover = 9, // DOWN 
        OptionTaxPaymentStockSwap = 10,
        SARAppreciationShares = 12,
        HandilngDownExerciseResidualAmounts = 13,
        HandilngUpExerciseResidualAmounts = 14,
        PerformanceBankingModelCarryForward = 15,
        SharedGrantedFromSalary = 16,
        TaxableEventsFractionalShares = 17,
        PIUStockDistribution = 18
    }
}
