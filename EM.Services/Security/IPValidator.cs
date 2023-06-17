using EM.BusinessLogic.Interfaces.Persistence;
using NewRelic.Api.Agent;

namespace EM.Services.Security
{
    /// <summary>
    /// Security utility to verify IP addresses
    /// </summary>
    public class IPValidator
    {
        private static readonly Serilog.ILogger log = Serilog.Log.ForContext<IPValidator>();
        private string _serverIp = "";
        private readonly IUserRepository _userRepository;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="userRepo"></param>
        public IPValidator(IUserRepository userRepo)
        {
            _userRepository = userRepo;
        }

        /// <summary>
        /// Checks IP equality and also the IP whitelist if applicable
        /// </summary>
        /// <param name="originalIp"></param>
        /// <param name="originalClientIp"></param>
        /// <param name="currentIp"></param>
        /// <param name="companyId"></param>
        /// <param name="roleId"></param>
        /// <returns></returns>
        [Transaction]
        public bool IPVerified(string originalIp, string originalClientIp, string currentIp, int companyId, int roleId)
        {
            _serverIp = originalIp;
            if (originalIp != currentIp)
            {
                if (originalClientIp != currentIp) return false;
            }
            if (!IPWhitelisted(currentIp, companyId, roleId)) return false;
            return true;
        }

        /// <summary>
        /// Checks to see if your IP is in a whitelist, if the whitelist is available
        /// </summary>
        /// <param name="currentIp"></param>
        /// <param name="companyId"></param>
        /// <param name="roleId"></param>
        /// <returns></returns>
        [Transaction]
        public bool IPWhitelisted(string currentIp, int companyId, int roleId)
        {
            if (_serverIp == currentIp) return true;
            var validIPs = _userRepository.AllowableIPAddresses(roleId, companyId);
           
            if (validIPs.Count == 0) return true;
            if (validIPs.Contains(currentIp.ToUpper())) return true;
            log.Information("IP is not in allowable range. Company = {CompanyId} Role = {RoleId}", companyId, roleId);
            return false;
        }

    }
}