using EM.BusinessLogic.Documents.DocPackages.Validation.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using FluentValidation;
using System.Linq;

namespace EM.BusinessLogic.Documents.DocPackages.Validation
{
    public class ExerciseAgreementPackageCreateValidator
        : PackageBaseValidator<ExerciseAgreementPackage>, IExerciseAgreementPackageCreateValidator
    {
        public ExerciseAgreementPackageCreateValidator(IDocumentManagementRepository documentManagementRepository)
            : base(documentManagementRepository)
        {
            Include(new ExerciseAgreementPackageValidator(documentManagementRepository));

            RuleFor(x => x.Id.Value)
                .Equal(0).When(x => x.Id.HasValue);

            RuleFor(x => x.Name)
                .Must((x, name) => !documentManagementRepository.GetPackageNames(x.CompanyId).Any(y => y.Equals(name, System.StringComparison.OrdinalIgnoreCase)))
                .WithMessage("Package name must be unique.");
        }
    }
}
