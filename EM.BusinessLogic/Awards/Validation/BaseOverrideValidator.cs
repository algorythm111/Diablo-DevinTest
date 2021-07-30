using EM.BusinessLogic.Awards.Overrides;
using FluentValidation;

namespace EM.BusinessLogic.Awards.Validation
{
    class BaseOverrideValidator : AbstractValidator<BaseOverride>
    {
        public BaseOverrideValidator()
        {
            RuleFor(x => x.AsOfDate)
                .NotEmpty()
                .WithMessage("As of date is required.");
        }
    }
}
