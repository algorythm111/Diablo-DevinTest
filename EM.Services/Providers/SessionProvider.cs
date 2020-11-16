using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Users;
using NewRelic.Api.Agent;

namespace EM.Services.Providers
{
    /// <summary>
    /// This will set the session values for the audit history
    /// </summary>
    public class SessionProvider : ISessionProvider
    {
        private readonly ISessionInfoRepository _sessionInfoRepository;

        /// <summary>
        /// Initialize the session repository
        /// </summary>
        /// <param name="sessionInfoRepository"></param>
        public SessionProvider(ISessionInfoRepository sessionInfoRepository)
        {
            _sessionInfoRepository = sessionInfoRepository;
        }

        /// <summary>
        /// This function will privately set the audit history session variables
        /// </summary>
        /// <param name="sessionValues"></param>
        [Transaction]
        public void SetSession(SessionValues sessionValues)
        {
            _sessionInfoRepository.SetSession(sessionValues);
        }
    }
}