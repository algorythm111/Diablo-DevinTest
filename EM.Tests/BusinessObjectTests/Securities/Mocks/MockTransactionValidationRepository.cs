using System;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Interfaces.Validation;
using EM.BusinessLogic.Taxes.Enums;
using EM.BusinessLogic.Transactions;

namespace EM.Tests.BusinessObjectTests.Securities.Mocks
{
    internal sealed class MockTransactionValidationRepository : ITransactionValidationRepository
    {
        public bool IsGrantExpired(int awardId, DateTime exerciseDate)
        {
            throw new NotImplementedException();
        }

        public decimal MaxSharesForExercise(int awardId, int equityHolderId, int companyId, DateTime exerciseDate)
        {
            throw new NotImplementedException();
        }

        public decimal GetGrantPriceForExercise(int awardId)
        {
            throw new NotImplementedException();
        }

        public bool EquityHolderInBlackout(int awardId, int equityHolderId, DateTime exerciseDate,
            AwardPaymentMethod awardPaymentMethod, TaxPaymentMethod taxPaymentMethod, ShareElectionMethod shareElectionMethod)
        {
            throw new NotImplementedException();
        }

        public OptionExercise GetPreChangedExercise(int companyId, int exerciseId)
        {
            throw new NotImplementedException();
        }

        public bool IsCertNumberUsed(int companyId, decimal? certNumber, string certPrefix)
        {
            throw new NotImplementedException();
        }

        public bool IsSeedCapitalCertNumberUsed(int companyId, decimal? certNumber)
        {
            throw new NotImplementedException();
        }

        public bool ExerciseIsAgainstVestedSharesOnly(int grantId, decimal sharesToExercise, DateTime exerciseDate)
        {
            throw new NotImplementedException();
        }
    }
}