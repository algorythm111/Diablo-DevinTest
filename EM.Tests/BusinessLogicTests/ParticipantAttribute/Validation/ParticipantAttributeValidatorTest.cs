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
                        "'Name' must not be empty.",
                        "'Is Tracked' must not be empty.",
                        "'Is Tracked' must not be empty.",
                        "Tracked value must be either Y or N.",
                        "'Security Matrix Enabled' must not be empty.",
                        "'Security Matrix Enabled' must not be empty.",
                        "Security Matrix value must be either Y or N.",
                        "'Disable' must not be empty.",
                        "'Disable' must not be empty.",
                        "Disable value must be either Y or N."
                     }
                 );

                yield return (
                    new ParticipantAttributeBase
                    {
                        Name = string.Empty,
                        IsTracked = string.Empty,
                        SecurityMatrixEnabled = string.Empty,
                        Disable = string.Empty
                    },
                    false,
                    new List<string>
                    {
                        "'Name' must not be empty.",
                        "'Is Tracked' must not be empty.",
                        "'Is Tracked' must be 1 characters in length. You entered 0 characters.",
                        "Tracked value must be either Y or N.",
                        "'Security Matrix Enabled' must not be empty.",
                        "'Security Matrix Enabled' must be 1 characters in length. You entered 0 characters.",
                        "Security Matrix value must be either Y or N.",
                        "'Disable' must not be empty.",
                        "'Disable' must be 1 characters in length. You entered 0 characters.",
                        "Disable value must be either Y or N."
                    }
                );

                yield return (
                    new ParticipantAttributeBase
                    {
                        Name = "PA_001 PA_001 PA_001 PA_001 PA_001 PA_001 PA_001 PA_001",
                        IsTracked = "N",
                        SecurityMatrixEnabled = "N",
                        Disable = "N"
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
                        IsTracked = "N",
                        SecurityMatrixEnabled = "N",
                        Disable = "N"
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
                        Name = "PA_001 PA_001 PA_001 PA_001 PA_001 PA_001 PA_001",
                        Description = "PA_001 PA_001 PA_001 PA_001 PA_001 PA_001 PA_001 PA_001 PA_001 PA_001 PA_001 PA_001 PA_001 PA_001",
                        IsTracked = "true",
                        SecurityMatrixEnabled = "false",
                        Disable = "True"
                    },
                    false,
                    new List<string>
                    {
                        "Tracked value must be either Y or N.",
                        "'Is Tracked' must be 1 characters in length. You entered 4 characters.",
                        "Security Matrix value must be either Y or N.",
                        "'Security Matrix Enabled' must be 1 characters in length. You entered 5 characters.",
                        "Disable value must be either Y or N.",
                        "'Disable' must be 1 characters in length. You entered 4 characters."
                    }
                );

                yield return (
                    new ParticipantAttributeBase
                    {
                        Name = "PA_001 PA_001 PA_001 PA_001 PA_001 PA_001 PA_001",
                        Description = "PA_001 PA_001 PA_001 PA_001 PA_001 PA_001 PA_001 PA_001 PA_001 PA_001 PA_001 PA_001 PA_001 PA_001",
                        IsTracked = "A",
                        SecurityMatrixEnabled = "A",
                        Disable = "A"
                    },
                    false,
                    new List<string>
                    {
                        "Tracked value must be either Y or N.",
                        "Security Matrix value must be either Y or N.",
                        "Disable value must be either Y or N."
                    }
                );

                yield return (
                    new ParticipantAttributeBase
                    {
                        Name = "PA_001",
                        IsTracked = "N",
                        SecurityMatrixEnabled = "N",
                        Disable = "N"
                    },
                    true,
                    new List<string>()
                );
                yield return (
                    new ParticipantAttributeBase
                    {
                        Name = "PA_002",
                        Description = "Description for PA_002",
                        IsTracked = "Y",
                        SecurityMatrixEnabled = "Y",
                        Disable = "Y"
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
