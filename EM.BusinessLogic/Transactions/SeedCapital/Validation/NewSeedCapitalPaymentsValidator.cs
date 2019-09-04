using FluentValidation;

namespace EM.BusinessLogic.Transactions.SeedCapital.Validation
{
    /// <summary>
    /// Validator for the <see cref="NewSeedCapitalPayments"/> business object.
    /// </summary>
    /// <inheritdoc cref="AbstractValidator{T}"/>
    /// <seealso cref="AbstractValidator{T}"/>
    internal sealed class NewSeedCapitalPaymentsValidator : AbstractValidator<NewSeedCapitalPayments>
    {
        public NewSeedCapitalPaymentsValidator()
        {
            RuleFor(p => p.PayCurrentInterestAccrued)
                .NotEqual(p => p.PayPartialInterestAccrued)
                .WithMessage("You must select either 'Pay Current Interest Accrued' or 'Pay Partial Interest'");
                
            When(p => p.PartialInterestFixedAmount > 0,
                () => {
                    RuleFor(p => p.PartialInterestPercentageAmount)
                        .Must(value => value == 0m)
                        .WithMessage("The option to pay a partial interest amount was selected, however, " +
                                     "a partial interest percentage value was specified in addition to " +
                                     "a fixed amount.");
                    RuleFor(p => p.PartialInterestFixedAmount)
                        .GreaterThan(0m)
                        .WithMessage("The partial interest payment amount must be greater than 0");
                });

            When(p => p.PartialInterestPercentageAmount > 0,
                () => {
                    RuleFor(p => p.PartialInterestFixedAmount)
                        .Must(value => value == 0m)
                        .WithMessage("The option to pay a partial interest amount was selected, howeer, " +
                                     "a partial interest fixed amount was specified in addition to a" +
                                     "percentage amount.");
                    RuleFor(p => p.PartialInterestPercentageAmount)
                        .GreaterThan(0m)
                        .LessThanOrEqualTo(100m)
                        .WithMessage("The partial interest payment percentage must be a value greater " +
                                     "than 0 and less than or equal to 100");
                });
        }
    }
}