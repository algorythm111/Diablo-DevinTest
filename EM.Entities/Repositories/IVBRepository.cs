using System.Data;
using EM.Entities.Results;

namespace EM.Entities.Repositories
{
    public interface IVBRepository
    {
        DataSet GetReportData(IOracleContext context, ReportResult result);
    }
}
