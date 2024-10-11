using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Users;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EM.Services.Providers
{
    /// <summary>
    /// This will set the session values for the audit history
    /// </summary>
    public interface ISessionProvider
    {
        /// <summary>
        /// This function will privately set the audit history session variables
        /// </summary>
        /// <param name="sessionValues"></param>
        void SetSession(SessionValues sessionValues);

        /// <summary>
        /// Update any specific set of session values to DB
        /// </summary>
        /// <param name="attributes"></param>
        /// <param name="sessionId"></param>
        /// <returns></returns>
        Task<ISaveResult> UpdateDbSessionAttributes(IList<KeyValuePair<string, object>> attributes, int sessionId);
    }
}