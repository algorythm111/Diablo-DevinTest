using FluentValidation;

namespace EM.BusinessLogic.Awards.Validation
{
    class BasicVestingSegmentValidator : AbstractValidator<BasicVestingSegment>
    {
        public BasicVestingSegmentValidator()
        {
            RuleFor(x => x.DatePerformanceFactorApplied).NotEmpty().WithMessage("Accounting Effective Date cannot be empty.");
            RuleFor(x => x.DatePerformanceFactorApplied).GreaterThanOrEqualTo(x => x.VestDate)
                .WithMessage("Accounting Effective Date should be greater than or equal to Vest Date.");
        }
    }
}
