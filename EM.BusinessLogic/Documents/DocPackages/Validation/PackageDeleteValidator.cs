using EM.BusinessLogic.Documents.DocPackages.Validation.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using FluentValidation;

namespace EM.BusinessLogic.Documents.DocPackages.Validation
{
    public class PackageDeleteValidator : AbstractValidator<IPackage>, IPackageDeleteValidator
    {
        public PackageDeleteValidator(IDocumentManagementRepository documentManagementRepository)
        {
            RuleFor(x => x.Id).Must(x => x.HasValue && x.Value > 0);
            RuleFor(x => x.CompanyId).Must(x => x > 0);
            RuleFor(x => x).Must(x => documentManagementRepository.PackageExists(x.Id.Value, x.CompanyId)).When(x => x.Id.HasValue);
            RuleFor(x => x)
                .Must(x => !documentManagementRepository.PackageHasEnvelope(x.Id.Value, x.CompanyId))
                .When(x => x.Id.HasValue)
                .WithMessage("Can't delete packages that have released documents.");
        }
    }
}
