using EM.BusinessLogic.Enums;
using Hangfire;

namespace EM.BusinessLogic.BackgroundJobs
{
    public interface INotificationBackgroundJobs
    {
        [Queue(JobNames.NGQueueId)]
        void ProcessNotificationQueueItems();
    }
}