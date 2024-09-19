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
    public class GrantAttributeUpdateValidatorTest
    {
        [Theory]
        [MemberData(nameof(UpdateValidationData))]
        public void Should_Validate(GrantAttributeToUpdate grantAttributeToUpdate, bool valid, List<string> errorMessages)
        {
            // Arrange
            var sut = CreateSubjectUnderTest();

            // Act
            var result = sut.Validate(grantAttributeToUpdate);

            // Assert
            result.IsValid
                .Should()
                .Be(valid);

            result.Errors.Select(e => e.ErrorMessage)
                .Should()
                .BeEquivalentTo(errorMessages);
        }

        public static IEnumerable<object[]> UpdateValidationData()
        {
            return Data().Select(d => new object[] { d.grantAttributeToUpdate, d.valid, d.errorMessages });

            IEnumerable<(GrantAttributeToUpdate grantAttributeToUpdate, bool valid, List<string> errorMessages)> Data()
            {
                yield return (
                     new GrantAttributeToUpdate
                     {
                         Id = 1,
                         Name = "GA_001",
                         Disable = false,
                         DisplayOrder = 1,
                         ListOfValues = default,
                         DeletedListOfValues = default,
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
