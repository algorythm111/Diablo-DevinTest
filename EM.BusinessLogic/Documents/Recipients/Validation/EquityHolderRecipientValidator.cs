using FluentValidation;

namespace EM.BusinessLogic.Documents.Recipients.Validation
{
    public class EquityHolderRecipientValidator : RecipientBaseValidator<EquityHolderRecipient>
    {
        public EquityHolderRecipientValidator()
        {
            RuleFor(x => x.EquityHolderId).GreaterThan(0);
        }
    }
}
