using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Services;
using System.Web;
using EM.DTO.Documents;
using EM.BusinessLogic.Documents.Enums;

namespace EM.BusinessLogic.Documents.DocPackages
{
    public class SeedCapitalAcceptancePackage : PackageBase
    {
        public override PackageType Type { get { return PackageType.SeedCapitalAcceptance;  } }
        public override ISaveResult Create(IDocumentManagementService documentManagementService, int userId, int companyId, HttpFileCollection files = null)
        {
            documentManagementService.AttachPackageFiles(Documents, files);
            return documentManagementService.CreatePackage(this, userId, companyId);
        }

        public override ISaveResult Update(IDocumentManagementService documentManagementService, int userId, int companyId, HttpFileCollection files = null)
        {
            documentManagementService.AttachPackageFiles(Documents, files);
            return documentManagementService.UpdatePackage(this, userId, companyId);
        }
    }
}
