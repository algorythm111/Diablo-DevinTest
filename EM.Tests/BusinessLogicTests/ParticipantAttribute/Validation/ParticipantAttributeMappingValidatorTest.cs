using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Interfaces.Validation;
using EM.BusinessLogic.ParticipantAttribute;
using EM.BusinessLogic.ParticipantAttribute.Validation;
using FluentAssertions;
using NSubstitute;
using Syncfusion.Compression.Zip;
using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace EM.Tests.BusinessLogicTests.ParticipantAttribute.Validation
{
    [Trait("TestCategory", "UnitTest")]
    public class ParticipantAttributeMappingValidatorTest
    {
        private const string InvalidValueMessage = "Invalid Participant Attribute.";

        private readonly IEquityHolderValidationRepository _validationRepo;
        public ParticipantAttributeMappingValidatorTest()
        {
            _validationRepo = Substitute.For<IEquityHolderValidationRepository>();
        }

        [Theory]
        [MemberData(nameof(CreateValidationData))]
        public void Should_Validate(ParticipantAttributeMappingCreate participantAttributeMappingCreate, bool valid, List<string> errorMessages)
        {
            // Arrange
            var equityHolder = new EquityHolder {
                EquityHolderId = default
            };
            var sut = CreateSubjectUnderTest(_validationRepo, equityHolder);

            // Act
            var result = sut.Validate(participantAttributeMappingCreate);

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
            return Data().Select(d => new object[] { d.participantAttributeMappingCreate, d.valid, d.errorMessages });

            IEnumerable<(ParticipantAttributeMappingCreate participantAttributeMappingCreate, bool valid, List<string> errorMessages)> Data()
            {
                yield return (
                    new ParticipantAttributeMappingCreate
                    {
                        AttributeId = 1,
                        Value = "Mock_Data"
                    },
                    true,
                    new List<string>()
                );
                yield return (
                    new ParticipantAttributeMappingCreate
                    {
                        AttributeId = 2,
                        Value = default
                    },
                    true,
                    new List<string>()
                );
                yield return (
                    new ParticipantAttributeMappingCreate
                    {
                        AttributeId = 2,
                        Value = string.Empty
                    },
                    true,
                    new List<string>()
                );
                yield return (
                    new ParticipantAttributeMappingCreate
                    {
                        AttributeId = default,
                        Value = default
                    },
                    false,
                    new List<string> { InvalidValueMessage }
                );
            }
        }

        private static ParticipantAttributeMappingValidator CreateSubjectUnderTest(IEquityHolderValidationRepository validationRepo, EquityHolder equityHolder = null)
        {
            return new ParticipantAttributeMappingValidator(validationRepo, equityHolder);
        }
    }
}
