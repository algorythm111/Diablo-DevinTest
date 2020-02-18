using System;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Securities.Enums;
using EM.Tests.BusinessObjectTests.Securities.Mocks;
using Xunit;

#pragma warning disable IDE0059
// ReSharper disable RedundantAssignment

namespace EM.Tests.BusinessObjectTests.Securities
{
    /// <summary>
    /// Unit tests related to the <see cref="SeedCapital"/> business object type.
    /// </summary>
    public sealed class SeedCapitalTests
    {
        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void CannotSaveInvalidSeedCapitalBusinessObject()
        {
            // Arrange
            const int companyId = 5;
            var mockRepository = new MockSeedCapitalRepository();
            var seed = CreateValidSeedCapital(SecurityType.ConvertibleDebt, companyId);
            seed.SecurityName = null;
            ISaveResult result = null;

            // Act
            result = seed.Save(mockRepository, 123, 22, 56);

            // Assert
            Assert.NotNull(result);
            Assert.False(result.Successful);
            Assert.False(result.RecordsChanged > 0);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void CannotSaveValidSeedCapitalBusinessObjectsWithIdenticalSeedCapitalStartingIds()
        {
            // Arrange
            const int   companyId             = 50;
            const int   equityHolderIdOne     = 57;
            const int   equityHolderIdTwo     = 58;
            const int   roleId                = 22;
            const int   startingSeedCapitalId = 20;
            const int   userId                = 1234;
            var         mockRepository        = new MockSeedCapitalRepository();
            var         securityOne           = CreateValidSeedCapital(SecurityType.ConvertibleDebt, companyId, startingSeedCapitalId);
            var         securityTwo           = CreateValidSeedCapital(SecurityType.ConvertibleDebt, companyId, startingSeedCapitalId);
            ISaveResult resultOne             = null;
            ISaveResult resultTwo             = null;

            // Act
            resultOne = securityOne.Save(mockRepository, userId, roleId, equityHolderIdOne);
            resultTwo = securityTwo.Save(mockRepository, userId, roleId, equityHolderIdTwo);

            // Assert
            Assert.NotNull(resultOne);
            Assert.NotNull(resultTwo);
            Assert.True(resultOne.Successful);
            Assert.False(resultTwo.Successful);
            Assert.True(resultOne.RecordsChanged > 0);
            Assert.False(resultTwo.RecordsChanged > 0);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void CanSaveValidSeedCapitalBusinessObject()
        {
            // Arrange
            const int companyId = 12314;
            var mockRepository = new MockSeedCapitalRepository();
            var seed = CreateValidSeedCapital(SecurityType.ConvertibleDebt, companyId);
            ISaveResult result = null;

            // Act
            result = seed.Save(mockRepository, 123, 22, 56);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Successful);
            Assert.True(result.RecordsChanged > 0);
        }

        #region test helpers

        private static SeedCapital CreateValidSeedCapital(SecurityType securityType, int companyId = 1,
            int seedCapitalStartingId = 1)
        {
            return new SeedCapital
                   {
                       AccrualDays = AccrualDaysType.ThreeSixtyFive,
                       AdditionalConversionCost = null,
                       BoardApprovalDate = DateTime.Now,
                       CompanyId = companyId,
                       ConversionPrice = 1m,
                       ConversionSecurityId = 1,
                       ConvertAccruedInterest = true,
                       DebtMaturityDate = DateTime.Now.AddYears(1),
                       DiscountPercentage = 1m,
                       FractionalSharePayoutMethod = FractionalPayoutMethodType.CashPayout,
                       Id = 0,
                       InterestCalculationFrequency = InterestCalculationFrequencyType.Monthly,
                       InterestCompounding = true,
                       InterestPaymentMethod = InterestPaymentMethodType.Accrued,
                       InterestRate = 2.5m,
                       InterestRateVariesOverTime = false,
                       MaxAuthorizedPrincipal = 15000000m,
                       PostMoneyValuation = null,
                       PreMoneyValuation = null,
                       SecurityName = "Test",
                       SecurityType = securityType,
                       SecurityTypeId = MockSeedCapitalRepository.GetSecurityTypeIdFromSecurityType(securityType),
                       SeedCapitalStartingNumber = seedCapitalStartingId,
                       SequenceNumber = 2,
                       ValuationCap = null
                   };
        }

        #endregion
    }
}