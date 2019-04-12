using System;
using System.Linq;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Taxes.Enums;
using EM.BusinessLogic.Transactions;
using EM.BusinessLogic.Transactions.Enums;
using EM.Entities;

namespace EM.Tests.BusinessObjectTests.Transactions
{
    public class ExerciseSubmissionGenerator
    {
        public ExerciseSubmission GenerateBasicSubmission(int awardId, int equityholderId, DateTime exerciseDate)
        {
            var sub = new ExerciseSubmission();
            sub.ExerciseStatus = ExerciseStatus.Modeled;
            sub.AwardId = awardId;
            sub.EquityHolderId = equityholderId;
            sub.SalePrice = 34;
            sub.FMVforExerciseDate = 34;
            sub.FMVforSharePayment = 33;
            sub.ExerciseDate = exerciseDate;
            sub.SharesToExercise = 1;
            sub.AwardPaymentMethod = AwardPaymentMethod.FromSaleProceeds;
            sub.ShareElectionMethod = ShareElectionMethod.SellAll;
            sub.TaxPaymentMethod = TaxPaymentMethod.FromSaleProceeds;
            return sub;
        }

        public void CleanupCreatedExercise(int exerciseId, IOracleContext context)
        {
            var exers = context.BS__EMS_STOCK_OPTION_EXERCISES.Where(x => x.EXERCISEID == exerciseId).ToList();
            context.BS__EMS_STOCK_OPTION_EXERCISES.RemoveRange(exers);
            context.SaveChanges();
        }
    }
}
