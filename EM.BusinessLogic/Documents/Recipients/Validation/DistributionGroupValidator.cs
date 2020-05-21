using FluentValidation;

namespace EM.BusinessLogic.Documents.Recipients.Validation
{
    public class DistributionGroupValidator : RecipientBaseValidator<DistributionGroup>
    {
        public DistributionGroupValidator()
        {
            RuleFor(x => x.DistributionGroupId).GreaterThan(0);
        }
    }
}
