using Certent.EM.Hangfire.Abstractions;
using EM.Imports.Common.Factories.Interfaces;
using NewRelic.Api.Agent;

namespace EM.Services.Background
{
    public class HangfireJobManager : IHangfireJobs
    {
        private readonly IImportFactory _importFactory;
        public HangfireJobManager(IImportFactory importFactory)
        {
            _importFactory = importFactory;
        }

        [Transaction]
        public void Import(int runLogId, string clientCompanyId, int importType)
        {
            _importFactory.Import(runLogId, clientCompanyId, importType);
        }
    }
}
