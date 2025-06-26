using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Termination;
using FluentValidation;

namespace EM.BusinessLogic.Equityholders.Validation
{
    public class TerminationDetailValidator : AbstractValidator<TerminationDetail>
    {
        public TerminationDetailValidator()
        {
            RuleFor(x => x.TerminationDate)
                .NotEmpty()
                .WithMessage("Termination date is required.");

            RuleFor(x => x.TerminationAction)
                .IsInEnum()
                .When(x => x.TerminationAction.HasValue)
                .WithMessage("Invalid termination action.");

            RuleFor(x => x.TerminationReason)
                .NotNull()
                .WithMessage("Termination reason is required.");

            RuleFor(x => x.GracePeriod)
                .GreaterThanOrEqualTo(0)
                .When(x => x.GracePeriod.HasValue)
                .WithMessage("Grace period must be non-negative.");

            RuleFor(x => x.GracePeriodUnit)
                .NotEmpty()
                .When(x => x.GracePeriod.HasValue)
                .WithMessage("Grace period unit is required when grace period is specified.");

            RuleFor(x => x.Expiration)
                .GreaterThanOrEqualTo(0)
                .When(x => x.Expiration.HasValue)
                .WithMessage("Expiration must be non-negative.");

            RuleFor(x => x.ExpirationUnit)
                .NotEmpty()
                .When(x => x.Expiration.HasValue)
                .WithMessage("Expiration unit is required when expiration is specified.");
        }
    }
}

