using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Awards.Validation;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Equityholders.Enums;
using EM.Entities.Repositories;
using EM.Entities.Repositories.Validation;
using EM.Tests.Helpers;
using Xunit;

namespace EM.Tests.BusinessObjectTests.Awards
{
    public class StockOptionTests : BaseTest
    {

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void DeleteOptionTest()
        {
            var gen = new AwardDataGenerator();
            var uid = "#optdeletedummy#";
            int companyId = 106371; // ABCC
            int equityHolderId = 2485865; // hank aaron
            int userId = SessionScaffolder.GetUserId("ENGR");
            var baseAward = new ISO();
            var award = (ISO)gen.CreateDummyOption(equityHolderId, companyId, uid, baseAward);

            try
            {
                var result = award.Save(AwardRepository, AwardValidationRepository, PlanRepository, userId, companyId);
                Assert.Equal(true, result.Successful);
                int id = result.CreatedIds.First();
                var reload = (ISO)AwardRepository.GetStockOption(companyId, id);

                result = reload.Delete(AwardRepository, companyId, userId);
                Assert.Equal(true, result.Successful);

                var records = Database.BS__EMS_OPTION_GRANTS.Count(x => x.GRANTID == id);
                Assert.Equal(0, records);
            }
            finally
            {
                gen.CleanupCreatedAwards(companyId, equityHolderId, uid, Database);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void ValidationSharesGrantedHighTest()
        {
            int equityHolderId = 2485865; // hank aaron

            var award = new NQSO();
            award.Id = 0;
            award.CompanyId = 106371; // abcc
            award.AccountingCreateDate = new DateTime(2010, 1, 1);
            award.GrantDate = new DateTime(2010, 1, 1);
            award.SharesGranted = 999999999999999999;
            award.PlanId = 72716; // rsa reg
            award.VestingTemplateId = 5; // fake
            award.VestingStartDate = award.GrantDate;
            award.OptionExpirationDate = award.GrantDate.AddYears(10);
            award.GrantPrice = 1;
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


            var validator = new StockOptionValidator<NQSO>(AwardValidationRepository);

            var result = validator.Validate(award);
            Assert.False(result.IsValid);
            Assert.Equal(2, result.Errors.Count);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void ValidationSharesGrantedLowTest()
        {
            int equityHolderId = 2485865; // hank aaron

            var award = new NQSO();
            award.Id = 0;
            award.CompanyId = 106371; // abcc
            award.AccountingCreateDate = new DateTime(2010, 1, 1);
            award.GrantDate = new DateTime(2010, 1, 1);
            award.SharesGranted = 0;
            award.PlanId = 72716; // rsa reg
            award.VestingTemplateId = 5; // fake
            award.VestingStartDate = award.GrantDate;
            award.OptionExpirationDate = award.GrantDate.AddYears(10);
            award.GrantPrice = 1;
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


            var validator = new StockOptionValidator<NQSO>(AwardValidationRepository);

            var result = validator.Validate(award);
            Assert.False(result.IsValid);
            Assert.Equal(1, result.Errors.Count);
            Assert.Equal("'Shares Granted' must be greater than '0'.", result.Errors[0].ErrorMessage);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void ValidationOptionExpirationDateTest()
        {
            int equityHolderId = 2485865; // hank aaron

            var award = new NQSO();
            award.Id = 0;
            award.CompanyId = 106371; // abcc
            award.AccountingCreateDate = new DateTime(2010, 1, 1);
            award.GrantDate = new DateTime(2010, 1, 1);
            award.SharesGranted = 10;
            award.PlanId = 72716; // rsa reg
            award.VestingTemplateId = 5; // fake
            award.VestingStartDate = award.GrantDate;
            //award.OptionExpirationDate = award.GrantDate.AddYears(10);
            award.GrantPrice = 1;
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


            var validator = new StockOptionValidator<NQSO>(AwardValidationRepository);

            var result = validator.Validate(award);
            Assert.False(result.IsValid);
            Assert.Equal(1, result.Errors.Count);
            Assert.Equal("'Option Expiration Date' should not be empty.", result.Errors[0].ErrorMessage);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void ValidationReserveSharesTest()
        {
            int equityHolderId = 2485865; // hank aaron

            var award = new NQSO();
            award.Id = 0;
            award.CompanyId = 106371; // abcc
            award.AccountingCreateDate = new DateTime(2010, 1, 1);
            award.GrantDate = new DateTime(2010, 1, 1);
            award.SharesGranted = 999999999999;
            award.PlanId = 72716; // rsa reg
            award.VestingTemplateId = 5; // fake
            award.VestingStartDate = award.GrantDate;
            award.OptionExpirationDate = award.GrantDate.AddYears(10);
            award.GrantPrice = 1;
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


            var validator = new StockOptionValidator<NQSO>(AwardValidationRepository);

            var result = validator.Validate(award);
            Assert.False(result.IsValid);
            Assert.Equal(1, result.Errors.Count);
            Assert.Equal("Insufficient reserve shares", result.Errors[0].ErrorMessage);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void ValidationGrantStatusTest()
        {
            int equityHolderId = 2485865; // hank aaron

            var award = new NQSO();
            award.Id = 0;
            award.GrantStatus = GrantStatus.Active;
            award.CompanyId = 106371; // abcc
            award.AccountingCreateDate = new DateTime(2010, 1, 1);
            award.GrantDate = new DateTime(2010, 1, 1);
            award.SharesGranted = 10;
            award.PlanId = 72716; // rsa reg
            award.VestingTemplateId = 5; // fake
            award.VestingStartDate = award.GrantDate;
            award.OptionExpirationDate = award.GrantDate.AddYears(10);
            award.GrantPrice = 1;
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


            var validator = new StockOptionValidator<NQSO>(AwardValidationRepository);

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

            var award = new NQSO();
            award.Id = 0;
            award.CompanyId = 106371; // abcc
            award.AccountingCreateDate = new DateTime(2010, 1, 1);
            award.GrantDate = new DateTime(2010, 1, 1);
            award.SharesGranted = 10;
            award.PlanId = 72716; // rsa reg
            award.VestingTemplateId = 5; // fake
            award.VestingStartDate = award.GrantDate;
            award.OptionExpirationDate = award.GrantDate.AddYears(10);
            award.GrantPrice = 999999999;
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


            var validator = new StockOptionValidator<NQSO>(AwardValidationRepository);

            var result = validator.Validate(award);
            Assert.False(result.IsValid);
            Assert.Equal(1, result.Errors.Count);
            Assert.Equal("'Grant Price' must be less than or equal to '999999'.", result.Errors[0].ErrorMessage);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void ValidationLowPriceTest()
        {
            int equityHolderId = 2485865; // hank aaron

            var award = new NQSO();
            award.Id = 0;
            award.CompanyId = 106371; // abcc
            award.AccountingCreateDate = new DateTime(2010, 1, 1);
            award.GrantDate = new DateTime(2010, 1, 1);
            award.SharesGranted = 10;
            award.PlanId = 72716; // rsa reg
            award.VestingTemplateId = 5; // fake
            award.VestingStartDate = award.GrantDate;
            award.OptionExpirationDate = award.GrantDate.AddYears(10);
            award.GrantPrice = 0;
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


            var validator = new StockOptionValidator<NQSO>(AwardValidationRepository);

            var result = validator.Validate(award);
            Assert.False(result.IsValid);
            Assert.Equal(1, result.Errors.Count);
            Assert.Equal("Grant price must be greater than zero", result.Errors[0].ErrorMessage);
        }
    }
}
