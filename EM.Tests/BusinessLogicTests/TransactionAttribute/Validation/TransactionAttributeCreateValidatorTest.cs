using EM.BusinessLogic.TransactionAttribute;
using EM.BusinessLogic.TransactionAttribute.Validation;
using EM.DTO.TransactionAttribute.Enums;
using FluentAssertions;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace EM.Tests.BusinessLogicTests.TransactionAttribute.Validation
{
    [Trait("TestCategory", "UnitTest")]
    public class TransactionAttributeCreateValidatorTest
    {
        [Theory]
        [MemberData(nameof(CreateValidationData))]
        public void Should_Validate(TransactionAttributeToCreate transactionAttributeToCreate, bool valid, List<string> errorMessages)
        {
            // Arrange
            var sut = CreateSubjectUnderTest();

            // Act
            var result = sut.Validate(transactionAttributeToCreate);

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
            return Data().Select(d => new object[] { d.transactionAttributeToCreate, d.valid, d.errorMessages });

            IEnumerable<(TransactionAttributeToCreate transactionAttributeToCreate, bool valid, List<string> errorMessages)> Data()
            {
                yield return (
                     new TransactionAttributeToCreate
                     {
                         Name = "TA_001",
                         Disable = false,
                         DisplayOrder = 1,
                         DataTypeId = TransactionAttributeDataType.Date
                     },
                     true,
                     new List<string>()
                 );
                yield return (
                    new TransactionAttributeToCreate
                    {
                        Name = "TA_002",
                        Disable = false,
                        DisplayOrder = 11,
                        DataTypeId = TransactionAttributeDataType.Date
                    },
                    true,
                    new List<string>()
                );
                yield return (
                     new TransactionAttributeToCreate() { DataTypeId = TransactionAttributeDataType.Date },
                     false,
                     new List<string>
                     {
                        "'Name' must not be empty."
                     }
                );
                yield return (
                    new TransactionAttributeToCreate
                    {
                        Name = string.Empty,
                        DataTypeId = TransactionAttributeDataType.Date
                    },
                    false,
                    new List<string>
                    {
                        "'Name' must not be empty."
                    }
                );
                yield return (
                    new TransactionAttributeToCreate
                    {
                        Name = "TA_001 TA_001 TA_001 TA_001 TA_001 TA_001 TA_001 TA_001",
                        Disable = false,
                        DataTypeId = TransactionAttributeDataType.Date
                    },
                    false,
                    new List<string>
                    {
                        "The length of 'Name' must be 50 characters or fewer. You entered 55 characters."
                    }
                );
                yield return (
                    new TransactionAttributeToCreate
                    {
                        Name = "TA_001 TA_001 TA_001 TA_001 TA_001 TA_001 TA_001",
                        Description = "TA_001 TA_001 TA_001 TA_001 TA_001 TA_001 TA_001 TA_001 TA_001 TA_001 TA_001 TA_001 TA_001 TA_001 TA_001 TA_001",
                        Disable = false,
                        DataTypeId = TransactionAttributeDataType.Date
                    },
                    false,
                    new List<string>
                    {
                        "The length of 'Description' must be 100 characters or fewer. You entered 111 characters."
                    }
                );
                yield return (
                    new TransactionAttributeToCreate
                    {
                        Name = "TA_001",
                        Disable = false,
                        DataTypeId = TransactionAttributeDataType.Date
                    },
                    true,
                    new List<string>()
                );
                yield return (
                    new TransactionAttributeToCreate
                    {
                        Name = "TA_002",
                        Description = "Description for TA_002",
                        Disable = true,
                        DataTypeId = TransactionAttributeDataType.Date
                    },
                    true,
                    new List<string>()
                );
            }
        }

        private static TransactionAttributeCreateValidator CreateSubjectUnderTest()
        {
            return new TransactionAttributeCreateValidator();
        }
    }
}
