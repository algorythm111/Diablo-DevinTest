using System;
using System.Collections.Generic;
using System.Linq;
using EM.BusinessLogic.Securities.Enums;
using FluentValidation;
using Datadog.Trace.Annotations;

namespace EM.BusinessLogic.Securities.Validation
{
    /// <summary>
    /// Represents a validator for <see cref="SeedCapital"/> business object types.
    /// </summary>
    /// <inheritdoc cref="AbstractValidator{T}"/>
    /// <seealso cref="AbstractValidator{T}"/>
    internal sealed class SeedCapitalValidator : AbstractValidator<SeedCapital>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SeedCapitalValidator"/> class.
        /// </summary>
        public SeedCapitalValidator()
        {
            // number(6, 4)
            const decimal maxSixFour = 99.9999m;

            // number(10, 4)
            const decimal maxTenFour = 999999.9999m;    
            const decimal minTenFour = -999999.9999m;

            When(d => d.AdditionalConversionCost.HasValue,
                () => {
                    RuleFor(d => d.AdditionalConversionCost)
                        .GreaterThanOrEqualTo(minTenFour)
                        .LessThanOrEqualTo(maxTenFour)
                        .WithMessage($"Additional Conversion Cost Per Share must be a value between {minTenFour:F4} and {maxTenFour:F4}");
                });

            RuleFor(d => d.BoardApprovalDate).NotEqual(default(DateTime));
            RuleFor(d => d.ConversionSecurityId).GreaterThan(0)
                .WithMessage("A conversion security must be selected.");

            When(d => d.DebtMaturityDate.HasValue,
                () => {
                    RuleFor(d => d.DebtMaturityDate).NotEqual(default(DateTime));
                });

            When(d => d.DiscountPercentage.HasValue,
                    () => {
                        RuleFor(d => d.DiscountPercentage)
                            .GreaterThanOrEqualTo(0m)
                            .LessThanOrEqualTo(100m)
                            .WithMessage("{PropertyName} must be a number between 0 and 100");
                    });

            RuleFor(d => d.FractionalSharePayoutMethod)
                .NotEqual(FractionalPayoutMethodType.Unknown)
                .WithMessage("A value other than 'Unknown' must be specified for {PropertyName}");

            When(d => d.InterestRate.HasValue,
                () => {
                    RuleFor(d => d.InterestRate)
                        .GreaterThanOrEqualTo(0)
                        .LessThanOrEqualTo(maxSixFour)
                        .WithMessage("An {PropertyName} between 0 and 100 is required");
                });

            When(d => d.InterestRateVariesOverTime,
                () => {
                    RuleFor(d => d.InterestRates)
                        .Cascade(CascadeMode.StopOnFirstFailure)
                        .NotEmpty()
                        .ForEach(r => r.SetValidator(new InterestRateValidator()));
                });

            When(d => d.InterestRateVariesOverTime && d.InterestRates.Any(),
                () => {
                    RuleFor(d => d.InterestRates).Must(VerifyInterestRatePeriodsContainNoGaps)
                        .WithMessage("Variable interest rate periods must not contain gaps");
                    RuleFor(d => d.InterestRates).Must(VerifyInterestRatePeriodsDoNotOverlap)
                        .WithMessage("Variable interest rate periods must not overlap");
                });

            RuleFor(d => d.MaxAuthorizedPrincipal)
                .GreaterThan(0)
                .WithMessage("The {PropertyName} value must be greated than 0");

            RuleFor(d => d.SecurityName)
                .Cascade(CascadeMode.StopOnFirstFailure)
                .NotNull()
                .WithMessage("A valid {PropertyName} is required")
                .Length(1, 50)
                .WithMessage("{PropertyName} must be 1 to 50 characters in length");

            RuleFor(d => d.SecurityType)
                .Must(t => t == SecurityType.ConvertibleDebt || t == SecurityType.Safe)
                .WithMessage("Unexpected Security Type; expected 'ConvertibleDebt' or 'Safe'");

            When(d => d.SecurityType.Equals(SecurityType.ConvertibleDebt),
                () => {
                    RuleFor(d => d.AccrualDays)
                        .NotEqual(AccrualDaysType.Unknown)
                        .WithMessage("A value other than {PropertyValue} must be specified for {PropertyName}");
                    RuleFor(d => d.InterestCalculationFrequency)
                        .NotEqual(InterestCalculationFrequencyType.Unknown)
                        .WithMessage("A value other than 'Unknown' must be specified for {PropertyName}");
                    RuleFor(d => d.InterestPaymentMethod)
                        .NotEqual(InterestPaymentMethodType.Unknown)
                        .WithMessage("A value other than 'Unknown' must be specified for {PropertyName} When 'Convertible Debt'");
                }
            );

            RuleFor(d => d.SeedCapitalStartingNumber)
                .GreaterThan(0)
                .WithMessage("The Seed Capital starting ID must be greater than 0");

            When(d => d.ValuationCap.HasValue,
                () => {
                    RuleFor(d => d.ValuationCap).GreaterThanOrEqualTo(0)
                        .WithMessage("Must be greater than or equal to 0");
                });
        }

        /// <summary>
        /// Helper method verifies that there is no gap between periods in the specified collection
        /// of interest rates.
        /// </summary>
        /// <param name="rates">The collection of <see cref="InterestRate"/> objects to check.</param>
        /// <returns><c>true</c> if <paramref name="rates"/> does not contain periods with gaps between
        /// <see cref="InterestRate.From"/> and <see cref="InterestRate.To"/> values; otherwise,
        /// <c>false</c>.</returns>
        [Trace]
        private static bool VerifyInterestRatePeriodsContainNoGaps(ICollection<InterestRate> rates)
        {
            if (!rates.Any()) {
                return true;
            }

            // Add a day for the min/max periods to avoid "off-by-one" error
            var minMaxSpan = rates.Min(r => r.From.Date.AddDays(1))
                .Subtract(rates.Max(r => r.To.Date.AddDays(-1)));

            var contiguousTimeSpan = TimeSpan.Zero;

            contiguousTimeSpan = rates.OrderBy(r => r.From)
                .Aggregate(contiguousTimeSpan, 
                    (span, rate) => span.Add(rate.From.Date.Subtract(rate.To.Date)));

            // for this "no gaps" test we're only concerned with a gap of 1 day or more between the
            // preceeding "To" date and the following "From" date which would equate to minMaxSpan.Days
            // being greater than contiguousTimeSpan.Days
            return minMaxSpan.Days >= contiguousTimeSpan.Days;
        }

        /// <summary>
        /// Helper method verifies that there is no overlap in the from/to dates given the specified
        /// variable interest rates periods.
        /// </summary>
        /// <param name="rates">A collection of <see cref="InterestRate"/> objects to check.</param>
        /// <returns><c>true</c> if <paramref name="rates"/> does not contain periods that overlap;
        /// otherwise, <c>false</c>.</returns>
        [Trace]
        private static bool VerifyInterestRatePeriodsDoNotOverlap(ICollection<InterestRate> rates)
        {
            if (!rates.Any()) {
                return true;
            }

            var previousToDate = DateTime.MinValue.Date;

            foreach (var rate in rates.OrderBy(r => r.From)) {
                if (rate.From.Date <= previousToDate.Date) {
                    return false;
                }

                previousToDate = rate.To.Date;
            }

            return true;
        }
    }
}