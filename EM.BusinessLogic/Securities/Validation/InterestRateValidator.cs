using FluentValidation;

namespace EM.BusinessLogic.Securities.Validation
{
    /// <summary>
    /// Validator for instances of the <see cref="InterestRate"/> class.
    /// </summary>
    /// <inheritdoc cref="AbstractValidator{T}"/>
    /// <seealso cref="AbstractValidator{T}"/>
    internal sealed class InterestRateValidator : AbstractValidator<InterestRate>
    {
        public InterestRateValidator()
        {
            RuleFor(r => r.From)
                .LessThan(r => r.To)
                .WithMessage("Variable interest rate period begin date must be greater than the end date");

            RuleFor(r => r.Rate)
                .Cascade(CascadeMode.StopOnFirstFailure)
                .NotNull()
                .WithMessage("A valid interest rate must be specified")
                .GreaterThanOrEqualTo(0m)
                .WithMessage("An interest rate with a value greater than or equal to 0 is required");
        }
    }
}