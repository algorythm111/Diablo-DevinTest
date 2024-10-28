using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Users;
using EM.Entities;
using Datadog.Trace.Annotations;
using Oracle.ManagedDataAccess.Client;
using Serilog;
using System.Collections.Generic;
using System;
using System.Threading.Tasks;
using EM.BusinessLogic.Interfaces.Results;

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
        [Trace]
        public void SetSession(SessionValues sessionValues)
        {
            _sessionInfoRepository.SetSession(sessionValues);
        }

        /// <summary>
        /// Update any specific set of session attributes
        /// </summary>
        /// <param name="attributes"></param>
        /// <param name="sessionId"></param>
        /// <returns></returns>
        public async Task<ISaveResult> UpdateDbSessionAttributes(IList<KeyValuePair<string, object>> attributes, int sessionId)
        {
            return await _sessionInfoRepository.UpdateDbEMSessionObjectAttributes(attributes, sessionId);
        }
    }
}