using Datadog.Trace.Annotations;
using EM.BusinessLogic.BackgroundJobs;
using EM.BusinessLogic.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Services;
using EM.Services.Background;
using EM.Services.HangfireLogging;
using EM.Services.Helpers;
using EM.Utilities.Extensions;
using Hangfire;
using Hangfire.FluentNHibernateStorage;
using Hangfire.Storage;
using Owin;
using Snork.FluentNHibernateTools;
using System;
using System.Collections;
using System.Configuration;
using System.Linq;

namespace EM.Services
{
    public static class HangfireConfig
    {
        private static readonly Serilog.ILogger Logger = Serilog.Log.ForContext(typeof(HangfireConfig));
        private static readonly TimeZoneInfo easternTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Eastern Standard Time"); // "America/New_York"

        [Trace]
        public static IAppBuilder RegisterHangfire(this IAppBuilder app, IServiceProvider serviceProvider)
        {
            var hangfireProcessing = ConfigurationManager.AppSettings["hangfireProcessing"]?.ToBoolean() == true;

            Logger.Information("Setting up Hangfire... (Server Mode = {HangfireProcessing})", hangfireProcessing);

            try
            {
                var options = new FluentNHibernateStorageOptions
                {
                    UpdateSchema = false
                };

                GlobalConfiguration.Configuration.UseLogProvider(new HangfireLogProvider());
                var storage = FluentNHibernateStorageFactory.For(ProviderTypeEnum.OracleClient10Managed, "OracleContext", options);
                GlobalConfiguration.Configuration.UseStorage(storage);
                GlobalConfiguration.Configuration.UseActivator(new ContainerJobActivator(serviceProvider));
                GlobalConfiguration.Configuration.UseSimpleAssemblyNameTypeSerializer();
                GlobalJobFilters.Filters.Add(new AutomaticRetryAttribute { Attempts = 5 });
                GlobalJobFilters.Filters.Add(new LogJobAttribute());
                // Disable concurrency to avoid race conditions
                GlobalJobFilters.Filters.Add(new DisableConcurrentExecutionAttribute(timeoutInSeconds: 25 * 60));
                var captureCultureFilter = GlobalJobFilters.Filters
                    .Where(x => x.Instance is CaptureCultureAttribute)
                    .Select(x => x.Instance)
                    .FirstOrDefault();
                if (captureCultureFilter != null)
                {
                    GlobalJobFilters.Filters.Remove(captureCultureFilter);
                }

                if (hangfireProcessing)
                {
                    Logger.Information("Setting up Hangfire server mode for this instance...");
                    app.UseHangfireDashboard();
                    var hangfireOptions = new BackgroundJobServerOptions
                    {
                        Queues = new[] { QueueNames.EMQueueId, QueueNames.DefaultQueueId }
                    };

                    app.UseHangfireServer(hangfireOptions);

                    ConfigureHangfireJobs();

                }

                Logger.Information("Hangfire setup complete");
            }
            catch (Exception e)
            {
                Logger.Error(e, "Hangfire setup exception: {Message}", e.Message);

                if (hangfireProcessing) throw;
            }

            return app;
        }

