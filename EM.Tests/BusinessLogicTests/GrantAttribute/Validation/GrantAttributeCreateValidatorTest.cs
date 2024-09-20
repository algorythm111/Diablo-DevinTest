using EM.BusinessLogic.GrantAttribute;
using EM.BusinessLogic.GrantAttribute.Validation;
using EM.DTO.GrantAttribute.Enums;
using FluentAssertions;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace EM.Tests.BusinessLogicTests.GrantAttribute.Validation
{
    [Trait("TestCategory", "UnitTest")]
    public class GrantAttributeCreateValidatorTest
    {
        private const string ListOfValueLimit = "List of values can not be grater than 100";

        [Theory]
        [MemberData(nameof(CreateValidationData))]
        public void Should_Validate(GrantAttributeToCreate grantAttributeToCreate, bool valid, List<string> errorMessages)
        {
            // Arrange
            var sut = CreateSubjectUnderTest();

            // Act
            var result = sut.Validate(grantAttributeToCreate);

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
            return Data().Select(d => new object[] { d.grantAttributeToCreate, d.valid, d.errorMessages });

            IEnumerable<(GrantAttributeToCreate grantAttributeToCreate, bool valid, List<string> errorMessages)> Data()
            {
                yield return (
                     new GrantAttributeToCreate
                     {
                         Name = "GA_001",
                         Disable = false,
                         DisplayOrder = 1,
                         ListOfValues = default,
                         DataTypeId = GrantAttributeDataType.Date
                     },
                     true,
                     new List<string>()
                 );
                yield return (
                    new GrantAttributeToCreate
                    {
                        Name = "GA_002",
                        Disable = false,
                        DisplayOrder = 11,
                        DataTypeId = GrantAttributeDataType.Date,
                        ListOfValues = new List<GrantAttributeListValueResult>
                         {
                             new GrantAttributeListValueResult
                             {
                                 Id = 0,
                                 Value = "T2"
                             }
                         }
                    },
                    true,
                    new List<string>()
                );
                yield return (
                    new GrantAttributeToCreate
                    {
                        Name = "GA_002",
                        Disable = false,
                        DisplayOrder = 11,
                        DataTypeId = GrantAttributeDataType.Date,
                        ListOfValues = new List<GrantAttributeListValueResult>(new GrantAttributeListValueResult[101])
                    },
                    false,
                    new List<string> { ListOfValueLimit }
                );

                yield return (
                     new GrantAttributeToCreate() { DataTypeId = GrantAttributeDataType.Date },
                     false,
                     new List<string>
                     {
                        "'Name' must not be empty."
                     }
                 );

                yield return (
                    new GrantAttributeToCreate
                    {
                        Name = string.Empty,
                        DataTypeId = GrantAttributeDataType.Date
                    },
                    false,
                    new List<string>
                    {
                        "'Name' must not be empty."
                    }
                );

                yield return (
                    new GrantAttributeToCreate
                    {
                        Name = "GA_001 GA_001 GA_001 GA_001 GA_001 GA_001 GA_001 GA_001",
                        Disable = false,
                        DataTypeId = GrantAttributeDataType.Date
                    },
                    false,
                    new List<string>
                    {
                        "The length of 'Name' must be 50 characters or fewer. You entered 55 characters."
                    }
                );

                yield return (
                    new GrantAttributeToCreate
                    {
                        Name = "GA_001 GA_001 GA_001 GA_001 GA_001 GA_001 GA_001",
                        Description = "GA_001 GA_001 GA_001 GA_001 GA_001 GA_001 GA_001 GA_001 GA_001 GA_001 GA_001 GA_001 GA_001 GA_001 GA_001 GA_001",
                        Disable = false,
                        DataTypeId = GrantAttributeDataType.Date
                    },
                    false,
                    new List<string>
                    {
                        "The length of 'Description' must be 100 characters or fewer. You entered 111 characters."
                    }
                );
                yield return (
                    new GrantAttributeToCreate
                    {
                        Name = "GA_001",
                        Disable = false,
                        DataTypeId = GrantAttributeDataType.Date
                    },
                    true,
                    new List<string>()
                );
                yield return (
                    new GrantAttributeToCreate
                    {
                        Name = "GA_002",
                        Description = "Description for GA_002",
                        Disable = true,
                        DataTypeId = GrantAttributeDataType.Date
                    },
                    true,
                    new List<string>()
                );
            }
        }

        private static GrantAttributeCreateValidator CreateSubjectUnderTest()
        {
            return new GrantAttributeCreateValidator();
        }
    }
}
