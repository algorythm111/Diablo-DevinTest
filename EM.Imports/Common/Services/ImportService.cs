using EM.Entities.Importer;
using EM.Imports.Common.DataAccess.Interfaces;
using EM.Imports.Common.Services.Interfaces;
using Datadog.Trace.Annotations;
using System;
using System.Linq;

namespace EM.Imports.Common.Services
{
    public class ImportService : IImportService
    {
        private readonly IImportDal _importDal;

        public ImportService(IImportDal importDal)
        {
            _importDal = importDal;
        }

        [Trace]
        public void UpdateRunLog(decimal runLogId, decimal completedCount, bool updateEndTimeIfCompleted = false)
        {
            var entity = GetRunLog(runLogId);
            var errorStats = _importDal.GetErrorLogInfo(entity.RUNLOGID).FirstOrDefault();
            entity.CORRECTRECORDS = completedCount - (errorStats?.ErrorRecords ?? 0);
            entity.ERRORRECORDS = errorStats?.ErrorRecords ?? 0;
            entity.ERRORTYPES = errorStats?.ErrorTypes == null ? null : string.Join(string.Empty, errorStats.ErrorTypes);
            entity.NOOFERRORS = errorStats?.ErrorCount ?? 0;
            if (updateEndTimeIfCompleted && entity.RECSINSTAGING.HasValue && entity.RECSINSTAGING.Value > 0 && entity.RECSINSTAGING.Value == completedCount) entity.ENDTIME = DateTime.Now;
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
