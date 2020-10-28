using FluentValidation;

namespace EM.BusinessLogic.Documents.Links.Validation
{
    public class RsEventLinkValidator : LinkBaseValidator<RsEventLink>
    {
        public RsEventLinkValidator()
        {
            RuleFor(x => x.RsTaxableEventId).GreaterThan(0);
        }
    }
}
