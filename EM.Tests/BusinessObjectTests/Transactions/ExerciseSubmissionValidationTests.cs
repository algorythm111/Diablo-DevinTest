using System;
using System.Linq;
using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Transactions.Validation;
using EM.Tests.BusinessObjectTests.Awards;
using Xunit;

namespace EM.Tests.BusinessObjectTests.Transactions
{
    public class ExerciseSubmissionValidationTests : BaseTest
    {

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GrantExpiredTest()
        {
            var awardDataGenerator = new AwardDataGenerator();
            var exerGen = new ExerciseSubmissionGenerator();

            var uid = "#exerdummy#";
            int companyId = 106371; // ABCC
            int equityHolderId = 2485865; // hank aaron
            int userId = SessionScaffolder.GetUserId("ENGR");

            var baseAward = new NQSO();
            var award = awardDataGenerator.CreateDummyOption(equityHolderId, companyId, uid, baseAward);

            int exerciseId = 0;
            try
            {
                var awardResult = award.Save(AwardRepository, AwardValidationRepository, PlanRepository, userId, companyId);
                Assert.Equal(true, awardResult.Successful);
                var awardId = awardResult.CreatedIds.First();
                var reload = AwardRepository.GetStockOption(companyId, awardId);

                var exerDate = reload.OptionExpirationDate.AddDays(5);
                var sub = exerGen.GenerateBasicSubmission(awardId, equityHolderId, exerDate);
                var validator = new ExerciseSubmissionValidator(TransactionValidationRepository, EquityHolderRepository, AwardRepository);
                var result = validator.Validate(sub);
                Assert.False(result.IsValid);
                Assert.True(result.Errors.Any(x => x.ErrorMessage == "Exercise is not allowed because this grant expired prior to the Exercise Date."));

            }
            finally
            {
                awardDataGenerator.CleanupCreatedAwards(companyId, equityHolderId, uid, Database);
                exerGen.CleanupCreatedExercise(exerciseId, Database);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void ExercisableSharesExceededTest()
        {
            var awardDataGenerator = new AwardDataGenerator();
            var exerGen = new ExerciseSubmissionGenerator();

            var uid = "#exerdummy#";
            int companyId = 106371; // ABCC
            int equityHolderId = 2485865; // hank aaron
            int userId = SessionScaffolder.GetUserId("ENGR");

            var baseAward = new NQSO();
            var award = awardDataGenerator.CreateDummyOption(equityHolderId, companyId, uid, baseAward);

            int exerciseId = 0;
            try
            {
                var awardResult = award.Save(AwardRepository, AwardValidationRepository, PlanRepository, userId, companyId);
                Assert.Equal(true, awardResult.Successful);
                var awardId = awardResult.CreatedIds.First();
                var reload = AwardRepository.GetStockOption(companyId, awardId);

                var exerDate = reload.VestingStartDate.AddYears(5);
                var sub = exerGen.GenerateBasicSubmission(awardId, equityHolderId, exerDate);
                sub.SharesToExercise = 999999999;
                var validator = new ExerciseSubmissionValidator(TransactionValidationRepository, EquityHolderRepository, AwardRepository);
                var result = validator.Validate(sub);
                Assert.False(result.IsValid);
                Assert.True(result.Errors.Count == 1);
                Assert.True(result.Errors.Any(x => x.ErrorMessage == "Exercisable shares exceeded"));

            }
            finally
            {
                awardDataGenerator.CleanupCreatedAwards(companyId, equityHolderId, uid, Database);
                exerGen.CleanupCreatedExercise(exerciseId, Database);
            }
        }


        public void EquityholderBlackoutTest()
        {
            throw new NotImplementedException();
        }

    }
}
