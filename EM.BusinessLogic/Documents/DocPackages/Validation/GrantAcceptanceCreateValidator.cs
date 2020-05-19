using EM.BusinessLogic.Documents.DocPackages.Validation.Interfaces;
using EM.BusinessLogic.Documents.Enums;
using EM.BusinessLogic.Documents.Recipients;
using EM.BusinessLogic.Interfaces.Persistence;
using FluentValidation;
using System.Linq;

namespace EM.BusinessLogic.Documents.DocPackages.Validation
{
    public class GrantAcceptanceCreateValidator : PackageBaseValidator<GrantAcceptance>, IGrantAcceptanceCreateValidator
    {
        public GrantAcceptanceCreateValidator(IDocumentManagementRepository documentManagementRepository)
        {
            RuleFor(x => x.Id.Value).Equal(0).When(x => x.Id.HasValue);
            RuleFor(x => x.Documents).NotEmpty().Must(x => x.Any(y => y.UseMergeTags == true))
                .WithMessage("Package must have at least one document that uses merge tags");
            RuleFor(x => x.Recipients).NotEmpty().Must(x => x.OfType<Dynamic>().Count(x => x.DynamicType == RecipientDynamicType.LinkedGrants) == 1)
                .WithMessage($"Package must have a dynamic recipient that links to grants");
            RuleFor(x => x.Name)
                .Must((x, name) => !documentManagementRepository.GetPackageNames(x.CompanyId).Any(y => y.Equals(name, System.StringComparison.OrdinalIgnoreCase)))
                .WithMessage("Package name must be unique.");
        }
    }
}
