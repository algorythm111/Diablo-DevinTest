using FluentValidation;

namespace EM.BusinessLogic.Securities.Validation
{
    class AuthorizedSharesValidator : AbstractValidator<AuthorizedShares>
    {
        public AuthorizedSharesValidator()
        {
            RuleFor(x => x.AuthorizationDate).NotEmpty();
            RuleFor(x => x.Comment).Length(0, 250);
            //RuleFor(x => x.SecurityId).NotEmpty(); //Not required since security id is passed from security object during save. Create new security will never have security ID
            RuleFor(x => x.Shares).GreaterThan(0);
        }
    }
}
