using EM.BusinessLogic.Documents.DocPackages.Validation.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using FluentValidation;
using System.Linq;
using EM.BusinessLogic.Documents.Factories.Interfaces;

namespace EM.BusinessLogic.Documents.DocPackages.Validation
{
    public class SecurityCertificatePackageCreateValidator : PackageBaseValidator<SecurityCertificatePackage>, ISecurityCertificatePackageCreateValidator
    {
        public SecurityCertificatePackageCreateValidator(IDocumentManagementRepository documentManagementRepository, IDocumentManagementQueryFactory documentManagementQueryFactory)
            : base(documentManagementRepository, documentManagementQueryFactory)
        {
            RuleFor(x => x.Id.Value).Equal(0).When(x => x.Id.HasValue);
            RuleFor(x => x.Documents).NotEmpty();
            RuleFor(x => x.Name)
                .Must((x, name) => !documentManagementRepository.GetPackageNames(x.CompanyId).Any(y => y.Equals(name, System.StringComparison.OrdinalIgnoreCase)))
                .WithMessage("Package name must be unique.");
        }
    }
}
