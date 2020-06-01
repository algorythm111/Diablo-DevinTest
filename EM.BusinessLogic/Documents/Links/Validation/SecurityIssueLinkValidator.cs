using FluentValidation;

namespace EM.BusinessLogic.Documents.Links.Validation
{
    public class SecurityIssueLinkValidator : LinkBaseValidator<SecurityIssueLink>
    {
        public SecurityIssueLinkValidator()
        {
            RuleFor(x => x.SecurityIssueId).GreaterThan(0);
        }
    }
}
