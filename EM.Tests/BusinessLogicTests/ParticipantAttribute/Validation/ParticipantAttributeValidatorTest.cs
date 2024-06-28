using EM.BusinessLogic.ParticipantAttribute;
using EM.BusinessLogic.ParticipantAttribute.Validation;
using FluentAssertions;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace EM.Tests.BusinessLogicTests.ParticipantAttribute.Validation
{
    [Trait("TestCategory", "UnitTest")]
    public class ParticipantAttributeValidatorTest
    {
        [Theory]
        [MemberData(nameof(ValidationData))]
        public void Should_Validate(ParticipantAttributeBase participantAttributeBase, bool valid, List<string> errorMessages)
        {
            // Arrange
            var sut = CreateSubjectUnderTest();

            // Act
            var result = sut.Validate(participantAttributeBase);

            // Assert
            result.IsValid
                .Should()
                .Be(valid);

            result.Errors.Select(e => e.ErrorMessage)
                .Should()
                .BeEquivalentTo(errorMessages);
        }

        public static IEnumerable<object[]> ValidationData()
        {
            return Data().Select(d => new object[] { d.participantAttributeBase, d.valid, d.errorMessages });

            IEnumerable<(ParticipantAttributeBase participantAttributeBase, bool valid, List<string> errorMessages)> Data()
            {

                yield return (
                     new ParticipantAttributeBase(),
                     false,
                     new List<string>
                     {
                        "'Name' must not be empty.",
                     }
                 );

                yield return (
                    new ParticipantAttributeBase
                    {
                        Name = string.Empty,
                    },
                    false,
                    new List<string>
                    {
                        "'Name' must not be empty.",
                    }
                );

                yield return (
                    new ParticipantAttributeBase
                    {
                        Name = "PA_001 PA_001 PA_001 PA_001 PA_001 PA_001 PA_001 PA_001",
                        IsTracked = false,
                        SecurityMatrixEnabled = false,
                        Disable = false
                    },
                    false,
                    new List<string>
                    {
                        "The length of 'Name' must be 50 characters or fewer. You entered 55 characters."
                    }
                );

                yield return (
                    new ParticipantAttributeBase
                    {
                        Name = "PA_001 PA_001 PA_001 PA_001 PA_001 PA_001 PA_001",
                        Description = "PA_001 PA_001 PA_001 PA_001 PA_001 PA_001 PA_001 PA_001 PA_001 PA_001 PA_001 PA_001 PA_001 PA_001 PA_001 PA_001",
                        IsTracked = false,
                        SecurityMatrixEnabled = false,
                        Disable = false
                    },
                    false,
                    new List<string>
                    {
                        "The length of 'Description' must be 100 characters or fewer. You entered 111 characters."
                    }
                );

                yield return (
                    new ParticipantAttributeBase
                    {
                        Name = "PA_001",
                        IsTracked = false,
                        SecurityMatrixEnabled = false,
                        Disable = false
                    },
                    true,
                    new List<string>()
                );
                yield return (
                    new ParticipantAttributeBase
                    {
                        Name = "PA_002",
                        Description = "Description for PA_002",
                        IsTracked = true,
                        SecurityMatrixEnabled = true,
                        Disable = true
                    },
                    true,
                    new List<string>()
                );
            }
        }

        private static ParticipantAttributeValidator CreateSubjectUnderTest()
        {
            return new ParticipantAttributeValidator();
        }
    }
}
