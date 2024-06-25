using EM.BusinessLogic.ParticipantAttribute;
using EM.BusinessLogic.ParticipantAttribute.Validation;
using FluentAssertions;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace EM.Tests.BusinessLogicTests.ParticipantAttribute.Validation
{
    [Trait("TestCategory", "UnitTest")]
    public class ParticipantAttributeUpdateValidatorTest
    {
        [Theory]
        [MemberData(nameof(CreateValidationData))]
        public void Should_Validate(ParticipantAttributeToUpdate participantAttributeToUpdate, bool valid, List<string> errorMessages)
        {
            // Arrange
            var sut = CreateSubjectUnderTest();

            // Act
            var result = sut.Validate(participantAttributeToUpdate);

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

            IEnumerable<(ParticipantAttributeToUpdate participantAttributeToCreate, bool valid, List<string> errorMessages)> Data()
            {
                yield return (
                     new ParticipantAttributeToUpdate
                     {
                         Id = 1,
                         Name = "PA_001",
                         IsTracked = false,
                         SecurityMatrixEnabled = false,
                         Disable = false
                     },
                     true,
                     new List<string>()
                 );
                yield return (
                    new ParticipantAttributeToUpdate
                    {
                        Id = 2,
                        Name = "PA_002",
                        IsTracked = false,
                        SecurityMatrixEnabled = false,
                        Disable = false
                    },
                    true,
                    new List<string>()
                );
            }
        }

        private static ParticipantAttributeUpdateValidator CreateSubjectUnderTest()
        {
            return new ParticipantAttributeUpdateValidator();
        }
    }
}
