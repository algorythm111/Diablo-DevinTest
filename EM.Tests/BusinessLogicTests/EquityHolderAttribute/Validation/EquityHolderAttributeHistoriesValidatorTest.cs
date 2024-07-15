using EM.BusinessLogic.Enums;
using EM.BusinessLogic.EquityHolderAttribute;
using EM.BusinessLogic.EquityHolderAttribute.Validation;
using FluentAssertions;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace EM.Tests.BusinessLogicTests.EquityHolderAttribute.Validation
{
    [Trait("TestCategory", "UnitTest")]
    public class EquityHolderAttributeHistoriesValidatorTest
    {
        private const string InvalidIdMessage = "Invalid Participant Attribute mapping history.";
        private const string InvalidValueMessage = "Invalid Participant Attribute value.";
        private const string InvalidValueTypeMessage = "Invalid Participant Attribute value type.";

        [Theory]
        [MemberData(nameof(CreateHistoryValidationData))]
        public void Should_Validate(EquityHolderAttributeHistoryToUpdate equityHolderAttributeHistoryToUpdate, bool valid, List<string> errorMessages)
        {
            // Arrange
            var sut = CreateSubjectUnderTest();

            // Act
            var result = sut.Validate(equityHolderAttributeHistoryToUpdate);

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
            return Data().Select(d => new object[] { d.equityHolderAttributeHistoryToUpdate, d.valid, d.errorMessages });

            IEnumerable<(EquityHolderAttributeHistoryToUpdate equityHolderAttributeHistoryToUpdate, bool valid, List<string> errorMessages)> Data()
            {
                yield return (
                    new EquityHolderAttributeHistoryToUpdate
                    {
                        Histories = new List<EquityHolderAttributeHistoryValueToUpdate>
                        {
                            new EquityHolderAttributeHistoryValueToUpdate
                            {
                                Id  = 1,
                                MappingId = 1,
                                Value = "MockData MockData MockData MockData MockData MockData MockData MockData MockData MockData MockData MockData",
                                ValueType = EquityHolderAttributeValue.Historical
                            }
                        }
                    },
                    false,
                    new List<string> { InvalidValueMessage }
                );
                yield return (
                    new EquityHolderAttributeHistoryToUpdate
                    {
                        Histories = new List<EquityHolderAttributeHistoryValueToUpdate>
                        {
                            new EquityHolderAttributeHistoryValueToUpdate
                            {
                                Id  = 1,
                                MappingId = 0,
                                Value = "MockData",
                                ValueType = EquityHolderAttributeValue.Historical
                            }
                        }
                    },
                    false,
                    new List<string> { InvalidIdMessage }
                );
                yield return (
                    new EquityHolderAttributeHistoryToUpdate
                    {
                        Histories = new List<EquityHolderAttributeHistoryValueToUpdate>
                        {
                            new EquityHolderAttributeHistoryValueToUpdate
                            {
                                Id  = -1,
                                MappingId = 1,
                                Value = "MockData",
                                ValueType = EquityHolderAttributeValue.Historical
                            }
                        }
                    },
                    false,
                    new List<string> { InvalidIdMessage }
                );
                yield return (
                    new EquityHolderAttributeHistoryToUpdate
                    {
                        Histories = new List<EquityHolderAttributeHistoryValueToUpdate>
                        {
                            new EquityHolderAttributeHistoryValueToUpdate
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
                    new EquityHolderAttributeHistoryToUpdate
                    {
                        Histories = new List<EquityHolderAttributeHistoryValueToUpdate>
                        {
                            new EquityHolderAttributeHistoryValueToUpdate
                            {
                                Id  = 1,
                                MappingId = 1,
                                Value = "MockData",
                                ValueType = EquityHolderAttributeValue.Historical
                            },
                            new EquityHolderAttributeHistoryValueToUpdate
                            {
                                Id  = 2,
                                MappingId = 1,
                                Value = "MockData 2",
                                ValueType = EquityHolderAttributeValue.Historical
                            }
                        }
                    },
                    true,
                    new List<string>()
                );
            }
        }

        private static EquityHolderAttributeHistoryValidator CreateSubjectUnderTest()
        {
            return new EquityHolderAttributeHistoryValidator();
        }
    }
}
