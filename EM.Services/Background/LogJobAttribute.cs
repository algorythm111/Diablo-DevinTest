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
            Logger.Verbose("Hangfire: Creating a job based on method {MethodName}...", context.Job.Method.Name);
        }

        public void OnCreated(CreatedContext context)
        {
            Logger.Debug(
                "Hangfire: Created job {MethodName} ({BackgroundJobId:l})",
                context.Job.Method.Name,
                context.BackgroundJob?.Id);
        }

        public void OnPerforming(PerformingContext context)
        {
            Logger.Debug(
                "Hangfire: Performing job {MethodName} ({BackgroundJobId:l})...",
                context.BackgroundJob.Job.Method.Name,
                context.BackgroundJob.Id);
        }

        public void OnPerformed(PerformedContext context)
        {
            Logger.Information(
                "Hangfire: Performed Job {MethodName} ({BackgroundJobId:l})",
                context.BackgroundJob.Job.Method.Name,
                context.BackgroundJob.Id);
        }

        public void OnStateElection(ElectStateContext context)
        {
            var failedState = context.CandidateState as FailedState;
            if (failedState != null)
            {
                Logger.Error(failedState.Exception,
                    "Hangfire: Job {MethodName} ({BackgroundJobId:l}) failed: {Message}",
                    context.BackgroundJob.Job?.Method.Name ?? "null",
                    context.BackgroundJob.Id,
                    failedState.Exception.Message);
            }
        }

        public void OnStateApplied(ApplyStateContext context, IWriteOnlyTransaction transaction)
        {
            Logger.Verbose(
                "Hangfire: Job {BackgroundJobId:l} state was changed from {OldStateName} to {NewStateName}",
                context.BackgroundJob.Id,
                context.OldStateName,
                context.NewState.Name);
        }

        public void OnStateUnapplied(ApplyStateContext context, IWriteOnlyTransaction transaction)
        {
            Logger.Verbose(
                "Hangfire: Job {BackgroundJobId:l} state {OldStateName} was unapplied",
                context.BackgroundJob.Id,
                context.OldStateName);
        }
    }
}