using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Services;
using System;
using System.Web;

namespace EM.BusinessLogic.Documents.DocPackages
{
    public class GrantAcceptance : PackageBase
    {
        public override ISaveResult Save(IDocumentManagementService documentManagementService, int userId, int companyId, HttpFileCollection files = null)
        {
            documentManagementService.AttachFiles(Documents, files);
            throw new NotImplementedException();
        }
    }
}
