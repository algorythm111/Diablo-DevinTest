using System;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Securities.Enums;
using EM.BusinessLogic.Transactions;
using EM.Entities.Repositories.Infrastructure;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Xunit;
using Assert = Xunit.Assert;

namespace EM.Tests.BusinessObjectTests.Securities
{
    /// <summary>
    /// Tests for verifying results of the <see cref="ConversionCalculator"/> class.
    /// </summary>
    public sealed class ConversionCalculatorTests
    {
        [Fact]
        [Trait("Category", "Unit Test")]
        public void CalculatingInterestWithEndDateLessThanStartDateThrowsArgumentException()
        {
            // Arrange
            const decimal         principal    = 120000m;
            const decimal         interestRate = 0.05m;
            const AccrualDaysType daysInYear   = AccrualDaysType.ThreeSixtyFive;
            const InterestCalculationFrequencyType interestCalculationFrequency =
                InterestCalculationFrequencyType.Quarterly;
            var endDate   = new DateTime(2018, 2, 20);
            var startDate = new DateTime(2019, 1, 1);

            // Act/Assert
            var exception = Assert.Throws<ArgumentException>(() => ConversionCalculator
                                               .CalculateCompoundingInterestAccruedToDate(principal,
                                                   startDate, endDate, interestRate, 
                                                   daysInYear,interestCalculationFrequency));
            Assert.NotNull(exception);
            Assert.Equal(typeof(ArgumentException), exception.GetType());
            Assert.False(string.IsNullOrWhiteSpace(exception.Message));
        }

        [Fact]
        [Trait("Category", "Unit Test")]
        public void CalculatingInterestWithInterestRateLessThanZeroThrowsArgumentException()
        {
            // Arrange
            const decimal         principal    = 120000m;
            const decimal         interestRate = -0.0456m;
            const AccrualDaysType daysInYear   = AccrualDaysType.ThreeSixtyFive;
            const InterestCalculationFrequencyType interestCalculationFrequency =
                InterestCalculationFrequencyType.Quarterly;
            var endDate   = new DateTime(2019, 2, 20);
            var startDate = new DateTime(2018, 1, 1);

            // Act/Assert
            var exception = Assert.Throws<ArgumentException>(() => ConversionCalculator
                                                                 .CalculateCompoundingInterestAccruedToDate(principal,
                                                                     startDate, endDate, interestRate, 
                                                                     daysInYear,interestCalculationFrequency));
            Assert.NotNull(exception);
            Assert.Equal(typeof(ArgumentException), exception.GetType());
            Assert.False(string.IsNullOrWhiteSpace(exception.Message));
        }

        [Fact]
        [Trait("Category", "Unit Test")]
        public void CalculatingInterestWithPrincipalLessThanZeroThrowsArgumentException()
        {
            // Arrange
            const decimal         principal    = -1m;
            const decimal         interestRate = 0.05m;
            const AccrualDaysType daysInYear   = AccrualDaysType.ThreeSixtyFive;
            const InterestCalculationFrequencyType interestCalculationFrequency =
                InterestCalculationFrequencyType.Quarterly;
            var endDate   = new DateTime(2019, 2, 20);
            var startDate = new DateTime(2018, 1, 1);

            // Act/Assert
            var exception = Assert.Throws<ArgumentException>(() => ConversionCalculator
                                                                 .CalculateCompoundingInterestAccruedToDate(principal,
                                                                     startDate, endDate, interestRate, 
                                                                     daysInYear,interestCalculationFrequency));
            Assert.NotNull(exception);
            Assert.Equal(typeof(ArgumentException), exception.GetType());
            Assert.False(string.IsNullOrWhiteSpace(exception.Message));
        }

        [Fact]
        [Trait("Category", "Unit Test")]
        public void CalculatingInterestWithUnknownAccrualDaysValuesThrowsArgumentException()
        {
            // Arrange
            const decimal         principal    = 120000m;
            const decimal         interestRate = 0.05m;
            const AccrualDaysType daysInYear   = AccrualDaysType.Unknown;
            const InterestCalculationFrequencyType interestCalculationFrequency =
                InterestCalculationFrequencyType.Quarterly;
            var endDate   = new DateTime(2019, 2, 20);
            var startDate = new DateTime(2018, 1, 1);

            // Act/Assert
            var exception = Assert.Throws<ArgumentException>(() => ConversionCalculator
                                                                 .CalculateCompoundingInterestAccruedToDate(principal,
                                                                     startDate, endDate, interestRate, 
                                                                     daysInYear,interestCalculationFrequency));
            Assert.NotNull(exception);
            Assert.Equal(typeof(ArgumentException), exception.GetType());
            Assert.False(string.IsNullOrWhiteSpace(exception.Message));
        }

