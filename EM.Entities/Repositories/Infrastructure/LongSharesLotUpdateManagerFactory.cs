using EM.BusinessLogic.Interfaces.Services;
using Datadog.Trace.Annotations;

namespace EM.Entities.Repositories.Infrastructure
{
    public class LongSharesLotUpdateManagerFactory : ILongSharesLotUpdateManagerFactory
    {
        [Trace]
        public ILongSharesLotUpdateManager CreateLotUpdateManager()
        {
            return new LongSharesLotUpdateManager();
        }
    }
}
