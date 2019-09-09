using FluentValidation;

namespace EM.BusinessLogic.Awards.Validation
{
    public class CancellationSegmentValidator : AbstractValidator<CancellationSegment>
    {
        public CancellationSegmentValidator()
        {
            RuleFor(x => x.CancelShares).GreaterThanOrEqualTo(0).WithMessage("Cancel/Forfeit should be greater than or equal to 0.");
            RuleFor(x => x.CancelShares).LessThanOrEqualTo(x=>x.Unvested).WithMessage("Cancel/Forfeit should not be greater than Unvested grants.");
        }
    }
}