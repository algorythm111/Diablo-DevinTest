using EM.BusinessLogic.Interfaces.Validation;
using FluentValidation;

namespace EM.BusinessLogic.Awards.Validation
{
    public class PIUValidator : ProfitInterestValidator<PIU>
    {
        public PIUValidator(IAwardValidationRepository repo) : base(repo)
        {
            RuleFor(x => x.MarketPriceAtAward).GreaterThanOrEqualTo(0);
        }
    }
}
