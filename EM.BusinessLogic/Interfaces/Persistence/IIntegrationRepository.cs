using System.Collections.Generic;
using EM.BusinessLogic.Integrations;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface IIntegrationRepository
    {
        List<IssuerIntegrationTransferStatus> GetIssuerIntegrationTransferStatus(int companyId, int pageSize, int page, Dictionary<string, List<string>> filters, string sortColumn, bool sortDescending);
        List<IssuerIntegrationTransferStatusError> GetIssuerIntegrationTransferStatusErrors(int companyId, string runId);
        int GetIssuerIntegrationTransferJobCount(int companyId);
        IssuerIntegrationImportFilterOptions GetIssuerIntegrationImportFilterOptions(int companyId);

    }
}
