using EM.Entities.Importer;
using EM.Imports.Common.DataAccess.Interfaces;
using EM.Imports.Common.Services.Interfaces;
using Microsoft.Extensions.Logging;
using NewRelic.Api.Agent;
using System;
using System.Linq;

namespace EM.Imports.Common.Services
{
    public class ImportService : IImportService
    {
        private readonly ILogger<ImportService> _logger;
        private readonly IImportDal _importDal;

        public ImportService(ILogger<ImportService> logger, IImportDal importDal)
        {
            _logger = logger;
            _importDal = importDal;
        }

        [Transaction]
        public decimal? GetCompanyId(decimal runLogId)
        {
            return _importDal.GetCompanyIds(runLogId).companyId;
        }

        [Transaction]
        public void UpdateRunLog(decimal runLogId, decimal totalRecordsProcessed)
        {
            var entity = GetRunLog(runLogId);
            var (errorCount, errorRecords, errorTypes) = _importDal.GetErrorLogStats(entity.RUNLOGID);
            entity.CORRECTRECORDS = totalRecordsProcessed - errorRecords;
            entity.ERRORRECORDS = errorRecords;
            entity.ERRORTYPES = errorTypes;
            entity.NOOFERRORS = errorCount;
            _importDal.SaveChanges();
        }

        private IMP_RUNLOG GetRunLog(decimal runLogId)
        {
            var entity = _importDal.GetRunLog(runLogId).FirstOrDefault();
            if (entity == null) throw new InvalidOperationException($"Import run log ID {runLogId} not found.");
            return entity;
        }
    }
}
