using System;
using System.Linq;
using EM.BusinessLogic.BackgroundJobs;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Services;
using EM.BusinessLogic.LongShares;
using EM.BusinessLogic.Notifications.Enums;
using Microsoft.Extensions.Logging;
using Datadog.Trace.Annotations;

namespace EM.Entities.BackgroundJobs
{
    public class NotificationBackgroundJobs : INotificationBackgroundJobs
    {
        private readonly ILogger<LongSharesBackgroundJobs> logger;
        private readonly IOracleContext context;
        private readonly INotificationRepository notificationRepository;
        private readonly INotificationService notificationService;

        public NotificationBackgroundJobs(
            ILogger<LongSharesBackgroundJobs> logger,
            IOracleContext context,
            INotificationRepository notificationRepository,
            INotificationService notificationService)
        {
            this.logger = logger;
            this.context = context;
            this.notificationRepository = notificationRepository;
            this.notificationService = notificationService;
        }

        // This method moved here from NotificationRepository
        [Trace]
        public void ProcessNotificationQueueItems()
        {
            try
            {
                var readyStateId = notificationRepository.GetNotificationQueueStateId(NotificationQueueState.Ready);
                var processingStateId = notificationRepository.GetNotificationQueueStateId(NotificationQueueState.Processing);

                var readyRecords = context.NOTIFICATION_QUEUE.Where(n => n.QUEUESTATEID == readyStateId).ToList();
                foreach (var record in readyRecords)
                {
                    record.QUEUESTATEID = processingStateId;
                    record.LASTMODDATETIME = DateTime.Now;
                }
                context.SaveChanges();

                var queueIds = readyRecords.Select(x => (int)x.QUEUEID).ToList();

                //RESOLVE: Is Waiting a bad feature for async methods? The async method chain starts at sendgrid method send.
                notificationService.ProcessNotificationQueueItems(queueIds);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Hangfire: Unable to Process Notification Queue Items");
            }
        }
    }
}
