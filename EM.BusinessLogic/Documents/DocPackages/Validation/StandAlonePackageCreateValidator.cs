using EM.BusinessLogic.Documents.DocPackages.Validation.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;

namespace EM.BusinessLogic.Documents.DocPackages.Validation
{
    public class StandAlonePackageCreateValidator : StandAlonePackageBaseValidator, IStandAlonePackageCreateValidator
    {
        public StandAlonePackageCreateValidator(IDocumentManagementRepository documentManagementRepository) : base(documentManagementRepository)
        {
        }
    }
}
