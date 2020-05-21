using FluentValidation;

namespace EM.BusinessLogic.Documents.Links.Validation
{
    public class SeedCapitalIssueValidator : LinkBaseValidator<SeedCapitalIssue>
    {
        public SeedCapitalIssueValidator()
        {
            RuleFor(x => x.SeedCapitalIssuanceId).GreaterThan(0);
        }
    }
}
