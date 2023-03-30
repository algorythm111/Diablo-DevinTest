using EM.BusinessLogic.Documents.DocPackages.Validation.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using FluentValidation;
using System.Linq;

namespace EM.BusinessLogic.Documents.DocPackages.Validation
{
    public class CertificateRepresentationPackageUpdateValidator
        : AbstractValidator<CertificateRepresentationPackage>, ICertificateRepresentationPackageUpdateValidator
    {
        public CertificateRepresentationPackageUpdateValidator(IDocumentManagementRepository documentManagementRepository)
        {
            Include(new CertificateRepresentationPackageValidator(documentManagementRepository));

            RuleFor(x => x.Id).Must(x => x.HasValue && x.Value > 0);

            RuleFor(x => x.Name)
                .Must((x, name) => !documentManagementRepository.GetOtherPackageNames(x.CompanyId, x.Id.Value).Any(y => y.Equals(name, System.StringComparison.OrdinalIgnoreCase)))
                .WithMessage("Package name must be unique.");
        }
    }
}
