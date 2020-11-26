using EM.BusinessLogic.Interfaces.Services;
using NewRelic.Api.Agent;

namespace EM.Entities.Repositories.Infrastructure
{
    public class LongSharesLotUpdateManagerFactory : ILongSharesLotUpdateManagerFactory
    {
        [Transaction]
        public ILongSharesLotUpdateManager CreateLotUpdateManager()
        {
            return new LongSharesLotUpdateManager();
        }
    }
}