        public static void ConfigureHangfireJobs()
        {
            //Remove all jobs before job registrations to eliminate duplicate job registrations 
            using (var connection = JobStorage.Current.GetConnection())
            {
                //!job.Id.StartsWith("HFJOB:") condition was added to remove old job ids since we now are using same hangfire db for all services and we have a new job naming pattern
                var recurringJobs = connection.GetRecurringJobs().Where(job => job.Id.StartsWith("HFJOB:EM") || !job.Id.StartsWith("HFJOB:"));
                foreach (var recurringJob in recurringJobs)
                {
                    RecurringJob.RemoveIfExists(recurringJob.Id);
                }
            }

            // cron cheat sheet
            // * * * * *    -> minute hour day month weekday
            // */15 * * * * -> every 15 minutes
            // 0 * * * *    -> every hour
            // 0 1 * * *    -> every day at 1am
            // Default timezone: UTC
            RecurringJob.AddOrUpdate<ITaLetterBackgroundJobs>(JobNames.TaLetterEnqueue, x => x.EnqueueTaLetters(easternTimeZone), "0 17,19,22 * * *", easternTimeZone); // 5pm, 7pm, 10pm ET
            RecurringJob.AddOrUpdate<INotificationRepository>(JobNames.NotificationQueueItemsForProcessing, x => x.QueueItemsForProcessing(), "*/15 * * * *");
            RecurringJob.AddOrUpdate<INotificationRepository>(JobNames.NotificationChangeQueueStatus, x => x.ChangeQueueStatusOfItemsReadyToBeProcessed(), "*/3 * * * *");
            RecurringJob.AddOrUpdate<INotificationBackgroundJobs>(JobNames.NotificationProcessQueueItems, x => x.ProcessNotificationQueueItems(), "*/5 * * * *");
            RecurringJob.AddOrUpdate<IDocumentManagementService>(JobNames.DocumentManagementProcessEnvelopeEvents, x => x.ProcessEnvelopeEvents(), "*/1 * * * *");
            RecurringJob.AddOrUpdate<IDocumentManagementService>(JobNames.DocumentManagementProcessEnvelopeReleaseQueue, x => x.ProcessEnvelopeReleaseQueue(), Cron.Hourly());
            //@TODO: **** FIX BELOW JOB. See job class OptionExerciseJobs for description of issue. ****
            //RecurringJob.AddOrUpdate<IOptionExerciseJobs>(JobNames.OptionExerciseProcessDeletingModeledExercises, x => x.ProcessDeletingModeledExercises(), Cron.Hourly());

            // TODO migrate LSRepo jobs to LongSharesBackgroundJobs
            RecurringJob.AddOrUpdate<ILongSharesRepository>(JobNames.LongSharesQueueLotsForProcessing, x => x.QueueLotsForProcessing(), "*/5 * * * *");
            RecurringJob.AddOrUpdate<ILongSharesRepository>(JobNames.LongSharesCheckOrderAndUpdateSaleStatus, x => x.CheckOrderAndUpdateSaleStatus(), "*/1 * * * *");
            RecurringJob.AddOrUpdate<ILongSharesBackgroundJobs>(JobNames.LongSharesQueueBatchedLotsForProcessing, x => x.QueueBatchedLotsForProcessing(), "45 12 * * *"); // every day at 12:45 PM UTC or 5:45 AM PDT/PST
            RecurringJob.AddOrUpdate<ILongSharesRepository>(JobNames.LongSharesLotSaleOrdersSplitDayAndCancelExpired, x => x.LotSaleOrdersSplitDayAndCancelExpired(), "30 22 * * *"); // every day at 330pm PT
            RecurringJob.AddOrUpdate<ILongSharesRepository>(JobNames.LongSharesProcessImportedLots, x => x.ProcessImportedLots(), "*/10 * * * *"); // every 10 minutes per Brad 01/22/2020

            var enableQueuedLotTransactionProcessing = ConfigurationManager.AppSettings["enableQueuedLotTransactionProcessing"];
            if (enableQueuedLotTransactionProcessing != null && enableQueuedLotTransactionProcessing.ToBoolean() == true)
            {
                RecurringJob.AddOrUpdate<ILongSharesBackgroundJobs>(JobNames.LongSharesProcessQueuedLotTransactions, x => x.ProcessQueuedLotTransactions(), "*/30 * * * *");
            }

            RecurringJob.AddOrUpdate<ILongSharesBackgroundJobs>(JobNames.LongSharesCancelPendingBlackoutOrders, x => x.CancelPendingBlackoutOrders(), "0 9 * * *"); // every day at 2am PT

            RecurringJob.AddOrUpdate<IDocumentManagementMigrationRepository>(JobNames.DocumentManagementMigrationMigrateCompanies, x => x.MigrateCompanies(), (ConfigurationManager.GetSection("coreStyleConfiguration") as Hashtable)["DocumentManagementMigrationCron"].ToString());

            // This job is intended to be triggered manually on demand through hangfire dashboard
            // As defined, it will trigger around 1am every year on Dec 31
            RecurringJob.AddOrUpdate<ILongSharesBackgroundJobs>(JobNames.LongSharesCompleteUnprocessedSoldLsTransactions, x => x.CompleteUnprocessedSoldLsTransactions(), "0 9 31 12 *");

            var deleteOldDeltaHistoryRecordsCron = ConfigurationManager.AppSettings["DeltaHistoryRecordsCleanupCron"];
            if (deleteOldDeltaHistoryRecordsCron != null)
            {
                RecurringJob.AddOrUpdate<IDeltaFilesBackgroundJobs>(JobNames.DeltaFilesDeleteRedundantDeltaHistoryRecords, x => x.DeleteRedundantDeltaHistoryRecords(), deleteOldDeltaHistoryRecordsCron);
            }
        }

    }
}