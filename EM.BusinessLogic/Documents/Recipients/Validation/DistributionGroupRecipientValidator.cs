using FluentValidation;

namespace EM.BusinessLogic.Documents.Recipients.Validation
{
    public class DistributionGroupRecipientValidator : RecipientBaseValidator<DistributionGroupRecipient>
    {
        public DistributionGroupRecipientValidator()
        {
            RuleFor(x => x.DistributionGroupId).GreaterThan(0);
        }
    }
}