        [Fact]
        [Trait("Category", "Unit Test")]
        public void CalculatingInterestWithUnknownInterestCalculationFrequencyValueThrowsArgumentException()
        {
            // Arrange
            const decimal         principal    = 120000m;
            const decimal         interestRate = 0.05m;
            const AccrualDaysType daysInYear   = AccrualDaysType.ThreeSixtyFive;
            const InterestCalculationFrequencyType interestCalculationFrequency =
                InterestCalculationFrequencyType.Unknown;
            var endDate   = new DateTime(2019, 2, 20);
            var startDate = new DateTime(2018, 1, 1);

            // Act/Assert
            var exception = Assert.Throws<ArgumentException>(() => ConversionCalculator
                                                 .CalculateCompoundingInterestAccruedToDate(principal, startDate,
                                                     endDate, interestRate, daysInYear, 
                                                     interestCalculationFrequency));
            Assert.NotNull(exception);
            Assert.Equal(typeof(ArgumentException), exception.GetType());
            Assert.False(string.IsNullOrWhiteSpace(exception.Message));
        }

        [Fact]
        [Trait("Category", "Unit Test")]
        [Description("Verifies that we can correctly calculate compounding interest accrued to a date that is " +
                     "less than the debt's actual maturity date.")]
        public void CanCalculateCompoundingInterestToDateForImmatureDebtsAndGetExpectedResult()
        {
            // Arrange
            //   The following expected interest amounts used to validate results were obtained from the
            //   CapControls application using a convertible debt created for testing purposes
            const int             roundDecimalsToDigit            = 4;
            const decimal         expectedInterestForAnnually     = 4831.2082m;
            const decimal         expectedInterestForMonthy       = 4893.4019m;
            const decimal         expectedInterestForQuarterly    = 4886.9373m;
            const decimal         expectedInterestForSemiAnnually = 4868.1450m;
            const decimal         initialPrincipal                = 120000m;
            const decimal         interestRate                    = 0.035m;
            const AccrualDaysType daysInYear                      = AccrualDaysType.ThreeSixtyFive;
            
            var interestToDate = new DateTime(2019, 2, 22);
            var startDate = new DateTime(2018, 1, 1);

            // Act
            var annualInterestToDate = ConversionCalculator.CalculateCompoundingInterestAccruedToDate(initialPrincipal,
                startDate, interestToDate, interestRate, daysInYear, InterestCalculationFrequencyType.Annually);
            var monthlyInterestToDate = ConversionCalculator.CalculateCompoundingInterestAccruedToDate(initialPrincipal,
                startDate, interestToDate, interestRate, daysInYear, InterestCalculationFrequencyType.Monthly);
            var quarterlyInterestToDate = ConversionCalculator.CalculateCompoundingInterestAccruedToDate(initialPrincipal, 
                startDate,interestToDate, interestRate, daysInYear, InterestCalculationFrequencyType.Quarterly);
            var semiAnnuallyInterestToDate = ConversionCalculator.CalculateCompoundingInterestAccruedToDate(initialPrincipal,
                startDate, interestToDate, interestRate, daysInYear, InterestCalculationFrequencyType.SemiAnnually);

            var roundedAnnualInterestToDate            = Math.Round(annualInterestToDate, roundDecimalsToDigit);
            var roundedPrincipalPlusAnnualInterest     = Math.Round(annualInterestToDate + initialPrincipal, roundDecimalsToDigit);
            var roundedMonthlyInterestToDate           = Math.Round(monthlyInterestToDate, roundDecimalsToDigit);
            var roundedPrincipalPlusMonthlyInterest    = Math.Round(monthlyInterestToDate + initialPrincipal, roundDecimalsToDigit);
            var roundedQuarterlyInterestToDate         = Math.Round(quarterlyInterestToDate, roundDecimalsToDigit);
            var roundedPrincipalPlusQuarterlyInterest  = Math.Round(quarterlyInterestToDate + initialPrincipal, roundDecimalsToDigit);
            var roundedSemiAnnuallyInterestToDate      = Math.Round(semiAnnuallyInterestToDate, roundDecimalsToDigit);
            var roundedPrincipalPlusSemiAnnualInterest = Math.Round(semiAnnuallyInterestToDate + initialPrincipal, roundDecimalsToDigit);

            // Assert
            Assert.NotEqual(0m, annualInterestToDate);
            Assert.Equal(expectedInterestForAnnually, roundedAnnualInterestToDate);
            Assert.Equal(expectedInterestForAnnually + initialPrincipal, roundedPrincipalPlusAnnualInterest);

            Assert.NotEqual(0m, monthlyInterestToDate);
            Assert.Equal(expectedInterestForMonthy, roundedMonthlyInterestToDate);
            Assert.Equal(expectedInterestForMonthy + initialPrincipal, roundedPrincipalPlusMonthlyInterest);

            Assert.NotEqual(0m, quarterlyInterestToDate);
            Assert.Equal(expectedInterestForQuarterly, roundedQuarterlyInterestToDate);
            Assert.Equal(expectedInterestForQuarterly + initialPrincipal, roundedPrincipalPlusQuarterlyInterest);

            Assert.NotEqual(0m, semiAnnuallyInterestToDate);
            Assert.Equal(expectedInterestForSemiAnnually, roundedSemiAnnuallyInterestToDate);
            Assert.Equal(expectedInterestForSemiAnnually + initialPrincipal, roundedPrincipalPlusSemiAnnualInterest);
        }

