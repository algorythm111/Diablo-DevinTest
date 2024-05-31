using System;
using EM.BusinessLogic.Interfaces.Services;
using EM.BusinessLogic.Securities.Enums;
using EM.BusinessLogic.Securities.Enums.Extensions;
using EM.BusinessLogic.Transactions.SeedCapital;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.Services
{
    /// <summary>
    /// Service used to calculate interest and payment amounts for <see cref="SeedCapitalIssuance"/>
    /// business objects.
    /// </summary>
    /// <inheritdoc cref="ISeedCapitalCalculatorService"/>
    /// <seealso cref="ISeedCapitalCalculatorService"/>
    public sealed class SeedCapitalCalculatorService : ISeedCapitalCalculatorService
    {
        #region public methods

        /// <inheritdoc cref="ISeedCapitalCalculatorService.CalculateCompoundingInterestAccruedToDate"/>
        /// <exception cref="ArgumentException">
        /// <para><paramref name="maturityOrAsOfDate"/> is less than <paramref name="interestStartDate"/></para> or 
        /// <para> <paramref name="interestRate"/> is less than <c>0</c></para> or 
        /// <para> <paramref name="initialPrincipal"/> is less than <c>0</c></para> or 
        /// <para> <paramref name="accrualDays"/> is <see cref="AccrualDaysType.Unknown"/></para> or 
        /// <para> <paramref name="interestCalculationFrequency"/> is <see cref="InterestCalculationFrequencyType.Unknown"/> or 
        /// <para> <paramref name="interestPaymentMethod"/> is <see cref="InterestPaymentMethodType.Unknown"/></para></para>
        /// </exception>
        /// <remarks>
        /// <para>
        /// Uses the formula (modified to calculate interest where "as of" dates fall in the middle of a compounding period):
        ///   A = P(1 + r/n)^(nt)
        /// Where:
        ///   A = Accrued Amount (principal + interest)
        ///   P = Principal Amount
        ///   r = Annual Nominal Interest Rate as a decimal
        ///   t = Time Involved in years, 0.5 years is calculated as 6 months, etc.
        ///   n = number of compounding periods per unit t; at the END of each period
        /// </para></remarks>
        [Transaction]
        public decimal CalculateCompoundingInterestAccruedToDate(decimal initialPrincipal, DateTime interestStartDate,
            DateTime maturityOrAsOfDate,decimal interestRate, AccrualDaysType accrualDays,
            InterestCalculationFrequencyType interestCalculationFrequency,
            InterestPaymentMethodType interestPaymentMethod = InterestPaymentMethodType.Accrued)
        {
            if (maturityOrAsOfDate.Date < interestStartDate.Date) {
                throw new ArgumentException("The specified end date must be equal to or " +
                                            "greater than the specified start date", nameof(maturityOrAsOfDate));
            }

            if (interestRate < 0) {
                throw new ArgumentException("The specified interest rate must be greater than or equal to zero",
                    nameof(interestRate));
            }

            if (initialPrincipal < 0) {
                throw new ArgumentException("The specified principal amount must be greater than or equal to zero",
                    nameof(initialPrincipal));
            }

            if (interestPaymentMethod == InterestPaymentMethodType.Unknown) {
                throw new ArgumentException("The specified interest payment method is invalid; " +
                                            $"'{interestPaymentMethod}'");
            }

            // TODO need to handle varies over time here
            // the interest rate will be 0 from the transaction if varies over time, have to get from variable interest rates
            return CalculateCompoundingInterest(initialPrincipal, interestRate, interestStartDate,
                maturityOrAsOfDate, accrualDays, interestCalculationFrequency, interestPaymentMethod);
        }

        /// <inheritdoc cref="ISeedCapitalCalculatorService.CalculateConversionShares"/>
        [Transaction]
        public decimal CalculateConversionShares(decimal price, decimal dollarsToConvert, decimal additionalConversionCost)
        {
            // not accounting for available shares, may add this in future
            var adjustedDollarsToConvert = dollarsToConvert - additionalConversionCost;
            var newValue = adjustedDollarsToConvert > 0 ? adjustedDollarsToConvert / price : 0m;
            return newValue;
        }

        /// <inheritdoc cref="ISeedCapitalCalculatorService.CalculateDiscountedPricePerShare"/>
        /// <remarks>It is assumed that the value of <paramref name="discount"/> is passed as whole percentage -
        /// for example 5.55 for 5.55% instead of .0555 or 0.5 for 0.5% instead of 0.005.</remarks>
        [Transaction]
        public decimal CalculateDiscountedPricePerShare(decimal price, decimal discount)
        {
            var discountedPrice = price - (discount / 100) * price;
            return discountedPrice;
        }

        /// <inheritdoc cref="ISeedCapitalCalculatorService.CalculateInterestAccruedAndConversionAmount"/>
        /// <remarks>The <see cref="SeedCapitalIssuance.InterestAccruedToDate"/> and
        /// <see cref="SeedCapitalIssuance.InterestAccruedToMaturityDate"/> properties are set by this method.</remarks>
        [Transaction]
        public void CalculateInterestAccruedAndConversionAmount(SeedCapitalIssuance issuance)
        {
            // safe will be debt issued, convertible debt will add interest
            issuance.ConversionAmountToDate = issuance.PrincipalIssued;

            if (issuance.SeedCapitalSecurity.SecurityType == SecurityType.Safe) {
                return;
            }

            var interestRate = issuance.InterestRate.HasValue ? Convert.ToDecimal(issuance.InterestRate.Value) / 100 : 0m;

            // calculate TO DATE & TO MATURITY DATE
            if (issuance.SeedCapitalSecurity.InterestCompounding) {
                issuance.InterestAccruedToDate = CalculateCompoundingInterestAccruedToDate(
                    issuance.PrincipalIssued, issuance.InterestStartDate ?? DateTime.Now,
                    issuance.Conversion?.ConversionDate ?? DateTime.Now, interestRate,
                    issuance.SeedCapitalSecurity.AccrualDays,
                    issuance.SeedCapitalSecurity.InterestCalculationFrequency);
                issuance.InterestAccruedToMaturityDate = CalculateCompoundingInterestAccruedToDate(
                    issuance.PrincipalIssued, issuance.InterestStartDate ?? DateTime.Now,
                    issuance.DebtMaturityDate ?? issuance.SeedCapitalSecurity.DebtMaturityDate ?? DateTime.Now,
                    interestRate,issuance.SeedCapitalSecurity.AccrualDays,
                    issuance.SeedCapitalSecurity.InterestCalculationFrequency);
            } else {
                issuance.InterestAccruedToDate = CalculateSimpleInterestAccruedToDate(issuance.PrincipalIssued,
                    issuance.InterestStartDate ?? DateTime.Now, issuance.Conversion?.ConversionDate ?? DateTime.Now,
                    interestRate, issuance.SeedCapitalSecurity.AccrualDays,
                    issuance.SeedCapitalSecurity.InterestCalculationFrequency);
                issuance.InterestAccruedToMaturityDate = CalculateSimpleInterestAccruedToDate(
                    issuance.PrincipalIssued, issuance.InterestStartDate ?? DateTime.Now,
                    issuance.DebtMaturityDate ?? issuance.SeedCapitalSecurity.DebtMaturityDate ?? DateTime.Now,
                    interestRate, issuance.SeedCapitalSecurity.AccrualDays,
                    issuance.SeedCapitalSecurity.InterestCalculationFrequency);
            }

            if (issuance.Conversion == null) {
                issuance.ConversionAmountToDate += issuance.InterestAccruedToDate;
            } else {
                issuance.ConversionAmountToDate = 0;
            }

            issuance.ConversionAmountToMaturityDate = issuance.PrincipalIssued + issuance.InterestAccruedToMaturityDate;
        }

        /// <inheritdoc cref="ISeedCapitalCalculatorService.CalculateInterestAccruedToDate"/>
        /// <exception cref="ArgumentNullException"><paramref name="issuance"/> or
        /// <see name="SeedCapitalIssuance.SeedCapitalSecurity"/> are <c>null</c>.</exception>
        /// <exception cref="ArgumentException"><para>The interest rate for the specified
        /// <see name="SeedCapitalIssuance.SeedCapitalSecurity"/> or <paramref name="issuance"/> is not set.</para>
        /// <para>or</para>
        /// <para>The <paramref name="issuance"/> interest start date is <c>null</c>.</para></exception>
        [Transaction]
        public decimal CalculateInterestAccruedToDate(SeedCapitalIssuance issuance, DateTime maturityOrAsOfDate)
        {
            if (issuance == null) {
                throw new ArgumentNullException(nameof(issuance));
            }

            if (issuance.SeedCapitalSecurity == null) {
                throw new ArgumentNullException(nameof(issuance.SeedCapitalSecurity));
            }

            var interestRate = issuance.InterestRate ?? issuance.SeedCapitalSecurity.InterestRate ?? 0m;
            if (interestRate == 0) {
                throw new ArgumentException("Unable to calculate interest for Seed Capital issuance " +
                                            $"ID '{issuance.Id}'; the Seed Capital issuance interest rate " +
                                            "is not set.", nameof(issuance.InterestRate));
            }

            if (!issuance.InterestStartDate.HasValue) {
                throw new ArgumentException("Unable to calculate interest for Seed Capital issuance " +
                                            $"ID '{issuance.Id}'; the Seed Capital issuance interest start " +
                                            "date is not set.");
            }

            // Test to determine if interest rate is expressed/stored as a percentage
            // (i.e. 5.5% as opposed to 0.055)
            if (decimal.Truncate(interestRate) != 0) {
                interestRate /= 100;
            }

            return issuance.SeedCapitalSecurity.InterestCompounding
                ? CalculateCompoundingInterestAccruedToDate(issuance.PrincipalIssued, issuance.InterestStartDate.Value,
                    maturityOrAsOfDate, interestRate, issuance.SeedCapitalSecurity.AccrualDays,
                    issuance.SeedCapitalSecurity.InterestCalculationFrequency,
                    issuance.SeedCapitalSecurity.InterestPaymentMethod)
                : CalculateSimpleInterestAccruedToDate(issuance.PrincipalIssued, issuance.InterestStartDate.Value,
                    maturityOrAsOfDate, interestRate, issuance.SeedCapitalSecurity.AccrualDays,
                    issuance.SeedCapitalSecurity.InterestCalculationFrequency,
                    issuance.SeedCapitalSecurity.InterestPaymentMethod);
        }

        /// <inheritdoc cref="ISeedCapitalCalculatorService.CalculateIssuanceConversionShares"/>
        [Transaction]
        public void CalculateIssuanceConversionShares(SeedCapitalIssuance issuance)
        {
            // new issuance created without conversionPrice, need to use from seedCap if still 0
            var conversionPrice            = issuance.ConversionPrice ?? 0m;
            var seedCapitalConversionPrice = issuance.SeedCapitalSecurity.ConversionPrice;

            // if transaction discount is null or 0, check seedCap for value. might still be null or 0
            var discount = issuance.DiscountPercentage ?? issuance.SeedCapitalSecurity.DiscountPercentage ?? 0m;

            decimal price;

            if (conversionPrice == 0 && seedCapitalConversionPrice > 0) {
                price = CalculateDiscountedPricePerShare(seedCapitalConversionPrice, discount);
            } else if (conversionPrice > 0) {
                price = CalculateDiscountedPricePerShare(conversionPrice, discount);
            } else {
                return;
            }

            issuance.EstimatedConversionSharesToDate = CalculateConversionShares(price,
                issuance.ConversionAmountToDate ?? 0, issuance.AdditionalConversionCost ?? 0);
            issuance.EstimatedConversionSharesToMaturityDate = CalculateConversionShares(price,
                issuance.ConversionAmountToMaturityDate ?? 0, issuance.AdditionalConversionCost ?? 0);
        }

        /// <inheritdoc cref="ISeedCapitalCalculatorService.CalculateSimpleInterestAccruedToDate"/>
        /// <exception cref="ArgumentException">
        /// <para><paramref name="maturityOrAsOfDate"/> is less than <paramref name="interestStartDate"/></para> or 
        /// <para><paramref name="interestRate"/> is less than <c>0</c></para> or
        /// <para><paramref name="initialPrincipal"/> is less than <c>0</c></para> or
        /// <para><paramref name="accrualDays"/> is <see cref="AccrualDaysType.Unknown"/></para>
        /// </exception>
        /// <remarks>
        /// <para>
        /// Uses the formula:
        ///   A = P(1 + rt)
        /// Where:
        ///   A = Total Accrued Amount (principal + interest)
        ///   P = Principal Amount
        ///   r = Rate of Interest per year in decimal
        ///   t = Time Period involved in terms of years
        /// </para>
        /// </remarks>
        [Transaction]
        public decimal CalculateSimpleInterestAccruedToDate(decimal initialPrincipal, DateTime interestStartDate,
            DateTime maturityOrAsOfDate,decimal interestRate, AccrualDaysType accrualDays,
            InterestCalculationFrequencyType interestCalculationFrequency,
            InterestPaymentMethodType interestPaymentMethod = InterestPaymentMethodType.Accrued)
        {
            if (maturityOrAsOfDate.Date < interestStartDate.Date) {
                throw new ArgumentException("The specified end date must be equal to or " +
                                            "greater than the specified start date", nameof(maturityOrAsOfDate));
            }

            if (interestRate < 0) {
                throw new ArgumentException("The specified interest rate must be greater than or equal to zero",
                    nameof(interestRate));
            }

            if (initialPrincipal < 0) {
                throw new ArgumentException("The specified principal amount must be greater than or equal to zero",
                    nameof(initialPrincipal));
            }

            // TODO need to handle varies over time here
            // the interest rate will be 0 from the transaction if varies over time, have to get from variable interest rates
            return CalculateNonCompoundingInterest(initialPrincipal, interestRate, interestStartDate,
                maturityOrAsOfDate, accrualDays, interestCalculationFrequency, interestPaymentMethod);
        }

        #endregion

        #region private methods

        [Trace]
        private static decimal CalculateCompoundingInterest(decimal initialPrincipal, decimal interestRate,
            DateTime interestStartDate, DateTime maturityOrAsOfDate, AccrualDaysType accrualDays,
            InterestCalculationFrequencyType interestCalculationFrequency, 
            InterestPaymentMethodType interestPaymentMethod)
        {
            var currentPrincipal   = initialPrincipal;
            var cumulativeInterest = 0m;

            // overflow days are the number of days beyond the number of whole compounding periods that
            // by themselves do not make up a whole compounding period;
            // we calculate interest differently in the event of overflow
            int overflowDays;
            var compoundingPeriodsPerYear = interestCalculationFrequency.ToPeriodsPerYear();
            var totalCompoundingPeriods = GetCompoundingPeriods(interestStartDate, maturityOrAsOfDate,
                interestCalculationFrequency.ToMonthsPerPeriod(), out overflowDays);

            for (var currentPeriod = 0; currentPeriod < totalCompoundingPeriods + 1; currentPeriod++) {
                if (currentPrincipal <= 0) {
                    break;
                }

                decimal interest;
                var     previousPrincipal = currentPrincipal;

                if (currentPeriod > 0) {
                    interest = previousPrincipal * (interestRate / compoundingPeriodsPerYear);
                    cumulativeInterest += interest;
                    currentPrincipal = initialPrincipal + cumulativeInterest;
                }

                if (interestPaymentMethod == InterestPaymentMethodType.PaidInCash) {
                    //interest = initialPrincipal * (interestRate / compoundingPeriodsPerYear);
                    cumulativeInterest = 0;
                }

                
                if (currentPeriod != totalCompoundingPeriods || overflowDays <= 0) { continue; }

                // If we've calculated interest for the final compounding period and there are overflow days
                // we use a slightly different formula for determining the remaining accrused interest
                interest = currentPrincipal * interestRate * (overflowDays / (decimal)accrualDays.ToDaysInYear());
                currentPrincipal += interest;
                cumulativeInterest += interest;

                if (interestPaymentMethod == InterestPaymentMethodType.PaidInCash) {
                    currentPrincipal = initialPrincipal;
                    cumulativeInterest = 0;
                }
            }

            return cumulativeInterest;
        }

        [Trace]
        private static decimal CalculateNonCompoundingInterest(decimal initialPrincipal, decimal interestRate,
            DateTime interestStartDate, DateTime maturityOrAsOfDate, AccrualDaysType accrualDays,
            InterestCalculationFrequencyType interestCalculationFrequency,
            InterestPaymentMethodType interestPaymentMethod)
        {
            var currentPrincipal   = initialPrincipal;
            var cumulativeInterest = 0m;

            // overflow days are the number of days beyond the number of whole compounding periods that
            // by themselves do not make up a whole compounding period;
            // we calculate interest differently in the event of overflow
            int overflowDays;
            var compoundingPeriodsPerYear = interestCalculationFrequency.ToPeriodsPerYear();
            var totalCompoundingPeriods = GetCompoundingPeriods(interestStartDate, maturityOrAsOfDate,
                interestCalculationFrequency.ToMonthsPerPeriod(), out overflowDays);

            for (var currentPeriod = 0; currentPeriod < totalCompoundingPeriods + 1; currentPeriod++) {
                if (currentPrincipal <= 0) {
                    break;
                }

                decimal interest;

                if (currentPeriod > 0) {
                    interest = initialPrincipal * (interestRate / compoundingPeriodsPerYear);
                    cumulativeInterest += interest;
                    currentPrincipal = initialPrincipal + cumulativeInterest;
                }

                if (interestPaymentMethod == InterestPaymentMethodType.PaidInCash) {
                    //interest = initialPrincipal * (interestRate / compoundingPeriodsPerYear);
                    cumulativeInterest = 0;
                }

                
                if (currentPeriod != totalCompoundingPeriods || overflowDays <= 0) { continue; }

                // If we've calculated interest for the final compounding period and there are overflow days
                // we use a slightly different formula for determining the remaining accrused interest
                interest = initialPrincipal * interestRate * (overflowDays / (decimal)accrualDays.ToDaysInYear());
                currentPrincipal += interest;
                cumulativeInterest += interest;

                if (interestPaymentMethod == InterestPaymentMethodType.PaidInCash) {
                    currentPrincipal = initialPrincipal;
                    cumulativeInterest = 0;
                }
            }

            return cumulativeInterest;
        }

        [Trace]
        private static int GetCompoundingPeriods(DateTime startDate, DateTime endDate, int monthsPerPeriod,
            out int overflowDays)
        {
            //endDate = endDate.AddDays(1);
            var totalMonths   = GetTotalMonthsForDateRange(startDate, endDate);
            var periodEndDate = startDate.AddMonths(totalMonths / monthsPerPeriod * monthsPerPeriod);

            var remainingDays = Math.Floor((endDate - periodEndDate).TotalDays);

            // Get any leap days in remaining days to remove
            remainingDays -= GetLeapYearDaysForDateRange(periodEndDate, endDate);
            if (remainingDays < 0) {
                remainingDays = 0;
            }

            // Check if first day is a leap day
            remainingDays -= GetLeapYearDaysForDateRange(startDate, startDate.AddDays(1));

            // Get the leap year days between start and end dates
            var leapYearDays = GetLeapYearDaysForDateRange(startDate, endDate);

            if (remainingDays <= 0 && leapYearDays <= 0) {
                overflowDays = 0;
            } else {
                overflowDays = Convert.ToInt32(remainingDays) + leapYearDays;
            }

            return Convert.ToInt32(totalMonths / monthsPerPeriod);
        }

        [Trace]
        private static int GetLeapYearDaysForDateRange(DateTime startDate, DateTime endDate)
        {
            var result    = 0;
            var endYear   = endDate.Year;
            var startYear = startDate.Year;
            
            // Skip first year if startDate is March 1 or later
            if (startDate.Month >= 3) {
                startYear++;
            }

            // Skip last year if endDate is February 28 or earlier
            var leapYear = new DateTime(endYear, 2, 28);
            if (endDate <= leapYear) {
                endYear--;
            }

            for (var index = startYear; index <= endYear; index++) {
                if (DateTime.IsLeapYear(index)) {
                    result++;
                }
            }

            return result;
        }

        [Trace]
        private static int GetTotalMonthsForDateRange(DateTime startDate, DateTime endDate)
        {
            var result = 0;
            startDate = startDate.AddMonths(1);

            while (startDate <= endDate) {
                ++result;
                startDate = startDate.AddMonths(1);
            }

            return result;
        }

        #endregion
    }
}