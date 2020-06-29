using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Equityholders.Enums;
using EM.BusinessLogic.Equityholders.Validation;
using EM.Entities;
using EM.Entities.Repositories.Validation;
using Xunit;

namespace EM.Tests.BusinessObjectTests.Equityholders
{
    public class EquityHolderValidationTests : BaseTest
    {
        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TerminationTypeValidationTest()
        {
            var badCompanyInfo = new EquityHolderCompanyInfo();
            badCompanyInfo.TerminationType = "Doesn't matter";
            badCompanyInfo.TerminationDate = null;
            badCompanyInfo.Status = EquityHolderStatus.Active;
            badCompanyInfo.HireDate = new DateTime(2000,1,1);

            var validator = new EquityHolderCompanyInfoValidator();
            var result = validator.Validate(badCompanyInfo);
            Assert.Equal(false, result.IsValid);
            Assert.Equal(true, result.Errors.Any(x => x.ErrorMessage == "'Termination Date' must not be empty."));
            Assert.Equal(true, result.Errors.Any(x => x.ErrorMessage == "'Status' should be equal to 'Terminated'."));
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TerminationStatusValidationTest()
        {
            var badCompanyInfo = new EquityHolderCompanyInfo();
            badCompanyInfo.TerminationType = "";
            badCompanyInfo.TerminationDate = null;
            badCompanyInfo.Status = EquityHolderStatus.Terminated;
            badCompanyInfo.HireDate = new DateTime(2000, 1, 1);

            var validator = new EquityHolderCompanyInfoValidator();
            var result = validator.Validate(badCompanyInfo);
            Assert.Equal(false, result.IsValid);
            Assert.Equal(true, result.Errors.Any(x => x.ErrorMessage == "'Termination Date' must not be empty."));
            Assert.Equal(true, result.Errors.Any(x => x.ErrorMessage == "'Termination Type' should not be empty."));
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TerminationDateValidationTest()
        {
            var badCompanyInfo = new EquityHolderCompanyInfo();
            badCompanyInfo.TerminationType = "";
            badCompanyInfo.TerminationDate = DateTime.Now;
            badCompanyInfo.Status = EquityHolderStatus.Active;
            badCompanyInfo.HireDate = new DateTime(2000, 1, 1);

            var validator = new EquityHolderCompanyInfoValidator();
            var result = validator.Validate(badCompanyInfo);
            Assert.Equal(false, result.IsValid);
            Assert.Equal(true, result.Errors.Any(x => x.ErrorMessage == "'Status' should be equal to 'Terminated'."));
            Assert.Equal(true, result.Errors.Any(x => x.ErrorMessage == "'Termination Type' should not be empty."));
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void HireDateValidationTest()
        {
            var badCompanyInfo = new EquityHolderCompanyInfo();
            badCompanyInfo.TerminationType = "Terminated";
            badCompanyInfo.TerminationDate = new DateTime(2009, 1, 1);
            badCompanyInfo.Status = EquityHolderStatus.Terminated;
            badCompanyInfo.HireDate = new DateTime(2010, 1, 1);

            var validator = new EquityHolderCompanyInfoValidator();
            var result = validator.Validate(badCompanyInfo);
            Assert.Equal(false, result.IsValid);
            string expectedErr = $"'Hire Date' must be less than '{badCompanyInfo.TerminationDate}'.";
            Assert.Equal(true, result.Errors.Any(x => x.ErrorMessage == expectedErr));
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void DuplicateTaxIdValidationTest()
        {
            int companyId = 153774; // qa-diablo unit test
            int eqhId = 3766178; // eqh code is POORJOHN

            var eqh = EquityHolderRepository.FindById(eqhId, companyId, DateTime.Now);
            Assert.NotNull(eqh);

            var existingTaxId = eqh.TaxID;
            var duplicateId = existingTaxId;

            var isUnique = EquityHolderValidationRepository.IsUniqueTaxId(duplicateId, companyId, eqhId);
            Assert.False(isUnique);

        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "UnitTest")]
        public void NamedExecutiveNonEmployeeTest()
        {
            var badInfo = new EquityHolderCompanyInfo();
            badInfo.HireDate = new DateTime(2000, 1, 1);
            badInfo.IsNamedExecutive = true;
            badInfo.Relationship = EquityHolderRelationship.NonEmployee;

            var validator = new EquityHolderCompanyInfoValidator();
            var result = validator.Validate(badInfo);
            Assert.False(result.IsValid);
            Assert.True(result.Errors.Any(x => x.ErrorMessage == "Named Executives Cannot Have Non-Employee Status"));
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void EquityHolderTest_CodeLength()
        {
            var badEqh = new EquityHolder();
            badEqh.EquityHolderCode = "myequityholdercodeexceeds25characterslong";  //41 characters
            badEqh.FirstName = "test";
            badEqh.LastName = "test";
            badEqh.EquityHolderCompanyInfo.HireDate = DateTime.Today;

            var validator = new EquityHolderValidator(new EquityHolderValidationRepository(new OracleContext()), false);
            var result = validator.Validate(badEqh);
            Assert.False(result.IsValid);
            Assert.True(result.Errors.Count == 1);
            Assert.True(result.Errors.Any(x => x.ErrorMessage == "Participant ID cannot exceed 25 characters."));
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void EquityHolderTest_CodeNull()
        {
            var badEqh = new EquityHolder();
            badEqh.FirstName = "test";
            badEqh.LastName = "test";
            badEqh.EquityHolderCompanyInfo.HireDate = DateTime.Today;

            var validator = new EquityHolderValidator(new EquityHolderValidationRepository(new OracleContext()), false);
            var result = validator.Validate(badEqh);
            Assert.False(result.IsValid);
            Assert.True(result.Errors.Count == 1);
            Assert.True(result.Errors.Any(x => x.ErrorMessage == "'Equity Holder Code' should not be empty."));
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void EquityHolderTest_NameNull()
        {
            var badEqh = new EquityHolder();
            badEqh.EquityHolderCode = "test";
            badEqh.EquityHolderCompanyInfo.HireDate = DateTime.Today;

            var validator = new EquityHolderValidator(new EquityHolderValidationRepository(new OracleContext()), false);
            var result = validator.Validate(badEqh);
            Assert.False(result.IsValid);
            Assert.True(result.Errors.Count == 2);
            Assert.True(result.Errors.Any(x => x.ErrorMessage == "'First Name' should not be empty."));
            Assert.True(result.Errors.Any(x => x.ErrorMessage == "'Last Name' should not be empty."));
        }
    }
}