        [Fact]
        [Trait("Category", "Unit Test")]
        [Description("Verifies that we can calculate compounding interest correctly for a debt whose interest " +
                     "start date and maturity date occur in the past")]
        public void CanCalculateCompoundingInterestToDateForMatureDebtsAndGetExpectedResult()
        {
            // Arrange
            //   The following expected interest amounts used to validate results were obtained from the
            //   CapControls application using a convertible debt created for testing purposes
            const int             roundDecimalsToDigit            = 4;
            const decimal         expectedInterestForAnnually     = 4200.0000m;
            const decimal         expectedInterestForMonthy       = 4268.0344m;
            const decimal         expectedInterestForQuarterly    = 4255.4473m;
            const decimal         expectedInterestForSemiAnnually = 4236.7500m;
            const decimal         initialPrincipal                = 120000m;
            const decimal         interestRate                    = 0.035m;
            const AccrualDaysType daysInYear                      = AccrualDaysType.ThreeSixtyFive;
            
            var interestToDate = new DateTime(2018, 12, 31);
            var startDate = new DateTime(2018, 1, 1);

            // Act
            var annualInterestToDate = ConversionCalculator.CalculateCompoundingInterestAccruedToDate(initialPrincipal,
                startDate, interestToDate, interestRate, daysInYear, InterestCalculationFrequencyType.Annually);
            var monthlyInterestToDate = ConversionCalculator.CalculateCompoundingInterestAccruedToDate(initialPrincipal,
                startDate, interestToDate, interestRate, daysInYear, InterestCalculationFrequencyType.Monthly);
            var quarterlyInterestToDate = ConversionCalculator.CalculateCompoundingInterestAccruedToDate(initialPrincipal, 
                startDate,interestToDate, interestRate, daysInYear, InterestCalculationFrequencyType.Quarterly);
            var semiAnnuallyInterestToDate = ConversionCalculator.CalculateCompoundingInterestAccruedToDate(initialPrincipal,
                startDate, interestToDate, interestRate, daysInYear, InterestCalculationFrequencyType.SemiAnnually);

            var roundedAnnualInterestToDate            = Math.Round(annualInterestToDate, roundDecimalsToDigit);
            var roundedPrincipalPlusAnnualInterest     = Math.Round(annualInterestToDate + initialPrincipal, roundDecimalsToDigit);
            var roundedMonthlyInterestToDate           = Math.Round(monthlyInterestToDate, roundDecimalsToDigit);
            var roundedPrincipalPlusMonthlyInterest    = Math.Round(monthlyInterestToDate + initialPrincipal, roundDecimalsToDigit);
            var roundedQuarterlyInterestToDate         = Math.Round(quarterlyInterestToDate, roundDecimalsToDigit);
            var roundedPrincipalPlusQuarterlyInterest  = Math.Round(quarterlyInterestToDate + initialPrincipal, roundDecimalsToDigit);
            var roundedSemiAnnuallyInterestToDate      = Math.Round(semiAnnuallyInterestToDate, roundDecimalsToDigit);
            var roundedPrincipalPlusSemiAnnualInterest = Math.Round(semiAnnuallyInterestToDate + initialPrincipal, roundDecimalsToDigit);

            // Assert
            Assert.NotEqual(0m, annualInterestToDate);
            Assert.Equal(expectedInterestForAnnually, roundedAnnualInterestToDate);
            Assert.Equal(expectedInterestForAnnually + initialPrincipal, roundedPrincipalPlusAnnualInterest);

            Assert.NotEqual(0m, monthlyInterestToDate);
            Assert.Equal(expectedInterestForMonthy, roundedMonthlyInterestToDate);
            Assert.Equal(expectedInterestForMonthy + initialPrincipal, roundedPrincipalPlusMonthlyInterest);

            Assert.NotEqual(0m, quarterlyInterestToDate);
            Assert.Equal(expectedInterestForQuarterly, roundedQuarterlyInterestToDate);
            Assert.Equal(expectedInterestForQuarterly + initialPrincipal, roundedPrincipalPlusQuarterlyInterest);

            Assert.NotEqual(0m, semiAnnuallyInterestToDate);
            Assert.Equal(expectedInterestForSemiAnnually, roundedSemiAnnuallyInterestToDate);
            Assert.Equal(expectedInterestForSemiAnnually + initialPrincipal, roundedPrincipalPlusSemiAnnualInterest);
        }

