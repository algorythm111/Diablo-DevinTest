using EM.BusinessLogic.EquityHolderAttribute;
using EM.BusinessLogic.EquityHolderAttribute.Validation;
using FluentAssertions;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace EM.Tests.BusinessLogicTests.EquityHolderAttribute.Validation
{
    [Trait("TestCategory", "UnitTest")]
    public class EquityHolderAttributeUpdateValidatorTest
    {
        [Theory]
        [MemberData(nameof(CreateValidationData))]
        public void Should_Validate(EquityHolderAttributeToUpdate equityHolderAttributeToUpdate, bool valid, List<string> errorMessages)
        {
            // Arrange
            var sut = CreateSubjectUnderTest();

            // Act
            var result = sut.Validate(equityHolderAttributeToUpdate);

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
            return Data().Select(d => new object[] { d.equityHolderAttributeToCreate, d.valid, d.errorMessages });

            IEnumerable<(EquityHolderAttributeToUpdate equityHolderAttributeToCreate, bool valid, List<string> errorMessages)> Data()
            {
                yield return (
                     new EquityHolderAttributeToUpdate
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
                    new EquityHolderAttributeToUpdate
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

        private static EquityHolderAttributeUpdateValidator CreateSubjectUnderTest()
        {
            return new EquityHolderAttributeUpdateValidator();
        }
    }
}
