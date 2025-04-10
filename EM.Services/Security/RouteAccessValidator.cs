using Datadog.Trace.Annotations;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.Utilities.Extensions;
using System;
using System.Net.Http;

namespace EM.Services.Security
{
    /// <summary>
    /// Used to make sure you are allowed to call the route you want based on
    /// menu security database structure from the old site
    /// </summary>
    public class RouteAccessValidator
    {
        private static readonly Serilog.ILogger log = Serilog.Log.ForContext<RouteAccessValidator>();
        private readonly IUserRepository _userRepository;
        private readonly IFieldLevelRestrictionMaskingRepository _fieldLevelRestrictionMaskingRepository;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="userRepository"></param>
        /// <param name="fieldLevelRestrictionMaskingRepository"></param>
        public RouteAccessValidator(IUserRepository userRepository, IFieldLevelRestrictionMaskingRepository fieldLevelRestrictionMaskingRepository)
        {
            _userRepository = userRepository;
            _fieldLevelRestrictionMaskingRepository = fieldLevelRestrictionMaskingRepository;
        }

        /// <summary>
        /// Verifies your role/company can access the supplied route
        /// </summary>
        /// <param name="roleId">Currently logged in role</param>
        /// <param name="request">The current HTTP request where the verb will be extracted from</param>
        /// <param name="skipReadOnlyCheck">Skip security level check for these methods</param>
        /// <param name="securityLevel">will allow to override the security settings for any given route.</param>
        /// <param name="companyId">Current logged in company ID</param>
        /// <param name="userId">Current logged in user ID</param>
        /// <returns></returns>
        [Trace]
        public bool CanAccessURL(int roleId, HttpRequestMessage request, bool skipReadOnlyCheck = false, int securityLevel = 2, int companyId = -1, int userId = -1)
        {
            var incomingRoute = request.RequestUri.GetAPIPath(true);

            log.Debug("Attempting to access API route {IncomingRoute} with role ID of {RoleId} and security level of {SecurityLevel}", incomingRoute, roleId, securityLevel);
            var result = false;
            var accessRestrictionResult = false;

            // security level 0 is NO ACCESS
            if (securityLevel == 0) return false;
            try
            {
                var roleSecurity = _userRepository.GetRoleAccessLevel(incomingRoute, roleId);

                if (companyId > 0 && userId > 0)
                {
                    accessRestrictionResult = _fieldLevelRestrictionMaskingRepository.CanAccessUrl(companyId, userId, incomingRoute, request.Method).Result;
                }
                else if (companyId <= 0)
                {
                    // Field-level restrictions are only applied to users logged in to a specific company, and not to service users, such as BAMLUSERMGMTAPI
                    accessRestrictionResult = true;
                }

                // security level 1 is READ-ONLY
                // which means, no access, unless it's a get request or we're specifying that access should be given to a specific verb
                if (securityLevel == 1 && request.Method != HttpMethod.Get && !skipReadOnlyCheck && incomingRoute != "/API/REPORTS/INTERACTIVE") return false;

                if (roleSecurity.CanHttpGet && request.Method == HttpMethod.Get) result = true;
                if (roleSecurity.CanHttpPost && request.Method == HttpMethod.Post) result = true;
                if (roleSecurity.CanHttpPut && request.Method == HttpMethod.Put) result = true;
                if (roleSecurity.CanHttpDelete && request.Method == HttpMethod.Delete) result = true;

                if (result) return true && accessRestrictionResult;

                // no hit on the role? try parent role.
                var parentRoleId = _userRepository.GetRoleById(roleId).ParentRoleId;
                if (parentRoleId == 0) return false;

                roleSecurity = _userRepository.GetRoleAccessLevel(incomingRoute, parentRoleId);

                if (securityLevel == 1 && !roleSecurity.CanHttpGet) return false;

                if (roleSecurity.CanHttpGet && request.Method == HttpMethod.Get) result = true;
                if (roleSecurity.CanHttpPost && request.Method == HttpMethod.Post) result = true;
                if (roleSecurity.CanHttpPut && request.Method == HttpMethod.Put) result = true;
                if (roleSecurity.CanHttpDelete && request.Method == HttpMethod.Delete) result = true;

                return result && accessRestrictionResult;
            }
            catch (Exception ex)
            {
                log.Error(ex, "Cannot access route.");
                return false;
            }
        }
    }
}