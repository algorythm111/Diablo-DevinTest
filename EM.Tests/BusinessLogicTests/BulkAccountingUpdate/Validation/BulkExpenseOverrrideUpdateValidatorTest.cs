using EM.BusinessLogic.BulkAccountingUpdate;
using EM.BusinessLogic.BulkAccountingUpdate.Override.Validation;
using FluentAssertions;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace EM.Tests.BusinessLogicTests.BulkAccountingUpdate.Validation
{
    [Trait("TestCategory", "UnitTest")]
    public class BulkExpenseOverrrideUpdateValidatorTest
    {
        [Theory]
        [MemberData(nameof(CreateValidationData))]
        public void Should_Validate(IList<BulkExpenseOverride> bulkExpenseOverride, bool valid, List<string> errorMessages)
        {
            // Arrange
            var sut = CreateSubjectUnderTest();

            //Act
            var result = sut.Validate(bulkExpenseOverride);

            //Assert
            result.IsValid.Should().Be(valid);
            result.Errors.Select(e => e.ErrorMessage).Should().BeEquivalentTo(errorMessages);
        }

        public static IEnumerable<object[]> CreateValidationData()
        {
            return Data().Select(validationData => new object[] { validationData.bulkExpenseOverrides, validationData.valid, validationData.errorMessages });
            IEnumerable<(IList<BulkExpenseOverride> bulkExpenseOverrides, bool valid, List<string> errorMessages)> Data()
            {
                yield return (
                    new List<BulkExpenseOverride>
                    {
                new BulkExpenseOverride
                {
                    CommonEquivalentExpenseToDate = 1,
                    ExpenseToDate = 1,
                    VestedExpense = 1
                }
                    },
                    true,
                    new List<string>()
                );
                yield return (
                    new List<BulkExpenseOverride>
                    {
                new BulkExpenseOverride
                {
                    CommonEquivalentExpenseToDate = 21,
                    ExpenseToDate = 21,
                    VestedExpense = 21
                }
                    },
                    true,
                    new List<string>()
                );
            }
        }

        private static BulkExpenseOverrrideUpdateValidator CreateSubjectUnderTest()
        {
            return new BulkExpenseOverrrideUpdateValidator();
        }
    }
}
