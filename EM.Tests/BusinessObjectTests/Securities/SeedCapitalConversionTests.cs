using System;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Securities;
using EM.Tests.BusinessObjectTests.Securities.Mocks;
using EM.Utilities.Extensions;
using Xunit;

// ReSharper disable RedundantAssignment

namespace EM.Tests.BusinessObjectTests.Securities
{
    public sealed class SeedCapitalConversionTests
    {
        private readonly ISeedCapitalRepository _seedCapitalRepository;

        public SeedCapitalConversionTests()
        {
            _seedCapitalRepository = new MockSeedCapitalRepository();
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void CanSaveValidSeedCapitalConversionBusinessObject()
        {
            // Arrange
            var conversion = CreateValidSeedCapitalConversionObject();
            ISaveResult result = null;

            // Act
            result = conversion?.Save(_seedCapitalRepository, 123, 22, conversion.CompanyId.ToInt());

            // Assert
            Assert.NotNull(conversion);
            Assert.NotNull(result);
        }

        #region test helpers

        private static SeedCapitalConversion CreateValidSeedCapitalConversionObject(int companyId = 1,
            int equityHolderId = 12)
        {
            return new SeedCapitalConversion
                   {
                       AdditionalConversionCost = 0m,
                       ApprovalDate = DateTime.Now.AddDays(-4).Date,
                       CompanyId = companyId,
                       ConversionDate = DateTime.Now.Date,
                       ConversionInterest = 4356.7891m,
                       ConversionResidual = 45.12m,
                       ConversionShares = Convert.ToInt32(Math.Floor(104356.7891 / 8.75)),
                       DebtIdNumber = "0001",
                       DiscountPercentage = 0,
                       DiscountPurchasePrice = 8.75m,
                       EquityHolderId = equityHolderId,
                       PricePerShare = 8.75m,
                       Principal = 100000m,
                       TotalConversionAmount = 104356.7891m,
                       TotalConversionShares = Convert.ToInt32(Math.Floor(104356.7891 / 8.75))
                   };
        }

        #endregion
    }
}