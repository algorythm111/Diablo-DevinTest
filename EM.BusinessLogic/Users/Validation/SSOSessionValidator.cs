using FluentValidation;

namespace EM.BusinessLogic.Users.Validation
{
    public class SSOSessionValidator : AbstractValidator<SSOSession>
    {
        public SSOSessionValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0);
        }
    }
}
