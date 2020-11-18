using EM.BusinessLogic.Documents.DocPackages.Validation.Interfaces;
using EM.BusinessLogic.Documents.Enums;
using EM.BusinessLogic.Documents.Links;
using EM.BusinessLogic.Documents.Recipients;
using EM.BusinessLogic.Interfaces.Persistence;
using FluentValidation;
using System.Linq;

namespace EM.BusinessLogic.Documents.DocPackages.Validation
{
    public class SeedCapitalAcceptancePackageCreateValidator : SeedCapitalAcceptancePackageBaseValidator, ISeedCapitalAcceptancePackageCreateValidator
    {
        public SeedCapitalAcceptancePackageCreateValidator(IDocumentManagementRepository documentManagementRepository) : base(documentManagementRepository)
        {
            RuleFor(x => x.Id.Value).Equal(0).When(x => x.Id.HasValue); 
            RuleFor(x => x.Name)
              .Must((x, name) => !documentManagementRepository.GetPackageNames(x.CompanyId).Any(y => y.Equals(name, System.StringComparison.OrdinalIgnoreCase)))
              .WithMessage("Package name must be unique.");
        }
    }
}
