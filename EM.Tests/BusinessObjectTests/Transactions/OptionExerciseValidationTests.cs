using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Transactions.Enums;
using EM.BusinessLogic.Transactions.Validation;
using EM.Tests.BusinessObjectTests.Awards;
using Xunit;

namespace EM.Tests.BusinessObjectTests.Transactions
{
    public class OptionExerciseValidationTests : BaseTest
    {
        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void SettledFieldsNotChangingFailTest()
        {
            var awardDataGenerator = new AwardDataGenerator();
            var exerGen = new ExerciseSubmissionGenerator();

            var uid = "#exerdummy#";
            int companyId = 106371; // ABCC
            int equityHolderId = 2485865; // hank aaron
            int userId = SessionScaffolder.GetUserId("ENGR");
            var roleId = 22; // soa

            var baseAward = new NQSO();
            var award = awardDataGenerator.CreateDummyOption(equityHolderId, companyId, uid, baseAward);

            int exerciseId = 0;
            try
            {
                var awardResult = award.Save(AwardRepository, AwardValidationRepository, PlanRepository, userId, companyId);
                Assert.Equal(true, awardResult.Successful);
                var awardId = awardResult.CreatedIds.First();

                var sub = exerGen.GenerateBasicSubmission(awardId, equityHolderId, new DateTime(2016, 5, 5));

                var result = TransactionRepository.CreateExercise(companyId, userId, roleId, sub);
                Assert.True(result.Successful);
                exerciseId = result.CreatedIds.First();

                var reload = TransactionRepository.GetExercise(companyId, exerciseId);
                reload.ExerciseStatus = ExerciseStatus.Settled;
                reload.SharesExercised++;
                reload.WithholdToCoverFMV++;
                reload.StockSwapFMV++;

                var validator = new OptionExerciseValidator(TransactionValidationRepository);
                var valResult = validator.Validate(reload);
                Assert.False(valResult.IsValid);
                Assert.True(valResult.Errors.Any(x => x.ErrorMessage == "Settled exercises cannot be altered"));


            }
            finally
            {
                awardDataGenerator.CleanupCreatedAwards(companyId, equityHolderId, uid, Database);
                exerGen.CleanupCreatedExercise(exerciseId, Database);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void SettledFieldsNotChangingNewSettledExerTest()
        {
            var awardDataGenerator = new AwardDataGenerator();
            var exerGen = new ExerciseSubmissionGenerator();

            var uid = "#exerdummy#";
            int companyId = 106371; // ABCC
            int equityHolderId = 2485865; // hank aaron
            int userId = SessionScaffolder.GetUserId("ENGR");
            var roleId = 22; // soa

            var baseAward = new NQSO();
            var award = awardDataGenerator.CreateDummyOption(equityHolderId, companyId, uid, baseAward);

            int exerciseId = 0;
            try
            {
                var awardResult = award.Save(AwardRepository, AwardValidationRepository, PlanRepository, userId, companyId);
                Assert.Equal(true, awardResult.Successful);
                var awardId = awardResult.CreatedIds.First();

                var sub = exerGen.GenerateBasicSubmission(awardId, equityHolderId, new DateTime(2021, 5, 5));
                sub.ExerciseStatus = ExerciseStatus.Transacted;

                var result = TransactionRepository.CreateExercise(companyId, userId, roleId, sub);
                Assert.True(result.Successful);
                exerciseId = result.CreatedIds.First();

                var reload = TransactionRepository.GetExercise(companyId, exerciseId);

                var validator = new OptionExerciseValidator(TransactionValidationRepository);
                var valResult = validator.Validate(reload);
                Assert.True(valResult.IsValid);


            }
            finally
            {
                awardDataGenerator.CleanupCreatedAwards(companyId, equityHolderId, uid, Database);
                exerGen.CleanupCreatedExercise(exerciseId, Database);
            }
        }


    }
}
