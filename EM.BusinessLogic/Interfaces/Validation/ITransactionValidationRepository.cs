using System;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Taxes.Enums;
using EM.BusinessLogic.Transactions;

namespace EM.BusinessLogic.Interfaces.Validation
{
    public interface ITransactionValidationRepository
    {
        bool IsGrantExpired(int awardId, DateTime exerciseDate);
        decimal MaxSharesForExercise(int awardId, int equityHolderId, int companyId, DateTime exerciseDate);
        decimal GetGrantPriceForExercise(int awardId);
        bool EquityHolderInBlackout(int awardId, int equityHolderId, DateTime exerciseDate, AwardPaymentMethod awardPaymentMethod, TaxPaymentMethod taxPaymentMethod, ShareElectionMethod shareElectionMethod);
        OptionExercise GetPreChangedExercise(int companyId, int exerciseId);
        bool IsCertNumberUsed(int companyId, decimal? certNumber, string certPrefix);
        bool IsSeedCapitalCertNumberUsed(int companyId, decimal? certNumber);
        bool ExerciseIsAgainstVestedSharesOnly(int grantId, decimal sharesToExercise, DateTime exerciseDate);
    }
}
