using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Taxes.Enums;
using EM.BusinessLogic.Transactions;
using EM.BusinessLogic.Transactions.Enums;
using EM.DTO.Transactions;
using EM.Tests.BusinessObjectTests.Awards;
using EM.Tests.Fixtures;
using Xunit;

namespace EM.Tests.BusinessObjectTests.Transactions
{
    public class SaveExerciseTests : BaseTest
    {
        public SaveExerciseTests()
        {
            AutomapperFixture.Initialize();
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void BasicCreateExerciseTest()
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
            }
            finally
            {
                awardDataGenerator.CleanupCreatedAwards(companyId, equityHolderId, uid, Database);
                exerGen.CleanupCreatedExercise(exerciseId, Database);
            }

        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void CreateExerciseNoExerDateTest()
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

            try
            {
                var awardResult = award.Save(AwardRepository, AwardValidationRepository, PlanRepository, userId, companyId);
                Assert.Equal(true, awardResult.Successful);
                var awardId = awardResult.CreatedIds.First();

                var sub = exerGen.GenerateBasicSubmission(awardId, equityHolderId, new DateTime(2016, 5, 5));
                sub.ExerciseDate = null;

                var result = TransactionRepository.CreateExercise(companyId, userId, roleId, sub);
                Assert.False(result.Successful);
                Assert.True(result.Errors.Any(x => x == "The Exercise Date is null.  This is not allowed."));

            }
            finally
            {
                awardDataGenerator.CleanupCreatedAwards(companyId, equityHolderId, uid, Database);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void CreateExerciseNoGrantIdTest()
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

            try
            {
                var awardResult = award.Save(AwardRepository, AwardValidationRepository, PlanRepository, userId, companyId);
                Assert.Equal(true, awardResult.Successful);

                var sub = exerGen.GenerateBasicSubmission(-1, equityHolderId, new DateTime(2016, 5, 5));

                var result = TransactionRepository.CreateExercise(companyId, userId, roleId, sub);
                Assert.False(result.Successful);
                Assert.Equal(1, result.Errors.Count);
                Assert.Equal("Unable to locate grant associated with exercise attempt.", result.Errors[0]);

            }
            finally
            {
                awardDataGenerator.CleanupCreatedAwards(companyId, equityHolderId, uid, Database);
            }




        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void CreateExerciseMismatchShareElection()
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

            try
            {
                var awardResult = award.Save(AwardRepository, AwardValidationRepository, PlanRepository, userId, companyId);
                Assert.Equal(true, awardResult.Successful);
                var awardId = awardResult.CreatedIds.First();

                var sub = exerGen.GenerateBasicSubmission(awardId, equityHolderId, new DateTime(2016, 5, 5));
                sub.AwardPaymentMethod = AwardPaymentMethod.CashCheck;

                var result = TransactionRepository.CreateExercise(companyId, userId, roleId, sub);
                Assert.False(result.Successful);
                Assert.True(result.Errors.Any(x => x == "If Share Election is Sell All, Grant Price Payment Methods must be from Sale Proceeds."));

            }
            finally
            {
                awardDataGenerator.CleanupCreatedAwards(companyId, equityHolderId, uid, Database);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void BasicUpdateExerciseTest()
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

                var exer = TransactionRepository.GetExercise(companyId, exerciseId);
                exer.Comment = "I am a comment" + DateTime.Now;

                result = TransactionRepository.UpdateExercise(companyId, userId, roleId, exer, false);
                Assert.True(result.Successful);

                var reload = TransactionRepository.GetExercise(companyId, exerciseId);
                Assert.Equal(reload.Comment, exer.Comment);

            }
            finally
            {
                awardDataGenerator.CleanupCreatedAwards(companyId, equityHolderId, uid, Database);
                exerGen.CleanupCreatedExercise(exerciseId, Database);
            }

        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void CreateExerciseWHTCTest()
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
                sub.AwardPaymentMethod = AwardPaymentMethod.WithholdToCover;
                sub.TaxPaymentMethod = TaxPaymentMethod.WithholdToCover;
                sub.ShareElectionMethod = ShareElectionMethod.HoldRemaining;

                var result = TransactionRepository.CreateExercise(companyId, userId, roleId, sub);
                Assert.True(result.Successful);
                exerciseId = result.CreatedIds.First();

                var reload = TransactionRepository.GetExercise(companyId, exerciseId);
                Assert.NotNull(reload);
            }
            finally
            {
                awardDataGenerator.CleanupCreatedAwards(companyId, equityHolderId, uid, Database);
                exerGen.CleanupCreatedExercise(exerciseId, Database);
            }

        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void CreateExerciseStockSwapTest()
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
                sub.AwardPaymentMethod = AwardPaymentMethod.StockSwap;
                sub.TaxPaymentMethod = TaxPaymentMethod.StockSwap;
                sub.ShareElectionMethod = ShareElectionMethod.HoldAll;
                sub.StockSwapMethod = StockSwapMethod.Attestation;

