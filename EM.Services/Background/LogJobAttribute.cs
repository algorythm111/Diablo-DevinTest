using Hangfire.Client;
using Hangfire.Common;
using Hangfire.Server;
using Hangfire.States;
using Hangfire.Storage;
using Serilog;

namespace EM.Services.Background
{
    internal class LogJobAttribute : JobFilterAttribute, IClientFilter, IServerFilter, IElectStateFilter, IApplyStateFilter
    {
        private readonly ILogger Logger = Log.Logger.ForContext<LogJobAttribute>();

        public void OnCreating(CreatingContext context)
        {
            Logger.Information("Hangfire: Creating a job based on method `{0}`...", context.Job.Method.Name);
        }

        public void OnCreated(CreatedContext context)
        {
            Logger.Information(
                "Hangfire: Job that is based on method `{0}` has been created with id `{1}`",
                context.Job.Method.Name,
                context.BackgroundJob?.Id);
        }

        public void OnPerforming(PerformingContext context)
        {
            Logger.Information(
                "Hangfire: Starting to perform job `{0}` ({1})",
                context.BackgroundJob.Id,
                context.BackgroundJob.Job.Method.Name);
        }

        public void OnPerformed(PerformedContext context)
        {
            Logger.Information(
                "Hangfire: Job `{0}` ({1}) has been performed",
                context.BackgroundJob.Id,
                context.BackgroundJob.Job.Method.Name);
        }

        public void OnStateElection(ElectStateContext context)
        {
            var failedState = context.CandidateState as FailedState;
            if (failedState != null)
            {
                Logger.Warning(
                    "Hangfire: Job `{0}` ({1}) has been failed due to an exception `{2}`",
                    context.BackgroundJob.Id,
                    context.BackgroundJob.Job.Method.Name,
                    failedState.Exception);
            }
        }

        public void OnStateApplied(ApplyStateContext context, IWriteOnlyTransaction transaction)
        {
            Logger.Information(
                "Hangfire: Job `{0}` state was changed from `{1}` to `{2}`",
                context.BackgroundJob.Id,
                context.OldStateName,
                context.NewState.Name);
        }

        public void OnStateUnapplied(ApplyStateContext context, IWriteOnlyTransaction transaction)
        {
            Logger.Information(
                "Hangfire: Job `{0}` state `{1}` was unapplied.",
                context.BackgroundJob.Id,
                context.OldStateName);
        }
    }
}