        [Fact]
        [Trait("Category", "Unit Test")]
        public void CanCalculateCompoundingInterestToDateAndGetExpectedResult()
        {
            // Arrange
            const decimal         expectedInterest = 4255.4473m;
            const decimal         principal        = 120000m;
            const decimal         interestRate     = 0.035m;
            const AccrualDaysType daysInYear       = AccrualDaysType.ThreeSixtyFive;
            const InterestCalculationFrequencyType interestCalculationFrequency =
                InterestCalculationFrequencyType.Quarterly;
            var debtMaturityDate = new DateTime(2022, 12, 31);
            var endDate   = new DateTime(2018, 12, 31);
            var startDate = new DateTime(2018, 1, 1);
            
            var issuance = new SeedCapitalSecurityTransaction
                           {
                               DebtIssued = principal,
                               InterestRate = interestRate,
                               InterestStartDate = startDate,
                           };
            var security = new SeedCapital
                           {
                               AccrualDays = daysInYear,
                               DebtMaturityDate = debtMaturityDate,
                               InterestCalculationFrequency = interestCalculationFrequency,
                               InterestCompounding = true,
                               InterestPaymentMethod = InterestPaymentMethodType.Accrued,
                               InterestRate = interestRate
                           };

            // Act
            var interestToDate = ConversionCalculator.CalculateCompoundingInterestAccruedToDate(principal, startDate,
                endDate, interestRate, daysInYear, interestCalculationFrequency);
            var interestToDateTwo = ConversionCalculator.CalculateInterestAccruedToDate(issuance, security, endDate);
            var roundedInterestToDate        = Math.Round(interestToDate, 4, MidpointRounding.AwayFromZero);
            var roundedPrincipalPlusInterest = Math.Round(interestToDate + principal, 4, MidpointRounding.AwayFromZero);

            // Assert
            Assert.NotEqual(0m, interestToDate);
            Assert.Equal(interestToDate, interestToDateTwo);
            Assert.Equal(expectedInterest, roundedInterestToDate);
            Assert.Equal(expectedInterest + principal, roundedPrincipalPlusInterest);
        }

        [Fact]
        [Trait("Category", "Unit Test")]
        public void CanCalculateNonCompoundingInterestToDateAndGetExpectedResult_Annually_ThreeSixty()
        {
            // Arrange
            const decimal         expectedInterest = 9.6667m;
            const decimal         principal        = 1000m;
            const decimal         interestRate     = 0.06m;
            const AccrualDaysType daysInYear       = AccrualDaysType.ThreeSixty;
            const InterestCalculationFrequencyType interestCalculationFrequency =
                InterestCalculationFrequencyType.Annually;
            var debtMaturityDate = new DateTime(2022, 12, 31);
            var endDate = new DateTime(2019, 2, 27);
            var startDate = new DateTime(2019, 1, 1);
            
            var issuance = new SeedCapitalSecurityTransaction
                           {
                               DebtIssued = principal,
                               InterestRate = interestRate * 100,
                               InterestStartDate = startDate
                           };
            var security = new SeedCapital
                           {
                               AccrualDays = daysInYear,
                               DebtMaturityDate = debtMaturityDate,
                               InterestCalculationFrequency = interestCalculationFrequency,
                               InterestCompounding = false,
                               InterestRate = interestRate * 100
                           };

            // Act
            var interestToDate = ConversionCalculator.CalculateSimpleInterestAccruedToDate(principal, startDate,
                endDate, interestRate, daysInYear, interestCalculationFrequency);
            var interestToDateTwo = ConversionCalculator.CalculateInterestAccruedToDate(issuance, security, endDate);
            var roundedInterestToDate        = Math.Round(interestToDate, 4, MidpointRounding.AwayFromZero);
            var roundedPrincipalPlusInterest = Math.Round(interestToDate + principal, 4, MidpointRounding.AwayFromZero);

            // Assert
            Assert.NotEqual(0m, interestToDate);
            Assert.Equal(interestToDate, interestToDateTwo);
            Assert.Equal(expectedInterest, roundedInterestToDate);
            Assert.Equal(expectedInterest + principal, roundedPrincipalPlusInterest);
        }

