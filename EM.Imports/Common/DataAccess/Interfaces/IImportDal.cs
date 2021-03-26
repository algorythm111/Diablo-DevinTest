using EM.Entities.Importer;
using EM.Imports.Common.DataAccess.Models;
using System.Linq;

namespace EM.Imports.Common.DataAccess.Interfaces
{
    public interface IImportDal
    {
        IQueryable<ErrorLogInfo> GetErrorLogInfo(decimal runLogId);
        IQueryable<IMP_RUNLOG> GetRunLog(decimal runLogId);
        void InsertErrorLog(IMP_ERRORLOG errorLog);
        int SaveChanges();
    }
}
