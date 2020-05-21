using FluentValidation;

namespace EM.BusinessLogic.Documents.Recipients.Validation
{
    public class EquityHolderValidator : RecipientBaseValidator<EquityHolder>
    {
        public EquityHolderValidator()
        {
            RuleFor(x => x.EquityHolderId).GreaterThan(0);
        }
    }
}
