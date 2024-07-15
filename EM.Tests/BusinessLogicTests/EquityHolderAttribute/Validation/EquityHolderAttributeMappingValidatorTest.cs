using EM.BusinessLogic.EquityHolderAttribute;
using EM.BusinessLogic.EquityHolderAttribute.Validation;
using FluentAssertions;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace EM.Tests.BusinessLogicTests.EquityHolderAttribute.Validation
{
    [Trait("TestCategory", "UnitTest")]
    public class EquityHolderAttributeMappingValidatorTest
    {
        private const string InvalidValueMessage = "Invalid Participant Attribute.";

        [Theory]
        [MemberData(nameof(CreateValidationData))]
        public void Should_Validate(EquityHolderAttributeMappingCreate equityHolderAttributeMappingCreate, bool valid, List<string> errorMessages)
        {
            // Arrange
            var sut = CreateSubjectUnderTest();

            // Act
            var result = sut.Validate(equityHolderAttributeMappingCreate);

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
            return Data().Select(d => new object[] { d.equityHolderAttributeMappingCreate, d.valid, d.errorMessages });

            IEnumerable<(EquityHolderAttributeMappingCreate equityHolderAttributeMappingCreate, bool valid, List<string> errorMessages)> Data()
            {
                yield return (
                    new EquityHolderAttributeMappingCreate
                    {
                        AttributeId = 1,
                        Value = "Mock_Data"
                    },
                    true,
                    new List<string>()
                );
                yield return (
                    new EquityHolderAttributeMappingCreate
                    {
                        AttributeId = 2,
                        Value = default
                    },
                    true,
                    new List<string>()
                );
                yield return (
                    new EquityHolderAttributeMappingCreate
                    {
                        AttributeId = 2,
                        Value = string.Empty
                    },
                    true,
                    new List<string>()
                );
                yield return (
                    new EquityHolderAttributeMappingCreate
                    {
                        AttributeId = default,
                        Value = default
                    },
                    false,
                    new List<string> { InvalidValueMessage }
                );
            }
        }

        private static EquityHolderAttributeMappingValidator CreateSubjectUnderTest()
        {
            return new EquityHolderAttributeMappingValidator();
        }
    }
}
