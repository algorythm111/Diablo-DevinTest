using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Services;
using EM.DTO.Documents.Enums;
using NewRelic.Api.Agent;
using System;
using System.Web;

namespace EM.BusinessLogic.Documents.DocPackages
{
    public class DistributionPackage : PackageBase
    {
        public DateTimeOffset? EffectiveDate { get; set; }
        public bool PublicToParticipantPortal { get; set; }
        public override PackageType Type { get { return PackageType.Distribution; } }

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
