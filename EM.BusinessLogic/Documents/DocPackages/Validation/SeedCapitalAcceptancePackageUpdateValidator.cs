using EM.BusinessLogic.Documents.DocPackages.Validation.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using FluentValidation;

namespace EM.BusinessLogic.Documents.DocPackages.Validation
{
    public class SeedCapitalAcceptancePackageUpdateValidator : SeedCapitalAcceptancePackageBaseValidator, ISeedCapitalAcceptancePackageUpdateValidator
    {
        public SeedCapitalAcceptancePackageUpdateValidator(IDocumentManagementRepository documentManagementRepository) : base(documentManagementRepository)
        {
            RuleFor(x => x.Id).NotNull();
            RuleFor(x => x.Id).GreaterThan(0);
        }
    }
}
