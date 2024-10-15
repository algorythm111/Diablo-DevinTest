using Certent.EM.Hangfire.Abstractions;
using EM.Imports.Common.Factories.Interfaces;
using Datadog.Trace.Annotations;

namespace EM.Services.Background
{
    public class HangfireJobManager : IHangfireJobs
    {
        private readonly IImportFactory _importFactory;
        public HangfireJobManager(IImportFactory importFactory)
        {
            _importFactory = importFactory;
        }

        [Trace]
        public void Import(int runLogId, string clientCompanyId, int importType)
        {
            _importFactory.Import(runLogId, clientCompanyId, importType);
        }
    }
}
