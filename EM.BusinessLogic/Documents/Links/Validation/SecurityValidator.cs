using FluentValidation;

namespace EM.BusinessLogic.Documents.Links.Validation
{
    public class SecurityValidator : LinkBaseValidator<Security>
    {
        public SecurityValidator()
        {
            RuleFor(x => x.SecurityId).GreaterThan(0);
        }
    }
}
