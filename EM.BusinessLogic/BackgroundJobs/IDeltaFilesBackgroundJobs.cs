using EM.BusinessLogic.Enums;
using Hangfire;

namespace EM.BusinessLogic.BackgroundJobs
{
    public interface IDeltaFilesBackgroundJobs
    {
        [Queue(JobNames.NGQueueId)]
        void DeleteRedundantDeltaHistoryRecords();
    }
}
