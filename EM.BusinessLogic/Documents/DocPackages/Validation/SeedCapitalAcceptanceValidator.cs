using EM.BusinessLogic.Documents.Enums;
using EM.BusinessLogic.Documents.Recipients;
using FluentValidation;
using System.Linq;

namespace EM.BusinessLogic.Documents.DocPackages.Validation
{
    public class SeedCapitalAcceptanceValidator : PackageBaseValidator<SeedCapitalAcceptance>
    {
        public SeedCapitalAcceptanceValidator()
        {
            RuleFor(x => x.Documents).Must(x => x.Any(y => y.UseMergeTags == true))
                .WithMessage("Package must have at least one document that uses merge tags");
            RuleFor(x => x.Recipients).Must(x => x.OfType<Dynamic>().Count(x => x.DynamicType == RecipientDynamicType.LinkedSeedCapitalIssues) == 1)
                .WithMessage($"Package must have a dynamic recipient that links to grants");
        }
    }
}
