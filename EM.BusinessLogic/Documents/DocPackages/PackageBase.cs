using EM.BusinessLogic.Documents.Recipients;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Services;
using EM.BusinessLogic.Services;
using EM.DTO.Documents;
using System.Collections.Generic;
using System.Web;

namespace EM.BusinessLogic.Documents.DocPackages
{
    public abstract class PackageBase : IPackage
    {
        public string Description { get; set; }
        public IList<Document> Documents { get; set; }
        public decimal CompanyId { get; set; }
        public decimal? Id { get; set; }
        public bool IsValid { get; protected internal set; }
        public string Name { get; set; }
        public IList<IRecipient> Recipients { get; set; }

        public abstract ISaveResult Create(IDocumentManagementService documentManagementService, int userId, int companyId, HttpFileCollection files = null);

        public abstract PackageDTO CreateDto(IDocumentManagementService documentManagementService);
    }
}
