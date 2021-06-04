using FluentValidation;

namespace EM.BusinessLogic.Awards.Validation
{
    public class DeuCancellationValidator : AbstractValidator<DeuCancellation>
    {
        public DeuCancellationValidator()
        {
            RuleFor(x => x.Id).NotEmpty();
            RuleFor(x => x.RecordDate).NotEmpty();
            RuleFor(x => x.VestingSegments).NotEmpty().WithMessage("DEU Vesting segment cannot be empty.");
            RuleForEach(x => x.VestingSegments).SetValidator(new CancellationSegmentValidator());
        }
    }
}