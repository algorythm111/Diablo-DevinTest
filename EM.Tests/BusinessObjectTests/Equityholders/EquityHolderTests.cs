using System;
using System.Data.Entity;
using System.Linq;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Equityholders.Enums;
using EM.Entities.Repositories;
using Xunit;

namespace EM.Tests.BusinessObjectTests.Equityholders
{
    public class EquityHolderTests : BaseTest
    {

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void DisplayNameWithOwnerTest()
        {
            var eqh = new EquityHolder();
            eqh.FirstName = "foo";
            eqh.LastName = "bar";
            eqh.MiddleName = "t";
            eqh.OwnerName = "baz";

            Assert.Equal("baz",eqh.DisplayName);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void DisplayNameNoOwnerTest()
        {
            var eqh = new EquityHolder();
            eqh.FirstName = "foo";
            eqh.LastName = "bar";
            eqh.MiddleName = "t";
            eqh.OwnerName = "";

            Assert.Equal("bar, foo t", eqh.DisplayName);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void DisplayNameOfNothingTest()
        {
            var eqh = new EquityHolder();
            eqh.FirstName = "";
            eqh.LastName = "";
            eqh.MiddleName = "";
            eqh.OwnerName = "";

            Assert.Equal("N/A", eqh.DisplayName);
        }


        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void TerminateTest()
        {
            var gen = new EquityholderDataGenerator();
            int companyId = 106371; // abcc
            var asOf = new DateTime(2020, 1, 1);
            int userId = SessionScaffolder.GetUserId("ENGR");
            int equityHolderId = 0;
            string testinglastName = "About to be canned";
            var originalModel = gen.GenerateEquityHolder(testinglastName,asOf);
            var newModel = gen.GenerateUpdatedEquityHolder(testinglastName,asOf.AddYears(1));
            newModel.EquityHolderCompanyInfo.TerminationType = "Termination Due to Death";
            newModel.EquityHolderCompanyInfo.TerminationDate = newModel.AsOfDate;
            newModel.EquityHolderCompanyInfo.Status = EquityHolderStatus.Terminated;
            newModel.EquityHolderCompanyInfo.TerminationDateAsOf = newModel.AsOfDate;
            newModel.EquityHolderCompanyInfo.TerminationTypeAsOf = newModel.AsOfDate;
            newModel.EquityHolderCompanyInfo.StatusAsOf = newModel.AsOfDate;

            try
            {

                var result = originalModel.Save(EquityHolderRepository, AwardRepository, EquityHolderValidationRepository, AccountingRepository, FeatureRepository, userId, companyId);
                int newId = result.CreatedIds.First();
                newModel.Id = newId;
                result = newModel.Save(EquityHolderRepository, AwardRepository, EquityHolderValidationRepository, AccountingRepository, FeatureRepository, userId, companyId);
                equityHolderId = result.CreatedIds.First();
                Assert.Equal(newId, equityHolderId);
                Assert.True(result.Successful);

                // reload the entity to make sure all is well
                var reloaded = EquityHolderRepository.FindById(equityHolderId, companyId, newModel.AsOfDate);

                Assert.Equal("Termination Due to Death", reloaded.EquityHolderCompanyInfo.TerminationType);
                Assert.Equal(newModel.AsOfDate, reloaded.EquityHolderCompanyInfo.TerminationDate);
                Assert.Equal(EquityHolderStatus.Terminated, reloaded.EquityHolderCompanyInfo.Status);
            }
            finally
            {
                EquityHolderRepository.DeleteEquityHolder(equityHolderId, companyId);
            }

        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void UnterminateTest()
        {
            var gen = new EquityholderDataGenerator();
            int companyId = 106371; // abcc
            int userId = SessionScaffolder.GetUserId("ENGR");
            int equityHolderId = 0;
            var asOf = new DateTime(2020, 1, 1);
            string testinglastName = "About to be canned";
            var originalModel = gen.GenerateEquityHolder(testinglastName,asOf);
            var termModel = gen.GenerateUpdatedEquityHolder(testinglastName,asOf.AddYears(1));
            var rehiredModel = gen.GenerateEquityHolder(testinglastName, asOf.AddYears(2));
            termModel.EquityHolderCompanyInfo.TerminationType = "Termination Due to Death";
            termModel.EquityHolderCompanyInfo.TerminationDate = termModel.AsOfDate;
            termModel.EquityHolderCompanyInfo.Status = EquityHolderStatus.Terminated;
            termModel.EquityHolderCompanyInfo.TerminationDateAsOf = termModel.AsOfDate;
            termModel.EquityHolderCompanyInfo.TerminationTypeAsOf = termModel.AsOfDate;
            termModel.EquityHolderCompanyInfo.StatusAsOf = termModel.AsOfDate;

            
            try
            {
                // create the new person
                var result = originalModel.Save(EquityHolderRepository, AwardRepository, EquityHolderValidationRepository, AccountingRepository, FeatureRepository,  userId, companyId);
                Assert.True(result.Successful);
                equityHolderId = result.CreatedIds.First();
                termModel.Id = equityHolderId;
                // term them
                result = termModel.Save(EquityHolderRepository, AwardRepository, EquityHolderValidationRepository, AccountingRepository, FeatureRepository, userId, companyId);
                Assert.True(result.Successful);
                rehiredModel.Id = equityHolderId;
                // rehire them
                result = rehiredModel.Save(EquityHolderRepository, AwardRepository, EquityHolderValidationRepository, AccountingRepository, FeatureRepository, userId, companyId);
                Assert.True(result.Successful);

                // reload the entity to make sure all is well
                var reloaded = EquityHolderRepository.FindById(equityHolderId, companyId, rehiredModel.AsOfDate);

                Assert.Equal(originalModel.EquityHolderCompanyInfo.TerminationType, reloaded.EquityHolderCompanyInfo.TerminationType);
                Assert.Equal(originalModel.EquityHolderCompanyInfo.TerminationDate, reloaded.EquityHolderCompanyInfo.TerminationDate);
                Assert.Equal(originalModel.EquityHolderCompanyInfo.Status, reloaded.EquityHolderCompanyInfo.Status);
            }
            finally
            {
                EquityHolderRepository.DeleteEquityHolder(equityHolderId, companyId);
            }

        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void TermUntermTermUntermTest()
        {
            var gen = new EquityholderDataGenerator();
            int companyId = 106371; // abcc
            int userId = SessionScaffolder.GetUserId("ENGR");
            int equityHolderId = 0;
            var asOf = new DateTime(2020, 1, 1);
            string testinglastName = "About to be canned";
            var originalModel = gen.GenerateEquityHolder(testinglastName, asOf);
            var termModel = gen.GenerateUpdatedEquityHolder(testinglastName, asOf.AddYears(1));
            var rehiredModel = gen.GenerateEquityHolder(testinglastName, asOf.AddYears(2));
            var termedAgainModel = gen.GenerateUpdatedEquityHolder(testinglastName, asOf.AddYears(3));
            var raisedFromTheDeadModel = gen.GenerateEquityHolder(testinglastName, asOf.AddYears(4));

            termModel.EquityHolderCompanyInfo.TerminationType = "Termination Due to Death";
            termModel.EquityHolderCompanyInfo.TerminationDate = termModel.AsOfDate;
            termModel.EquityHolderCompanyInfo.Status = EquityHolderStatus.Terminated;
            termModel.EquityHolderCompanyInfo.TerminationDateAsOf = termModel.AsOfDate;
            termModel.EquityHolderCompanyInfo.TerminationTypeAsOf = termModel.AsOfDate;
            termModel.EquityHolderCompanyInfo.StatusAsOf = termModel.AsOfDate;

            termedAgainModel.EquityHolderCompanyInfo.TerminationType = "Termination Due to Death";
            termedAgainModel.EquityHolderCompanyInfo.TerminationDate = termedAgainModel.AsOfDate;
            termedAgainModel.EquityHolderCompanyInfo.Status = EquityHolderStatus.Terminated;
            termedAgainModel.EquityHolderCompanyInfo.TerminationDateAsOf = termedAgainModel.AsOfDate;
            termedAgainModel.EquityHolderCompanyInfo.TerminationTypeAsOf = termedAgainModel.AsOfDate;
            termedAgainModel.EquityHolderCompanyInfo.StatusAsOf = termedAgainModel.AsOfDate;

            try
            {
                // create the new person
                var result = originalModel.Save(EquityHolderRepository, AwardRepository, EquityHolderValidationRepository, AccountingRepository, FeatureRepository, userId, companyId);
                Assert.True(result.Successful);
                equityHolderId = result.CreatedIds.First();
                termModel.Id = equityHolderId;
                rehiredModel.Id = equityHolderId;
                termedAgainModel.Id = equityHolderId;
                raisedFromTheDeadModel.Id = equityHolderId;

                // term them
                result = termModel.Save(EquityHolderRepository, AwardRepository, EquityHolderValidationRepository, AccountingRepository, FeatureRepository, userId, companyId);
                Assert.True(result.Successful);
                // rehire them
                result = rehiredModel.Save(EquityHolderRepository, AwardRepository, EquityHolderValidationRepository, AccountingRepository, FeatureRepository, userId, companyId);
                Assert.True(result.Successful);
                // term them again!
                result = termedAgainModel.Save(EquityHolderRepository, AwardRepository, EquityHolderValidationRepository, AccountingRepository, FeatureRepository, userId, companyId);
                Assert.True(result.Successful);
                // bring them back again!
                result = raisedFromTheDeadModel.Save(EquityHolderRepository, AwardRepository, EquityHolderValidationRepository, AccountingRepository, FeatureRepository, userId, companyId);
                Assert.True(result.Successful);

                // reload the entity to make sure all is well
                var reloaded = EquityHolderRepository.FindById(equityHolderId, companyId, raisedFromTheDeadModel.AsOfDate);

                Assert.Equal(originalModel.EquityHolderCompanyInfo.TerminationType, reloaded.EquityHolderCompanyInfo.TerminationType);
                Assert.Equal(originalModel.EquityHolderCompanyInfo.TerminationDate, reloaded.EquityHolderCompanyInfo.TerminationDate);
                Assert.Equal(originalModel.EquityHolderCompanyInfo.Status, reloaded.EquityHolderCompanyInfo.Status);
            }
            finally
            {
                EquityHolderRepository.DeleteEquityHolder(equityHolderId, companyId);
            }
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void GetUniqueAsOfDates_UniqueDates()
        {
            var validDate1 = new DateTime(2020, 1, 1);
            var validDate2 = new DateTime(2020, 2, 3);
            var invalidDate = new DateTime(1776, 7, 4); // Murica!

            var eqHolder = new EquityHolder
            {
                EquityHolderInfo = new EquityHolderInfo()
                {
                    AnnualSalaryAsOf = validDate1,
                    Is10b51AsOf = validDate2,
                    HomeCountryAsOf = invalidDate
                },
                EquityHolderCompanyInfo = new EquityHolderCompanyInfo()
                {
                    StatusAsOf = validDate1,
                    RelationshipAsOf = validDate2,
                    TerminationTypeAsOf = invalidDate
                }
            };

            var actual = eqHolder.GetUniqueAsOfDates();

            Assert.Equal(2, actual.Count);
            Assert.Contains(validDate1, actual);
            Assert.Contains(validDate2, actual);
            Assert.DoesNotContain(invalidDate, actual);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void GetUniqueAsOfDates_Empty()
        {
            var eqHolder = new EquityHolder
            {
                EquityHolderInfo = new EquityHolderInfo(),
                EquityHolderCompanyInfo = new EquityHolderCompanyInfo()
            };

            var actual = eqHolder.GetUniqueAsOfDates();

            Assert.Single(actual);
            Assert.Equal(DateTime.Today, actual[0]);
        }

        //[Fact]
        //public void GetORacleSpTest()
        //{
        //    var result = EquityHolderRepository.GetTest(3);
        //    Assert.NotNull(result);
        //}

    }
}
