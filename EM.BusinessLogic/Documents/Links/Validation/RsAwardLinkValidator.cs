using FluentValidation;

namespace EM.BusinessLogic.Documents.Links.Validation
{
    public class RsAwardLinkValidator : LinkBaseValidator<RsAwardLink>
    {
        public RsAwardLinkValidator()
        {
            RuleFor(x => x.RsAwardId).GreaterThan(0);
        }
    }
}
