using FluentValidation;

namespace EM.BusinessLogic.Documents.Links.Validation
{
    public class StockOptionValidator : LinkBaseValidator<StockOption>
    {
        public StockOptionValidator()
        {
            RuleFor(x => x.GrantId).GreaterThan(0);
        }
    }
}
