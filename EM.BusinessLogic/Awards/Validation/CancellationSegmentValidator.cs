using FluentValidation;

namespace EM.BusinessLogic.Awards.Validation
{
    public class CancellationSegmentValidator : AbstractValidator<CancellationSegment>
    {
        public CancellationSegmentValidator()
        {
            RuleFor(x => x.CancelShares).GreaterThanOrEqualTo(0).WithMessage("Cancel/Forfeit should be greater than or equal to 0.");
        }
    }
}