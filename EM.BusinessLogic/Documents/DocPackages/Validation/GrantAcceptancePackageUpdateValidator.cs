using EM.BusinessLogic.Documents.DocPackages.Validation.Interfaces;
using EM.BusinessLogic.Documents.Enums;
using EM.BusinessLogic.Documents.Recipients;
using EM.BusinessLogic.Interfaces.Persistence;
using FluentValidation;
using System.Linq;

namespace EM.BusinessLogic.Documents.DocPackages.Validation
{
    public class GrantAcceptancePackageUpdateValidator : PackageBaseValidator<GrantAcceptancePackage>, IGrantAcceptancePackageUpdateValidator
    {
        public GrantAcceptancePackageUpdateValidator(IDocumentManagementRepository documentManagementRepository)
        {
            RuleFor(x => x.Id).Must(x => x.HasValue && x.Value > 0);
            RuleFor(x => x.Documents).NotEmpty().Must(x => x.Any(y => y.UseMergeTags == true))
                .WithMessage("Package must have at least one document that uses merge tags");
            RuleFor(x => x.Recipients).NotEmpty().Must(x => x.OfType<DynamicRecipient>().Count(y => y.DynamicType == RecipientDynamicType.LinkedGrants) == 1)
                .WithMessage($"Package must have a dynamic recipient that links to grants");
            RuleFor(x => x).Must(x => documentManagementRepository.PackageExists(x.Id.Value, x.CompanyId)).When(x => x.Id.HasValue);
            RuleFor(x => x.Name)
                .Must((x, name) => !documentManagementRepository.GetOtherPackageNames(x.Id.Value, x.CompanyId).Any(y => y.Equals(name, System.StringComparison.OrdinalIgnoreCase)))
                .WithMessage("Package name must be unique.");
        }
    }
}
