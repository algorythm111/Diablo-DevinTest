using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Services;
using System.Web;
using EM.BusinessLogic.Documents.Enums;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.Documents.DocPackages
{
    public class SeedCapitalAcceptancePackage : PackageBase
    {
        public override PackageType Type { get { return PackageType.SeedCapitalAcceptance;  } }

        [Transaction]
        public override ISaveResult Create(IDocumentManagementService documentManagementService, int userId, int companyId, HttpFileCollection files = null)
        {
            documentManagementService.AttachPackageFiles(Documents, files);
            return documentManagementService.CreatePackage(this, userId, companyId);
        }

        [Transaction]
        public override ISaveResult Update(IDocumentManagementService documentManagementService, int userId, int companyId, HttpFileCollection files = null)
        {
            documentManagementService.AttachPackageFiles(Documents, files);
            return documentManagementService.UpdatePackage(this, userId, companyId);
        }
    }
}
