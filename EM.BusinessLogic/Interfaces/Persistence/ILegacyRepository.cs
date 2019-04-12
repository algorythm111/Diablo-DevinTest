using System.Collections.Generic;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface ILegacyRepository
    {
        /// <summary>
        /// Loads multiple vars in less trips. The safety check prevents unhandled exceptions when a var already exists.
        /// Always use the safety check unless you can be absolutely guaranteed that the var does not exist.
        /// </summary>
        /// <param name="suid"></param>
        /// <param name="vars"></param>
        /// <param name="safetyCheck"></param>
        void RegisterMultipleSessionVars(string suid, Dictionary<string, string> vars, bool safetyCheck = true);

        /// <summary>
        /// Loads multiple vars in less trips. The safety check prevents unhandled exceptions when a var already exists.
        /// Always use the safety check unless you can be absolutely guaranteed that the var does not exist.
        /// </summary>
        /// <param name="sessionId"></param>
        /// <param name="userId"></param>
        /// <param name="vars"></param>
        /// <param name="safetyCheck"></param>
        void RegisterMultipleSessionVars(decimal sessionId, decimal userId, Dictionary<string, string> vars,
            bool safetyCheck = true);

        void RegisterSessionVar(string suid, string key, string value);
        string ReadSessionVar(string suid, string key);
        string ReadSessionVar(decimal sessionId, string key);
        void RemoveSessionVar(string suid, string key);
        void RemoveSessionVar(decimal sessionId, string key);
        void RemoveMultipleSessionVars(string suid, List<string> keys);
        void RemoveMultipleSessionVars(decimal sessionId, List<string> keys);
        void ClearCompanySessionVars(decimal sessionId);
        void ClearRoleSessionVars(decimal sessionId);
    }
}
