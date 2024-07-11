using EM.BusinessLogic.Interfaces.Persistence;
using NewRelic.Api.Agent;
using System.Web.Helpers;

namespace EM.Services.Helpers
{
    /// <summary>
    /// Utilities to aid with token creation
    /// </summary>
    public class TokenHelper
    {
        private readonly IUserRepository _userRepository;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="userRepository"></param>
        public TokenHelper(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        /// <summary>
        /// Finds the users chosen company + role to find the configurable timeout period for them
        /// </summary>
        /// <param name="suid">SUID that should exist in the session table</param>
        /// <returns>Timeout in seconds</returns>
        [Transaction]
        public decimal GetBearerTokenTimeout(string suid)
        {
            decimal expectedTimeout = _userRepository.GetWebsiteSessionTimeout(suid);
            // we are looking up the expected timeout, meaning refresh token. we are passing back the
            // bearer token timeout which needs to account for the span of time that the refresh lasts longer than bearer.
            return expectedTimeout;
        }

        /// <summary>
        /// Generates an Antiforgery Token 
        /// </summary>
        /// <returns></returns>
        [Transaction]
        public static string GetAntiForgeryToken()
        {
            AntiForgery.GetTokens(null, out var cookieToken, out var formToken);
            return cookieToken + ":" + formToken;
        }
    }
}