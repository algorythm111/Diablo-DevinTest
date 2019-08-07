using System;
using EM.BusinessLogic.Securities.Enums;
using EM.BusinessLogic.Transactions.SeedCapital;

namespace EM.BusinessLogic.Interfaces.Services
{
    /// <summary>
    /// Represents a service that performs various calculations (interest, payment amounts, etc.)
    /// for Seed Capital issuance records.
    /// </summary>
    public interface ISeedCapitalCalculatorService
    {
        /// <summary>
        /// When implemented in a Calculates compounding interest accrued given the specified values.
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
        decimal CalculateCompoundingInterestAccruedToDate(decimal initialPrincipal, DateTime interestStartDate,
            DateTime maturityOrAsOfDate, decimal interestRate, AccrualDaysType accrualDays,
            InterestCalculationFrequencyType interestCalculationFrequency,
            InterestPaymentMethodType interestPaymentMethod = InterestPaymentMethodType.Accrued);

        /// <summary>
        /// Calculates the total number of shares to convert given the specified price per share, the total
        /// debt amount and any additional conversion costs.
        /// </summary>
        /// <param name="price">A <see cref="decimal"/> value representing the price per share.</param>
        /// <param name="dollarsToConvert">A <see cref="decimal"/> value representing the total amount of the
        /// original debt to convert.</param>
        /// <param name="additionalConversionCost">A <see cref="decimal"/> value representing any additional conversion
        /// costs to apply prior to the conversion.</param>
        /// <returns>A <see cref="decimal"/> value representing the total, non-rounded, number of shares to be converted.</returns>
        decimal CalculateConversionShares(decimal price, decimal dollarsToConvert, decimal additionalConversionCost);

        /// <summary>
        /// Calculates a price per share given the specified original price per share and discount percentages.
        /// </summary>
        /// <param name="price">A <see cref="decimal"/> value representing the pre-discounted price per share.</param>
        /// <param name="discount">An <see cref="decimal"/> value representing a percentage to discount the original
        /// <paramref name="price"/>.</param>
        /// <returns>A <see cref="decimal"/> value representing the discounted price per share.</returns>
        decimal CalculateDiscountedPricePerShare(decimal price, decimal discount);

        /// <summary>
        /// Calculates interest accrued to date and to the debt maturity date for the specified Seed Capital
        /// Security Issuance.
        /// </summary>
        /// <param name="issuance">A <see cref="SeedCapitalIssuance"/> instance to calculate interest acrrued for.</param>
        void CalculateInterestAccruedAndConversionAmount(SeedCapitalIssuance issuance);

        /// <summary>
        /// Calculates interest accrued to the specified date for the specified security and issuance.
        /// </summary>
        /// <param name="issuance">A <see cref="SeedCapitalIssuance"/> instance containing data
        /// used to calculate interest accrued to date.</param>
        /// <param name="maturityOrAsOfDate">A <see cref="DateTime"/> value representing the date to calculate
        /// interest up to. In most cases, this should be the current date or the debt maturity date, whichever
        /// is smaller.</param>
        /// <returns>A <see cref="decimal"/> value representing the total interest accrued from
        /// the security's interest start date to <paramref name="maturityOrAsOfDate"/>.</returns>
        decimal CalculateInterestAccruedToDate(SeedCapitalIssuance issuance, DateTime maturityOrAsOfDate);

        /// <summary>
        /// Calculates the specified Seed Capital security issuance's estimated conversion shares to date and
        /// to maturitiy date.
        /// </summary>
        /// <param name="issuance">The <see cref="SeedCapitalIssuance"/> instance to calculate estimated
        /// conversion shares to date and to maturitiy date for.</param>
        void CalculateIssuanceConversionShares(SeedCapitalIssuance issuance);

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
        decimal CalculateSimpleInterestAccruedToDate(decimal initialPrincipal, DateTime interestStartDate,
            DateTime maturityOrAsOfDate, decimal interestRate, AccrualDaysType accrualDays,
            InterestCalculationFrequencyType interestCalculationFrequency,
            InterestPaymentMethodType interestPaymentMethod = InterestPaymentMethodType.Accrued);
    }
}