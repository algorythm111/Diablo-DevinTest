using EM.DTO.Documents.Enums;
using EM.BusinessLogic.Documents.Recipients;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Services;
using EM.BusinessLogic.Services;
using EM.DTO.Documents;
using System.Collections.Generic;
using System.Web;

namespace EM.BusinessLogic.Documents.DocPackages
{
    public interface IPackage
    {
        string Description { get; set; }
        IList<Document> Documents { get; set; }
        decimal CompanyId { get; set; }
        decimal? Id { get; set; }
        string Name { get; set; }
        IList<IRecipient> Recipients { get; set; }
        PackageStatus Status { get; set; }
        PackageType Type { get; }

        ISaveResult Create(IDocumentManagementService documentManagementService, int userId, int companyId, HttpFileCollection files = null);
        ISaveResult Update(IDocumentManagementService documentManagementService, int userId, int companyId, HttpFileCollection files = null);
    }
}
