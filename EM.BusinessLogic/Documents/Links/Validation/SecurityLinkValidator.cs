using FluentValidation;

namespace EM.BusinessLogic.Documents.Links.Validation
{
    public class SecurityLinkValidator : LinkBaseValidator<SecurityLink>
    {
        public SecurityLinkValidator()
        {
            RuleFor(x => x.SecurityId).GreaterThan(0);
        }
    }
}
