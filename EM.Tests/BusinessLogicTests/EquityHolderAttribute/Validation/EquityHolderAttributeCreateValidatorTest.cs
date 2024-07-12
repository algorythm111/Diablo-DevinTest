using EM.BusinessLogic.EquityHolderAttribute;
using EM.BusinessLogic.EquityHolderAttribute.Validation;
using FluentAssertions;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace EM.Tests.BusinessLogicTests.EquityHolderAttribute.Validation
{
    [Trait("TestCategory", "UnitTest")]
    public class EquityHolderAttributeCreateValidatorTest
    {
        [Theory]
        [MemberData(nameof(CreateValidationData))]
        public void Should_Validate(EquityHolderAttributeToCreate participantAttributeToCreate, bool valid, List<string> errorMessages)
        {
            // Arrange
            var sut = CreateSubjectUnderTest();

            // Act
            var result = sut.Validate(participantAttributeToCreate);

            // Assert
            result.IsValid
                .Should()
                .Be(valid);

            result.Errors.Select(e => e.ErrorMessage)
                .Should()
                .BeEquivalentTo(errorMessages);
        }

        public static IEnumerable<object[]> CreateValidationData()
        {
            return Data().Select(d => new object[] { d.equityHolderAttributeToCreate, d.valid, d.errorMessages });

            IEnumerable<(EquityHolderAttributeToCreate equityHolderAttributeToCreate, bool valid, List<string> errorMessages)> Data()
            {
                yield return (
                     new EquityHolderAttributeToCreate
                     {
                         Name = "PA_001",
                         IsTracked = false,
                         SecurityMatrixEnabled = false,
                         Disable = false,
                         DisplayOrder = 1
                     },
                     true,
                     new List<string>()
                 );
                yield return (
                    new EquityHolderAttributeToCreate
                    {
                        Name = "PA_002",
                        IsTracked = false,
                        SecurityMatrixEnabled = false,
                        Disable = false,
                        DisplayOrder = 11
                    },
                    true,
                    new List<string>()
                );
            }
        }

        private static EquityHolderAttributeCreateValidator CreateSubjectUnderTest()
        {
            return new EquityHolderAttributeCreateValidator();
        }
    }
}
