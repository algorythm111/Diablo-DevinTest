using EM.BusinessLogic.Enums;
using EM.BusinessLogic.ParticipantAttribute;
using EM.BusinessLogic.ParticipantAttribute.Validation;
using FluentAssertions;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace EM.Tests.BusinessLogicTests.ParticipantAttribute.Validation
{
    [Trait("TestCategory", "UnitTest")]
    public class ParticipantAttributeHistoriesValidatorTest
    {
        private const string DuplicateParticipantAttributeValue = "Duplicate Participant Attribute value is not allowed.";
        private const string InvalidIdMessage = "Invalid Participant Attribute mapping history.";
        private const string InvalidValueMessage = "Invalid Participant Attribute value.";
        private const string InvalidValueTypeMessage = "Invalid Participant Attribute value type.";

        [Theory]
        [MemberData(nameof(CreateHistoryValidationData))]
        public void Should_Validate(ParticipantAttributeHistoryToUpdate participantAttributeHistoryToUpdate, bool valid, List<string> errorMessages)
        {
            // Arrange
            var sut = CreateSubjectUnderTest();

            // Act
            var result = sut.Validate(participantAttributeHistoryToUpdate);

            // Assert
            result.IsValid
                .Should()
                .Be(valid);

            result.Errors.Select(e => e.ErrorMessage)
                .Should()
                .BeEquivalentTo(errorMessages);
        }

        public static IEnumerable<object[]> CreateHistoryValidationData()
        {
            return Data().Select(d => new object[] { d.participantAttributeHistoryToUpdate, d.valid, d.errorMessages });

            IEnumerable<(ParticipantAttributeHistoryToUpdate participantAttributeHistoryToUpdate, bool valid, List<string> errorMessages)> Data()
            {
                yield return (
                     new ParticipantAttributeHistoryToUpdate
                     {
                         Histories = new List<ParticipantAttributeHistoryToUpdate.History>
                         {
                             new ParticipantAttributeHistoryToUpdate.History
                             {
                               Id  = 1,
                               MappingId = 1,
                               Value = "MockData",
                               ValueType = ParticipantAttributeValue.Historical
                             },
                             new ParticipantAttributeHistoryToUpdate.History
                             {
                                 Id  = 2,
                                 MappingId = 1,
                                 Value = "MockData",
                                 ValueType = ParticipantAttributeValue.Historical
                             }
                         }
                     },
                     false,
                     new List<string> { DuplicateParticipantAttributeValue }
                 );
                yield return (
                    new ParticipantAttributeHistoryToUpdate
                    {
                        Histories = new List<ParticipantAttributeHistoryToUpdate.History>
                        {
                            new ParticipantAttributeHistoryToUpdate.History
                            {
                                Id  = 1,
                                MappingId = 1,
                                Value = "MockData MockData MockData MockData MockData MockData MockData MockData MockData MockData MockData MockData",
                                ValueType = ParticipantAttributeValue.Historical
                            }
                        }
                    },
                    false,
                    new List<string> { InvalidValueMessage }
                );
                yield return (
                    new ParticipantAttributeHistoryToUpdate
                    {
                        Histories = new List<ParticipantAttributeHistoryToUpdate.History>
                        {
                            new ParticipantAttributeHistoryToUpdate.History
                            {
                                Id  = 1,
                                MappingId = 0,
                                Value = "MockData",
                                ValueType = ParticipantAttributeValue.Historical
                            }
                        }
                    },
                    false,
                    new List<string> { InvalidIdMessage }
                );
                yield return (
                    new ParticipantAttributeHistoryToUpdate
                    {
                        Histories = new List<ParticipantAttributeHistoryToUpdate.History>
                        {
                            new ParticipantAttributeHistoryToUpdate.History
                            {
                                Id  = -1,
                                MappingId = 1,
                                Value = "MockData",
                                ValueType = ParticipantAttributeValue.Historical
                            }
                        }
                    },
                    false,
                    new List<string> { InvalidIdMessage }
                );
                yield return (
                    new ParticipantAttributeHistoryToUpdate
                    {
                        Histories = new List<ParticipantAttributeHistoryToUpdate.History>
                        {
                            new ParticipantAttributeHistoryToUpdate.History
                            {
                                Id  = 1,
                                MappingId = 1,
                                Value = "MockData",
                                ValueType = 0
                            }
                        }
                    },
                    false,
                    new List<string> { InvalidValueTypeMessage }
                );
                yield return (
                    new ParticipantAttributeHistoryToUpdate
                    {
                        Histories = new List<ParticipantAttributeHistoryToUpdate.History>
                        {
                            new ParticipantAttributeHistoryToUpdate.History
                            {
                                Id  = 1,
                                MappingId = 1,
                                Value = "MockData",
                                ValueType = ParticipantAttributeValue.Historical
                            },
                            new ParticipantAttributeHistoryToUpdate.History
                            {
                                Id  = 2,
                                MappingId = 1,
                                Value = "MockData 2",
                                ValueType = ParticipantAttributeValue.Historical
                            }
                        }
                    },
                    true,
                    new List<string>()
                );
            }
        }

        private static ParticipantAttributeHistoryValidator CreateSubjectUnderTest()
        {
            return new ParticipantAttributeHistoryValidator();
        }
    }
}
