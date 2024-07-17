using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Results;

namespace EM.Services.Services
{
    /// <summary>
    /// Manage Logi Account
    /// </summary>
    public class LogiAccountService : ILogiAccountService
    {
        public ISaveResult LogiAccountSession(string loginId, int companyId, int roleId, int securityLevel) => throw new System.NotImplementedException();
    }
}