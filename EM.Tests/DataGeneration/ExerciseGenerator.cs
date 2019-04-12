using System;
using System.Linq;
using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Taxes.Enums;
using EM.BusinessLogic.Transactions;
using EM.BusinessLogic.Transactions.Enums;

namespace EM.Tests.DataGeneration
{
    public class ExerciseGenerator
    {
        private readonly ITransactionRepository _transRepo;

        public ExerciseGenerator(ITransactionRepository transRepo)
        {
            _transRepo = transRepo;
        }

        public void CleanupGeneratedData(OptionExercise exercise)
        {
            _transRepo.DeleteExercise(exercise.CompanyId, exercise.Id);
        }

        public OptionExercise GenerateExercise(IStockOption option, decimal sharesToExercise = 5, decimal fmv = 5)
        {
            var sub = new ExerciseSubmission();
            sub.ExerciseStatus = ExerciseStatus.Modeled;
            sub.AwardId = option.Id;
            sub.EquityHolderId = option.EquityHolder.Id;
            sub.SalePrice = fmv;
            sub.FMVforExerciseDate = fmv;
            sub.FMVforSharePayment = fmv;
            sub.ExerciseDate = DateTime.Now;
            sub.SharesToExercise = sharesToExercise;
            sub.AwardPaymentMethod = AwardPaymentMethod.FromSaleProceeds;
            sub.ShareElectionMethod = ShareElectionMethod.SellAll;
            sub.TaxPaymentMethod = TaxPaymentMethod.SellAll;

            var result = _transRepo.CreateExercise(option.CompanyId, 0, 22, sub);
            var exer = _transRepo.GetExercise(option.CompanyId, result.CreatedIds.First());
            return exer;
        }
    }
}
