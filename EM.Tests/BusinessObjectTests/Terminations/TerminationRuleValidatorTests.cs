using System.Collections.Generic;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Common.Enums;
using EM.BusinessLogic.Lookup;
using EM.BusinessLogic.Termination;
using EM.BusinessLogic.Termination.Validation;
using Xunit;

namespace EM.Tests.BusinessObjectTests.Terminations
{
    public class TerminationRuleValidatorTests : BaseTest
    {
        [Theory]
        [Trait("TestCategory", "UnitTest")]
        [InlineData("A", -1, CommonDateType.Days)]
        [InlineData("A", -1, CommonDateType.Months)]
        [InlineData("A", -1, CommonDateType.Years)]
        [InlineData("F", -1, CommonDateType.Days)]
        [InlineData("F", -1, CommonDateType.Months)]
        [InlineData("F", -1, CommonDateType.Years)]
        [InlineData("A", null, CommonDateType.Days)]
        [InlineData("A", null, CommonDateType.Months)]
        [InlineData("A", null, CommonDateType.Years)]
        [InlineData("F", null, CommonDateType.Days)]
        [InlineData("F", null, CommonDateType.Months)]
        [InlineData("F", null, CommonDateType.Years)]
        [InlineData("A", 1, CommonDateType.Quarters)]
        [InlineData("F", 1, CommonDateType.Quarters)]
        [InlineData("D", null, CommonDateType.Days)]
        [InlineData("X", 1, CommonDateType.Days)]
        [InlineData("Y", 1, CommonDateType.Months)]
        [InlineData("Z", 1, CommonDateType.Years)]
        [InlineData("X", 1, null)]
        [InlineData("Y", 1, null)]
        [InlineData("Z", 1, null)]
        [InlineData("7", null, null)]
        public void TerminationRuleValidatorShouldNotValidateInvalidObject(string termAction, 
            int? gracePeriod, CommonDateType? gracePeriodUnit)
        {
            // Arrange
            var validator = new TerminationRuleValidator();
            var termRule = CreateTermRule(termAction, gracePeriod, gracePeriodUnit);
            
            // Act
            var result = validator.Validate(termRule);

            // Assert
            Assert.NotNull(result);
            Assert.False(result.IsValid);
        }

        [Theory]
        [Trait("TestCategory", "UnitTest")]
        [InlineData("A", null, null)]
        [InlineData("C", null, null)]
        [InlineData("F", null, null)]
        [InlineData("5", null, null)]
        [InlineData("F", 0, CommonDateType.Days)]
        [InlineData("F", 0, CommonDateType.Months)]
        [InlineData("F", 0, CommonDateType.Years)]
        [InlineData("F", 1, CommonDateType.Days)]
        [InlineData("F", 1, CommonDateType.Months)]
        [InlineData("F", 1, CommonDateType.Years)]
        [InlineData("A", 0, CommonDateType.Days)]
        [InlineData("A", 0, CommonDateType.Months)]
        [InlineData("A", 0, CommonDateType.Years)]
        [InlineData("A", 1, CommonDateType.Days)]
        [InlineData("A", 1, CommonDateType.Months)]
        [InlineData("A", 1, CommonDateType.Years)]
        public void TerminationRuleValidatorShouldValidateValidObject(string termAction, 
            int? gracePeriod, CommonDateType? gracePeriodUnit)
        {
            // Arrange
            var validator = new TerminationRuleValidator();
            var termRule = CreateTermRule(termAction, gracePeriod, gracePeriodUnit);

            // Act
            var result = validator.Validate(termRule);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.IsValid);
        }

        private TerminationRule CreateTermRule(string termAction, int? gracePeriod,
            CommonDateType? gracePeriodUnit)
        {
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
                ProrationSettings = null,
                SortOrder = 1,
                TerminationAction = termAction
            };

            return new TerminationRule
            {
                AwardTypes = new List<AwardType>(new [] { AwardType.ISO, AwardType.RSU }),
                GracePeriod = gracePeriod,
                GracePeriodUnit = gracePeriodUnit,
                Id = 1,
                Plans = new List<LookupValueDomain>(new [] { plan }),
                ProrationSettings = null,
                Qualifications = new List<Qualification>(new [] { qualification }),
                TerminationAction = termAction,
                TerminationReason = termReason
            };
        }
    }
}