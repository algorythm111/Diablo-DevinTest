using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Awards.Validation;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Equityholders.Enums;
using Xunit;

namespace EM.Tests.BusinessObjectTests.Awards
{
    public class RestrictedAwardTests : BaseTest
    {
        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void DeletePerformanceRSTest()
        {
            var gen = new AwardDataGenerator();
            var uid = "#perfrsdelete#";
            int companyId = 106371; // ABCC
            int equityHolderId = 2485865; // hank aaron
            int userId = SessionScaffolder.GetUserId("ENGR");
            var baseAward = new RSU();
            var award = (RSU)gen.CreateDummyRestrictedAward(equityHolderId, companyId,uid, baseAward);

            try
            {
                var result = award.Save(AwardRepository, AwardValidationRepository, PlanRepository, userId, companyId);
                Assert.Equal(true, result.Successful);
                int id = result.CreatedIds.First();
                var reload = (RSU)AwardRepository.GetRestrictedAward(companyId, id);

                result = reload.Delete(AwardRepository, companyId, userId);
                Assert.Equal(true, result.Successful);

                var records = Database.EMS_RS_AWARDS.Count(x => x.RSAWARDID == id);
                Assert.Equal(0, records);
            }
            finally
            {
                gen.CleanupCreatedAwards(companyId, equityHolderId, uid, Database);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void ValidationAwardStatusTest()
        {
            int equityHolderId = 2485865; // hank aaron

            var award = new RSU();
            award.Id = 0;
            award.GrantStatus = GrantStatus.Active;
            award.CompanyId = 106371; // abcc
            award.AccountingCreateDate = new DateTime(2010, 1, 1);
            award.GrantDate = new DateTime(2010, 1, 1);
            award.SharesGranted = 10;
            award.MarketPriceAtAward = 1;
            award.PlanId = 72716; // rsa reg
            award.VestingTemplateId = 5; // fake
            award.VestingStartDate = award.GrantDate;
            award.EquityHolder = new EquityHolder
            {
                Id = equityHolderId,
                EquityHolderCompanyInfo =
                    new EquityHolderCompanyInfo
                    {
                        Relationship = EquityHolderRelationship.Employee,
                        HireDate = new DateTime(2005, 1, 1),
                        TerminationDate = new DateTime(2015, 1, 1)
                    }
            };


            var validator = new RestrictedAwardValidator<RSU>(AwardValidationRepository);

            var result = validator.Validate(award);
            Assert.False(result.IsValid);
            Assert.Equal(1, result.Errors.Count);
            Assert.Equal("New grants must initialize to a pending status", result.Errors[0].ErrorMessage);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void ValidationHighPriceTest()
        {
            int equityHolderId = 2485865; // hank aaron

            var award = new RSU();
            award.GrantStatus = GrantStatus.Pending;
            award.Id = 0;
            award.CompanyId = 106371; // abcc
            award.AccountingCreateDate = new DateTime(2010, 1, 1);
            award.GrantDate = new DateTime(2010, 1, 1);
            award.SharesGranted = 10;
            award.MarketPriceAtAward = 99999999999;
            award.PlanId = 72716; // rsa reg
            award.VestingTemplateId = 5; // fake
            award.VestingStartDate = award.GrantDate;
            award.EquityHolder = new EquityHolder
            {
                Id = equityHolderId,
                EquityHolderCompanyInfo =
                    new EquityHolderCompanyInfo
                    {
                        Relationship = EquityHolderRelationship.Employee,
                        HireDate = new DateTime(2005, 1, 1),
                        TerminationDate = new DateTime(2015, 1, 1)
                    }
            };


            var validator = new RestrictedAwardValidator<RSU>(AwardValidationRepository);

            var result = validator.Validate(award);
            Assert.False(result.IsValid);
            Assert.Equal(1, result.Errors.Count);
            Assert.Equal("'Market Price At Award' must be less than '999999'.", result.Errors[0].ErrorMessage);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void ValidationLowPriceTest()
        {
            int equityHolderId = 2485865; // hank aaron

            var award = new RSU();
            award.GrantStatus = GrantStatus.Pending;
            award.Id = 0;
            award.CompanyId = 106371; // abcc
            award.AccountingCreateDate = new DateTime(2010, 1, 1);
            award.GrantDate = new DateTime(2010, 1, 1);
            award.SharesGranted = 10;
            award.MarketPriceAtAward = 0;
            award.PlanId = 72716; // rsa reg
            award.VestingTemplateId = 5; // fake
            award.VestingStartDate = award.GrantDate;
            award.EquityHolder = new EquityHolder
            {
                Id = equityHolderId,
                EquityHolderCompanyInfo =
                    new EquityHolderCompanyInfo
                    {
                        Relationship = EquityHolderRelationship.Employee,
                        HireDate = new DateTime(2005, 1, 1),
                        TerminationDate = new DateTime(2015, 1, 1)
                    }
            };


            var validator = new RestrictedAwardValidator<RSU>(AwardValidationRepository);

            var result = validator.Validate(award);
            Assert.False(result.IsValid);
            Assert.Equal(1, result.Errors.Count);
            Assert.Equal("'Market Price At Award' must be greater than '0'.", result.Errors[0].ErrorMessage);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void ValidationReserveSharesTest()
        {
            int equityHolderId = 2485865; // hank aaron

            var award = new RSU();
            award.GrantStatus = GrantStatus.Pending;
            award.Id = 0;
            award.CompanyId = 106371; // abcc
            award.AccountingCreateDate = new DateTime(2010, 1, 1);
            award.GrantDate = new DateTime(2010, 1, 1);
            award.SharesGranted = 999999999;
            award.MarketPriceAtAward = 1;
            award.PlanId = 72716; // rsa reg
            award.VestingTemplateId = 5; // fake
            award.VestingStartDate = award.GrantDate;
            award.EquityHolder = new EquityHolder
            {
                Id = equityHolderId,
                EquityHolderCompanyInfo =
                    new EquityHolderCompanyInfo
                    {
                        Relationship = EquityHolderRelationship.Employee,
                        HireDate = new DateTime(2005, 1, 1),
                        TerminationDate = new DateTime(2015, 1, 1)
                    }
            };


            var validator = new RestrictedAwardValidator<RSU>(AwardValidationRepository);

            var result = validator.Validate(award);
            Assert.False(result.IsValid);
            Assert.Equal(1, result.Errors.Count);
            Assert.Equal("Insufficient reserve shares", result.Errors[0].ErrorMessage);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void ValidationReleaseDateTest()
        {
            int equityHolderId = 2485865; // hank aaron

            var award = new RSU();
            award.GrantStatus = GrantStatus.Pending;
            award.Id = 0;
            award.CompanyId = 106371; // abcc
            award.AccountingCreateDate = new DateTime(2010, 1, 1);
            award.GrantDate = new DateTime(2010, 1, 1);
            award.SharesGranted = 10;
            award.MarketPriceAtAward = 1;
            award.PlanId = 72716; // rsa reg
            award.VestingTemplateId = 5; // fake
            award.VestingStartDate = award.GrantDate;
            award.ReleaseDate = award.VestingStartDate.AddDays(-30);
            award.EquityHolder = new EquityHolder
            {
                Id = equityHolderId,
                EquityHolderCompanyInfo =
                    new EquityHolderCompanyInfo
                    {
                        Relationship = EquityHolderRelationship.Employee,
                        HireDate = new DateTime(2005, 1, 1),
                        TerminationDate = new DateTime(2015, 1, 1)
                    }
            };


            var validator = new RestrictedAwardValidator<RSU>(AwardValidationRepository);

            var result = validator.Validate(award);
            Assert.False(result.IsValid);
            Assert.Equal(1, result.Errors.Count);
            Assert.Equal("Release Date cannot be earlier than Vesting Start Date", result.Errors[0].ErrorMessage);
        }

    }
}
