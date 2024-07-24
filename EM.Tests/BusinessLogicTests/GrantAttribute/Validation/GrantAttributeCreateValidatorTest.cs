using EM.BusinessLogic.GrantAttribute;
using EM.BusinessLogic.GrantAttribute.Validation;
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
                         DataTypeId = BusinessLogic.Enums.GrantAttributeDataType.Date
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
                        DataTypeId = BusinessLogic.Enums.GrantAttributeDataType.Date,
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
                        DataTypeId = BusinessLogic.Enums.GrantAttributeDataType.Date,
                        ListOfValues = new List<GrantAttributeListValueResult>(new GrantAttributeListValueResult[101])
                    },
                    false,
                    new List<string> { ListOfValueLimit }
                );
            }
        }

        private static GrantAttributeCreateValidator CreateSubjectUnderTest()
        {
            return new GrantAttributeCreateValidator();
        }
    }
}
