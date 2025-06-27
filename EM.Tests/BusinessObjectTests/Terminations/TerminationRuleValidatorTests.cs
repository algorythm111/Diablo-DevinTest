using System;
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
        [InlineData(ComplexTerminationAction.Accelerate, 0, CommonDateType.Days)]
        [InlineData(ComplexTerminationAction.Accelerate, 0, CommonDateType.Months)]
        [InlineData(ComplexTerminationAction.Accelerate, 0, CommonDateType.Years)]
        [InlineData(ComplexTerminationAction.Forfeit, 0, CommonDateType.Days)]
        [InlineData(ComplexTerminationAction.Forfeit, 0, CommonDateType.Months)]
        [InlineData(ComplexTerminationAction.Forfeit, 0, CommonDateType.Years)]
        [InlineData(ComplexTerminationAction.Accelerate, -1, CommonDateType.Days)]
        [InlineData(ComplexTerminationAction.Accelerate, -1, CommonDateType.Months)]
        [InlineData(ComplexTerminationAction.Accelerate, -1, CommonDateType.Years)]
        [InlineData(ComplexTerminationAction.Forfeit, -1, CommonDateType.Days)]
        [InlineData(ComplexTerminationAction.Forfeit, -1, CommonDateType.Months)]
        [InlineData(ComplexTerminationAction.Forfeit, -1, CommonDateType.Years)]
        [InlineData(ComplexTerminationAction.Accelerate, 1, CommonDateType.Quarters)]
        [InlineData(ComplexTerminationAction.Forfeit, 1, CommonDateType.Quarters)]
        [InlineData(ComplexTerminationAction.Cancel, null, CommonDateType.Days)]
        [InlineData((ComplexTerminationAction)'5', null, CommonDateType.Days)]
        [InlineData((ComplexTerminationAction)'6', null, CommonDateType.Days)]
        [InlineData(ComplexTerminationAction.Prorate, null, CommonDateType.Days)]
        [InlineData((ComplexTerminationAction)'L', null, CommonDateType.Days)]
        [InlineData((ComplexTerminationAction)'9', null, CommonDateType.Days)]
        [InlineData((ComplexTerminationAction)'0', null, CommonDateType.Days)]
        [InlineData(ComplexTerminationAction.ContinueVest, null, CommonDateType.Days)]
        [InlineData(ComplexTerminationAction.Forfeit, null, CommonDateType.Days)]
        [InlineData(ComplexTerminationAction.Forfeit, null, CommonDateType.Months)]
        [InlineData(ComplexTerminationAction.Forfeit, null, CommonDateType.Years)]
        [InlineData(ComplexTerminationAction.Accelerate, null, CommonDateType.Days)]
        [InlineData(ComplexTerminationAction.Accelerate, null, CommonDateType.Months)]
        [InlineData(ComplexTerminationAction.Accelerate, null, CommonDateType.Years)]
        public void TerminationRuleValidatorShouldNotValidateInvalidObject(ComplexTerminationAction termAction,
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
        [InlineData(ComplexTerminationAction.Forfeit, null, null)]
        [InlineData(ComplexTerminationAction.Forfeit, 1, CommonDateType.Days)]
        [InlineData(ComplexTerminationAction.Forfeit, 1, CommonDateType.Months)]
        [InlineData(ComplexTerminationAction.Forfeit, 1, CommonDateType.Years)]
        [InlineData(ComplexTerminationAction.Accelerate, 1, CommonDateType.Days)]
        [InlineData(ComplexTerminationAction.Accelerate, 1, CommonDateType.Months)]
        [InlineData(ComplexTerminationAction.Accelerate, 1, CommonDateType.Years)]
        [InlineData(ComplexTerminationAction.Cancel, null, null)]
        [InlineData(ComplexTerminationAction.Prorate, null, null)]
        [InlineData(ComplexTerminationAction.ContinueVest, null, null)]
        [InlineData(ComplexTerminationAction.Accelerate, null, null)]
        public void TerminationRuleValidatorShouldValidateValidObject(ComplexTerminationAction termAction,
            int? gracePeriod, CommonDateType? gracePeriodUnit)
        {
            // Arrange
            var validator = new TerminationRuleValidator();
            var termRule = CreateTermRule(termAction, gracePeriod, gracePeriodUnit, termAction.Equals(ComplexTerminationAction.Prorate));

            // Act
            var result = validator.Validate(termRule);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.IsValid);
        }

        private TerminationRule CreateTermRule(ComplexTerminationAction termAction, int? gracePeriod,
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
                Id = 99,
                IsValid = true,
                Action = new TerminationRuleAction()
                {
                    TerminationAction = termAction,
                    ProrationSettings = includeValidProrationSettings ? prorationSettings : null,
                    FlipTerminationReason = termReason,
                },
                Conditions = new List<QualificationCondition>()
                {
                    new QualificationCondition
                    {
                        Operator = "BETWEEN",
                        Logic = "AND",
                        Criteria = new CriteriaMetadata
                        {
                            CriteriaKey = "hireDate",
                            DataType = "dateRange",
                        },
                        DateAValue = DateTime.Today,
                        DateBValue = DateTime.Today,
                    }
                },
            };

            return new TerminationRule
            {
                AwardTypes = new List<AwardType>(new[] { AwardType.ISO, AwardType.RSU }),
                Action = new TerminationRuleAction()
                {
                    TerminationAction = termAction,
                    GracePeriod = gracePeriod,
                    GracePeriodUnit = gracePeriodUnit,
                    ProrationSettings = includeValidProrationSettings ? prorationSettings : null,
                },
                Id = 1,
                Plans = new List<LookupValueDomain>(new[] { plan }),
                Qualifications = new List<Qualification>(new[] { qualification }),
                TerminationReason = termReason
            };
        }

        private ProrationSettings CreateProrationSettings(bool createAsValid = true)
        {
            var result = new ProrationSettings
            {
                ConstantProrationOf = 1.1m,
                DenominatorEndDate = null,
                DenominatorEndDateType = null,
                DenominatorRounding = null,
                IncludeEndDateInProrationPeriod = false,
                NumeratorEndDateType = null,
                NumeratorStartDate = null,
                NumeratorStartDateType = null,
                TranchesToProrate = "A",
                VestingOnProratedShares = "A"
            };

            if (createAsValid)
            {
                new ProrationSettingsValidator().ValidateAndThrow(result);
            }

            return result;
        }

    }
}