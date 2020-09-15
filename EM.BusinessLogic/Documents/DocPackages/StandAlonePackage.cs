using EM.BusinessLogic.Documents.Enums;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace EM.BusinessLogic.Documents.DocPackages
{
    public class StandAlonePackage : PackageBase
    {
        public override PackageType Type { get; } = PackageType.StandAlone;
        public DateTimeOffset? EffectiveDate { get; set; }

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
