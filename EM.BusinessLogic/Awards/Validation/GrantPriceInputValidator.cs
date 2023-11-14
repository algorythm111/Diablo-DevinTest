using EM.BusinessLogic.Interfaces.Validation;
using FluentValidation;

namespace EM.BusinessLogic.Awards.Validation
{
    public class GrantPriceInputValidator : AbstractValidator<CurrencyInput>
    {
        public GrantPriceInputValidator(int companyId, IAwardValidationRepository repo)
        {
            RuleFor(x => x.Value)
                .GreaterThan(0)
                .WithMessage("Grant Price Input must be greater than 0.");

            RuleFor(x => x.Currency)
                .Must((stockOption, currency) => repo.IsCompanyCurrency(companyId, currency))
                .WithMessage("Invalid Grant Price Input currency code.");
        }
    }
}
