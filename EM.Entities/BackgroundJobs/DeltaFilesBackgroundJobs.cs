using System;
using System.Linq;
using EM.BusinessLogic.BackgroundJobs;
using EM.BusinessLogic.Interfaces;
using Microsoft.Extensions.Logging;
using Datadog.Trace.Annotations;

namespace EM.Entities.BackgroundJobs
{
    public class DeltaFilesBackgroundJobs : IDeltaFilesBackgroundJobs
    {
        private readonly IDeltaFilesRepository _deltaFilesRepository;
        private readonly ILogger<DeltaFilesBackgroundJobs> _logger;

        public DeltaFilesBackgroundJobs(IDeltaFilesRepository deltaFilesRepository, ILogger<DeltaFilesBackgroundJobs> logger)
        {
            _deltaFilesRepository = deltaFilesRepository;
            _logger = logger;
        }

        [Trace]
        public void DeleteRedundantDeltaHistoryRecords()
        {
            try
            {
                var deleteResult = _deltaFilesRepository.DeleteRedundantNextGenDeltaHistoryRecords();
                var deletedRecordsAmount = deleteResult.Select(x => $"Table: '{x.Key}' - records deleted: {x.Value}");
                var deletedRecords = String.Join(";", deletedRecordsAmount);
                _logger.LogInformation("Hangfire: Successfully deleted redundant delta history records. Deleted records: {deletedRecords}", deletedRecords);
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Hangfire: Unable to delete redundant delta history records");
                throw;
            }
        }
    }
}
