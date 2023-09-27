using EM.BusinessLogic.Interfaces.Validation;
using FluentValidation;

namespace EM.BusinessLogic.Awards.Validation
{
    public class PIUValidator : ProfitInterestValidator<PIU>
    {
        public PIUValidator(IAwardValidationRepository repo) : base(repo)
        {
            RuleFor(x => x.MarketPriceAtAward).GreaterThanOrEqualTo(0);
            RuleFor(x => x).Must(x => repo.ValidateEnablePiu(x.PlanId)).WithMessage("The selected plan prohibits PIUs. In order to select PIU as the grant type, select a plan that allows PIUs.");
        }
    }
}
