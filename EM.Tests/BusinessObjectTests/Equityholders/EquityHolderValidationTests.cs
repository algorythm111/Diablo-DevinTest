using System;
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
        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("Incorrect value")]
        [InlineData("Pay With Exercise")]
        [InlineData("Payroll Withholding")]
        [InlineData("Form 1099")]
        [Trait("TestCategory", "UnitTest")]
        public void EquityHolderInfoValidationExerciseTaxTreatmentTest(string exerciseTaxTreatment)
        {
            var equityHolderInfo = new EquityHolderInfo();
            equityHolderInfo.ExerciseTaxTreatment = exerciseTaxTreatment;
            equityHolderInfo.AnnualSalary = 11;
            var validator = new EquityHolderInfoValidator();
            var result = validator.Validate(equityHolderInfo);
            if(string.IsNullOrEmpty(exerciseTaxTreatment) || exerciseTaxTreatment.Equals("Incorrect value")){
                Assert.False(result.IsValid);
                Assert.Contains(result.Errors, x => x.ErrorMessage == "Incorrect Exercise Tax Treatment value.");
                return;
            }
            Assert.True(result.IsValid);
        }

        [Theory]
        [InlineData(-11)]
        [InlineData(0)]
        [InlineData(11)]
        [Trait("TestCategory", "UnitTest")]
        public void EquityHolderInfoValidationAnnualSalaryTest(int annualSalary)
        {
            var equityHolderInfo = new EquityHolderInfo();
            equityHolderInfo.ExerciseTaxTreatment = "Pay With Exercise";
            equityHolderInfo.AnnualSalary = annualSalary;
            var validator = new EquityHolderInfoValidator();
            var result = validator.Validate(equityHolderInfo);
            if (annualSalary<0)
            {
                Assert.False(result.IsValid);
                Assert.Contains(result.Errors, x => x.ErrorMessage == "'Annual Salary' must be greater than or equal to '0'.");
                return;
            }
            Assert.True(result.IsValid);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TerminationTypeValidationTest()
        {
            var badCompanyInfo = new EquityHolderCompanyInfo();
            badCompanyInfo.TerminationType = "Doesn't matter";
            badCompanyInfo.TerminationTypeId = 1;
            badCompanyInfo.TerminationDate = null;
            badCompanyInfo.Status = EquityHolderStatus.Active;
            badCompanyInfo.HireDate = new DateTime(2000,1,1);

            var validator = new EquityHolderCompanyInfoValidator();
            var result = validator.Validate(badCompanyInfo);
            Assert.False(result.IsValid);
            Assert.Contains(result.Errors, x => x.ErrorMessage == "'Termination Date' must not be empty.");
            Assert.Contains(result.Errors, x => x.ErrorMessage == "'Status' must be equal to 'Terminated'.");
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
            Assert.False(result.IsValid);
            Assert.Contains(result.Errors, x => x.ErrorMessage == "'Termination Date' must not be empty.");
            Assert.Contains(result.Errors, x => x.ErrorMessage == "'Termination Type Id' must not be empty.");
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
            Assert.False(result.IsValid);
            Assert.Contains(result.Errors, x => x.ErrorMessage == "'Status' must be equal to 'Terminated'.");
            Assert.Contains(result.Errors, x => x.ErrorMessage == "'Termination Type Id' must not be empty.");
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
            Assert.False(result.IsValid);
            string expectedErr = $"'Hire Date' must be less than '{badCompanyInfo.TerminationDate}'.";
            Assert.Contains(result.Errors, x => x.ErrorMessage == expectedErr);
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
            Assert.Contains(result.Errors, x => x.ErrorMessage == "Named Executives Cannot Have Non-Employee Status");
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

            var validator = new EquityHolderValidator(new EquityHolderValidationRepository(new OracleContext(), FeatureRepository), false);
            var result = validator.Validate(badEqh);
            Assert.False(result.IsValid);
            Assert.True(result.Errors.Count == 1);
            Assert.Contains(result.Errors, x => x.ErrorMessage == "Participant ID cannot exceed 25 characters.");
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void EquityHolderTest_CodeNull()
        {
            var badEqh = new EquityHolder();
            badEqh.FirstName = "test";
            badEqh.LastName = "test";
            badEqh.EquityHolderCompanyInfo.HireDate = DateTime.Today;

            var validator = new EquityHolderValidator(new EquityHolderValidationRepository(new OracleContext(), FeatureRepository), false);
            var result = validator.Validate(badEqh);
            Assert.False(result.IsValid);
            Assert.True(result.Errors.Count == 1);
            Assert.Contains(result.Errors, x => x.ErrorMessage == "'Equity Holder Code' should not be empty.");
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void EquityHolderTest_NameNull()
        {
            var badEqh = new EquityHolder();
            badEqh.EquityHolderCode = "test";
            badEqh.EquityHolderCompanyInfo.HireDate = DateTime.Today;

            var validator = new EquityHolderValidator(new EquityHolderValidationRepository(new OracleContext(), FeatureRepository), false);
            var result = validator.Validate(badEqh);
            Assert.False(result.IsValid);
            Assert.True(result.Errors.Count == 2);
            Assert.Contains(result.Errors, x => x.ErrorMessage == "'First Name' should not be empty.");
            Assert.Contains(result.Errors, x => x.ErrorMessage == "'Last Name' should not be empty.");
        }
    }
}
