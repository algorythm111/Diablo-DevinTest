using FluentValidation;

namespace EM.BusinessLogic.Documents.Links.Validation
{
    public class GrantPackageCodeLinkValidator : LinkBaseValidator<GrantPackageCodeLink>
    {
        public GrantPackageCodeLinkValidator()
        {
            RuleFor(x => x.GrantPackageCodeId).GreaterThan(0);
        }
    }
}
