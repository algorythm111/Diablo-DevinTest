using System;
using System.Collections.Generic;
using System.Linq;
using AutoMapper.Internal;
using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Taxes.Enums;
using EM.BusinessLogic.Transactions;
using EM.BusinessLogic.Transactions.Enums;
using EM.DTO.Transactions;
using EM.Entities;
using EM.Entities.Repositories;
using EM.Tests.BusinessObjectTests.Awards;
using EM.Tests.BusinessObjectTests.Transactions;
using EM.Utilities.Extensions;
using Xunit;

namespace EM.Tests.RepositoryTests
{
    public class TransactionRepositoryTests : BaseTest
    {
        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetPendingExercisesAllTest()
        {
            int companyId = 140018; // stock cross fix text
            string status = "P"; // pending
            DateTime startDate = DateTime.MinValue;
            DateTime endDate = DateTime.Now;

            // brittle test if test data changes
            var count = TransactionRepository.GetPendingExerciseByStatusCount(companyId, status, startDate, endDate);

            Assert.Equal(3, count);

        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetSettledExercisesAllTest()
        {
            int companyId = 106371; // abcc
            string status = "S"; // settled
            DateTime startDate = DateTime.MinValue;
            DateTime endDate = DateTime.Now;

            // brittle test if test data changes
            var expectedCount = Database.BS__EMS_STOCK_OPTION_EXERCISES.Count(x => x.STATUS == "S" && x.BS__EMS_OPTION_GRANT.COMPANYID == companyId);
            var count = TransactionRepository.GetPendingExerciseByStatusCount(companyId, status, startDate, endDate);

            Assert.Equal(expectedCount, count);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetExercisesTest()
        {
            int companyId = 106371; // abcc

            var exers = TransactionRepository.GetExercises(companyId, 10000, 1);
            Assert.NotEmpty(exers);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetExerciseTest()
        {
            int companyId = 153774; 
            int exerciseId = 4139610;

            var exer = TransactionRepository.GetExercise(companyId, exerciseId);
            Assert.Equal(exerciseId, exer.Id);
            Assert.Equal(0, exer.SequenceNumber);
            Assert.Equal(ExerciseStatus.Modeled, exer.ExerciseStatus);
            Assert.Equal("", exer.ClientExerciseId);
            Assert.Equal(75644, exer.PlanId);
            Assert.Equal(10, exer.SharesExercised);
            Assert.Equal(100, exer.CashDistributed);

        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void AddTaxItemToExerciseTest()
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
                Assert.True(awardResult.Successful);
                var awardId = awardResult.CreatedIds.First();

                var sub = exerGen.GenerateBasicSubmission(awardId, equityHolderId, new DateTime(2016, 5, 5));

                var saveResult = TransactionRepository.CreateExercise(companyId, userId, roleId, sub);
                Assert.True(saveResult.Successful);
                exerciseId = saveResult.CreatedIds.First();

                bool useRate = true;
                decimal rateOrAmount = 0.9M;
                var taxName = "foo";
                decimal taxItemPaidAmount = 0.9M;
                decimal taxItemDueAmount = 0.9M;
                decimal taxItemResidualAmount = 0.9M;
                var taxResult = TransactionRepository.AddTaxItemToExercise(companyId, exerciseId, userId, useRate, rateOrAmount, taxItemPaidAmount, taxItemDueAmount, taxItemResidualAmount, taxName, null);
                Assert.True(taxResult.Successful);

                var reload = TransactionRepository.GetExercise(companyId, exerciseId);
                Assert.NotEmpty(reload.TaxItems);
                Assert.Contains(reload.TaxItems, x =>x.TaxItemName == "foo");
                

            }
            finally
            {
                awardDataGenerator.CleanupCreatedAwards(companyId, equityHolderId, uid, Database);
                exerGen.CleanupCreatedExercise(exerciseId, Database);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void DeleteTaxItemFromExerciseTest()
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
                Assert.True(awardResult.Successful);
                var awardId = awardResult.CreatedIds.First();

                var sub = exerGen.GenerateBasicSubmission(awardId, equityHolderId, new DateTime(2016, 5, 5));

                var saveResult = TransactionRepository.CreateExercise(companyId, userId, roleId, sub);
                Assert.True(saveResult.Successful);
                exerciseId = saveResult.CreatedIds.First();

                bool useRate = true;
                decimal rateOrAmount = 0.9M;
                var taxName = "foo";
                decimal  taxitempaidamount = 0.9m;
                decimal taxitemdueamount = 0.0m;
                decimal taxitemresidualamount = 0;
                var taxResult = TransactionRepository.AddTaxItemToExercise(companyId, exerciseId, userId, useRate, rateOrAmount, taxitempaidamount, taxitemdueamount, taxitemresidualamount, taxName, null);
                Assert.True(taxResult.Successful);

                var reload = TransactionRepository.GetExercise(companyId, exerciseId);
                Assert.NotEmpty(reload.TaxItems);
                Assert.Contains(reload.TaxItems, x => x.TaxItemName == "foo");

                var delSeq = reload.TaxItems.FirstOrDefault(x => x.TaxItemName == "foo")?.SequenceNumber ?? 0;
                var delResult = TransactionRepository.DeleteTaxItemFromExercise(companyId, exerciseId, delSeq, userId);
                Assert.True(delResult.Successful);

                reload = TransactionRepository.GetExercise(companyId, exerciseId);

                Assert.DoesNotContain(reload.TaxItems, x => x.TaxItemName == "foo");


            }
            finally
            {
                awardDataGenerator.CleanupCreatedAwards(companyId, equityHolderId, uid, Database);
                exerGen.CleanupCreatedExercise(exerciseId, Database);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetSecurityTransactionsByExerciseTest()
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
                Assert.True(awardResult.Successful);
                var awardId = awardResult.CreatedIds.First();

                var sub = exerGen.GenerateBasicSubmission(awardId, equityHolderId, new DateTime(2022, 5, 5));
                sub.ExerciseStatus = ExerciseStatus.Settled;
                sub.AwardPaymentMethod = AwardPaymentMethod.WithholdToCover;
                sub.TaxPaymentMethod = TaxPaymentMethod.WithholdToCover;
                sub.ShareElectionMethod = ShareElectionMethod.HoldRemaining;

                var saveResult = TransactionRepository.CreateExercise(companyId, userId, roleId, sub);
                Assert.True(saveResult.Successful);
                exerciseId = saveResult.CreatedIds.First();

                var securityTrans = TransactionRepository.GetSecurityTransactionsByExercise(companyId, exerciseId);
                Assert.NotEmpty(securityTrans);


            }
            finally
            {
                awardDataGenerator.CleanupCreatedAwards(companyId, equityHolderId, uid, Database);
                exerGen.CleanupCreatedExercise(exerciseId, Database);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void DeleteExerciseTest()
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
                Assert.True(awardResult.Successful);
                var awardId = awardResult.CreatedIds.First();

                var sub = exerGen.GenerateBasicSubmission(awardId, equityHolderId, new DateTime(2016, 5, 5));

                var result = TransactionRepository.CreateExercise(companyId, userId, roleId, sub);
                Assert.True(result.Successful);
                exerciseId = result.CreatedIds.First();

                // now do the actual delete
                var delResult = TransactionRepository.DeleteExercise(companyId, exerciseId);
                Assert.True(delResult.Successful);

                var reload = TransactionRepository.GetExercise(companyId, exerciseId);
                Assert.Null(reload);
            }
            finally
            {
                awardDataGenerator.CleanupCreatedAwards(companyId, equityHolderId, uid, Database);
                exerGen.CleanupCreatedExercise(exerciseId, Database);
            }
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetExercisesForGrantTest()
        {
            var companyId = 106371; // abcc
            var grantId = 7217466; // grant 1080 for hank aaron

            var exercises = TransactionRepository.GetExercisesForGrant(companyId, grantId);
            Assert.Equal(4,exercises.Count);

        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetOrdersTest()
        {
            var companyId = 106371; // abcc

            var orders = TransactionRepository.GetOrders(companyId);
            Assert.NotEmpty(orders);
            Assert.Equal(3,orders.Count);
            var order = orders.First(x => x.Id == 621);

            Assert.Equal(TransactionType.OptionExercise, order.TransactionType);
            Assert.Equal(0, order.FIXOrderId);
            Assert.Equal(1817171, order.ExerciseId);
            Assert.Equal(companyId, order.CompanyId);
            Assert.Equal(541994, order.EquityholderId);
            Assert.Equal("IBM", order.Ticker);
            Assert.Equal(1000, order.RequestedShares);
            Assert.Equal(AwardPaymentMethod.FromSaleProceeds, order.AwardPaymentMethod);
            Assert.Equal(TaxPaymentMethod.FromSaleProceeds, order.TaxPaymentMethod);
            Assert.Equal(ShareElectionMethod.SellAll, order.ShareElectionMethod);
            Assert.Equal(OrderStatus.Filled, order.OrderStatus);
            Assert.Equal(OrderActionType.NonMarketSale, order.OrderActionType);
            Assert.Equal(0, order.FilledPrice);
            Assert.Equal(0, order.FilledQuantity);
            Assert.Equal(8798, order.SecurityId);
            Assert.Equal(3, order.OrderSequenceNumber);

        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetSecurityIssuancesByAwardTest()
        {
            int companyId = 106371; // abcc
            int awardId = 4353629;

            var issuances = TransactionRepository.GetSecurityTransactionsByAward(companyId, awardId);
            Assert.Equal(20, issuances.Count);
            var issue = issuances.Single(x => x.Id == 7298191);

            Assert.Equal(companyId, issue.CompanyId);
            Assert.Equal(IssueType.RestrictedStock, issue.IssueType);
            Assert.Equal(1.44M, issue.SharePrice);
            Assert.Equal(0, issue.SharesFromTreasury);
            Assert.Equal(92, issue.SharesIssued);
            Assert.Equal(0, issue.TreasuryStockCostBasis);
            Assert.Equal(1120383, issue.CertificateNumber);
            Assert.Equal(new DateTime(2010, 5, 1), issue.IssueDate);
            Assert.Equal(IssueStatus.Active, issue.IssueStatus);
            Assert.Equal(8798, issue.Security.Id);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetSecurityIssuancesTest()
        {
            int companyId = 106371; // abcc

            var issuances = TransactionRepository.GetSecurityTransactions(companyId, 10000, 1);
            Assert.NotEmpty(issuances);
            Assert.True(issuances.Count > 100);
            var issue = issuances.Single(x => x.AwardId == 4408340);

            Assert.Equal(companyId, issue.CompanyId);
            Assert.Equal(IssueType.RestrictedStock, issue.IssueType);
            Assert.Equal(78, issue.SharePrice);
            Assert.Equal(0, issue.SharesFromTreasury);
            Assert.Equal(150, issue.SharesIssued);
            Assert.Equal(0, issue.TreasuryStockCostBasis);
            Assert.Equal(1120400, issue.CertificateNumber);
            Assert.Equal(new DateTime(2011, 1, 31), issue.IssueDate);
            Assert.Equal(IssueStatus.Active, issue.IssueStatus);
            Assert.Equal(8798, issue.Security.Id);

        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void DeleteSecurityTransactionsTest()
        {
            var companyId = 106371; // abcc
            var eqhId = 2485865; // hank aaron
            var securityId = 8798; // common stock
            var userId = SessionScaffolder.GetUserId("ENGR");

            int transId = 0;
            try
            {
                var issue = new SecurityTransaction();
                issue.CompanyId = companyId;
                issue.SharesIssued = 1;
                issue.SharePrice = 1;
                issue.IssueDate = new DateTime(2020, 1, 1);
                issue.EquityholderId = eqhId;
                issue.RegisteredOwner = new EquityHolder { Id = eqhId };
                issue.IssueType = IssueType.Purchase;
                issue.CertificateNumber = 99999998;
                issue.Security = new Security { Id = securityId };

                var result = issue.Save(TransactionRepository, companyId, TransactionValidationRepository);
                Assert.True(result.Successful);
                transId = result.CreatedIds.First();

                result = TransactionRepository.DeleteSecurityTransactions(companyId, new List<int> {transId}, userId);
                Assert.True(result.Successful);

                var reload = TransactionRepository.GetSecurityTransaction(companyId, transId);
                Assert.Null(reload);    


            }
            finally
            {
                var entities = Database.BS__EMS_SECURITY_ISSUES.Where(x => x.SECURITYISSUEID == transId);
                Database.BS__EMS_SECURITY_ISSUES.RemoveRange(entities);
                Database.SaveChanges();
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void DeleteSeedCapitalSecurityTransactionsTest()
        {
            var companyId = 154526; // capco test company
            var eqhId = 4053800; // smith, J1113303 eugene
            var seedCapitalId = 1; // convertible debt
            var userId = SessionScaffolder.GetUserId("ENGR");
            var roleId = 22; // stock option admin

            int transId = 0;
            try
            {
                var issue = new SeedCapitalSecurityTransaction();
                issue.Id = 0;
                issue.CompanyId = companyId;
                issue.IssueDate = new DateTime(2018, 1, 1);
                issue.EquityHolderId = eqhId;
                issue.EquityHolder = new EquityHolder { Id = eqhId };
                issue.IssueTypeCode = IssueType.ConvertibleDebtIssuance;
                issue.CertificateNumber = 99999998;
                issue.SeedCapitalId = seedCapitalId;
                issue.Status = SeedCapitalSecurityIssueStatus.Active;
                issue.DebtIssued = 30000000;
                issue.ConversionSecurityId = 8798; // common stock


                var result = issue.Save(TransactionRepository, companyId, userId, roleId, TransactionValidationRepository);
                Assert.True(result.Successful);
                transId = result.CreatedIds.First();

                result = TransactionRepository.DeleteSeedCapitalSecurityTransaction(companyId, transId, userId);
                Assert.True(result.Successful);

                var reload = TransactionRepository.GetSeedCapitalSecurityTransaction(companyId, transId);
                Assert.Null(reload);
            }
            finally
            {
                var entities = Database.EMS_SEEDCAPITAL_SEC_ISSUE.Where(x => x.ID == transId);
                Database.EMS_SEEDCAPITAL_SEC_ISSUE.RemoveRange(entities);
                Database.SaveChanges();
            }
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void CancelSecurityTransactionsTest()
        {
            var companyId = 106371; // abcc
            var eqhId = 2485865; // hank aaron
            var securityId = 8798; // common stock

            int transId = 0;
            try
            {
                var issue = new SecurityTransaction();
                issue.CompanyId = companyId;
                issue.SharesIssued = 1;
                issue.SharePrice = 1;
                issue.IssueDate = new DateTime(2020, 1, 1);
                issue.EquityholderId = eqhId;
                issue.RegisteredOwner = new EquityHolder { Id = eqhId };
                issue.IssueType = IssueType.Purchase;
                issue.CertificateNumber = 99999998;
                issue.Security = new Security { Id = securityId };

                var result = issue.Save(TransactionRepository, companyId, TransactionValidationRepository);
                Assert.True(result.Successful);
                transId = result.CreatedIds.First();

                result = TransactionRepository.CancelSecurityTransactions(companyId, new List<int>() {transId}, DateTime.Now);
                Assert.True(result.Successful);

                var reload = TransactionRepository.GetSecurityTransaction(companyId, transId);
                Assert.Equal(IssueStatus.Cancelled, reload.IssueStatus);


            }
            finally
            {
                var entities = Database.BS__EMS_SECURITY_ISSUES.Where(x => x.SECURITYISSUEID == transId);
                Database.BS__EMS_SECURITY_ISSUES.RemoveRange(entities);
                Database.SaveChanges();
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void RepurchaseSecurityIssueTest()
        {
            var companyId = 106371; // abcc
            var eqhId = 2485865; // hank aaron
            var securityId = 8798; // common stock

            int transId = 0;
            try
            {
                var issue = new SecurityTransaction();
                issue.CompanyId = companyId;
                issue.SharesIssued = 5;
                issue.SharePrice = 5;
                issue.IssueDate = new DateTime(2020, 1, 1);
                issue.EquityholderId = eqhId;
                issue.RegisteredOwner = new EquityHolder { Id = eqhId };
                issue.IssueType = IssueType.Purchase;
                issue.CertificateNumber = 99999998;
                issue.Security = new Security { Id = securityId };

                var result = issue.Save(TransactionRepository, companyId, TransactionValidationRepository);
                Assert.True(result.Successful);
                transId = result.CreatedIds.First();

                var repurchDate = new DateTime(2021,1,1);
                var repurchShares = 1;
                var repurchPrice = 1;
                result = TransactionRepository.RepurchaseSecurityIssue(companyId, transId, repurchDate,repurchShares,repurchPrice);
                Assert.True(result.Successful);
                var newId = result.CreatedIds.First();

                var origReload = TransactionRepository.GetSecurityTransaction(companyId, transId);
                Assert.Equal(IssueStatus.Repurchased, origReload.IssueStatus);

                var newReload = TransactionRepository.GetSecurityTransaction(companyId, newId);
                Assert.Equal(IssueStatus.Active, newReload.IssueStatus);


            }
            finally
            {
                var entities = Database.BS__EMS_SECURITY_ISSUES.Where(x => x.SECURITYISSUEID == transId);
                Database.BS__EMS_SECURITY_ISSUES.RemoveRange(entities);
                Database.SaveChanges();
            }
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void CreateSecurityIssuanceTest()
        {
            var companyId = 106371; // abcc
            var eqhId = 2485865; // hank aaron
            var securityId = 8798; // common stock

            int transId = 0;
            try
            {
                var issue = new SecurityTransaction();
                issue.CompanyId = companyId;
                issue.SharesIssued = 1;
                issue.SharePrice = 1;
                issue.IssueDate = new DateTime(2020, 1, 1);
                issue.EquityholderId = eqhId;                
                issue.RegisteredOwner = new EquityHolder { Id = eqhId };
                issue.IssueType = IssueType.Purchase;
                issue.CertificateNumber = 99999998;
                issue.Security = new Security { Id = securityId };

                var result = issue.Save(TransactionRepository, companyId, TransactionValidationRepository);
                Assert.True(result.Successful);
                transId = result.CreatedIds.First();
            }
            finally
            {
                var entities = Database.BS__EMS_SECURITY_ISSUES.Where(x => x.SECURITYISSUEID == transId);
                Database.BS__EMS_SECURITY_ISSUES.RemoveRange(entities);
                Database.SaveChanges();
            }
            
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void UpdateSecurityIssuanceTest()
        {
            var companyId = 106371; // abcc
            var eqhId = 2485865; // hank aaron
            var securityId = 8798; // common stock

            int transId = 0;
            try
            {
                var issue = new SecurityTransaction();
                issue.CompanyId = companyId;
                issue.SharesIssued = 1;
                issue.SharePrice = 1;
                issue.IssueDate = new DateTime(2020, 1, 1);
                issue.EquityholderId = eqhId;
                issue.RegisteredOwner = new EquityHolder { Id = eqhId };
                issue.IssueType = IssueType.Purchase;
                issue.CertificateNumber = 99999998;
                issue.Security = new Security { Id = securityId };

                var result = issue.Save(TransactionRepository, companyId, TransactionValidationRepository);
                Assert.True(result.Successful);
                transId = result.CreatedIds.First();

                issue.SharePrice = 5;
                issue.Comment = "foo";
                result = issue.Save(TransactionRepository, companyId, TransactionValidationRepository);
                Assert.True(result.Successful);

                var reload = TransactionRepository.GetSecurityTransaction(companyId, transId);
                Assert.Equal(issue.SharesIssued,reload.SharesIssued);
                Assert.Equal(issue.Comment, reload.Comment);


            }
            finally
            {
                var entities = Database.BS__EMS_SECURITY_ISSUES.Where(x => x.SECURITYISSUEID == transId);
                Database.BS__EMS_SECURITY_ISSUES.RemoveRange(entities);
                Database.SaveChanges();
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void TransferSecurityIssueTest()
        {
            var companyId = 106371; // abcc
            var eqhId = 2485865; // hank aaron
            var securityId = 8798; // common stock
            var targetEqhId = 1417390; // who to transfer to (baba booey)
            var userId = SessionScaffolder.GetUserId("ENGR");
            var roleId = 22;

            int transId = 0;
            try
            {
                var issue = new SecurityTransaction();
                issue.CompanyId = companyId;
                issue.SharesIssued = 1;
                issue.SharePrice = 1;
                issue.IssueDate = new DateTime(2020, 1, 1);
                issue.EquityholderId = eqhId;
                issue.RegisteredOwner = new EquityHolder { Id = eqhId };
                issue.IssueType = IssueType.Purchase;
                issue.CertificateNumber = 99999998;
                issue.Security = new Security { Id = securityId };

                var result = issue.Save(TransactionRepository, companyId, TransactionValidationRepository);
                Assert.True(result.Successful);
                transId = result.CreatedIds.First();

                List<SecurityTransfer> securityTransfers = new List<SecurityTransfer>();
                securityTransfers.Add(new SecurityTransfer()
                {
                    TransferDate = new DateTime(2021, 1, 1),
                    SharesTransferred = 5,
                    TargetEquityholderId = targetEqhId
                });
                result = TransactionRepository.TransferSecurityIssue(companyId, transId, securityTransfers, roleId, userId);
                Assert.True(result.Successful);

                var reload = TransactionRepository.GetSecurityTransaction(companyId, transId);
                Assert.Equal(targetEqhId, reload.EquityholderId);

            }
            finally
            {
                var entities = Database.BS__EMS_SECURITY_ISSUES.Where(x => x.SECURITYISSUEID == transId);
                Database.BS__EMS_SECURITY_ISSUES.RemoveRange(entities);
                Database.SaveChanges();
            }
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetRestrictedStockEventTest()
        {
            var companyId = 106371; //ABCC company
            var eventId = 1893557;

            var ev = TransactionRepository.GetRestrictedStockEvent(companyId, eventId);
            Assert.NotNull(ev);
            Assert.Equal(4212615 ,ev.AwardId);
            Assert.Equal(new DateTime(2015,3,31), ev.EventDate);
            Assert.Equal(new DateTime(2015, 3, 31), ev.ProcessedEventDate);
            Assert.Equal(new DateTime(2015, 3, 31), ev.ScheduledDate);
            Assert.Equal(TransactionType.FullRSTax, ev.TransactionType);
            Assert.Equal(4439, ev.EventShares);
            Assert.Equal(48.8M, ev.FMVonEventDate);
            Assert.Equal(216623.2M, ev.OrdinaryIncome);
            Assert.Equal(0, ev.FeesAndCommissions);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetRestrictedStockEventsTest()
        {
            var companyId = 106371; //ABCC company
            var evs = TransactionRepository.GetRestrictedStockEvents(companyId, 1000, 1);
            Assert.NotEmpty(evs);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void UpdateRestrictedStockEventTest()
        {
            var companyId = 106371; //ABCC company
            var eventId = 2469213;
            var userId = SessionScaffolder.GetUserId("ENGR");

            try
            {
                var existingEvent = TransactionRepository.GetRestrictedStockEvent(companyId, eventId);
                existingEvent.SalePrice = 99;
                existingEvent.EventDate = new DateTime(2012, 1, 1);
                existingEvent.SharesSold = 999;
                existingEvent.CashDistributed = 1000000;
                var result = existingEvent.Update(TransactionRepository, TransactionValidationRepository, companyId, userId);
                Assert.True(result.Successful);

                var reload = TransactionRepository.GetRestrictedStockEvent(companyId, existingEvent.Id);
                Assert.Equal(existingEvent.SalePrice, reload.SalePrice);
                Assert.Equal(existingEvent.EventDate, reload.EventDate);
                Assert.Equal(existingEvent.SharesSold, reload.SharesSold);
                Assert.Equal(existingEvent.CashDistributed, reload.CashDistributed);
            } finally
            {
                var entity = Database.EMS_RS_TAXABLE_EVENTS.FirstOrDefault(x => x.RSTAXABLEEVENTID == eventId);
                entity.TRADEPRICE = 0;
                entity.EVENTDATE = new DateTime(2014, 4, 30);
                entity.SHARESSOLD = null;
                entity.RESIDUALCASHPAID = null;
                Database.SaveChanges();
            }
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetWarrantListTest()
        {
            var companyId = 106371;
            var warrants = TransactionRepository.GetWarrants(companyId);
            Assert.True(warrants.Count > 1);
            Assert.Contains(warrants, x => x.OwnerName == "John Doe");
            Assert.Contains(warrants, x => x.UnderlyingSecurityId == 8798);
            Assert.Contains(warrants, x => x.NumberOfShares == 1500);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetWarrantDetailsTest()
        {
            var companyId = 106371;
            var warrantId = 24580;
            var issueDate = new DateTime(2011, 1, 10);
            var expirationDate = new DateTime(2021, 1, 10);
            var exerciseDate = new DateTime(2011, 3, 16);
            var warrant = TransactionRepository.GetWarrant(companyId, warrantId);
            Assert.NotNull(warrant);
            Assert.Equal(5, warrant.WarrantNumber);
            Assert.Equal(8798, warrant.UnderlyingSecurityId);
            Assert.Equal(warrant.NumberOfShares, 1500);
            Assert.Equal(warrant.SharePrice, 1m);
            Assert.Equal(warrant.IssueDate, issueDate);
            Assert.Equal(warrant.ExpirationDate, expirationDate);
            Assert.Equal(warrant.ExerciseDate, exerciseDate);
            Assert.Equal("EASi124359", warrant.CertificateNumber);
            Assert.Equal("AA Capital Investors", warrant.OwnerName);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void CreateWarrantTest()
        {
            ISaveResult result = null;
            var warrant = new Warrant();

            var companyId = 106371;
            var equityHolderId = 2485865;
            var equityHolder = EquityHolderRepository.FindById(equityHolderId, companyId, DateTime.Now);
            warrant.WarrantNumber = 5;
            warrant.UnderlyingSecurityId = 8798; // Common Stock
            warrant.SharePrice = 10;
            warrant.NumberOfShares = 2000;
            warrant.WarrantStatus = WarrantStatus.Active;
            warrant.EquityHolder = equityHolder;
            try
            {
                result = TransactionRepository.SaveWarrant(companyId, warrant, true, 22, 100);
                Assert.True(result.Successful);
                var savedWarrant = TransactionRepository.GetWarrant(companyId, result.CreatedIds[0]);
                Assert.NotNull(savedWarrant);
                Assert.Equal(2000, savedWarrant.NumberOfShares);
                Assert.Equal(10, savedWarrant.SharePrice);
                Assert.Equal(8798, savedWarrant.UnderlyingSecurityId);
                Assert.Equal(5, savedWarrant.WarrantNumber);
            }
            finally
            {
                if (result != null) TransactionRepository.DeleteWarrant(companyId, result.CreatedIds[0]);
            }
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void DeleteWarrantTest()
        {
            ISaveResult result = null;
            var warrant = new Warrant();

            var companyId = 106371;
            var equityHolderId = 2485865;
            var equityHolder = EquityHolderRepository.FindById(equityHolderId, companyId, DateTime.Now);
            warrant.WarrantNumber = 5;
            warrant.UnderlyingSecurityId = 8798; // Common Stock
            warrant.SharePrice = 10;
            warrant.NumberOfShares = 2000;
            warrant.WarrantStatus = WarrantStatus.Active;
            warrant.EquityHolder = equityHolder;
            try
            {
                result = TransactionRepository.SaveWarrant(companyId, warrant, true, 22, 100);
                Assert.True(result.Successful);
                var savedWarrant = TransactionRepository.GetWarrant(companyId, result.CreatedIds[0]);
                Assert.NotNull(savedWarrant);
                var deleteResult = TransactionRepository.DeleteWarrant(companyId, result.CreatedIds[0]);
                Assert.True(deleteResult.Successful);
                var nonExistentRecord = TransactionRepository.GetWarrant(companyId, result.CreatedIds[0]);
                Assert.Null(nonExistentRecord);
            }
            finally
            {
                if (result != null) TransactionRepository.DeleteWarrant(companyId, result.CreatedIds[0]);
            }
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void SaveWarrantTest()
        {
            ISaveResult result = null;
            var warrant = new Warrant();

            var companyId = 106371;
            var equityHolderId = 2485865;
            var equityHolder = EquityHolderRepository.FindById(equityHolderId, companyId, DateTime.Now);
            warrant.WarrantNumber = 5;
            warrant.UnderlyingSecurityId = 8798; // Common Stock
            warrant.SharePrice = 10;
            warrant.NumberOfShares = 2000;
            warrant.WarrantStatus = WarrantStatus.Active;
            warrant.EquityHolder = equityHolder;
            try
            {
                result = TransactionRepository.SaveWarrant(companyId, warrant, true, 22, 100);
                Assert.True(result.Successful);
                warrant.Id = result.CreatedIds[0];
                warrant.SharePrice = 25;
                warrant.WarrantNumber = 66;
                warrant.NumberOfShares = 2500;
                var savedWarrant = TransactionRepository.SaveWarrant(companyId, warrant, false, 22, 100);
                Assert.NotNull(savedWarrant);
                var changedRecord = TransactionRepository.GetWarrant(companyId, result.CreatedIds[0]);
                Assert.Equal(25, changedRecord.SharePrice);
                Assert.Equal(66, changedRecord.WarrantNumber);
                Assert.Equal(2500, changedRecord.NumberOfShares);
            }
            finally
            {
                if (result != null) TransactionRepository.DeleteWarrant(companyId, result.CreatedIds[0]);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void UpdateExerciseApprovalToApprovedTest()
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
            award.PlanProvisionOverride.RequireExerciseApproval = true;

            int exerciseId = 0;
            try
            {
                var awardResult = award.Save(AwardRepository, AwardValidationRepository, PlanRepository, userId, companyId);
                Assert.True(awardResult.Successful);
                var awardId = awardResult.CreatedIds.First();

                var sub = exerGen.GenerateBasicSubmission(awardId, equityHolderId, new DateTime(2016, 5, 5));

                var result = TransactionRepository.CreateExercise(companyId, userId, roleId, sub);
                Assert.True(result.Successful);
                exerciseId = result.CreatedIds.First();

                var updateResult = TransactionRepository.UpdateExerciseApproval(companyId, exerciseId, true, userId,roleId);
                Assert.True(updateResult.Successful);

            }
            finally
            {
                awardDataGenerator.CleanupCreatedAwards(companyId, equityHolderId, uid, Database);
                exerGen.CleanupCreatedExercise(exerciseId, Database);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void UpdateExerciseApprovalToDeniedTest()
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
            award.PlanProvisionOverride.RequireExerciseApproval = true;

            int exerciseId = 0;
            try
            {
                var awardResult = award.Save(AwardRepository, AwardValidationRepository, PlanRepository, userId, companyId);
                Assert.True(awardResult.Successful);
                var awardId = awardResult.CreatedIds.First();

                var sub = exerGen.GenerateBasicSubmission(awardId, equityHolderId, new DateTime(2016, 5, 5));

                var result = TransactionRepository.CreateExercise(companyId, userId, roleId, sub);
                Assert.True(result.Successful);
                exerciseId = result.CreatedIds.First();

                var updateResult = TransactionRepository.UpdateExerciseApproval(companyId, exerciseId, false, userId, roleId);
                Assert.True(updateResult.Successful);

            }
            finally
            {
                awardDataGenerator.CleanupCreatedAwards(companyId, equityHolderId, uid, Database);
                exerGen.CleanupCreatedExercise(exerciseId, Database);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetPendingExerciseApprovalsTest()
        {
            var awardDataGenerator = new AwardDataGenerator();
            var exerGen = new ExerciseSubmissionGenerator();

            var uid = "#approvetest#";
            int companyId = 106371; // ABCC
            int equityHolderId = 2485865; // hank aaron
            int userId = SessionScaffolder.GetUserId("ENGR");
            var roleId = 22; // soa

            var baseAward = new NQSO();
            var award = awardDataGenerator.CreateDummyOption(equityHolderId, companyId, uid, baseAward);
            award.SharesGranted = 10000;            
            award.PlanProvisionOverride.RequireExerciseApproval = true;
            award.VestingTemplateId = 103351; // immediate
            award.GrantDate = DateTime.Now.Date.AddYears(-4);

            int exerciseId = 0;
            try
            {
                var awardResult = award.Save(AwardRepository, AwardValidationRepository, PlanRepository, userId, companyId);
                Assert.True(awardResult.Successful);
                var awardId = awardResult.CreatedIds.First();

                var sub = exerGen.GenerateBasicSubmission(awardId, equityHolderId, new DateTime(2016, 5, 5));
                sub.ExerciseStatus = ExerciseStatus.Elected;

                var result = TransactionRepository.CreateExercise(companyId, userId, roleId, sub);
                Assert.True(result.Successful);
                exerciseId = result.CreatedIds.First();

                var pendingApprovals = TransactionRepository.GetPendingExerciseApprovals(companyId);
                Assert.NotEmpty(pendingApprovals);
                Assert.True(pendingApprovals.Any());
                Assert.Contains(pendingApprovals, x =>x.GrantNumber == award.AwardNumber);

            }
            finally
            {
                awardDataGenerator.CleanupCreatedAwards(companyId, equityHolderId, uid, Database);
                exerGen.CleanupCreatedExercise(exerciseId, Database);
            }
        }

        #region seed capital

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetSeedCapitalSecurityIssuanceTest()
        {
            int companyId = 154526; // CapCo Test Company
            var userId = 12345;
            var roleId = 22; // stock option admin
            var eqhId = 2485865; // hank aaron

            int transId = 0;
            try
            {
                // create seed capital issuance
                var issue = new SeedCapitalSecurityTransaction();
                issue.CompanyId = companyId;
                issue.IssueDate = new DateTime(2016, 1, 1);
                issue.DebtIssued = 100000M;
                issue.EquityHolderId = eqhId;
                issue.EquityHolder = new EquityHolder {Id = eqhId, };
                issue.SeedCapitalId = SeedCapitalRepository.GetSeedCapital(companyId).First().Id;
                issue.IssueTypeCode = IssueType.ConvertibleDebtIssuance;
                issue.Status = SeedCapitalSecurityIssueStatus.Active;
                issue.ErrorInfo = "created seed capital issuance";

                var result = issue.Save(TransactionRepository, companyId, userId, roleId,
                    TransactionValidationRepository);
                Assert.True(result.Successful);
                transId = result.CreatedIds.First();

                // get the issuance
                var issuance = TransactionRepository.GetSeedCapitalSecurityTransaction(companyId, transId);
                Assert.NotNull(issuance);

                Assert.Equal(issue.CompanyId, issuance.CompanyId);
                Assert.Equal(issue.IssueTypeCode, issuance.IssueTypeCode);
                Assert.Equal(issue.CertificateNumber, issuance.CertificateNumber);
                Assert.Equal(issue.IssueDate, issuance.IssueDate);
                Assert.Equal(issue.Status, issuance.Status);
                Assert.Equal(issue.SeedCapitalId, issuance.SeedCapitalId);
            }
            finally
            {
                if (transId > 0)
                {
                    var entities = Database.EMS_SEEDCAPITAL_SEC_ISSUE.Where(x => x.ID == transId);
                    Database.EMS_SEEDCAPITAL_SEC_ISSUE.RemoveRange(entities);
                    Database.SaveChanges();
                }

                // fail test if transaction did not get created
                Assert.True(transId > 0);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetAllSeedCapitalSecurityIssuancesTest()
        {
            int companyId = 154526; // CapCo Test Company
            var userId = 12345;
            var roleId = 22; // stock option admin
            var eqhId = 2485865; // hank aaron

            int transId = 0;
            try
            {
                // create seed capital issuance
                var issue = new SeedCapitalSecurityTransaction();
                issue.CompanyId = companyId;
                issue.IssueDate = new DateTime(2016, 1, 1);
                issue.DebtIssued = 100000M;
                issue.EquityHolderId = eqhId;
                issue.EquityHolder = new EquityHolder { Id = eqhId };
                issue.SeedCapitalId = SeedCapitalRepository.GetSeedCapital(companyId).First().Id;
                issue.IssueTypeCode = IssueType.ConvertibleDebtIssuance;
                issue.Status = SeedCapitalSecurityIssueStatus.Active;
                issue.ErrorInfo = "created seed capital issuance";

                var result = issue.Save(TransactionRepository, companyId, userId, roleId,
                    TransactionValidationRepository);
                Assert.True(result.Successful);
                transId = result.CreatedIds.First();

                // get the issuance
                var issuances = TransactionRepository.GetSeedCapitalSecurityTransactions(companyId, 10000, 1);
                Assert.NotNull(issuances);
                Assert.True(issuances.Count > 0);

                var issued = issuances.Find(x => x.Id == transId);
                Assert.Equal(issue.CompanyId, issued.CompanyId);
                Assert.Equal(issue.IssueTypeCode, issued.IssueTypeCode);
                Assert.Equal(issue.CertificateNumber, issued.CertificateNumber);
                Assert.Equal(issue.IssueDate, issued.IssueDate);
                Assert.Equal(issue.Status, issued.Status);
                Assert.Equal(issue.SeedCapitalId, issued.SeedCapitalId);
            }
            finally
            {
                if (transId > 0)
                {
                    var entities = Database.EMS_SEEDCAPITAL_SEC_ISSUE.Where(x => x.ID == transId);
                    Database.EMS_SEEDCAPITAL_SEC_ISSUE.RemoveRange(entities);
                    Database.SaveChanges();
                }

                // fail test if transaction did not get created
                Assert.True(transId > 0);
            }
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void CreateSeedCapitalSecurityIssuanceTest()
        {
            int companyId = 154526; // CapCo Test Company
            var userId = 12345;
            var roleId = 22;  // stock option admin
            var eqhId = 2485865; // hank aaron

            int transId = 0;
            try
            {
                var issue = new SeedCapitalSecurityTransaction();
                issue.CompanyId = companyId;
                issue.IssueDate = new DateTime(2016, 1, 1);
                issue.DebtIssued = 100000M;
                issue.EquityHolderId = eqhId;
                issue.EquityHolder = new EquityHolder { Id = eqhId };
                issue.SeedCapitalId = SeedCapitalRepository.GetSeedCapital(companyId).First().Id;
                issue.IssueTypeCode = IssueType.ConvertibleDebtIssuance;
                issue.Status = SeedCapitalSecurityIssueStatus.Active;
                issue.ErrorInfo = "created seed capital issuance";

                var result = issue.Save(TransactionRepository, companyId, userId, roleId, TransactionValidationRepository);
                Assert.True(result.Successful);
                Assert.True(result.RecordsChanged > 0);
                transId = result.CreatedIds.First();
            }
            finally
            {
                if (transId > 0)
                {
                    var entities = Database.EMS_SEEDCAPITAL_SEC_ISSUE.Where(x => x.ID == transId);
                    Database.EMS_SEEDCAPITAL_SEC_ISSUE.RemoveRange(entities);
                    Database.SaveChanges();
                }
                // fail test if transaction did not get created
                Assert.True(transId > 0);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void UpdateSeedCapitalSecurityIssuanceTest()
        {
            int companyId = 154526; // CapCo Test Company
            var userId = 12345;
            var roleId = 22; // stock option admin
            var eqhId = 2485865; // hank aaron

            int transId = 0;
            try
            {
                var issue = new SeedCapitalSecurityTransaction();
                issue.CompanyId = companyId;
                issue.IssueDate = new DateTime(2016, 1, 1);
                issue.DebtIssued = 100000M;
                issue.EquityHolderId = eqhId;
                issue.EquityHolder = new EquityHolder {Id = eqhId, FirstName = "Hank", LastName = "Aaron", MiddleName = "H", OwnerName = ""};
                issue.SeedCapitalId = SeedCapitalRepository.GetSeedCapital(companyId).First().Id;
                issue.IssueTypeCode = IssueType.ConvertibleDebtIssuance;
                issue.Status = SeedCapitalSecurityIssueStatus.Active;
                issue.ErrorInfo = "created seed capital issuance";

                var result = issue.Save(TransactionRepository, companyId, userId, roleId,
                    TransactionValidationRepository);
                Assert.True(result.Successful);
                Assert.True(result.RecordsChanged > 0);
                transId = result.CreatedIds.First();


                issue = TransactionRepository.GetSeedCapitalSecurityTransaction(companyId, transId);
                // change issuance
                if (issue != null)
                {
                    issue.DebtIssued = 250000M;
                    issue.ErrorInfo = "changed seed capital issuance";

                    result = issue.Save(TransactionRepository, companyId, userId, roleId, TransactionValidationRepository);
                    Assert.True(result.Successful);
                    Assert.True(result.RecordsChanged > 0);

                    var reload = TransactionRepository.GetSeedCapitalSecurityTransaction(companyId, transId);
                    Assert.Equal(issue.CertificateNumber, reload.CertificateNumber);
                    Assert.Equal(issue.ErrorInfo, reload.ErrorInfo);
                    Assert.True(reload.ErrorInfo == "changed seed capital issuance");
                    Assert.Equal(issue.IssueDate, reload.IssueDate);
                    Assert.Equal(issue.EquityHolderId, reload.EquityHolderId);
                    Assert.Equal(issue.DebtIssued, reload.DebtIssued);
                    Assert.True(reload.DebtIssued == 250000M);
                }
            }
            finally
            {
                if (transId > 0)
                {
                    var entities = Database.EMS_SEEDCAPITAL_SEC_ISSUE.Where(x => x.ID == transId);
                    Database.EMS_SEEDCAPITAL_SEC_ISSUE.RemoveRange(entities);
                    Database.SaveChanges();
                }

                // fail test if transaction did not get created
                Assert.True(transId > 0);
            }
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetSeedCapitalSecurityTransactionsCountTest()
        {
            int companyId = 154526; // CapCo Test Company
            var userId = 12345;
            var roleId = 22; // stock option admin
            var eqhId = 2485865; // hank aaron

            int transId = 0;
            try
            {
                var issue = new SeedCapitalSecurityTransaction();
                issue.CompanyId = companyId;
                issue.IssueDate = new DateTime(2016, 1, 1);
                issue.DebtIssued = 100000M;
                issue.EquityHolderId = eqhId;
                issue.EquityHolder = new EquityHolder
                    {Id = eqhId, FirstName = "Hank", LastName = "Aaron", MiddleName = "H", OwnerName = ""};
                //get seedCapitalId
                issue.SeedCapitalId = SeedCapitalRepository.GetSeedCapital(companyId).First().Id;
                issue.IssueTypeCode = IssueType.ConvertibleDebtIssuance;
                issue.Status = SeedCapitalSecurityIssueStatus.Active;
                issue.ErrorInfo = "created seed capital issuance";

                var result = issue.Save(TransactionRepository, companyId, userId, roleId,
                    TransactionValidationRepository);
                Assert.True(result.Successful);
                Assert.True(result.RecordsChanged > 0);
                transId = result.CreatedIds.First();

                var expectedCount = Database.EMS_SEEDCAPITAL_SEC_ISSUE.Count(x => x.COMPANYID == companyId);
                var count = TransactionRepository.GetSeedCapitalSecurityTransactionsCount(companyId);

                Assert.Equal(expectedCount, count);
            }
            finally
            {
                if (transId > 0)
                {
                    var entities = Database.EMS_SEEDCAPITAL_SEC_ISSUE.Where(x => x.ID == transId);
                    Database.EMS_SEEDCAPITAL_SEC_ISSUE.RemoveRange(entities);
                    Database.SaveChanges();
                }

                // fail test if transaction did not get created
                Assert.True(transId > 0);
            }
        }

        #endregion seed capital

        #region Long Shares
        [Fact(Skip = "DevTest")]
        [Trait("TestCategory", "DevTest")]
        public void RecalcCreatedLot()
        {
            int rsId = 6784359;
            int companyId = 108791;
            int userId = 4032838;

            var newTaxDto = new SimpleNewTaxForEventDTO
            {
                IsRate = false,
                RateOrAmount = 2000,
                TaxItemName = "FICA",
                TaxItemCode = "FICA"
            };

            //var result = TransactionRepository.AddTaxItemToRSEvent(companyId, rsId, userId,
            //   newTaxDto.IsRate, newTaxDto.RateOrAmount, newTaxDto.TaxItemName, newTaxDto.AnnualSalaryLimit, newTaxDto.Id, newTaxDto.TaxItemCode);

            TransactionRepository.ReloadTaxesForRSEvent(companyId, rsId, userId);
        }
        #endregion
    }
}
