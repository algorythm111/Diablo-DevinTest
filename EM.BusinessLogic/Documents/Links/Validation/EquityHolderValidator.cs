using FluentValidation;

namespace EM.BusinessLogic.Documents.Links.Validation
{
    public class EquityHolderValidator : LinkBaseValidator<EquityHolder>
    {
        public EquityHolderValidator()
        {
            RuleFor(x => x.EquityHolderId).GreaterThan(0);
        }
    }
}
