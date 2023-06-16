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
            Logger.Debug("Hangfire: Creating a job based on method `{MethodName}`...", context.Job.Method.Name);
        }

        public void OnCreated(CreatedContext context)
        {
            Logger.Debug(
                "Hangfire: Job that is based on method `{MethodName}` has been created with id `{BackgroundJobId:l}`",
                context.Job.Method.Name,
                context.BackgroundJob?.Id);
        }

        public void OnPerforming(PerformingContext context)
        {
            Logger.Debug(
                "Hangfire: Starting to perform job `{BackgroundJobId:l}` ({MethodName})",
                context.BackgroundJob.Id,
                context.BackgroundJob.Job.Method.Name);
        }

        public void OnPerformed(PerformedContext context)
        {
            Logger.Information(
                "Hangfire: Job `{BackgroundJobId:l}` ({MethodName}) has been performed",
                context.BackgroundJob.Id,
                context.BackgroundJob.Job.Method.Name);
        }

        public void OnStateElection(ElectStateContext context)
        {
            var failedState = context.CandidateState as FailedState;
            if (failedState != null)
            {
                Logger.Warning(failedState.Exception,
                    "Hangfire: Job `{BackgroundJobId:l}` ({MethodName}) has been failed due to an exception",
                    context.BackgroundJob.Id,
                    context.BackgroundJob.Job.Method.Name);
            }
        }

        public void OnStateApplied(ApplyStateContext context, IWriteOnlyTransaction transaction)
        {
            Logger.Debug(
                "Hangfire: Job `{BackgroundJobId:l}` state was changed from `{OldStateName}` to `{NewStateName}`",
                context.BackgroundJob.Id,
                context.OldStateName,
                context.NewState.Name);
        }

        public void OnStateUnapplied(ApplyStateContext context, IWriteOnlyTransaction transaction)
        {
            Logger.Debug(
                "Hangfire: Job `{BackgroundJobId:l}` state `{OldStateName}` was unapplied",
                context.BackgroundJob.Id,
                context.OldStateName);
        }
    }
}