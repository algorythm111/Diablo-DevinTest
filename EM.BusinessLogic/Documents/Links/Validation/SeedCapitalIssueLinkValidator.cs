using FluentValidation;

namespace EM.BusinessLogic.Documents.Links.Validation
{
    public class SeedCapitalIssueLinkValidator : LinkBaseValidator<SeedCapitalIssueLink>
    {
        public SeedCapitalIssueLinkValidator()
        {
            RuleFor(x => x.SeedCapitalIssuanceId).GreaterThan(0);
        }
    }
}
