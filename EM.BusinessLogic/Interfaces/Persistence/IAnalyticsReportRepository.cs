using System.Data;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface IAnalyticsReportRepository
    {
        DataSet ReturnCompanyData(int companyId, string tableNames);
    }
}
