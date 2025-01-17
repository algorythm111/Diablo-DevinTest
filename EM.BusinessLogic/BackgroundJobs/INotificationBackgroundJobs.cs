using EM.BusinessLogic.Enums;
using Hangfire;

namespace EM.BusinessLogic.BackgroundJobs
{
    public interface INotificationBackgroundJobs
    {
        [Queue(JobNames.EMQueueId)]
        void ProcessNotificationQueueItems();
    }
}