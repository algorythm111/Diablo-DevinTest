using FluentValidation;

namespace EM.BusinessLogic.Documents.Links.Validation
{
    public class StockOptionLinkValidator : LinkBaseValidator<StockOptionLink>
    {
        public StockOptionLinkValidator()
        {
            RuleFor(x => x.GrantId).GreaterThan(0);
        }
    }
}
