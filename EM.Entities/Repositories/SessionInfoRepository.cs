using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Users;
using NewRelic.Api.Agent;

namespace EM.Entities.Repositories
{
    public class SessionInfoRepository : BaseRepository, ISessionInfoRepository
    {
        public SessionInfoRepository(IOracleContext dbContext) : base(dbContext)
        {
        }

        [Transaction]
        public void SetSession(SessionValues sessionValues)
        {
            context.SetSession(sessionValues.SessionID, sessionValues.CompanyID, sessionValues.UserID, sessionValues.RoleID, sessionValues.IPAddress);
        }
    }
}