        [Fact]
        [Trait("Category", "Unit Test")]
        public void CanCalculateNonCompoundingInterestToDateAndGetExpectedResult_Annually_ThreeSixtyFive()
        {
            // Arrange
            const decimal         expectedInterest = 9.5342m;
            const decimal         principal        = 1000m;
            const decimal         interestRate     = 0.06m;
            const AccrualDaysType daysInYear       = AccrualDaysType.ThreeSixtyFive;
            const InterestCalculationFrequencyType interestCalculationFrequency =
                InterestCalculationFrequencyType.Annually;
            var debtMaturityDate = new DateTime(2022, 12, 31);
            var endDate = new DateTime(2019, 2, 27);
            var startDate = new DateTime(2019, 1, 1);
            
            var issuance = new SeedCapitalSecurityTransaction
                           {
                               DebtIssued = principal,
                               InterestRate = interestRate,
                               InterestStartDate = startDate
                           };
            var security = new SeedCapital
                           {
                               DebtMaturityDate = debtMaturityDate,
                               InterestRate = interestRate,
                               AccrualDays = daysInYear,
                               InterestCompounding = false,
                               InterestCalculationFrequency = interestCalculationFrequency
                           };

            // Act
            var interestToDate = ConversionCalculator.CalculateSimpleInterestAccruedToDate(principal, startDate,
                endDate, interestRate, daysInYear, interestCalculationFrequency);
            var interestToDateTwo = ConversionCalculator.CalculateInterestAccruedToDate(issuance, security, endDate);
            var roundedInterestToDate        = Math.Round(interestToDate, 4, MidpointRounding.AwayFromZero);
            var roundedPrincipalPlusInterest = Math.Round(interestToDate + principal, 4, MidpointRounding.AwayFromZero);

            // Assert
            Assert.NotEqual(0m, interestToDate);
            Assert.Equal(interestToDate, interestToDateTwo);
            Assert.Equal(expectedInterest, roundedInterestToDate);
            Assert.Equal(expectedInterest + principal, roundedPrincipalPlusInterest);
        }

        [Fact]
        [Trait("Category", "Unit Test")]
        public void CanCalculateNonCompoundingInterestToDateAndGetExpectedResult_Monthly_ThreeSixty()
        {
            // Arrange
            const decimal         expectedInterest = 9.5000m;
            const decimal         principal        = 1000m;
            const decimal         interestRate     = 0.06m;
            const AccrualDaysType daysInYear       = AccrualDaysType.ThreeSixty;
            const InterestCalculationFrequencyType interestCalculationFrequency =
                InterestCalculationFrequencyType.Monthly;
            var debtMaturityDate = new DateTime(2022, 12, 31);
            var endDate = new DateTime(2019, 2, 27);
            var startDate = new DateTime(2019, 1, 1);
            
            var issuance = new SeedCapitalSecurityTransaction
                           {
                               DebtIssued = principal,
                               InterestRate = interestRate * 100,
                               InterestStartDate = startDate
                           };
            var security = new SeedCapital
                           {
                               DebtMaturityDate = debtMaturityDate,
                               InterestRate = interestRate * 100,
                               AccrualDays = daysInYear,
                               InterestCompounding = false,
                               InterestCalculationFrequency = interestCalculationFrequency
                           };

            // Act
            var interestToDate = ConversionCalculator.CalculateSimpleInterestAccruedToDate(principal, startDate,
                endDate, interestRate, daysInYear, interestCalculationFrequency);
            var interestToDateTwo = ConversionCalculator.CalculateInterestAccruedToDate(issuance, security, endDate);
            var roundedInterestToDate        = Math.Round(interestToDate, 4);
            var roundedPrincipalPlusInterest = Math.Round(interestToDate + principal, 4);

            // Assert
            Assert.NotEqual(0m, interestToDate);
            Assert.Equal(interestToDate, interestToDateTwo);
            Assert.Equal(expectedInterest, roundedInterestToDate);
            Assert.Equal(expectedInterest + principal, roundedPrincipalPlusInterest);
        }

