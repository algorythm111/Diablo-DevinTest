using EM.BusinessLogic.Common.Validation;
using EM.BusinessLogic.Documents.Links;
using EM.BusinessLogic.Documents.Links.Validation;
using FluentValidation;

namespace EM.BusinessLogic.Documents.Recipients.Validation
{
    public class DynamicRecipientValidator : RecipientBaseValidator<DynamicRecipient>
    {
        public DynamicRecipientValidator()
        {
            RuleForEach(x => x.Links).SetInheritanceValidator(v =>
            {
                v.Add(new EquityHolderLinkValidator());
                v.Add(new ExerciseLinkValidator());
                v.Add(new GrantPackageCodeLinkValidator());
                v.Add(new PlanLinkValidator());
                v.Add(new RsAwardLinkValidator());
                v.Add(new RsEventLinkValidator());
                v.Add(new SecurityIssueLinkValidator());
                v.Add(new SecurityLinkValidator());
                v.Add(new SeedCapitalIssueLinkValidator());
                v.Add(new StockOptionLinkValidator());
            });
        }
    }
}
