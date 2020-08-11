using EM.BusinessLogic.Documents.DocPackages.Validation.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using FluentValidation;
using System.Linq;
using EM.BusinessLogic.Documents.Factories.Interfaces;

namespace EM.BusinessLogic.Documents.DocPackages.Validation
{
    public class SecurityCertificatePackageUpdateValidator : PackageBaseValidator<SecurityCertificatePackage>, ISecurityCertificatePackageUpdateValidator
    {
        public SecurityCertificatePackageUpdateValidator(IDocumentManagementRepository documentManagementRepository, IDocumentManagementQueryFactory documentManagementQueryFactory)
            : base(documentManagementRepository, documentManagementQueryFactory)
        {
            RuleFor(x => x.Id).Must(x => x.HasValue && x.Value > 0);
            RuleFor(x => x.Documents).NotEmpty();
            RuleFor(x => x.Name)
                .Must((x, name) => !documentManagementRepository.GetPackageNames(x.CompanyId, x.Id.Value).Any(y => y.Equals(name, System.StringComparison.OrdinalIgnoreCase)))
                .WithMessage("Package name must be unique.");
        }
    }
}
