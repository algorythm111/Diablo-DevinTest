using System;
using System.Collections.Generic;
using System.Linq;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Securities.Enums;
using EM.Tests.BusinessObjectTests.Securities.Mocks;
using FluentValidation.Results;
using Xunit;

// ReSharper disable RedundantAssignment

namespace EM.Tests.BusinessObjectTests.Securities
{
    /// <summary>
    /// Unit tests related to validation of the <see cref="SeedCapital"/> business object.
    /// </summary>
    public sealed class SeedCapitalValidationTests : BaseTest
    {
        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void InvalidAccualDaysPropertyFailsValidation()
        {
            // Arrange
            var seed = CreateValidSeedCapitalObject(SecurityType.ConvertibleDebt);
            seed.AccrualDays = AccrualDaysType.Unknown;

            // Act
            var result = seed.Validate();

            // Assert
            Assert.False(result.IsValid);
            Assert.NotEmpty(result.Errors);
            Assert.Equal(1, result.Errors.Count);
            Assert.Equal(nameof(SeedCapital.AccrualDays), result.Errors[0].PropertyName);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void InvalidAdditionalConversionCostPropertyFailsValidation()
        {
            // Arrange
            var seed1 = CreateValidSeedCapitalObject(SecurityType.ConvertibleDebt);
            seed1.AdditionalConversionCost = null;
            var seed2 = CreateValidSeedCapitalObject(SecurityType.ConvertibleDebt);
            seed2.AdditionalConversionCost = -1000000m;
            var seed3 = CreateValidSeedCapitalObject(SecurityType.ConvertibleDebt);
            seed3.AdditionalConversionCost = 1000000m;

            // Act
            var result1 = seed1.Validate();
            var result2 = seed2.Validate();
            var result3 = seed3.Validate();

            // Assert
            Assert.True(result1.IsValid);
            Assert.Empty(result1.Errors);
            
            Assert.False(result2.IsValid);
            Assert.NotEmpty(result2.Errors);
            Assert.Equal(1, result2.Errors.Count);
            Assert.Equal(nameof(SeedCapital.AdditionalConversionCost), result2.Errors[0].PropertyName);

            Assert.False(result3.IsValid);
            Assert.NotEmpty(result3.Errors);
            Assert.Equal(1, result3.Errors.Count);
            Assert.Equal(nameof(SeedCapital.AdditionalConversionCost), result3.Errors[0].PropertyName);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void InvalidBoardApprovalDateFailsValidation()
        {
            // Arrange
            var seed = CreateValidSeedCapitalObject(SecurityType.ConvertibleDebt);
            seed.BoardApprovalDate = default(DateTime);

            // Act
            var result = seed.Validate();

            // Assert
            Assert.False(result.IsValid);
            Assert.NotEmpty(result.Errors);
            Assert.Equal(1, result.Errors.Count);
            Assert.Equal(nameof(SeedCapital.BoardApprovalDate), result.Errors[0].PropertyName);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void InvalidDebtMaturityDatePropertyFailsValidation()
        {
            // Arrange
            var seed = CreateValidSeedCapitalObject(SecurityType.ConvertibleDebt);
            seed.DebtMaturityDate = default(DateTime);

            // Act
            var result = seed.Validate();

            // Assert
            Assert.False(result.IsValid);
            Assert.NotEmpty(result.Errors);
            Assert.Equal(1, result.Errors.Count);
            Assert.Equal(nameof(SeedCapital.DebtMaturityDate), result.Errors[0].PropertyName);
        }
       
        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void InvalidDiscountPercentagePropertyFailsValidation()
        {
            // Arrange
            var seed1 = CreateValidSeedCapitalObject(SecurityType.ConvertibleDebt);
            seed1.DiscountPercentage = null;
            var seed2 = CreateValidSeedCapitalObject(SecurityType.ConvertibleDebt);
            seed2.DiscountPercentage = -1m;
            var seed3 = CreateValidSeedCapitalObject(SecurityType.ConvertibleDebt);
            seed3.DiscountPercentage = 101m;

            // Act
            var result1 = seed1.Validate();
            var result2 = seed2.Validate();
            var result3 = seed3.Validate();

            // Assert
            Assert.True(result1.IsValid);
            Assert.Empty(result1.Errors);

            Assert.False(result2.IsValid);
            Assert.NotEmpty(result2.Errors);
            Assert.Equal(1, result2.Errors.Count);
            Assert.Equal(nameof(SeedCapital.DiscountPercentage), result2.Errors[0].PropertyName);

            Assert.False(result3.IsValid);
            Assert.NotEmpty(result3.Errors);
            Assert.Equal(1, result3.Errors.Count);
            Assert.Equal(nameof(SeedCapital.DiscountPercentage), result3.Errors[0].PropertyName);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void InvalidFractionalSharePayoutMethodPropertyFailsValidation()
        {
            // Arrange
            var seed = CreateValidSeedCapitalObject(SecurityType.ConvertibleDebt);
            seed.FractionalSharePayoutMethod = FractionalPayoutMethodType.Unknown;

            // Act
            var result = seed.Validate();

            // Assert
            Assert.False(result.IsValid);
            Assert.NotEmpty(result.Errors);
            Assert.Equal(1, result.Errors.Count);
            Assert.Equal(nameof(SeedCapital.FractionalSharePayoutMethod), result.Errors[0].PropertyName);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void InvalidInterestCalculationFrequencyPropertyFailsValidation()
        {
            // Arrange
            var seed = CreateValidSeedCapitalObject(SecurityType.ConvertibleDebt);
            seed.InterestCalculationFrequency = InterestCalculationFrequencyType.Unknown;

            // Act
            var result = seed.Validate();

            // Assert
            Assert.False(result.IsValid);
            Assert.NotEmpty(result.Errors);
            Assert.Equal(1, result.Errors.Count);
            Assert.Equal(nameof(SeedCapital.InterestCalculationFrequency), result.Errors[0].PropertyName);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void InvalidInterestPaymentMethodPropertyFailsValidation()
        {
            // Arrange
            var seed = CreateValidSeedCapitalObject(SecurityType.ConvertibleDebt);
            seed.InterestPaymentMethod = InterestPaymentMethodType.Unknown;

            // Act
            var result = seed.Validate();

            // Assert
            Assert.False(result.IsValid);
            Assert.NotEmpty(result.Errors);
            Assert.Equal(1, result.Errors.Count);
            Assert.Equal(nameof(SeedCapital.InterestPaymentMethod), result.Errors[0].PropertyName);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void InvalidInterestRatePropertyFailsValidation()
        {
            // Arrange
            var seed1 = CreateValidSeedCapitalObject(SecurityType.ConvertibleDebt);
            seed1.InterestRate = -1m;
            var seed2 = CreateValidSeedCapitalObject(SecurityType.ConvertibleDebt);
            seed2.InterestRate = -101m;

            // Act
            var result1 = seed1.Validate();
            var result2 = seed2.Validate();

            // Assert
            Assert.False(result1.IsValid);
            Assert.NotEmpty(result1.Errors);
            Assert.Equal(1, result1.Errors.Count);
            Assert.Equal(nameof(SeedCapital.InterestRate), result1.Errors[0].PropertyName);

            Assert.False(result2.IsValid);
            Assert.NotEmpty(result2.Errors);
            Assert.Equal(1, result2.Errors.Count);
            Assert.Equal(nameof(SeedCapital.InterestRate), result2.Errors[0].PropertyName);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void InvalidMaxAuthorizedPrincipalPropertyFailsValidation()
        {
            // Arrange
            var seed1 = CreateValidSeedCapitalObject(SecurityType.ConvertibleDebt);
            seed1.MaxAuthorizedPrincipal = -1m;
            var seed2 = CreateValidSeedCapitalObject(SecurityType.ConvertibleDebt);
            seed2.MaxAuthorizedPrincipal = 0.0m;

            // Act
            var result1 = seed1.Validate();
            var result2 = seed2.Validate();

            // Assert
            Assert.False(result1.IsValid);
            Assert.NotEmpty(result1.Errors);
            Assert.Equal(1, result1.Errors.Count);
            Assert.Equal(nameof(SeedCapital.MaxAuthorizedPrincipal), result1.Errors[0].PropertyName);

            Assert.False(result2.IsValid);
            Assert.NotEmpty(result2.Errors);
            Assert.Equal(1, result2.Errors.Count);
            Assert.Equal(nameof(SeedCapital.MaxAuthorizedPrincipal), result2.Errors[0].PropertyName);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void InvalidSecurityNamePropertyFailsValidation()
        {
            // Arrange
            var seed1 = CreateValidSeedCapitalObject(SecurityType.ConvertibleDebt);
            seed1.SecurityName = null;
            var seed2 = CreateValidSeedCapitalObject(SecurityType.ConvertibleDebt);
            seed2.SecurityName = string.Empty;
            var seed3 = CreateValidSeedCapitalObject(SecurityType.ConvertibleDebt);
            seed3.SecurityName = "Some string longer than fifty characters in length!";

            // Act
            var result1 = seed1.Validate();
            var result2 = seed2.Validate();
            var result3 = seed3.Validate();

            // Assert
            Assert.False(result1.IsValid);
            Assert.NotEmpty(result1.Errors);
            Assert.Equal(1, result1.Errors.Count);
            Assert.Equal(nameof(SeedCapital.SecurityName), result1.Errors[0].PropertyName);

            Assert.False(result2.IsValid);
            Assert.NotEmpty(result2.Errors);
            Assert.Equal(1, result2.Errors.Count);
            Assert.Equal(nameof(SeedCapital.SecurityName), result2.Errors[0].PropertyName);

            Assert.False(result3.IsValid);
            Assert.NotEmpty(result3.Errors);
            Assert.Equal(1, result3.Errors.Count);
            Assert.Equal(nameof(SeedCapital.SecurityName), result3.Errors[0].PropertyName);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void InvalidValuationCapPropertyFailsValidation()
        {
            // Arrange
            var seed = CreateValidSeedCapitalObject(SecurityType.ConvertibleDebt);
            seed.ValuationCap = -1m;

            // Act
            var result = seed.Validate();

            // Assert

            Assert.False(result.IsValid);
            Assert.NotEmpty(result.Errors);
            Assert.Equal(1, result.Errors.Count);
            Assert.Equal(nameof(SeedCapital.ValuationCap), result.Errors[0].PropertyName);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void InvalidVariableInterestRatePeriodsFailsValidationWhenDatesOverlap()
        {
            // Arrange
            var seed = CreateValidSeedCapitalObject(SecurityType.ConvertibleDebt, true);
            var interestRates = seed.InterestRates.OrderBy(d => d.From).ToArray();
            Assert.NotEmpty(interestRates);
            Assert.True(interestRates.Length > 1);

            // ex: From 1/1/2018 - To 1/31/2018
            var interestRate1 = interestRates[0];
            // ex: From 2/1/2018 - To 2/28/2018
            var interestRate2 = interestRates[1];
            
            // Make first period To date equal second period From date minus a few days to create overlap
            // ex: From 1/1/2018  - To 1/31/2018
            // ex: From 1/30/2018 - To 2/28/2018
            interestRate1.To = interestRate2.From.Date.AddDays(1);

            seed.InterestRates.Clear();
            seed.InterestRates.AddRange(interestRates);

            // Act
            var result = seed.Validate();

            // Assert
            Assert.False(result.IsValid);
            Assert.NotEmpty(result.Errors);
            Assert.Equal(1, result.Errors.Count);
            Assert.Equal(nameof(SeedCapital.InterestRates), result.Errors.First().PropertyName);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void InvalidVariableInterestRatePeriodsFailsValidationWhenFromDateIsGreaterThanToDate()
        {
            // Arrange
            var seed = CreateValidSeedCapitalObject(SecurityType.ConvertibleDebt);
            seed.InterestRateVariesOverTime = true;
            seed.InterestRates.Add(CreateVariableInterestRate(seed.Id, DateTime.Now.AddDays(1),
                DateTime.Now));

            // Act
            var result = seed.Validate();

            // Assert
            Assert.False(result.IsValid);
            Assert.NotEmpty(result.Errors);
            Assert.Equal(1, result.Errors.Count);
            Assert.EndsWith(nameof(InterestRate.From), result.Errors.First().PropertyName);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void InvalidVariableInterestRatePeriodsFailsValidationWhenGapExistsInDates()
        {
            // Arrange
            var seed = CreateValidSeedCapitalObject(SecurityType.ConvertibleDebt, true);
            var interestRates = seed.InterestRates.OrderBy(d => d.From).ToArray();
            Assert.NotEmpty(interestRates);
            Assert.True(interestRates.Length > 1);

            // ex: From 1/1/2018 - To 1/31/2018
            var interestRate1 = interestRates[0];
            // ex: From 2/1/2018 - To 2/28/2018
            var interestRate2 = interestRates[1];
            
            // Make second period From date equal first period To date plus a few days to create gap
            // ex: From 1/1/2018  - To 1/31/2018
            // ex: From 2/2/2018 - To 2/28/2018
            interestRate2.From = interestRate1.To.AddDays(2).Date;
 
            seed.InterestRates.Clear();
            seed.InterestRates.AddRange(interestRates);

            // Act
            var result = seed.Validate();

            // Assert
            Assert.False(result.IsValid);
            Assert.NotEmpty(result.Errors);
            Assert.Equal(1, result.Errors.Count);
            Assert.Equal(nameof(SeedCapital.InterestRates), result.Errors.First().PropertyName);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void InvalidVariableInterestRatePeriodsFailsValidationWhenToDateIsEqualToFromDate()
        {
            // Arrange
            var seed = CreateValidSeedCapitalObject(SecurityType.ConvertibleDebt);
            seed.InterestRateVariesOverTime = true;
            seed.InterestRates.Add(CreateVariableInterestRate(seed.Id, DateTime.Now, DateTime.Now));

            // Act
            var result = seed.Validate();

            // Assert
            Assert.False(result.IsValid);
            Assert.NotEmpty(result.Errors);
            Assert.Equal(1, result.Errors.Count);
            Assert.EndsWith(nameof(InterestRate.From), result.Errors.First().PropertyName);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void InvalidVariableInterestRatesRateFailsValidation()
        {
            // Arrange
            ValidationResult result1 = null;
            ValidationResult result2 = null;
            var seed1 = CreateValidSeedCapitalObject(SecurityType.ConvertibleDebt, true);
            var rate1 = seed1.InterestRates.FirstOrDefault();
            if (rate1 != null) {
                rate1.Rate = -1m;
            }

            var seed2 = CreateValidSeedCapitalObject(SecurityType.ConvertibleDebt, true);
            var rate2 = seed2.InterestRates.FirstOrDefault();
            if (rate2 != null) {
                rate2.To = rate2.To.AddDays(2);
            }

            // Act
            result1 = seed1.Validate();
            result2 = seed2.Validate();

            // Assert
            Assert.NotNull(rate1);
            Assert.NotNull(result1);
            Assert.False(result1.IsValid);
            Assert.NotEmpty(result1.Errors);
            Assert.Equal(1, result1.Errors.Count);
            Assert.EndsWith(nameof(InterestRate.Rate), result1.Errors.First().PropertyName);

            Assert.NotNull(rate2);
            Assert.NotNull(result2);
            Assert.False(result2.IsValid);
            Assert.NotEmpty(result2.Errors);
            Assert.Equal(1, result2.Errors.Count);
            Assert.Equal(nameof(SeedCapital.InterestRates), result2.Errors.First().PropertyName);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void ValidSeedCapitalObjectPassesValidation()
        {
            // Arrange
            var seed = CreateValidSeedCapitalObject(SecurityType.ConvertibleDebt);

            // Act
            var result = seed.Validate();

            // Assert
            Assert.True(result.IsValid);
            Assert.Empty(result.Errors);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void ValidSeedCapitalObjectWithVariableInterestRatesPassesValidation()
        {
            // Arrange
            var seed = CreateValidSeedCapitalObject(SecurityType.ConvertibleDebt, true);

            // Act
            var result = seed.Validate();

            // Assert
            Assert.True(result.IsValid);
            Assert.Empty(result.Errors);
        }

        #region test helpers

        private static SeedCapital CreateValidSeedCapitalObject(SecurityType securityType, 
            bool includeValidVariableInterestRates = false)
        {
            var seed = new SeedCapital
                   {
                       AccrualDays = AccrualDaysType.ThreeSixtyFive,
                       AdditionalConversionCost = null,
                       BoardApprovalDate = DateTime.Now,
                       CompanyId = 1,
                       ConversionPrice = 1m,
                       ConversionSecurityId = 1,
                       ConvertAccruedInterest = false,
                       DebtMaturityDate = DateTime.Now.AddYears(1),
                       DiscountPercentage = 1m,
                       FractionalSharePayoutMethod = FractionalPayoutMethodType.CashPayout,
                       Id = NextSeedCapitalId,
                       InterestCalculationFrequency = InterestCalculationFrequencyType.Monthly,
                       InterestCompounding = false,
                       InterestPaymentMethod = InterestPaymentMethodType.Accrued,
                       InterestRate = 2.5m,
                       InterestRateVariesOverTime = includeValidVariableInterestRates,
                       MaxAuthorizedPrincipal = 5m,
                       PostMoneyValuation = 2000000m,
                       PreMoneyValuation = 1000000m,
                       SecurityName = "Test",
                       SecurityType = securityType,
                       SecurityTypeId = MockSeedCapitalRepository.GetSecurityTypeIdFromSecurityType(securityType),
                       SeedCapitalStartingNumber = NextSeedCapitalStartingId,
                       SequenceNumber = NextSequenceNumber,
                       ValuationCap = null
                   };

            if (includeValidVariableInterestRates) {
                seed.InterestRates.AddRange(CreateValidVariableInterestRates(seed.Id));
            }

            return seed;
        }

        private static IEnumerable<InterestRate> CreateValidVariableInterestRates(int seedCapitalId)
        {
            var baseFromDate = DateTime.Now.Date;
            return new[]
                   {
                       CreateVariableInterestRate(seedCapitalId, baseFromDate, baseFromDate.AddDays(6)),
                       CreateVariableInterestRate(seedCapitalId, baseFromDate.AddDays(7), baseFromDate.AddDays(13)),
                       CreateVariableInterestRate(seedCapitalId, baseFromDate.AddDays(14), baseFromDate.AddDays(20))
                   };
        }

        private static InterestRate CreateVariableInterestRate(int seedCapitalId, DateTime from,
            DateTime to)
        {
            return new InterestRate
                   {
                       From = from.Date,
                       Id = NextVariableInterestRateId,
                       Rate = 3.25m,
                       SecurityId = seedCapitalId,
                       To = to.Date
                   };
        }

        private static int _seedCapitalId;
        private static int _seedCapitalStartingId;
        private static int _sequenceNumber;
        private static int _variableInterestRateId;

        private static int NextSeedCapitalId
        {
            get { return ++_seedCapitalId; }
        }

        private static int NextSeedCapitalStartingId
        {
            get { return ++_seedCapitalStartingId; }
        }

        private static int NextSequenceNumber
        {
            get { return ++_sequenceNumber; }
        }

        private static int NextVariableInterestRateId
        {
            get { return ++_variableInterestRateId; }
        }

        #endregion
    }
}