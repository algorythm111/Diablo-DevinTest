using EM.BusinessLogic.Users;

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
    }
}