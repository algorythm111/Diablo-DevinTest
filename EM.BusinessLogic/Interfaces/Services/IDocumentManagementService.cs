using EM.BusinessLogic.Documents;
using EM.BusinessLogic.Documents.DocPackages;
using EM.BusinessLogic.Interfaces.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace EM.BusinessLogic.Interfaces.Services
{
    public interface IDocumentManagementService
    {
        void AttachFiles(IList<Document> documents, HttpFileCollection files);
        ISaveResult Save(GrantAcceptance package, int userId, int companyId);
    }
}
