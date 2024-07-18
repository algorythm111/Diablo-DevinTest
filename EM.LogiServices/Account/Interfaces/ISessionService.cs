

namespace EM.LogiServices.Account.Interfaces
{
    public interface ISessionService
    {
        /// <summary>
        /// Get Current Session
        /// </summary>
        /// <returns>session id</returns>
        string GetCurrentSession();
    }
}
