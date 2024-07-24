using EM.BusinessLogic.GrantAttribute;
using EM.BusinessLogic.GrantAttribute.Validation;
using FluentAssertions;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using Xunit;

namespace EM.Tests.BusinessLogicTests.GrantAttribute.Validation
{
    [Trait("TestCategory", "UnitTest")]
    public class GrantAttributeValidatorTest
    {
        [Theory]
        [MemberData(nameof(ValidationData))]
        public void Should_Validate(GrantAttributeBase grantAttributeBase, bool valid, List<string> errorMessages)
        {
            // Arrange
            var sut = CreateSubjectUnderTest();

            // Act
            var result = sut.Validate(grantAttributeBase);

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
            return Data().Select(d => new object[] { d.grantAttributeBase, d.valid, d.errorMessages });

            IEnumerable<(GrantAttributeBase grantAttributeBase, bool valid, List<string> errorMessages)> Data()
            {

                yield return (
                     new GrantAttributeBase() { DataTypeId = BusinessLogic.Enums.GrantAttributeDataType.Date},
                     false,
                     new List<string>
                     {
                        "'Name' must not be empty."
                     }
                 );

                yield return (
                    new GrantAttributeBase
                    {
                        Name = string.Empty,
                        DataTypeId = BusinessLogic.Enums.GrantAttributeDataType.Date 
                    },
                    false,
                    new List<string>
                    {
                        "'Name' must not be empty."
                    }
                );

                yield return (
                    new GrantAttributeBase
                    {
                        Name = "GA_001 GA_001 GA_001 GA_001 GA_001 GA_001 GA_001 GA_001",
                        Disable = false,
                        DataTypeId = BusinessLogic.Enums.GrantAttributeDataType.Date
                    },
                    false,
                    new List<string>
                    {
                        "The length of 'Name' must be 50 characters or fewer. You entered 55 characters."
                    }
                );

                yield return (
                    new GrantAttributeBase
                    {
                        Name = "GA_001 GA_001 GA_001 GA_001 GA_001 GA_001 GA_001",
                        Description = "GA_001 GA_001 GA_001 GA_001 GA_001 GA_001 GA_001 GA_001 GA_001 GA_001 GA_001 GA_001 GA_001 GA_001 GA_001 GA_001",
                        Disable = false,
                        DataTypeId = BusinessLogic.Enums.GrantAttributeDataType.Date
                    },
                    false,
                    new List<string>
                    {
                        "The length of 'Description' must be 100 characters or fewer. You entered 111 characters."
                    }
                );
                yield return (
                    new GrantAttributeBase
                    {
                        Name = "GA_001",
                        Disable = false,
                        DataTypeId = BusinessLogic.Enums.GrantAttributeDataType.Date
                    },
                    true,
                    new List<string>()
                );
                yield return (
                    new GrantAttributeBase
                    {
                        Name = "GA_002",
                        Description = "Description for GA_002",
                        Disable = true,
                        DataTypeId = BusinessLogic.Enums.GrantAttributeDataType.Date
                    },
                    true,
                    new List<string>()
                );
            }
        }

        private static GrantAttributeValidator CreateSubjectUnderTest()
        {
            return new GrantAttributeValidator();
        }
    }
}
