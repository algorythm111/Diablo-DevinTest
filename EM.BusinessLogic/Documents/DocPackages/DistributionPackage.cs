using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Services;
using EM.DTO.Documents.Enums;
using Datadog.Trace.Annotations;
using System;
using System.Web;

namespace EM.BusinessLogic.Documents.DocPackages
{
    public class DistributionPackage : PackageBase
    {
        public DateTimeOffset? EffectiveDate { get; set; }
        public bool PublicToParticipantPortal { get; set; }
        public override PackageType Type { get { return PackageType.Distribution; } }

        [Trace]
        public override ISaveResult Create(IDocumentManagementService documentManagementService, int userId, int companyId, HttpFileCollection files = null)
        {
            documentManagementService.AttachPackageFiles(Documents, files);
            return documentManagementService.CreatePackage(this, userId, companyId);
        }

        [Trace]
        public override ISaveResult Update(IDocumentManagementService documentManagementService, int userId, int companyId, HttpFileCollection files = null)
        {
            documentManagementService.AttachPackageFiles(Documents, files);
            return documentManagementService.UpdatePackage(this, userId, companyId);
        }
    }
}
