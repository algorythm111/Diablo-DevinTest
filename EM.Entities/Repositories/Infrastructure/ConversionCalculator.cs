using System;
using EM.BusinessLogic.Interfaces.Services;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Securities.Enums;
using EM.BusinessLogic.Securities.Enums.Extensions;
using EM.BusinessLogic.Transactions;
using NewRelic.Api.Agent;

namespace EM.Entities.Repositories.Infrastructure
{
    /// <summary>
    /// Contains methods used for interest and related calculations for Seed Capital securities
    /// and conversions of those securities.
    /// </summary>
    [Obsolete("Use the injectable " + nameof (ISeedCapitalCalculatorService) + " instead")]
    public static class ConversionCalculator
    {
        #region public methods

        /// <summary>
        /// Calculates interest accrued to the specified date for the specified security and issuance.
        /// </summary>
        /// <param name="issuance">A <see cref="SeedCapitalSecurityTransaction"/> instance containing data
        /// used to calculate interest accrued to date.</param>
        /// <param name="security">A <see cref="SeedCapital"/> instance containing data used to calculate
        /// interest accrued to date.</param>
        /// <param name="maturityOrAsOfDate">A <see cref="DateTime"/> value representing the date to calculate
        /// interest up to. In most cases, this should be the current date or the debt maturity date, whichever
        /// is smaller.</param>
        /// <returns>A <see cref="decimal"/> value representing the total interest accrued from
        /// the security's interest start date to <paramref name="maturityOrAsOfDate"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="issuance"/> or <paramref name="security"/>
        /// are <c>null</c>.</exception>
        /// <exception cref="ArgumentException">
        /// <para>The interest rate for the specified <paramref name="security"/> or <paramref name="issuance"/>
        /// is not set.</para>
        /// <para>or</para>
        /// <para>The <paramref name="issuance"/> interest start date is <c>null</c>.</para>
        /// </exception>
        [Transaction]
        public static decimal CalculateInterestAccruedToDate(SeedCapitalSecurityTransaction issuance,
            SeedCapital security, DateTime maturityOrAsOfDate)
        {
            if (issuance == null) {
                throw new ArgumentNullException(nameof(issuance));
            }

            if (security == null) {
                throw new ArgumentNullException(nameof(security));
            }

            var interestRate = issuance.InterestRate ?? security.InterestRate ?? 0m;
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
                interestRate = interestRate / 100;
            }

            return security.InterestCompounding
                ? CalculateCompoundingInterestAccruedToDate(issuance.DebtIssued,
                    issuance.InterestStartDate.Value, maturityOrAsOfDate, interestRate,
                    security.AccrualDays,security.InterestCalculationFrequency, security.InterestPaymentMethod)
                : CalculateSimpleInterestAccruedToDate(issuance.DebtIssued,
                    issuance.InterestStartDate.Value, maturityOrAsOfDate, interestRate,
                    security.AccrualDays,security.InterestCalculationFrequency, security.InterestPaymentMethod);
        }

