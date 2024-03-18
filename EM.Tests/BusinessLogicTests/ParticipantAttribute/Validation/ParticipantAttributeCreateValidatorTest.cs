using EM.BusinessLogic.ParticipantAttribute;
using EM.BusinessLogic.ParticipantAttribute.Validation;
using FluentAssertions;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace EM.Tests.BusinessLogicTests.ParticipantAttribute.Validation
{
    [Trait("TestCategory", "UnitTest")]
    public class ParticipantAttributeCreateValidatorTest
    {
        [Theory]
        [MemberData(nameof(CreateValidationData))]
        public void Should_Validate(ParticipantAttributeToCreate participantAttributeToCreate, bool valid, List<string> errorMessages)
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
            return Data().Select(d => new object[] { d.participantAttributeToCreate, d.valid, d.errorMessages });

            IEnumerable<(ParticipantAttributeToCreate participantAttributeToCreate, bool valid, List<string> errorMessages)> Data()
            {
                yield return (
                    new ParticipantAttributeToCreate
                    {
                        Name = "PA_001",
                        IsTracked = "N",
                        SecurityMatrixEnabled = "N",
                        Disable = "N"
                    },
                    false,
                    new List<string>
                    {
                        "'Display Order' must be greater than or equal to '1'."
                    }
                );
                yield return (
                    new ParticipantAttributeToCreate
                    {
                        Name = "PA_001",
                        IsTracked = "N",
                        SecurityMatrixEnabled = "N",
                        Disable = "N",
                        DisplayOrder = default
                    },
                    false,
                    new List<string>
                    {
                        "'Display Order' must be greater than or equal to '1'."
                    }
                );
                yield return (
                    new ParticipantAttributeToCreate
                    {
                        Name = "PA_001",
                        IsTracked = "N",
                        SecurityMatrixEnabled = "N",
                        Disable = "N",
                        DisplayOrder = 1
                    },
                    true,
                    new List<string>()
                );
                yield return (
                    new ParticipantAttributeToCreate
                    {
                        Name = "PA_002",
                        IsTracked = "N",
                        SecurityMatrixEnabled = "N",
                        Disable = "N",
                        DisplayOrder = 11
                    },
                    true,
                    new List<string>()
                );
            }
        }

        private static ParticipantAttributeCreateValidator CreateSubjectUnderTest()
        {
            return new ParticipantAttributeCreateValidator();
        }
    }
}
