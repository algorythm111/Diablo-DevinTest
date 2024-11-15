using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Services;
using EM.DTO.Documents.Enums;
using Datadog.Trace.Annotations;
using System;
using System.Web;

namespace EM.BusinessLogic.Documents.DocPackages
{
    public class StandAlonePackage : PackageBase
    {
        public override PackageType Type { get; } = PackageType.StandAlone;
        public DateTimeOffset? EffectiveDate { get; set; }

        [Trace]
        public override ISaveResult Create(IDocumentManagementService documentManagementService, int userId, int companyId, HttpFileCollection files = null)
        {
            documentManagementService.AttachPackageFiles(Documents, files);
            return documentManagementService.CreatePackage(this, userId, companyId);
        }

        [Trace]
        public override ISaveResult Update(IDocumentManagementService documentManagementService, int userId, int companyId, HttpFileCollection files = null)
        {
            throw new NotSupportedException();
        }
    }
}
