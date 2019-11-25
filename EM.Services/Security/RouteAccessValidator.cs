using System;
using System.Collections.Generic;
using System.Net.Http;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.Utilities.Extensions;

namespace EM.Services.Security
{
    /// <summary>
    /// Used to make sure you are allowed to call the route you want based on
    /// menu security database structure from the old site
    /// </summary>
    public class RouteAccessValidator
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        private readonly IUserRepository _userRepository;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="userRepository"></param>
        public RouteAccessValidator(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        /// <summary>
        /// Verifies your role/company can access the supplied route
        /// </summary>
        /// <param name="roleId">Currently logged in role</param>
        /// <param name="request">The current HTTP request where the verb will be extracted from</param>
        /// <param name="skipReadOnlyCheck">Skip security level check for these methods</param>
        /// <param name="securityLevel">will allow to override the security settings for any given route.</param>
        /// <returns></returns>
        public bool CanAccessURL(int roleId, HttpRequestMessage request, bool skipReadOnlyCheck = false, int securityLevel = 2)
        {
            var incomingRoute = request.RequestUri.GetAPIPath(true);

            log.Debug("Attempting to access API route " + incomingRoute + " with role ID of "  + roleId + " and security level of "+ securityLevel);
            var result = false;

            // security level 0 is NO ACCESS
            if (securityLevel == 0) return false;
            try
            {
                var roleSecurity = _userRepository.GetRoleAccessLevel(incomingRoute, roleId);

                // security level 1 is READ-ONLY
                // which means, no access, unless it's a get request or we're specifying that access should be given to a specific verb
                if (securityLevel == 1 && request.Method != HttpMethod.Get && !skipReadOnlyCheck && incomingRoute != "/API/REPORTS/INTERACTIVE") return false;

                if (roleSecurity.CanHttpGet && request.Method == HttpMethod.Get) result = true;
                if (roleSecurity.CanHttpPost && request.Method == HttpMethod.Post) result = true;
                if (roleSecurity.CanHttpPut && request.Method == HttpMethod.Put) result = true;
                if (roleSecurity.CanHttpDelete && request.Method == HttpMethod.Delete) result = true;

                if (result) return true;

                // no hit on the role? try parent role.
                var parentRoleId = _userRepository.GetRoleById(roleId).ParentRoleId;
                if (parentRoleId == 0) return false;

                roleSecurity = _userRepository.GetRoleAccessLevel(incomingRoute, parentRoleId);

                if (securityLevel == 1 && !roleSecurity.CanHttpGet) return false;

                if (roleSecurity.CanHttpGet && request.Method == HttpMethod.Get) result = true;
                if (roleSecurity.CanHttpPost && request.Method == HttpMethod.Post) result = true;
                if (roleSecurity.CanHttpPut && request.Method == HttpMethod.Put) result = true;
                if (roleSecurity.CanHttpDelete && request.Method == HttpMethod.Delete) result = true;

                return result;
            }
            catch (Exception ex)
            {
                log.Error("Cannot access route.", ex);
                return false;
            }
                
            
        }
    }
}