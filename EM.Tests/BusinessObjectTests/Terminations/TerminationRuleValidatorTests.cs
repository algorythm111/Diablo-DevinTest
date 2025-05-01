using System.Collections.Generic;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Common.Enums;
using EM.BusinessLogic.Lookup;
using EM.BusinessLogic.Termination;
using EM.BusinessLogic.Termination.Validation;
using FluentValidation;
using Xunit;

namespace EM.Tests.BusinessObjectTests.Terminations
{
    public class TerminationRuleValidatorTests : BaseTest
    {
        [Theory]
        [Trait("TestCategory", "UnitTest")]
        [InlineData("A", 0, CommonDateType.Days)]
        [InlineData("A", 0, CommonDateType.Months)]
        [InlineData("A", 0, CommonDateType.Years)]
        [InlineData("F", 0, CommonDateType.Days)]
        [InlineData("F", 0, CommonDateType.Months)]
        [InlineData("F", 0, CommonDateType.Years)]
        [InlineData("A", -1, CommonDateType.Days)]
        [InlineData("A", -1, CommonDateType.Months)]
        [InlineData("A", -1, CommonDateType.Years)]
        [InlineData("F", -1, CommonDateType.Days)]
        [InlineData("F", -1, CommonDateType.Months)]
        [InlineData("F", -1, CommonDateType.Years)]
        [InlineData("A", 1, CommonDateType.Quarters)]
        [InlineData("F", 1, CommonDateType.Quarters)]
        [InlineData("C", null, CommonDateType.Days)]
        [InlineData("5", null, CommonDateType.Days)]
        [InlineData("6", null, CommonDateType.Days)]
        [InlineData("7", null, CommonDateType.Days)]
        [InlineData("L", null, CommonDateType.Days)]
        [InlineData("9", null, CommonDateType.Days)]
        [InlineData("0", null, CommonDateType.Days)]
        [InlineData("V", null, CommonDateType.Days)]
        [InlineData("F", null, CommonDateType.Days)]
        [InlineData("F", null, CommonDateType.Months)]
        [InlineData("F", null, CommonDateType.Years)]
        [InlineData("A", null, CommonDateType.Days)]
        [InlineData("A", null, CommonDateType.Months)]
        [InlineData("A", null, CommonDateType.Years)]
        public void TerminationRuleValidatorShouldNotValidateInvalidObject(string termAction, 
            int? gracePeriod, CommonDateType? gracePeriodUnit)
        {
            // Arrange
            var validator = new TerminationRuleValidator();
            var termRule = CreateTermRule(termAction, gracePeriod, gracePeriodUnit, termAction.Equals("7"));
            
            // Act
            var result = validator.Validate(termRule);

            // Assert
            Assert.NotNull(result);
            Assert.False(result.IsValid);
        }

        [Theory]
        [Trait("TestCategory", "UnitTest")]
        [InlineData("F", null, null)]
        [InlineData("F", 1, CommonDateType.Days)]
        [InlineData("F", 1, CommonDateType.Months)]
        [InlineData("F", 1, CommonDateType.Years)]
        [InlineData("A", 1, CommonDateType.Days)]
        [InlineData("A", 1, CommonDateType.Months)]
        [InlineData("A", 1, CommonDateType.Years)]
        [InlineData("C", null, null)]
        [InlineData("5", null, null)]
        [InlineData("6", null, null)]
        [InlineData("7", null, null)]
        [InlineData("L", null, null)]
        [InlineData("9", null, null)]
        [InlineData("0", null, null)]
        [InlineData("V", null, null)]
        [InlineData("A", null, null)]
        public void TerminationRuleValidatorShouldValidateValidObject(string termAction, 
            int? gracePeriod, CommonDateType? gracePeriodUnit)
        {
            // Arrange
            var validator = new TerminationRuleValidator();
            var termRule = CreateTermRule(termAction, gracePeriod, gracePeriodUnit, termAction.Equals("7"));

            // Act
            var result = validator.Validate(termRule);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.IsValid);
        }

        private TerminationRule CreateTermRule(string termAction, int? gracePeriod,
            CommonDateType? gracePeriodUnit, bool includeValidProrationSettings = false)
        {
            var prorationSettings = CreateProrationSettings(includeValidProrationSettings);

            var planParent = new LookupValueDomain
            {
                Description = "test plan parent",
                Id = 1,
                IsValid = true,
                ParentLookupValue = null,
                Value = "test plan parent"
            };
            var plan = new LookupValueDomain
            {
                Description = "test plan",
                Id = 2,
                IsValid = true,
                ParentLookupValue = planParent,
                Value = "test plan"
            };

            var termReason = new LookupValueDomain
            {
                Description = "test term reason",
                Id = 1,
                IsValid = true,
                ParentLookupValue = null,
                Value = "test term reason"
            };

            var qualification = new Qualification
            {
                Expression = "test-expression",
                Id = 99,
                IsValid = true,
                SortOrder = 1,
                Action = new TerminationRuleAction()
                {
                    TerminationAction = termAction,
                    ProrationSettings = includeValidProrationSettings ? prorationSettings : null
                }
            };

            return new TerminationRule
            {
                AwardTypes = new List<AwardType>(new [] { AwardType.ISO, AwardType.RSU }),
                Action = new TerminationRuleAction()
                {
                    TerminationAction = termAction,
                    GracePeriod = gracePeriod,
                    GracePeriodUnit = gracePeriodUnit,
                    ProrationSettings = includeValidProrationSettings ? prorationSettings : null,
                },
                Id = 1,
                Plans = new List<LookupValueDomain>(new [] { plan }),
                Qualifications = new List<Qualification>(new [] { qualification }),
                TerminationReason = termReason
            };
        }

        private ProrationSettings CreateProrationSettings(bool createAsValid = true)
        {
            var result = new ProrationSettings
            {
                ConstantProrationOf = 1.1m,
                CreditForMonthOfServiceDay = 1,
                CreditForPartialMonths = true,
                DenominatorEndDate = null,
                DenominatorEndDateType = null,
                DenominatorRounding = null,
                DenominatorStartDate = null,
                DenominatorStartDateType = null,
                Id = 999,
                IncludeEndDateInProrationPeriod = false,
                IsValid = createAsValid,
                NumeratorEndDateType = null,
                NumeratorStartDate = null,
                NumeratorStartDateType = null,
                Ratio = createAsValid ? "Constant" : string.Empty,
                TermRuleId = 99,
                TranchesToProrate = "test TranchesToProrate",
                UseMinimumRequiredServicePeriod = false,
                VestingOnProratedShares = "test VestingOnProratedShares"
            };

            if (createAsValid)
            {
                new ProrationSettingsValidator().ValidateAndThrow(result);
            }

            return result;
        }

    }
}