                var result = TransactionRepository.CreateExercise(companyId, userId, roleId, sub);
                Assert.True(result.Successful);
                exerciseId = result.CreatedIds.First();

                var reload = TransactionRepository.GetExercise(companyId, exerciseId);
                Assert.NotNull(reload);
            }
            finally
            {
                awardDataGenerator.CleanupCreatedAwards(companyId, equityHolderId, uid, Database);
                exerGen.CleanupCreatedExercise(exerciseId, Database);
            }

        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void CreateExerciseFromDTOWHTCProblemTest()
        {
            var exerGen = new ExerciseSubmissionGenerator();
            int companyId = 153600; // QA Diablo Automation
            //int equityHolderId = 3737028; // emclego
            int userId = SessionScaffolder.GetUserId("ENGR");
            var roleId = 22; // soa

            var exerciseSubmission = new ExerciseSubmissionDTO
            {
                AdvisorId = 0,
                AwardId = 7372206, // grant number 1039
                AwardPaymentMethod = "Withhold to Cover",
                BrokerId = 0,
                BypassAutomaticExecution = false,
                CompanyId = 0,
                ElectionDateFor83b = null,
                EquityHolderId = 3737028,
                ExerciseStatus = "modeled",
                ExerciseDate = new DateTime(2016, 12, 2),
                FMVforExerciseDate = 99m,
                FMVforSharePayment = 0m,
                Id = 0,
                LimitPrice = 0m,
                OrderActionType = "None",
                SalePrice = 0m,
                SellRemaining = false,
                ShareElectionMethod = "Hold Remaining",
                SharesToExercise = 1m,
                StockSwapMethod = "None",
                SurrenderedShares = 0m,
                Take83bElection = false,
                TaxPaymentMethod = "Withhold to Cover"
            };

            int exerciseId = 0;
            try
            {
                var sub = Mapper.Map<ExerciseSubmission>(exerciseSubmission);
                var result = sub.CreateExercise(TransactionRepository, TransactionValidationRepository, EquityHolderRepository, AwardRepository, LongSharesRepository, companyId, userId, roleId);
                Assert.True(result.Successful);
                exerciseId = result.CreatedIds.First();

                var reload = TransactionRepository.GetExercise(companyId, exerciseId);
                Assert.NotNull(reload);
            }
            finally
            {
                exerGen.CleanupCreatedExercise(exerciseId, Database);
            }

        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void CreateExerciseFromDTOStockSwapProblemTest()
        {
            var exerGen = new ExerciseSubmissionGenerator();
            int companyId = 153600; // QA Diablo Automation
            //int equityHolderId = 3737028; // emclego
            int userId = SessionScaffolder.GetUserId("ENGR");
            var roleId = 22; // soa

            var exerciseSubmission = new EM.DTO.Transactions.ExerciseSubmissionDTO
            {
                AdvisorId = 0,
                AwardId = 7372254,
                AwardPaymentMethod = "Stock Swap",
                BrokerId = 0,
                BypassAutomaticExecution = false,
                CompanyId = 0,
                ElectionDateFor83b = null,
                EquityHolderId = 3737028,
                ExerciseDate = new DateTime(2016, 12, 2),
                ExerciseStatus = "modeled",
                FMVforExerciseDate = 6m,
                FMVforSharePayment = 7m,
                Id = 0,
                LimitPrice = 0m,
                OrderActionType = "None",
                SalePrice = 0m,
                SellRemaining = false,
                ShareElectionMethod = "Hold All",
                SharesToExercise = 5m,
                StockSwapMethod = "Attestation",
                SurrenderedShares = 0m,
                Take83bElection = false,
                TaxPaymentMethod = "Stock Swap"
            };


            int exerciseId = 0;
            try
            {
                var sub = Mapper.Map<ExerciseSubmission>(exerciseSubmission);
                var result = sub.CreateExercise(TransactionRepository, TransactionValidationRepository, EquityHolderRepository, AwardRepository, LongSharesRepository, companyId, userId, roleId);
                Assert.True(result.Successful);
                exerciseId = result.CreatedIds.First();

                var reload = TransactionRepository.GetExercise(companyId, exerciseId);
                Assert.NotNull(reload);
            }
            finally
            {
                exerGen.CleanupCreatedExercise(exerciseId, Database);
            }

        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void CreateExerciseFromDTOSTCProblemTest()
        {
            var exerGen = new ExerciseSubmissionGenerator();
            int companyId = 153600; // QA Diablo Automation
            //int equityHolderId = 3737028; // emclego
            int userId = SessionScaffolder.GetUserId("ENGR");
            var roleId = 22; // soa

            var exerciseSubmission = new ExerciseSubmissionDTO
            {
                AdvisorId = 0,
                AwardId = 7372128,
                AwardPaymentMethod = "Sell to Cover",
                BrokerId = 0,
                BypassAutomaticExecution = false,
                CompanyId = 0,
                ElectionDateFor83b = null,
                EquityHolderId = 3737035,
                ExerciseDate = new DateTime(2016, 12, 6),
                ExerciseStatus = "modeled",
                FMVforExerciseDate = 20m,
                FMVforSharePayment = 0m,
                Id = 0,
                LimitPrice = 0m,
                OrderActionType = "None",
                SalePrice = 23m,
                SellRemaining = false,
                ShareElectionMethod = "Hold Remaining",
                SharesToExercise = 11m,
                StockSwapMethod = "None",
                SurrenderedShares = 0m,
                Take83bElection = false,
                TaxPaymentMethod = "Cash/Check"
            };


            int exerciseId = 0;
            try
            {
                var sub = Mapper.Map<ExerciseSubmission>(exerciseSubmission);
                var result = sub.CreateExercise(TransactionRepository, TransactionValidationRepository, EquityHolderRepository, AwardRepository, LongSharesRepository, companyId, userId, roleId);
                Assert.True(result.Successful);
                exerciseId = result.CreatedIds.First();

                var reload = TransactionRepository.GetExercise(companyId, exerciseId);
                Assert.NotNull(reload);
            }
            finally
            {
                exerGen.CleanupCreatedExercise(exerciseId, Database);
            }

        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void CreateExerciseFromDTOStockSwapSurrenderProblemTest()
        {
            var exerGen = new ExerciseSubmissionGenerator();
            int companyId = 153600; // QA Diablo Automation
            //int equityHolderId = 3737028; // emclego
            int userId = SessionScaffolder.GetUserId("ENGR");
            var roleId = 22; // soa

            var exerciseSubmission = new ExerciseSubmissionDTO
            {
                AdvisorId = 0,
                AwardId = 7372254,
                AwardPaymentMethod = "Stock Swap",
                BrokerId = 0,
                BypassAutomaticExecution = false,
                CompanyId = 0,
                ElectionDateFor83b = null,
                EquityHolderId = 3737028,
                ExerciseDate = new DateTime(2016, 12, 2),
                ExerciseStatus = "modeled",
                FMVforExerciseDate = 6m,
                FMVforSharePayment = 7m,
                Id = 0,
                LimitPrice = 0m,
                OrderActionType = "None",
                SalePrice = 0m,
                SellRemaining = false,
                ShareElectionMethod = "Hold All",
                SharesToExercise = 5m,
                StockSwapMethod = "Surrender",
                SurrenderedShares = 10m,
                Take83bElection = false,
                TaxPaymentMethod = "Stock Swap"
            };


            int exerciseId = 0;
            try
            {
                var sub = Mapper.Map<ExerciseSubmission>(exerciseSubmission);
                var result = sub.CreateExercise(TransactionRepository, TransactionValidationRepository, EquityHolderRepository, AwardRepository, LongSharesRepository, companyId, userId, roleId);
                Assert.True(result.Successful);
                exerciseId = result.CreatedIds.First();

                var reload = TransactionRepository.GetExercise(companyId, exerciseId);
                Assert.NotNull(reload);
            }
            finally
            {
                exerGen.CleanupCreatedExercise(exerciseId, Database);
            }

        }


        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void CreateExerciseFromDTOCSARProblemTest()
        {
            // this will break after a data refresh. need to stage data.
            var exerGen = new ExerciseSubmissionGenerator();
            int companyId = 153600; // QA Diablo Automation
            //int equityHolderId = 3737028; // emclego
            int userId = SessionScaffolder.GetUserId("ENGR");
            var roleId = 22; // soa

            var exerciseSubmission = new ExerciseSubmissionDTO
            {
                AdvisorId = 0,
                AwardId = 7462570,
                AwardPaymentMethod = "",
                BrokerId = 0,
                BypassAutomaticExecution = false,
                CompanyId = 0,
                ElectionDateFor83b = null,
                EquityHolderId = 3737034,
                ExerciseDate = new DateTime(2016, 12, 19),
                ExerciseStatus = "modeled",
                FMVforExerciseDate = 30m,
                FMVforSharePayment = 0m,
                Id = 0,
                LimitPrice = 0m,
                OrderActionType = "None",
                SalePrice = 30m,
                SellRemaining = false,
                ShareElectionMethod = "Sell Remaining",
                SharesToExercise = 5m,
                StockSwapMethod = "None",
                SurrenderedShares = 0m,
                Take83bElection = false,
                TaxPaymentMethod = "Cash/Check"
            };



            int exerciseId = 0;
            try
            {
                var sub = Mapper.Map<ExerciseSubmission>(exerciseSubmission);
                var result = sub.CreateExercise(TransactionRepository, TransactionValidationRepository, EquityHolderRepository, AwardRepository, LongSharesRepository, companyId, userId, roleId);
                Assert.True(result.Successful);
                exerciseId = result.CreatedIds.First();

                var reload = TransactionRepository.GetExercise(companyId, exerciseId);
                Assert.NotNull(reload);
            }
            finally
            {
                exerGen.CleanupCreatedExercise(exerciseId, Database);
            }

        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void CreateExerciseFromDTOSellRemainingStockSwapProblemTest()
        {
            // this will break after a data refresh. need to stage data.
            var exerGen = new ExerciseSubmissionGenerator();
            int companyId = 153600; // QA Diablo Automation
            //int equityHolderId = 3737028; // emclego
            int userId = SessionScaffolder.GetUserId("ENGR");
            var roleId = 22; // soa

            var exerciseSubmission = new ExerciseSubmissionDTO
            {
                AdvisorId = 0,
                AwardId = 7372257,
                AwardPaymentMethod = "Withhold to Cover",
                BrokerId = 0,
                BypassAutomaticExecution = false,
                CompanyId = 0,
                ElectionDateFor83b = null,
                EquityHolderId = 3737034,
                ExerciseDate = new DateTime(2016, 12, 19),
                ExerciseStatus = "modeled",
                FMVforExerciseDate = 11m,
                FMVforSharePayment = 12m,
                Id = 0,
                LimitPrice = 0m,
                OrderActionType = "None",
                SalePrice = 1m,
                SellRemaining = true,
                ShareElectionMethod = "Sell Remaining",
                SharesToExercise = 12m,
                StockSwapMethod = "Surrender",
                SurrenderedShares = 5m,
                Take83bElection = false,
                TaxPaymentMethod = "Stock Swap"
            };



            int exerciseId = 0;
            try
            {
                var sub = Mapper.Map<ExerciseSubmission>(exerciseSubmission);
                var result = sub.CreateExercise(TransactionRepository, TransactionValidationRepository, EquityHolderRepository, AwardRepository, LongSharesRepository, companyId, userId, roleId);
                Assert.True(result.Successful);
                exerciseId = result.CreatedIds.First();

                var reload = TransactionRepository.GetExercise(companyId, exerciseId);
                Assert.NotNull(reload);
            }
            finally
            {
                exerGen.CleanupCreatedExercise(exerciseId, Database);
            }

        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void CreateExerciseStockSwapWithTaxLoanTest()
        {
            // this will break after a data refresh. need to stage data.
            var exerGen = new ExerciseSubmissionGenerator();
            int companyId = 153560; // QA Lego Team 1
            //int equityHolderId = 3737028; // emclego
            int userId = SessionScaffolder.GetUserId("ENGR");
            var roleId = 22; // soa

            var bo = new ExerciseSubmission
            {
                AdvisorId = 0,
                AwardId = 7326933,
                AwardPaymentMethod = AwardPaymentMethod.StockSwap,
                BrokerId = 0,
                BypassAutomaticExecution = false,
                CompanyId = 153560,
                ElectionDateFor83b = null,
                EquityHolderId = 3738038,
                ExerciseDate = new DateTime(2017, 1, 4),
                ExerciseStatus = ExerciseStatus.Modeled,
                FMVforExerciseDate = 12m,
                FMVforSharePayment = 13m,
                Id = 0,
                LimitPrice = 0m,
                OrderActionType = OrderActionType.None,
                SalePrice = 0m,
                SellRemaining = false,
                ShareElectionMethod = ShareElectionMethod.HoldAll,
                SharesToExercise = 11m,
                StockSwapMethod = StockSwapMethod.Surrender,
                SurrenderedShares = 15m,
                Take83bElection = false,
                TaxPaymentMethod = TaxPaymentMethod.Loan
            };

            int exerciseId = 0;
            try
            {
                var result = bo.CreateExercise(TransactionRepository, TransactionValidationRepository, EquityHolderRepository, AwardRepository, LongSharesRepository, companyId, userId, roleId);
                Assert.True(result.Successful);
                exerciseId = result.CreatedIds.First();

                var reload = TransactionRepository.GetExercise(companyId, exerciseId);
                Assert.NotNull(reload);
            }
            finally
            {
                exerGen.CleanupCreatedExercise(exerciseId, Database);
            }


        }

    }
}
