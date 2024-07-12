

namespace EM.LogiServices.Account.Interfaces
{
    public interface ISessionManagement
    {
        /// <summary>
        /// Get Current Session
        /// </summary>
        /// <returns>session id</returns>
        string GetCurrentSession();
    }
}