        /// <summary>
        /// Calculates compounding interest accrued given the specified values.
        /// </summary>
        /// <param name="initialPrincipal">A <see cref="decimal"/> value representing the initial principal amount.</param>
        /// <param name="interestStartDate">A <see cref="DateTime"/> value representing the interest start date.</param>
        /// <param name="maturityOrAsOfDate">A <see cref="DateTime"/> value representing the date to calculate interest up to.
        /// In most cases, this should be the current date or the debt maturity date, whichever is smaller.</param>
        /// <param name="interestRate">A <see cref="decimal"/> value representing the interest rate in decimal form.
        /// For example, an interest rate of 5.5% should be passed as <c>0.055</c>.</param>
        /// <param name="accrualDays">One of the <see cref="AccrualDaysType"/> values representing the number of days
        /// in a year to use for interest calculations.</param>
        /// <param name="interestCalculationFrequency">One of the <see cref="InterestCalculationFrequencyType"/> values
        /// representing the interest calculation frequency type.</param>
        /// <param name="interestPaymentMethod">An optional <see cref="InterestPaymentMethodType"/> value that specifies
        /// how interest is paid. Default value is <see cref="InterestPaymentMethodType.Accrued"/>.</param>
        /// <returns>A <see cref="decimal"/> value representing the total interest accrused from
        /// <paramref name="interestStartDate"/> to <paramref name="maturityOrAsOfDate"/>.</returns>
        /// <exception cref="ArgumentException">
        /// <para><paramref name="maturityOrAsOfDate"/> is less than <paramref name="interestStartDate"/></para> or 
        /// <para><paramref name="interestRate"/> is less than <c>0</c></para> or
        /// <para><paramref name="initialPrincipal"/> is less than <c>0</c></para> or
        /// <para><paramref name="accrualDays"/> is <see cref="AccrualDaysType.Unknown"/></para> or
        /// <para><paramref name="interestCalculationFrequency"/> is <see cref="InterestCalculationFrequencyType.Unknown"/> or
        /// <para><paramref name="interestPaymentMethod"/> is <see cref="InterestPaymentMethodType.Unknown"/></para></para>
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
        public static decimal CalculateCompoundingInterestAccruedToDate(decimal initialPrincipal, DateTime interestStartDate,
            DateTime maturityOrAsOfDate, decimal interestRate, AccrualDaysType accrualDays, 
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

        /// <summary>
        /// Calculates simple interest (Non-Compounding) accrued to date given the specified values.
        /// </summary>
        /// <param name="initialPrincipal">A <see cref="decimal"/> value representing the principal amount.</param>
        /// <param name="interestStartDate">A <see cref="DateTime"/> value representing the interest start date.</param>
        /// <param name="maturityOrAsOfDate">A <see cref="DateTime"/> value representing the date to calculate interest
        /// up to.</param>
        /// <param name="interestRate">A <see cref="decimal"/> value representing the interest rate in decimal form.
        /// For example, an interest rate of 5.5% should be passed as <c>0.055</c>.</param>
        /// <param name="accrualDays">One of the <see cref="AccrualDaysType"/> values representing the number of days
        /// in a year to use for interest calculations.</param>
        /// <param name="interestCalculationFrequency">One of the <see cref="InterestCalculationFrequencyType"/> values
        /// representing the interest calculation frequency type.</param>
        /// <param name="interestPaymentMethod">An optional <see cref="InterestPaymentMethodType"/> value that specifies
        /// how interest is paid. Default value is <see cref="InterestPaymentMethodType.Accrued"/>.</param>
        /// <returns>A <see cref="decimal"/> value representing the total interest accrused from
        /// <paramref name="interestStartDate"/> to <paramref name="maturityOrAsOfDate"/>.</returns>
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
        public static decimal CalculateSimpleInterestAccruedToDate(decimal initialPrincipal, DateTime interestStartDate, 
            DateTime maturityOrAsOfDate, decimal interestRate, AccrualDaysType accrualDays, 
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

        [Transaction]
        public static decimal CalculateDiscountedPricePerShare(decimal price, decimal discount)
        {
            // 100% - discount% (ex: 100 - 60% = 40%) = percent to pay
            // percent to pay / 100 = percent to pay in decimal (ex: 40 / 100 = .4
            // percent to pay in decimal * price = price to pay (ex: .4 * 10 = 4)
            return (100 - discount) / 100 * price;
        }

        [Transaction]
        public static decimal CalculateConversionShares(decimal price, decimal dollarsToConvert, decimal additionalConversionCost)
        {
            // remove additional cost before converting
            dollarsToConvert = dollarsToConvert - additionalConversionCost;
            return dollarsToConvert / price; // not accounting for available shares, may add this in future
        }

        #endregion

        #region private methods

        [Trace]
        private static decimal CalculateCompoundingInterest(decimal initialPrincipal, decimal interestRate,
            DateTime interestStartDate, DateTime maturityOrAsOfDate, AccrualDaysType accrualDays,
            InterestCalculationFrequencyType interestCalculationFrequency, 
            InterestPaymentMethodType interestPaymentMethod)
        {
            var currentPrincipal = initialPrincipal;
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
                var previousPrincipal = currentPrincipal;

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
            endDate = endDate.AddDays(1);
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
            var result = 0;
            var endYear = endDate.Year;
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