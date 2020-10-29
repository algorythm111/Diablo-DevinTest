using EM.BusinessLogic.Common.Validation;
using EM.BusinessLogic.Documents.Links;
using EM.BusinessLogic.Documents.Links.Validation;

namespace EM.BusinessLogic.Documents.Recipients.Validation
{
    public class DynamicRecipientValidator : RecipientBaseValidator<DynamicRecipient>
    {
        public DynamicRecipientValidator()
        {
            RuleForEach(x => x.Links).SetValidator(new PolymorphicValidator<ILink>()
                .Add(new EquityHolderLinkValidator())
                .Add(new ExerciseLinkValidator())
                .Add(new GrantPackageCodeLinkValidator())
                .Add(new PlanLinkValidator())
                .Add(new RsAwardLinkValidator())
                .Add(new RsEventLinkValidator())
                .Add(new SecurityIssueLinkValidator())
                .Add(new SecurityLinkValidator())
                .Add(new SeedCapitalIssueLinkValidator())
                .Add(new StockOptionLinkValidator()));
        }
    }
}
