using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Services;
using System.Web;

namespace EM.BusinessLogic.Documents.DocPackages
{
    public class SeedCapitalAcceptance : PackageBase
    {
        public override ISaveResult Save(IDocumentManagementService documentManagementService, int userId, int companyId, HttpFileCollection files = null)
        {
            throw new System.NotImplementedException();
        }
    }
}
