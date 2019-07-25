using EM.Entities.Repositories;
using Xunit;

namespace EM.Tests.RepositoryTests
{
    public class LongSharesRepositoryTests : BaseTest
    {
        [Theory]
        [InlineData(10, 0, 0, 0, 10)]
        [InlineData(10, 10, 0, 0, 20)]
        [InlineData(10, 0, 10, 0, 0)]
        [InlineData(10, 10, 10, 10, 0)]
        public void CalculateSharesAvailableForSaleTestValidValues(decimal lotShares, decimal sharesTransferedInto, decimal sharesSold, decimal sharesTransferedOut, decimal expected)
        {
            // Arrange
            // Act
            decimal actual = ((LongSharesRepository)LongSharesRepository).CalculateSharesAvailableForSale(lotShares, sharesTransferedInto, sharesSold, sharesTransferedOut);
            // Assert
            Assert.Equal(expected, actual);
        }


        [Theory]
        [InlineData(10, 0, 10)]
        [InlineData(10, 10, 20)]
        [InlineData(0, 10, 10)]
        public void CalculateSharesSoldOrTransferedValidValues(decimal sharesSold, decimal transferedOut, decimal expected)
        {
            // Arrange
            // Act
            decimal actual = ((LongSharesRepository)LongSharesRepository).CalculateSharesSoldOrTransfered(sharesSold, transferedOut);
            // Assert
            Assert.Equal(expected, actual);
        }

        [Theory(Skip ="Invalid data handling will be handled in the follow up stories")]
        [InlineData(10, 0, 20, 0, 0)]
        [InlineData(0, -10, 0, 0, 0)]
        [InlineData(10, 0, 10, -10, 0)]
        [InlineData(10, 0, -10, 0, 10)]
        public void CalculateSharesAvailableForSaleTestInvalidValues(decimal lotShares, decimal sharesTransferedInto, decimal sharesSold, decimal sharesTransferedOut, decimal expected)
        {
            // Arrange
            // Act
            decimal actual = ((LongSharesRepository)LongSharesRepository).CalculateSharesAvailableForSale(lotShares, sharesTransferedInto, sharesSold, sharesTransferedOut);
            // Assert
            Assert.Equal(expected, actual);
        }

        [Theory(Skip = "Invalid data handling will be handled in the follow up stories")]
        [InlineData(-10, 0, 0)]
        [InlineData(0, -10, 0)]
        [InlineData(-10, -10, 0)]
        public void CalculateSharesSoldOrTransferedInvalidValues(decimal sharesSold, decimal transferedOut, decimal expected)
        {
            // Arrange
            // Act
            decimal actual = ((LongSharesRepository)LongSharesRepository).CalculateSharesSoldOrTransfered(sharesSold, transferedOut);
            // Assert
            Assert.Equal(expected, actual);
        }
    }
}
