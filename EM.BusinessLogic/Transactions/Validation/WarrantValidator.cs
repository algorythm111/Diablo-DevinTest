using EM.BusinessLogic.Transactions.Enums;
using FluentValidation;

namespace EM.BusinessLogic.Transactions.Validation
{
    public class WarrantValidator : AbstractValidator<Warrant>
    {
        public WarrantValidator()
        {
            RuleFor(x => x.WarrantStatus).NotNull();
            RuleFor(x => x.UnderlyingSecurityId).NotEmpty();
            RuleFor(x => x.SharePrice).NotNull().GreaterThan(0);
            RuleFor(x => x.NumberOfShares).NotNull();
            RuleFor(x => x.ExpirationDate).NotNull();
            RuleFor(x => x.IssueDate).NotNull();
            RuleFor(x => x.ExerciseDate)
                .GreaterThanOrEqualTo(x => x.IssueDate)
                .When(x => x.ExerciseDate != null)
                .WithMessage("Exercise Date must be after Issue Date.");
            RuleFor(x => x.ExerciseDate)
                .LessThanOrEqualTo(x => x.ExpirationDate)
                .When(x => x.ExerciseDate != null)
                .WithMessage("Exercise Date must be before the Expiration Date");
            RuleFor(x => x.CancellationDate)
                .GreaterThanOrEqualTo(x => x.IssueDate)
                .When(x => x.CancellationDate != null)
                .WithMessage("Cancellation Date must be after Issue Date.");
            RuleFor(x => x.CancellationDate)
                .LessThanOrEqualTo(x => x.ExpirationDate)
                .When(x => x.CancellationDate != null)
                .WithMessage("Cancellation date must be before Expiration Date.");
            RuleFor(x => x.CancellationDate).NotNull().When(x => x.WarrantStatus == WarrantStatus.Cancelled)
                .WithMessage("Cancellation date is required when setting status to Cancelled");
        }
    }
}
