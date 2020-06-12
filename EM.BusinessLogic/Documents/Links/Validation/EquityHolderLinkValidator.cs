using FluentValidation;

namespace EM.BusinessLogic.Documents.Links.Validation
{
    public class EquityHolderLinkValidator : LinkBaseValidator<EquityHolderLink>
    {
        public EquityHolderLinkValidator()
        {
            RuleFor(x => x.EquityHolderId).GreaterThan(0);
        }
    }
}
