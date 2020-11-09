using System.Data;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface IAnalyticsReportRepository
    {
        public DataSet ReturnCompanyData(int companyId, string tableNames);
    }
}
