using EM.Entities;
using EM.Entities.Importer;
using EM.Imports.Common.DataAccess.Interfaces;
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
        public (decimal? companyId, string clientCompanyId) GetCompanyIds(decimal runLogId)
        {
            var a = _context.IMP_RUNLOG
                .Where(x => x.RUNLOGID == runLogId)
                .Join(_context.BS__EMS_COMPANIES, r => r.COMPANYID, c => c.COMPANYID, (r, c) => new { r.COMPANYID, c.CLIENTCOMPANYID })
                .FirstOrDefault();
            return (a?.COMPANYID, a?.CLIENTCOMPANYID);
        }

        [Transaction]
        public decimal? GetEquityHolderId(decimal companyId, string equityHolderCode)
        {
            if (string.IsNullOrWhiteSpace(equityHolderCode)) return null;
            return _context.EMS_EQUITYHOLDERS
                .Where(x => x.COMPANYID == companyId && x.EQUITYHOLDERCODE != null && x.EQUITYHOLDERCODE == equityHolderCode)
                .Select(x => (decimal?)x.EQUITYHOLDERID).FirstOrDefault();
        }

        [Transaction]
        public (int errorCount, int errorRecords, string errorTypes) GetErrorLogStats(decimal runLogId)
        {
            var a = _context.IMP_ERRORLOG
                .Where(x => x.RUNLOGID == runLogId)
                .GroupBy(x => 1)
                .Select(x => new
                {
                    ErrorCount = x.Select(y => y.ROWNO).Distinct().Count(),
                    ErrorRecords = x.Count(),
                    ErrorTypes = x.Select(y => y.ERRORTYPE).Distinct()
                })
                .FirstOrDefault();
            return (a?.ErrorCount ?? 0, a?.ErrorRecords ?? 0, a?.ErrorTypes == null ? null : string.Join(string.Empty, a.ErrorTypes));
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
