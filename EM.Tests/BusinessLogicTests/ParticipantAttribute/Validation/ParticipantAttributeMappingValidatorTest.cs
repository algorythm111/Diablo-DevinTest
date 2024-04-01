using EM.BusinessLogic.ParticipantAttribute;
using EM.BusinessLogic.ParticipantAttribute.Validation;
using FluentAssertions;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace EM.Tests.BusinessLogicTests.ParticipantAttribute.Validation
{
    [Trait("TestCategory", "UnitTest")]
    public class ParticipantAttributeMappingValidatorTest
    {
        private const string InvalidValueMessage = "Invalid Participant Attribute.";

        [Theory]
        [MemberData(nameof(CreateValidationData))]
        public void Should_Validate(ParticipantAttributeMappingCreate participantAttributeMappingCreate, bool valid, List<string> errorMessages)
        {
            // Arrange
            var sut = CreateSubjectUnderTest();

            // Act
            var result = sut.Validate(participantAttributeMappingCreate);

            // Assert
            result.IsValid
                .Should()
                .Be(valid);

            result.Errors[0]
                .Should()
                .BeEquivalentTo(errorMessages);
        }

        public static IEnumerable<object[]> CreateValidationData()
        {
            return Data().Select(d => new object[] { d.participantAttributeMappingCreate, d.valid, d.errorMessage });

            IEnumerable<(ParticipantAttributeMappingCreate participantAttributeMappingCreate, bool valid, string errorMessage)> Data()
            {
                yield return (
                    new ParticipantAttributeMappingCreate
                    {
                        AttributeId = 1,
                        Value = "Mock_Data"
                    },
                    true,
                    default
                );
                yield return (
                    new ParticipantAttributeMappingCreate
                    {
                        AttributeId = 2,
                        Value = default
                    },
                    true,
                    default
                );
                yield return (
                    new ParticipantAttributeMappingCreate
                    {
                        AttributeId = 2,
                        Value = string.Empty
                    },
                    true,
                    default
                );
                yield return (
                    new ParticipantAttributeMappingCreate
                    {
                        AttributeId = default,
                        Value = default
                    },
                    false,
                    InvalidValueMessage
                );
            }
        }

        private static ParticipantAttributeMappingValidator CreateSubjectUnderTest()
        {
            return new ParticipantAttributeMappingValidator();
        }
    }
}
