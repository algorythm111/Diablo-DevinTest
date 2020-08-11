using EM.BusinessLogic.Documents.DocPackages.Validation.Interfaces;
using EM.BusinessLogic.Documents.Factories.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using FluentValidation;
using System.Linq;

namespace EM.BusinessLogic.Documents.DocPackages.Validation
{
    public class SignaturePackageCreateValidator : PackageBaseValidator<SignaturePackage>, ISignaturePackageCreateValidator
    {
        public SignaturePackageCreateValidator(IDocumentManagementRepository documentManagementRepository, IDocumentManagementQueryFactory documentManagementQueryFactory)
            : base(documentManagementRepository, documentManagementQueryFactory)
        {
            RuleFor(x => x.Id.Value).Equal(0).When(x => x.Id.HasValue);
            RuleFor(x => x.Documents).Must(x => x.Any(y => y.UseMergeTags == true))
                .WithMessage("Package must have at least one document that uses merge tags");
            RuleFor(x => x.Name)
                .Must((x, name) => !documentManagementRepository.GetPackageNames(x.CompanyId).Any(y => y.Equals(name, System.StringComparison.OrdinalIgnoreCase)))
                .WithMessage("Package name must be unique.");
        }
    }
}
