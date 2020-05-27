using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Services;
using EM.DTO.Documents;
using System;
using System.Web;

namespace EM.BusinessLogic.Documents.DocPackages
{
    public class DistributionPackage : PackageBase
    {
        public DateTime EffectiveDate { get; set; }
        public bool PublicToParticipantPortal { get; set; }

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
