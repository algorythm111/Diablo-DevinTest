using FluentValidation;

namespace EM.BusinessLogic.Documents.Links.Validation
{
    public class SecurityIssueValidator : LinkBaseValidator<SecurityIssue>
    {
        public SecurityIssueValidator()
        {
            RuleFor(x => x.SecurityIssueId).GreaterThan(0);
        }
    }
}
