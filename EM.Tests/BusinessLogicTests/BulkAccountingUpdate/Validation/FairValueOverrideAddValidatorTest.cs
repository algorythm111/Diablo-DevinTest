using EM.BusinessLogic.BulkAccountingUpdate.Override.FairValueOverride;
using EM.BusinessLogic.BulkAccountingUpdate.Override.Validation;
using FluentAssertions;
using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace EM.Tests.BusinessLogicTests.BulkAccountingUpdate.Validation
{
    /// <summary>
    /// Unit test cases for Fair value override Add validator
    /// </summary>

    [Trait("TestCategory", "UnitTest")]
    public class FairValueOverrideAddValidatorTest
    {
        [Theory]
        [MemberData(nameof(CreateValidationData))]
        public void Should_Validate(IList<FairValueOverrideAdd> fairValueOverrides, bool valid, List<string> errorMessages)
        {
            // Arrange
            var sut = CreateSubjectUnderTest();

            //Act
            var result = sut.Validate(fairValueOverrides);

            //Assert
            result.IsValid.Should().Be(valid);
            result.Errors.Select(e => e.ErrorMessage).Should().BeEquivalentTo(errorMessages);
        }

        public static IEnumerable<object[]> CreateValidationData()
        {
            return Data().Select(validationData => new object[] { validationData.fairValueOverrides, validationData.valid, validationData.errorMessages });
            IEnumerable<(IList<FairValueOverrideAdd> fairValueOverrides, bool valid, List<string> errorMessages)> Data()
            {
                yield return (
                    new List<FairValueOverrideAdd> {
                new FairValueOverrideAdd {
                    AsOfDate = DateTime.Now,
                    FairValue = 1
                    }}, true, new List<string>());

                yield return (
                    new List<FairValueOverrideAdd> {
                new FairValueOverrideAdd {
                    AsOfDate = DateTime.Now,
                    FairValue = 2
                    }}, true, new List<string>());

            }
        }

        private static FairValueOverrideAddValidator CreateSubjectUnderTest()
        {
            return new FairValueOverrideAddValidator();
        }
    }

}
