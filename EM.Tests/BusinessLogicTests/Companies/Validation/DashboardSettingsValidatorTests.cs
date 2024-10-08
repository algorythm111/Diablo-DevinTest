using EM.BusinessLogic.Companies;
using EM.BusinessLogic.Companies.Validation;
using Xunit;

namespace EM.Tests.BusinessLogicTests.Companies.Validation
{
    [Trait("TestCategory", "UnitTest")]
    public class DashboardSettingsValidatorTests
    {
        [Theory]
        [InlineData(true, 12.35, null, true)]
        [InlineData(true, null, 12.35, true)]
        [InlineData(false, 12.35, null, true)]
        [InlineData(false, null, 12.35, true)]
        [InlineData(true, 58.65223, 12.35, true)]
        [InlineData(true, 12.35, 58.65223, true)]
        [InlineData(false, 58.65223, 12.35, true)]
        [InlineData(false, null, null, true)]
        [InlineData(true, null, null, false)]
        [InlineData(true, -15.8882, null, false)]
        [InlineData(true, null, -15.8882, false)]
        [InlineData(false, null, -15.8882, true)]
        [InlineData(true, -598.23, -22.612, false)]
        [InlineData(true, -22.612, -598.23, false)]
        [InlineData(true, 12.682, -15.8882, false)]
        [InlineData(true, -15.8882, 12.682, false)]
        public void CompanySettingsValidator_EstimatedPriceValueValidationTests(bool showEstimatedPriceValue,
            double? priceValue1, double? priveValue2, bool expectSuccess) 
        {
            // Arrange
            var validator = new DashboardSettingsValidator();
            var bo = new DashboardSettings
            {
                ShowEstimatedPriceValue = showEstimatedPriceValue,
                EstimatedPriceValue1 = (decimal?)priceValue1,
                EstimatedPriceValue2 = (decimal?)priveValue2
            };
            
            // Act
            var result = validator.Validate(bo);

            // Assert
            Assert.Equal(expectSuccess, result.IsValid);
        }
    }
}