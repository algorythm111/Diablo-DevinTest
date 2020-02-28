using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Validation;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Equityholders.Enums;
using EM.BusinessLogic.Plans;
using EM.BusinessLogic.Plans.Enums;
using Xunit;

namespace EM.Tests.BusinessObjectTests.Awards
{
    public class BaseAwardTests : BaseTest
    {
        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void ValidationMissingGrantDateTest()
        {
            int equityHolderId = 2485865; // hank aaron

            var award = new NQSO();
            award.Id = 0;
            award.CompanyId = 106371; // abcc
            award.AccountingCreateDate = new DateTime(2010,1,1);
            award.SharesGranted = 10;
            award.PlanId = 72716; // rsa reg
            award.VestingTemplateId = 5; // fake
            award.VestingStartDate = new DateTime(2010, 1, 1);
            award.OptionExpirationDate = new DateTime(2010, 1, 1).AddYears(10);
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
            

            var validator = new BaseAwardValidator<NQSO>(AwardValidationRepository);

            var result = validator.Validate(award);
            Assert.False(result.IsValid);
            Assert.Equal(2,result.Errors.Count);
            Assert.Equal("Grant date is required", result.Errors[0].ErrorMessage);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void ValidationAccountingDateBadTest()
        {
            int equityHolderId = 2485865; // hank aaron

            var award = new NQSO();
            award.Id = 0;
            award.CompanyId = 106371; // abcc
            award.AccountingCreateDate = new DateTime(2001, 1, 1);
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


            var validator = new BaseAwardValidator<NQSO>(AwardValidationRepository);

            var result = validator.Validate(award);
            Assert.False(result.IsValid);
            Assert.Equal(1, result.Errors.Count);
            Assert.Equal("Accounting create date must not be before grant date", result.Errors[0].ErrorMessage);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void ValidationVestingDateMissingTest()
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


            var validator = new BaseAwardValidator<NQSO>(AwardValidationRepository);

            var result = validator.Validate(award);
            Assert.False(result.IsValid);
            Assert.Equal(1, result.Errors.Count);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void ValidationMissingEquityholderTest()
        {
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
            award.GrantPrice = 1;
            award.EquityHolder = new EquityHolder
            {
                EquityHolderCompanyInfo =
                    new EquityHolderCompanyInfo
                    {
                        Relationship = EquityHolderRelationship.Employee,
                        HireDate = new DateTime(2005, 1, 1),
                        TerminationDate = new DateTime(2015, 1, 1)
                    }
            };


            var validator = new BaseAwardValidator<NQSO>(AwardValidationRepository);

            var result = validator.Validate(award);
            Assert.False(result.IsValid);
            Assert.Equal(2, result.Errors.Count);
            Assert.Equal("Missing equityholder", result.Errors[0].ErrorMessage);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void ValidationMissingPlanTest()
        {
            int equityHolderId = 2485865; // hank aaron

            var award = new NQSO();
            award.Id = 0;
            award.CompanyId = 106371; // abcc
            award.AccountingCreateDate = new DateTime(2010, 1, 1);
            award.GrantDate = new DateTime(2010, 1, 1);
            award.SharesGranted = 10;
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


            var validator = new BaseAwardValidator<NQSO>(AwardValidationRepository);

            var result = validator.Validate(award);
            Assert.False(result.IsValid);
            Assert.Equal(1, result.Errors.Count);
            Assert.Equal("Grants must be associated with a plan", result.Errors[0].ErrorMessage);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void ValidationMissingVestingTemplateTest()
        {
            int equityHolderId = 2485865; // hank aaron

            var award = new NQSO();
            award.Id = 0;
            award.CompanyId = 106371; // abcc
            award.AccountingCreateDate = new DateTime(2010, 1, 1);
            award.GrantDate = new DateTime(2010, 1, 1);
            award.SharesGranted = 10;
            award.PlanId = 72716; // rsa reg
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


            var validator = new BaseAwardValidator<NQSO>(AwardValidationRepository);

            var result = validator.Validate(award);
            Assert.False(result.IsValid);
            Assert.Equal(1, result.Errors.Count);
            Assert.Equal("Vesting template is required", result.Errors[0].ErrorMessage);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void ValidationForExistingRecordTest()
        {
            int equityHolderId = 2485865; // hank aaron

            var award = new NQSO
            {
                Id = 12345, //fake
                CompanyId = 106371,
                AccountingCreateDate = new DateTime(2010, 1, 1),
                GrantDate = new DateTime(2010, 1, 1),
                SharesGranted = 10,
                PlanId = 72716,
                AwardNumber = "123456789"
            };

            award.VestingStartDate = award.GrantDate;
            award.OptionExpirationDate = award.GrantDate.AddYears(10);
            award.VestingStopDate = new DateTime();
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

            award.PlanProvisionOverride.TerminationOverrides.AddRange(new[]
            {
                new TerminationConfiguration {TerminationType = TerminationType.ForCause},
                new TerminationConfiguration {TerminationType = TerminationType.Voluntary},
                new TerminationConfiguration {TerminationType = TerminationType.Involuntary},
                new TerminationConfiguration {TerminationType = TerminationType.Death},
                new TerminationConfiguration {TerminationType = TerminationType.Disability},
                new TerminationConfiguration {TerminationType = TerminationType.Retirement}
            });


            var validator = new BaseAwardValidator<NQSO>(AwardValidationRepository);

            var result = validator.Validate(award);
            Assert.True(result.IsValid);
            Assert.Equal(0, result.Errors.Count);
            //Assert.Equal("Vesting template is required", result.Errors[0].ErrorMessage);
        }


        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void ValidationHireDateTest()
        {
            int equityHolderId = 2485865; // hank aaron

            var award = new NQSO();
            award.Id = 0;
            award.CompanyId = 106371; // abcc
            award.AccountingCreateDate = new DateTime(2010, 1, 1);
            award.GrantDate = new DateTime(1934, 1, 1);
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
                        HireDate = new DateTime(2014, 1, 1),
                        TerminationDate = new DateTime(2015, 1, 1)
                    }
            };


            var validator = new BaseAwardValidator<NQSO>(AwardValidationRepository);

            var result = validator.Validate(award);
            Assert.False(result.IsValid);
            Assert.Equal(1, result.Errors.Count);
            Assert.Equal("Grant date cannot be before hire date", result.Errors[0].ErrorMessage);
        }


        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void ValidationTermDateTest()
        {
            int equityHolderId = 3450187; 

            var award = new NQSO();
            award.Id = 0;
            award.CompanyId = 152507; // airbnb
            award.AccountingCreateDate = new DateTime(2030, 1, 1);
            award.GrantDate = new DateTime(2030, 1, 1);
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
                        TerminationDate = new DateTime(2007, 1, 1)
                    }
            };


            var validator = new BaseAwardValidator<NQSO>(AwardValidationRepository);

            var result = validator.Validate(award);
            Assert.False(result.IsValid);
            Assert.Equal(1, result.Errors.Count);
            Assert.Equal("Grant date cannot be after termination date", result.Errors[0].ErrorMessage);
        }
    }
}