        [Fact]
        [Trait("Category", "Unit Test")]
        public void CanCalculateNonCompoundingInterestToDateAndGetExpectedResult_Monthly_ThreeSixtyFive()
        {
            // Arrange
            const decimal         expectedInterest = 9.4384m;
            const decimal         principal        = 1000m;
            const decimal         interestRate     = 0.06m;
            const AccrualDaysType daysInYear       = AccrualDaysType.ThreeSixtyFive;
            const InterestCalculationFrequencyType interestCalculationFrequency =
                InterestCalculationFrequencyType.Monthly;
            var debtMaturityDate = new DateTime(2022, 12, 31);
            var endDate          = new DateTime(2019, 2, 27);
            var startDate        = new DateTime(2019, 1, 1);

            var issuance = new SeedCapitalSecurityTransaction
                           {
                               DebtIssued = principal,
                               InterestRate = interestRate * 100,
                               InterestStartDate = startDate
                           };
            var security = new SeedCapital
                           {
                               DebtMaturityDate = debtMaturityDate,
                               InterestRate = interestRate,
                               AccrualDays = daysInYear,
                               InterestCompounding = false,
                               InterestCalculationFrequency = interestCalculationFrequency
                           };

            // Act
            var interestToDateOne = ConversionCalculator.CalculateSimpleInterestAccruedToDate(principal, startDate,
                endDate, interestRate, daysInYear, interestCalculationFrequency);
            var interestToDateTwo               = ConversionCalculator.CalculateInterestAccruedToDate(issuance, security, endDate);
            var roundedInterestToDateOne        = Math.Round(interestToDateOne, 4);
            var roundedPrincipalPlusInterestOne = Math.Round(interestToDateOne + principal, 4);
            var roundedInterestToDateTwo        = Math.Round(interestToDateTwo, 4);
            var roundedPrincipalPlusInterestTwo = Math.Round(interestToDateTwo + principal, 4);

            // Assert
            Assert.NotEqual(0m, interestToDateOne);
            Assert.Equal(interestToDateOne, interestToDateTwo);
            Assert.Equal(roundedInterestToDateOne, roundedInterestToDateTwo);
            Assert.Equal(roundedPrincipalPlusInterestOne, roundedPrincipalPlusInterestTwo);
            Assert.Equal(expectedInterest, roundedInterestToDateOne);
            Assert.Equal(expectedInterest + principal, roundedPrincipalPlusInterestOne);
            Assert.Equal(expectedInterest, roundedInterestToDateTwo);
            Assert.Equal(expectedInterest + principal, roundedPrincipalPlusInterestTwo);
        }

        [Fact]
        [Trait("Category", "Unit Test")]
        public void CanCalculateCompoundingInterestToDateAndGetExpectedResult_Monthly_ThreeSixtyFive()
        {
            // Arrange
            const decimal         expectedInterest = 9.4605m;
            const decimal         principal        = 1000m;
            const decimal         interestRate     = 0.06m;
            const AccrualDaysType daysInYear       = AccrualDaysType.ThreeSixtyFive;
            const InterestCalculationFrequencyType interestCalculationFrequency =
                InterestCalculationFrequencyType.Monthly;
            var debtMaturityDate = new DateTime(2022, 12, 31);
            var endDate          = new DateTime(2019, 2, 27);
            var startDate        = new DateTime(2019, 1, 1);

            var issuance = new SeedCapitalSecurityTransaction
                           {
                               DebtIssued = principal,
                               InterestRate = interestRate * 100,
                               InterestStartDate = startDate
                           };
            var security = new SeedCapital
                           {
                               AccrualDays = daysInYear,
                               DebtMaturityDate = debtMaturityDate,
                               InterestCalculationFrequency = interestCalculationFrequency,
                               InterestCompounding = true,
                               InterestPaymentMethod = InterestPaymentMethodType.Accrued,
                               InterestRate = interestRate
                           };

            // Act
            var interestToDateOne = ConversionCalculator.CalculateCompoundingInterestAccruedToDate(principal, 
                startDate, endDate, interestRate, daysInYear, interestCalculationFrequency);
            var interestToDateTwo               = ConversionCalculator.CalculateInterestAccruedToDate(issuance, security, endDate);
            var roundedInterestToDateOne        = Math.Round(interestToDateOne, 4);
            var roundedPrincipalPlusInterestOne = Math.Round(interestToDateOne + principal, 4);
            var roundedInterestToDateTwo        = Math.Round(interestToDateTwo, 4);
            var roundedPrincipalPlusInterestTwo = Math.Round(interestToDateTwo + principal, 4);

            // Assert
            Assert.NotEqual(0m, interestToDateOne);
            Assert.Equal(interestToDateOne, interestToDateTwo);
            Assert.Equal(roundedInterestToDateOne, roundedInterestToDateTwo);
            Assert.Equal(roundedPrincipalPlusInterestOne, roundedPrincipalPlusInterestTwo);
            Assert.Equal(expectedInterest, roundedInterestToDateOne);
            Assert.Equal(expectedInterest + principal, roundedPrincipalPlusInterestOne);
            Assert.Equal(expectedInterest, roundedInterestToDateTwo);
            Assert.Equal(expectedInterest + principal, roundedPrincipalPlusInterestTwo);
        }

