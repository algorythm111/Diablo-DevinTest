using EM.Entities.Importer;
using System.Linq;

namespace EM.Imports.Common.DataAccess.Interfaces
{
    public interface IImportDal
    {
        (decimal? companyId, string clientCompanyId) GetCompanyIds(decimal runLogId);
        decimal? GetEquityHolderId(decimal companyId, string equityHolderCode);
        (int errorCount, int errorRecords, string errorTypes) GetErrorLogStats(decimal runLogId);
        IQueryable<IMP_RUNLOG> GetRunLog(decimal runLogId);
        void InsertErrorLog(IMP_ERRORLOG errorLog);
        int SaveChanges();
    }
}
