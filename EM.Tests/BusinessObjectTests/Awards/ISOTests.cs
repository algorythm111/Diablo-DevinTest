using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Validation;
using EM.BusinessLogic.Transactions;
using EM.BusinessLogic.Transactions.Enums;
using EM.Entities.Repositories;
using EM.Tests.Helpers;
using Xunit;

namespace EM.Tests.BusinessObjectTests.Awards
{
    public class ISOTests : BaseTest
    {
        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void CreateISOTest()
        {
            var gen = new AwardDataGenerator();
            var uid = "#isodummy#";
            int companyId = 106371; // ABCC
            int equityHolderId = 2485865; // hank aaron
            int userId = SessionScaffolder.GetUserId("ENGR");


            // ISO's are special, compared to NQSO/SAR
            var baseAward = new ISO();
            baseAward.TaxAsNQSO = true;
            var award = (ISO)gen.CreateDummyOption(equityHolderId, companyId, uid, baseAward);

            try
            {
                var result = award.Save(AwardRepository, AwardValidationRepository, PlanRepository, userId, companyId);
                Assert.Equal(true, result.Successful);


                var reload = (ISO)AwardRepository.GetStockOption(companyId, result.CreatedIds.First());
                Assert.Equal(award.GrantPrice, reload.GrantPrice);
                Assert.Equal(award.GrantStatus, reload.GrantStatus);
                Assert.Equal(award.OptionExpirationDate, reload.OptionExpirationDate);
                Assert.Equal(award.SharesGranted, reload.SharesGranted);
                Assert.Equal(award.AccountingCreateDate, reload.AccountingCreateDate);
                Assert.Equal(award.AwardNumber, reload.AwardNumber);
                Assert.Equal(award.AwardType, reload.AwardType);
                Assert.Equal(award.CancelledShares, reload.CancelledShares);
                Assert.Equal(award.EquityHolder.Id, reload.EquityHolder.Id);
                Assert.Equal(award.GrantDate, reload.GrantDate);
                Assert.Equal(award.LinkedCancelledGrantId, reload.LinkedCancelledGrantId);
                Assert.Equal(award.LinkedReGrantId, reload.LinkedReGrantId);
                Assert.Equal(award.PlanId, reload.PlanId);
                Assert.Equal(award.SharesGranted, reload.ShareBalance); // not identical fields on purpose
                Assert.NotEqual(0, reload.VestingScheduleId);
                Assert.Equal(award.VestingStartDate, reload.VestingStartDate);
                Assert.Equal(award.VestingStopDate, reload.VestingStopDate);
                Assert.Equal(award.VestingTemplateId, reload.VestingTemplateId);
                Assert.Equal(true,reload.TaxAsNQSO);


            }
            finally
            {
                gen.CleanupCreatedAwards(companyId,equityHolderId,uid,Database);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void DeleteISODDTest()
        {
            var gen = new AwardDataGenerator();
            var uid = "#isodummy#";
            int companyId = 106371; // ABCC
            int equityHolderId = 2485865; // hank aaron
            int userId = SessionScaffolder.GetUserId("ENGR");

            var isodd = new ISODisqualifyingDisposition();
            isodd.ClientDispositionNumber = "foo";
            isodd.MarketPriceOnDispositionDate = 5;
            isodd.Source = DispositionSource.Gift;
            isodd.TransactionAmount = 9;
            isodd.ExerciseDate = new DateTime(2016, 1, 1);
            isodd.FairMarketValueOnExercise = 7;
            isodd.SharesDisposed = 1;
            isodd.DispositionNumber = 1;

            var baseAward = new ISO();
            var award = (ISO)gen.CreateDummyOption(equityHolderId, companyId, uid, baseAward);
            isodd.DispositionDate = award.GrantDate.AddDays(30);

            try
            {
                var result = award.Save(AwardRepository, AwardValidationRepository, PlanRepository, userId, companyId);
                Assert.Equal(true, result.Successful);
                var id = result.CreatedIds.First();
                var reload = (ISO)AwardRepository.GetStockOption(companyId, id);

                result = reload.AddDisqualifyingDisposition(isodd, companyId, userId, AwardRepository);
                Assert.Equal(true, result.Successful);

                var dd = AwardRepository.GetISODisqualifyingDispositions(companyId, id);

                result = reload.DeleteDisqualifyingDisposition(dd.First().Id, companyId, AwardRepository);
                Assert.Equal(true, result.Successful);

                var ddReload = AwardRepository.GetISODisqualifyingDispositions(companyId, id);

                Assert.Equal(0, ddReload.Count);
            }
            finally
            {
                gen.CleanupCreatedAwards(companyId, equityHolderId, uid, Database);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void CreateISODDTest()
        {
            var gen = new AwardDataGenerator();
            var uid = "#isodummy#";
            int companyId = 106371; // ABCC
            int equityHolderId = 2485865; // hank aaron
            int userId = SessionScaffolder.GetUserId("ENGR");

            var isodd = new ISODisqualifyingDisposition();
            isodd.ClientDispositionNumber = "foo";
            isodd.MarketPriceOnDispositionDate = 5;
            isodd.Source = DispositionSource.Gift;
            isodd.TransactionAmount = 9;
            isodd.ExerciseDate = new DateTime(2016,1,1);
            isodd.FairMarketValueOnExercise = 7;
            isodd.SharesDisposed = 1;

            var baseAward = new ISO();
            var award = (ISO)gen.CreateDummyOption(equityHolderId, companyId, uid, baseAward);
            isodd.DispositionDate = award.GrantDate.AddDays(30);

            try
            {
                var result = award.Save(AwardRepository, AwardValidationRepository, PlanRepository, userId, companyId);
                Assert.Equal(true, result.Successful);
                var id = result.CreatedIds.First();
                var reload = (ISO)AwardRepository.GetStockOption(companyId, id);

                result = reload.AddDisqualifyingDisposition(isodd, companyId, userId, AwardRepository);
                Assert.Equal(true,result.Successful);

                var dd = AwardRepository.GetISODisqualifyingDispositions(companyId, id);
                Assert.Equal(1,dd.Count);
                Assert.NotEqual(isodd.ClientDispositionNumber, dd.First().ClientDispositionNumber);
                Assert.Equal(isodd.MarketPriceOnDispositionDate, dd.First().MarketPriceOnDispositionDate);
                Assert.Equal(isodd.Source, dd.First().Source);
                Assert.Equal(isodd.TransactionAmount, dd.First().TransactionAmount);
                Assert.Equal(null, dd.First().ExerciseDate); // null since not linked to a real exercise
                Assert.Equal(0, dd.First().FairMarketValueOnExercise); // 0 since not linked to a real exercise
                Assert.Equal(isodd.SharesDisposed, dd.First().SharesDisposed);
                Assert.NotEqual(0, dd.First().DispositionNumber);

            }
            finally
            {
                gen.CleanupCreatedAwards(companyId, equityHolderId, uid, Database);
            }
            
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void UpdateISODDTest()
        {
            var gen = new AwardDataGenerator();
            var uid = "#isodummy#";
            int companyId = 106371; // ABCC
            int equityHolderId = 2485865; // hank aaron
            int userId = SessionScaffolder.GetUserId("ENGR");

            var isodd = new ISODisqualifyingDisposition();
            isodd.ClientDispositionNumber = "foo";
            isodd.MarketPriceOnDispositionDate = 5;
            isodd.Source = DispositionSource.Gift;
            isodd.TransactionAmount = 9;
            isodd.ExerciseDate = new DateTime(2016, 1, 1);
            isodd.FairMarketValueOnExercise = 7;
            isodd.SharesDisposed = 1;

            var baseAward = new ISO();
            var award = (ISO)gen.CreateDummyOption(equityHolderId, companyId, uid, baseAward);
            isodd.DispositionDate = award.GrantDate.AddDays(30);

            try
            {
                var result = award.Save(AwardRepository, AwardValidationRepository, PlanRepository, userId, companyId);
                Assert.Equal(true, result.Successful);
                var id = result.CreatedIds.First();
                var reload = (ISO)AwardRepository.GetStockOption(companyId, id);

                result = reload.AddDisqualifyingDisposition(isodd, companyId, userId, AwardRepository);
                Assert.Equal(true, result.Successful);

                var dd = AwardRepository.GetISODisqualifyingDispositions(companyId, id);
                Assert.Equal(1, dd.Count);
                var isoddreload = dd.First();

                isoddreload.SharesDisposed = 2;
                isoddreload.Source = DispositionSource.AtExerciseSDS;
                isoddreload.MarketPriceOnDispositionDate = 6;
                isoddreload.TransactionAmount = 10;

                result = reload.UpdateDisqualifyingDisposition(isoddreload.Id, isoddreload, companyId, userId,
                    AwardRepository);
                Assert.Equal(true, result.Successful);
                var ddreload = AwardRepository.GetISODisqualifyingDispositions(companyId, id);
                Assert.Equal(1, dd.Count);


                Assert.Equal(isoddreload.ClientDispositionNumber, ddreload.First().ClientDispositionNumber);
                Assert.Equal(isoddreload.MarketPriceOnDispositionDate, ddreload.First().MarketPriceOnDispositionDate);
                Assert.Equal(isoddreload.Source, ddreload.First().Source);
                Assert.Equal(isoddreload.TransactionAmount, ddreload.First().TransactionAmount);
                Assert.Equal(null, ddreload.First().ExerciseDate); // null since not linked to a real exercise
                Assert.Equal(0, ddreload.First().FairMarketValueOnExercise); // 0 since not linked to a real exercise
                Assert.Equal(isoddreload.SharesDisposed, ddreload.First().SharesDisposed);
                Assert.Equal(isoddreload.DispositionNumber, ddreload.First().DispositionNumber);

            }
            finally
            {
                gen.CleanupCreatedAwards(companyId, equityHolderId, uid, Database);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void ISOValidationTest()
        {
            var gen = new AwardDataGenerator();
            var uid = "#valdummy#";
            int equityHolderId = 1397756; // james cahill
            int companyId = 106371; // abcc
            int userId = SessionScaffolder.GetUserId("ENGR");

            var baseAward = new ISO();
            var award = (ISO)gen.CreateDummyOption(equityHolderId, companyId, uid, baseAward);
            var validator = new ISOValidator(AwardValidationRepository);

            try
            {
                // validate pre-save
                var result = validator.Validate(award);
                Assert.Equal(true, result.IsValid);

                // validate post-save
                var save = award.Save(AwardRepository, AwardValidationRepository, PlanRepository, userId, companyId);
                Assert.Equal(true, save.Successful);
                var id = save.CreatedIds.First();

                var reload = (ISO)AwardRepository.GetStockOption(companyId, id);
                result = validator.Validate(reload);
                Assert.Equal(true, result.IsValid);
            }
            finally
            {
                gen.CleanupCreatedAwards(companyId, equityHolderId, uid, Database);
            }

        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void ISOValidationNonEmployeeTest()
        {
            var gen = new AwardDataGenerator();
            var uid = "#valdummy#";
            int equityHolderId = 3522693; // henry moneybags, a non-employee
            int companyId = 106371; // abcc
            var baseAward = new ISO();
            var award = (ISO)gen.CreateDummyOption(equityHolderId, companyId, uid, baseAward);
            award.CompanyId = companyId;

            try
            {
                var validator = new ISOValidator(AwardValidationRepository);
                var result = validator.Validate(award);
                Assert.Equal(false, result.IsValid);
                Assert.Equal(1, result.Errors.Count);
                Assert.Equal("ISO cannot be granted to a non-employee", result.Errors[0].ErrorMessage);
            }
            finally
            {
                gen.CleanupCreatedAwards(companyId, equityHolderId, uid, Database);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void ISOValidation100KRuleTest()
        {
            var gen = new AwardDataGenerator();
            var uid = "#valdummy#";
            int equityHolderId = 2485865; // hank aaron
            int companyId = 106371; // abcc
            var baseAward = new ISO();
            int userId = SessionScaffolder.GetUserId("ENGR");

            var award = (ISO)gen.CreateDummyOption(equityHolderId, companyId, uid, baseAward);
            award.CompanyId = companyId;

            // bad data to trigger ISO limit
            award.SharesGranted = 200000;

            try
            {
                var validator = new ISOValidator(AwardValidationRepository);
                var result = validator.Validate(award);
                Assert.Equal(true, result.IsValid);

                // validate post-save
                var save = award.Save(AwardRepository, AwardValidationRepository, PlanRepository, userId, companyId);
                Assert.Equal(true, save.Successful);
                var id = save.CreatedIds.First();

                var reload = (ISO)AwardRepository.GetStockOption(companyId, id);
                result = validator.Validate(reload);
                Assert.Equal(false, result.IsValid);
                Assert.Equal("Some or all shares must be converted to NQSOs per IRS rule 422(d)", result.Errors[0].ErrorMessage);
                // the above error is OK, as ISO's will rebalance themselves
            }
            finally
            {
                gen.CleanupCreatedAwards(companyId, equityHolderId, uid, Database);
            }
        }
    }
}
