using FluentValidation;

namespace EM.BusinessLogic.Awards.Validation
{
    class BasicVestingSegmentValidator : AbstractValidator<BasicVestingSegment>
    {
        public BasicVestingSegmentValidator()
        {
            RuleFor(x => x.DatePerformanceFactorApplied).NotEmpty().WithMessage("Accounting Effective Date cannot be empty.");
            RuleFor(x => x.VestDate).LessThan(x => x.DatePerformanceFactorApplied)
                .WithMessage("Accounting Effective Date should be greater than or equal to Vest Date.");
        }
    }
}