        [Fact]
        [Trait("Category", "Unit Test")]
        public void CanCalculateNonCompoundingInterestToDateAndGetExpectedResult_Quarterly_ThreeSixty()
        {
            // Arrange
            const decimal         expectedInterest = 9.6667m;
            const decimal         principal        = 1000m;
            const decimal         interestRate     = 0.06m;
            const AccrualDaysType daysInYear       = AccrualDaysType.ThreeSixty;
            const InterestCalculationFrequencyType interestCalculationFrequency =
                InterestCalculationFrequencyType.Quarterly;
            var debtMaturityDate = new DateTime(2022, 12, 31);
            var endDate = new DateTime(2019, 2, 27);
            var startDate = new DateTime(2019, 1, 1);
            
            var issuance = new SeedCapitalSecurityTransaction
                           {
                               DebtIssued = principal,
                               InterestRate = interestRate * 100,
                               InterestStartDate = startDate
                           };
            var security = new SeedCapital
                           {
                               DebtMaturityDate = debtMaturityDate,
                               InterestRate = interestRate,
                               AccrualDays = daysInYear,
                               InterestCalculationFrequency = interestCalculationFrequency
                           };

            // Act
            var interestToDateOne = ConversionCalculator.CalculateSimpleInterestAccruedToDate(principal, startDate,
                endDate, interestRate, daysInYear, interestCalculationFrequency);
            var interestToDateTwo = ConversionCalculator.CalculateInterestAccruedToDate(issuance, security, endDate);
            var roundedInterestToDate        = Math.Round(interestToDateOne, 4);
            var roundedPrincipalPlusInterest = Math.Round(interestToDateOne + principal, 4);

            // Assert
            Assert.NotEqual(0m, interestToDateOne);
            Assert.Equal(interestToDateOne, interestToDateTwo);
            Assert.Equal(expectedInterest, roundedInterestToDate);
            Assert.Equal(expectedInterest + principal, roundedPrincipalPlusInterest);
        }

        [Fact]
        [Trait("Category", "Unit Test")]
        public void CanCalculateNonCompoundingInterestToDateAndGetExpectedResult_Quarterly_ThreeSixtyFive()
        {
            // Arrange
            const decimal         expectedInterest = 9.5342m;
            const decimal         principal        = 1000m;
            const decimal         interestRate     = 0.06m;
            const AccrualDaysType daysInYear       = AccrualDaysType.ThreeSixtyFive;
            const InterestCalculationFrequencyType interestCalculationFrequency =
                InterestCalculationFrequencyType.Quarterly;
            var debtMaturityDate = new DateTime(2022, 12, 31);
            var endDate   = new DateTime(2019, 2, 27);
            var startDate = new DateTime(2019, 1, 1);

            var issuance = new SeedCapitalSecurityTransaction
                           {
                               DebtIssued = principal,
                               InterestRate = interestRate * 100,
                               InterestStartDate = startDate
                           };
            var security = new SeedCapital
                           {
                               DebtMaturityDate = debtMaturityDate,
                               InterestRate = interestRate * 100,
                               AccrualDays = daysInYear,
                               InterestCalculationFrequency = interestCalculationFrequency
                           };

            // Act
            var interestToDate = ConversionCalculator.CalculateSimpleInterestAccruedToDate(principal, startDate,
                endDate, interestRate, daysInYear, interestCalculationFrequency);
            var interestToDateTwo = ConversionCalculator.CalculateInterestAccruedToDate(issuance, security, endDate);
            var roundedInterestToDate        = Math.Round(interestToDate, 4);
            var roundedPrincipalPlusInterest = Math.Round(interestToDate + principal, 4);

            // Assert
            Assert.NotEqual(0m, interestToDate);
            Assert.Equal(interestToDate, interestToDateTwo);
            Assert.Equal(expectedInterest, roundedInterestToDate);
            Assert.Equal(expectedInterest + principal, roundedPrincipalPlusInterest);
        }

