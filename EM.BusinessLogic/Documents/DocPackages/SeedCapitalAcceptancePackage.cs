using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Services;
using System.Web;
using EM.DTO.Documents;

namespace EM.BusinessLogic.Documents.DocPackages
{
    public class SeedCapitalAcceptancePackage : PackageBase
    {
        public override ISaveResult Create(IDocumentManagementService documentManagementService, int userId, int companyId, HttpFileCollection files = null)
        {
            documentManagementService.AttachPackageFiles(Documents, files);
            return documentManagementService.CreatePackage(this, userId, companyId);
        }

        public override PackageDTO CreateDto(IDocumentManagementService documentManagementService)
        {
            return documentManagementService.CreateDto(this);
        }
    }
}
