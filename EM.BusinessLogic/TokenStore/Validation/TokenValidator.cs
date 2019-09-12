using EM.BusinessLogic.TokenStore.Enums;
using FluentValidation;

namespace EM.BusinessLogic.TokenStore.Validation
{
    public class TokenValidator : AbstractValidator<Token>
    {
        public TokenValidator()
        {
            RuleFor(x => x.Attempts).GreaterThanOrEqualTo(0);

            RuleFor(x => x.Expiration).Must((model, field) => field >= model.Created);

            RuleFor(x => x.MaxAttempts).GreaterThan(0);

            RuleFor(x => x.TokenValidity).NotNull().NotEqual(TokenValidity.Undefined);

            RuleFor(x => x.TokenValue).NotNull().NotEmpty();
        } 
    }
}