        [Fact]
        [Trait("Category", "Unit Test")]
        public void CanCalculateNonCompoundingInterestToDateAndGetExpectedResult_SemiAnnually_ThreeSixty()
        {
            // Arrange
            const decimal         expectedInterest = 9.6667m;
            const decimal         principal        = 1000m;
            const decimal         interestRate     = 0.06m;
            const AccrualDaysType daysInYear       = AccrualDaysType.ThreeSixty;
            const InterestCalculationFrequencyType interestCalculationFrequency =
                InterestCalculationFrequencyType.SemiAnnually;
            var debtMaturityDate = new DateTime(2022, 12, 31);
            var endDate   = new DateTime(2019, 2, 27);
            var startDate = new DateTime(2019, 1, 1);

            var issuance = new SeedCapitalSecurityTransaction
                           {
                               DebtIssued = principal,
                               InterestRate = interestRate,
                               InterestStartDate = startDate
                           };
            var security = new SeedCapital
                           {
                               DebtMaturityDate = debtMaturityDate,
                               InterestRate = interestRate,
                               AccrualDays = daysInYear,
                               InterestCalculationFrequency = interestCalculationFrequency
                           };

            // Act
            var interestToDate = ConversionCalculator.CalculateSimpleInterestAccruedToDate(principal, startDate,
                endDate, interestRate, daysInYear, interestCalculationFrequency);
            var interestToDateTwo = ConversionCalculator.CalculateInterestAccruedToDate(issuance, security, endDate);
            var roundedInterestToDate        = Math.Round(interestToDate, 4);
            var roundedPrincipalPlusInterest = Math.Round(interestToDate + principal, 4);

            // Assert
            Assert.NotEqual(0m, interestToDate);
            Assert.Equal(interestToDate, interestToDateTwo);
            Assert.Equal(expectedInterest, roundedInterestToDate);
            Assert.Equal(expectedInterest + principal, roundedPrincipalPlusInterest);
        }

        [Fact]
        [Trait("Category", "Unit Test")]
        public void CanCalculateNonCompoundingInterestToDateAndGetExpectedResult_SemiAnnually_ThreeSixtyFive()
        {
            // Arrange
            const decimal         expectedInterest = 9.5342m;
            const decimal         principal        = 1000m;
            const decimal         interestRate     = 0.06m;
            const AccrualDaysType daysInYear       = AccrualDaysType.ThreeSixtyFive;
            const InterestCalculationFrequencyType interestCalculationFrequency =
                InterestCalculationFrequencyType.SemiAnnually;
            var debtMaturityDate = new DateTime(2022, 12, 31);
            var endDate   = new DateTime(2019, 2, 27);
            var startDate = new DateTime(2019, 1, 1);
            
            var issuance = new SeedCapitalSecurityTransaction
                           {
                               DebtIssued = principal,
                               InterestRate = interestRate * 100,
                               InterestStartDate = startDate
                           };
            var security = new SeedCapital
                           {
                               DebtMaturityDate = debtMaturityDate,
                               InterestRate = interestRate * 100,
                               AccrualDays = daysInYear,
                               InterestCalculationFrequency = interestCalculationFrequency
                           };

            // Act
            var interestToDate = ConversionCalculator.CalculateSimpleInterestAccruedToDate(principal, startDate,
                endDate, interestRate, daysInYear, interestCalculationFrequency);
            var interestToDateTwo = ConversionCalculator.CalculateInterestAccruedToDate(issuance, security, endDate);
            var roundedInterestToDate        = Math.Round(interestToDate, 4);
            var roundedPrincipalPlusInterest = Math.Round(interestToDate + principal, 4);

            // Assert
            Assert.NotEqual(0m, interestToDate);
            Assert.Equal(interestToDate, interestToDateTwo);
            Assert.Equal(expectedInterest, roundedInterestToDate);
            Assert.Equal(expectedInterest + principal, roundedPrincipalPlusInterest);
        }
    }
}