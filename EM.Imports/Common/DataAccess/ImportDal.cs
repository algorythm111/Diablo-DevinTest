using EM.Entities;
using EM.Entities.Importer;
using EM.Imports.Common.DataAccess.Interfaces;
using EM.Imports.Common.DataAccess.Models;
using NewRelic.Api.Agent;
using System.Linq;

namespace EM.Imports.Common.DataAccess
{
    public class ImportDal : IImportDal
    {
        private readonly IOracleContext _context;

        public ImportDal(IOracleContext context)
        {
            _context = context;
        }

        [Transaction]
        public IQueryable<ErrorLogInfo> GetErrorLogInfo(decimal runLogId)
        {
            return _context.IMP_ERRORLOG
                .Where(x => x.RUNLOGID == runLogId)
                .GroupBy(x => 1)
                .Select(x => new ErrorLogInfo()
                {
                    ErrorCount = x.Count(),
                    ErrorRecords = x.Select(y => y.ROWNO).Where(y => y > 0).Distinct().Count(),
                    ErrorTypes = x.Select(y => y.ERRORTYPE).Distinct()
                });
        }

        [Transaction]
        public IQueryable<IMP_RUNLOG> GetRunLog(decimal runLogId)
        {
            return _context.IMP_RUNLOG.Where(x => x.RUNLOGID == runLogId);
        }

        [Transaction]
        public void InsertErrorLog(IMP_ERRORLOG errorLog)
        {
            errorLog.ERRORLOGID = _context.GetSequence("seq_imp_errorlog").GetNextVal();
            _context.IMP_ERRORLOG.Add(errorLog);
            _context.SaveChanges();
        }

        [Transaction]
        public int SaveChanges()
        {
            return _context.SaveChanges();
        }
    }
}
