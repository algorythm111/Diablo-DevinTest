using Datadog.Trace.Annotations;
using EM.BusinessLogic.CapControls;
using EM.BusinessLogic.Companies;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Enums;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Users;
using EM.BusinessLogic.Users.Enums;
using EM.DTO.Brokers;
using EM.DTO.Companies;
using EM.DTO.FieldLevelRestriction;
using EM.DTO.Users;
using EM.Entities.Companies;
using EM.Entities.DataAccess;
using EM.Entities.Functions;
using EM.Entities.Helpers;
using EM.Entities.Results;
using EM.Entities.Users;
using EM.Utilities.Extensions;
using EM.Utilities.Helpers;
using LinqKit;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using System.Web.UI.WebControls;

namespace EM.Entities.Repositories
{
    /// <summary>
    /// Used for accessing "user" things, such as security level.
    /// </summary>
    public class UserRepository : SessionInfoRepository, IUserRepository
    {
        private readonly string ResetPasswordLink = "{0}/em/Account/ResetPassword?key={1}";
        private readonly string LoginLink = "{0}/em/Account/Login";
        private readonly string FromEmail = "no-reply@certent.com";
        private readonly string ContactUsEmail = "Investor@certent.com";
        // in case of changes change this message change analog in AccountControllerTest as well.
        private readonly string ResetPasswordSuccessMessage = "A reset password link has been sent to your email address on file.";

        private const int CertentCompanyId = 14384; // Certent company ID in production.
        private readonly ICompanyRepository _companyRepository;
        private readonly IEquityHolderRepository _equityHolderRepository;
        private readonly ILegacyRepository _legacyRepository;
        private readonly IWorkflowRepository _workflowRepository;
        private Dictionary<string, string> logSsoBindings = new Dictionary<string, string>();


        private static readonly Serilog.ILogger log = Serilog.Log.ForContext<UserRepository>();

        public UserRepository(
            IOracleContext databaseContext,
            ICompanyRepository companyRepository,
            IEquityHolderRepository equityHolderRepository,
            ILegacyRepository legacyRepository,
            IWorkflowRepository workflowRepository) : base(databaseContext)
        {
            _companyRepository = companyRepository;
            _equityHolderRepository = equityHolderRepository;
            _legacyRepository = legacyRepository;
            _workflowRepository = workflowRepository;
        }

        [Trace]
        public RouteSecurity GetRoleAccessLevel(string incomingRoute, int roleId)
        {
            var entity =
                context.EMS_API_ROUTE_SECURITY.FirstOrDefault(x => x.ROUTE == incomingRoute && x.ROLEID == roleId);
            if (entity == null)
            {
                log.Error("Route is undefined for this role. {IncomingRoute}, role = {RoleId}", incomingRoute, roleId);
                var failedRoute = new RouteSecurity(incomingRoute, roleId, false, false, false, false);
                return failedRoute;
            }

            bool get = entity.HTTPGET == "1";
            bool post = entity.HTTPPOST == "1";
            bool put = entity.HTTPPUT == "1";
            bool delete = entity.HTTPDELETE == "1";

            var routeSecurity = new RouteSecurity(entity.ROUTE, entity.ROLEID.ToInt(), get, post, put, delete);
            return routeSecurity;
        }

        [Trace]
        public void ClearSessionEntries(string suid)
        {
            var currentSession = context.BS__EMS_WEB_SITE_SESSIONS.FirstOrDefault(x => x.SUID == suid);
            if (currentSession != null)
            {
                context.BS__EMS_WEB_SITE_SESSION_SSO.RemoveRange(context.BS__EMS_WEB_SITE_SESSION_SSO.Where(x => x.SESSIONID == currentSession.SESSIONID));
                context.BS__EMS_WEB_SITE_SESSION_VARS.RemoveRange(context.BS__EMS_WEB_SITE_SESSION_VARS.Where(x => x.SESSIONID == currentSession.SESSIONID));
                context.BS__EMS_WEB_SITE_SESSIONS.RemoveRange(context.BS__EMS_WEB_SITE_SESSIONS.Where(x => x.SUID == suid));

                context.SaveChanges();
            }
        }

        [Trace]
        public Role GetRoleById(int roleId)
        {
            // get the data about the role that should be passed back
            var entity = context.BS__EMS_ROLES.FirstOrDefault(x => x.ROLEID == roleId && x.ACTIVE == "Y");
            return MapFromEntity(entity);
        }

        [Trace]
        public Role GetRoleBySUID(string suid)
        {
            var websiteSession = context.BS__EMS_WEB_SITE_SESSIONS.FirstOrDefault(x => x.SUID == suid);
            if (websiteSession == null || !websiteSession.ROLEID.HasValue)
            {
                return new Role(this);
            }

            var role = GetRoleById(websiteSession.ROLEID.Value.ToInt());
            return role;
        }

        [Trace]
        public Role GetParentRoleBySUID(string suid)
        {
            var websiteSession = context.BS__EMS_WEB_SITE_SESSIONS.FirstOrDefault(x => x.SUID == suid);
            if (websiteSession == null || !websiteSession.PARENTROLEID.HasValue) return new Role(this);

            var role = GetRoleById(websiteSession.PARENTROLEID.Value.ToInt());
            return role;
        }

        [Trace]
        public Company GetCompanyBySUID(string suid)
        {
            var websiteSession = context.BS__EMS_WEB_SITE_SESSIONS.FirstOrDefault(x => x.SUID == suid);
            if (websiteSession == null || !websiteSession.COMPANYID.HasValue) return new Company();

            //var company = _companyRepository.GetCompanyById(websiteSession.COMPANYID.Value.ToInt());
            var company = _companyRepository.GetBasicCompanyById(websiteSession.COMPANYID.Value.ToInt());
            return company;
        }

        [Trace]
        public Company GetProxyCompanyBySUID(string suid)
        {
            var proxyCompanyId = _legacyRepository.ReadSessionVar(suid, "PROXY_COMPANYID").ToInt();
            //var company = _companyRepository.GetCompanyById(proxyCompanyId);
            var company = _companyRepository.GetBasicCompanyById(proxyCompanyId);
            return company;
        }

        /// <summary>
        /// If a proxy equityholder has been assigned to the session, get that. Otherwise get the equityholder assigned to the user ID.
        /// </summary>
        /// <param name="suid"></param>
        /// <returns></returns>
        [Trace]
        public EquityHolder GetProxyEquityHolderBySUID(string suid)
        {
            var proxyEquityHolderId = _legacyRepository.ReadSessionVar(suid, "PROXY_EQUITYHOLDERID").ToInt();
            var proxyCompanyId = _legacyRepository.ReadSessionVar(suid, "PROXY_COMPANYID").ToInt();

            if (proxyEquityHolderId == 0)
            {
                var session = context.BS__EMS_WEB_SITE_SESSIONS.FirstOrDefault(x => x.SUID == suid);
                if (session == null) return new EquityHolder();
                return _equityHolderRepository.FindByUserId((session.USERID ?? 0).ToInt(),
                    (session.COMPANYID ?? 0).ToInt(), DateTime.Now);
            }

            var equityHolder = _equityHolderRepository.FindById(proxyEquityHolderId, proxyCompanyId, DateTime.Now);
            return equityHolder;
        }

        [Trace]
        public ICollection<Role> GetAvailableRoles(int userId)
        {
            var companyRoles =
                context.BS__EMS_COMPANY_ROLE_USERS.Where(x => x.USERID == userId).Select(x => x.ROLEID).Distinct();
            var userRoles = context.BS__EMS_USER_ROLES.Where(x => x.USERID == userId).Select(x => x.ROLEID).Distinct();

            var trackedRoles = new List<decimal>();
            foreach (var item in companyRoles)
            {
                if (!trackedRoles.Contains(item))
                {
                    trackedRoles.Add(item);

                }
            }

            foreach (var item in userRoles)
            {
                if (!trackedRoles.Contains(item))
                {
                    trackedRoles.Add(item);
                }
            }

            var roles = GetRolesByIds(trackedRoles);

            return roles;
        }

        /// <summary>
        /// Get the list of roles the user can choose from when singing in
        /// </summary>
        /// <remarks>
        /// Unlike <see cref="GetAvailableRoles"/>, this method does not include company-specific roles with no companies associated
        /// </remarks>
        [Trace]
        public ICollection<Role> GetAvailableRolesForSignIn(int userId)
        {
            var userRolesWithCompany = context.BS__EMS_COMPANY_ROLE_USERS
                .Where(x => x.USERID == userId)
                .Select(x => x.ROLEID).Distinct();
            var userRolesWithoutCompany = context.BS__EMS_USER_ROLES
                .Where(x => x.USERID == userId && x.BS__EMS_ROLE.COMPANYREQUIRED != "Y")
                .Select(x => x.ROLEID).Distinct();

            var roleIds = userRolesWithCompany.Concat(userRolesWithoutCompany).Distinct().ToList();
            // Fetch roles by IDs
            return GetRolesByIds(roleIds);
        }

        public int GetRoleIdByName(string roleName)
        {
            var roleIdDecimal = context.BS__EMS_ROLES
                                       .Where(r => r.ROLENAME == roleName)
                                       .Select(r => r.ROLEID)
                                       .FirstOrDefault();

            return (int)roleIdDecimal;
        }

        //Get Feature Flag By Name (fetches feature code from EMS_FEATURES table)
        public string GetFeatureFlagByName(string featureCode)
        {
            return context.EMS_FEATURES
                          .Where(f => f.FEATURECODE == featureCode)
                          .Select(f => f.FEATURECODE)
                          .FirstOrDefault();
        }

        //Is Feature Flag Enabled for Company (checks EMS_FEATURE_COMPANIES table)
        public bool IsFeatureFlagEnabledForCompany(string flagCode, int companyId)
        {
            const int SECURITY_ADMIN_RESTRICTION_FEATURE_ID = 151;
            var feature = context.EMS_FEATURES.FirstOrDefault(f => f.FEATURECODE == flagCode);
            if (feature == null) return false;

            return context.EMS_FEATURE_COMPANIES.Any(fc =>
                fc.FEATUREID == SECURITY_ADMIN_RESTRICTION_FEATURE_ID &&
                fc.COMPANYID == companyId &&
                fc.ENABLED == "Y");
        }

        //User Has Role In Company (checks if the user has a specific role assigned to a company)
        public bool UserHasRoleInCompany(int userId, int roleId, int companyId)
        {
            return context.BS__EMS_COMPANY_ROLE_USERS.Any(ur =>
                ur.USERID == userId &&
                ur.ROLEID == roleId &&
                ur.BS__EMS_COMPANY_ROLE.COMPANYID == companyId);
        }

        [Trace]
        public ICollection<Role> GetAvailableRolesByLogin(string loginId)
        {
            var roles = new List<Role>();

            // fish out the userID based on suid
            var user = context.BS__EMS_USERS.FirstOrDefault(x => x.LOGINID == loginId);
            if (user == null) return roles;
            var userId = user.USERID;

            var companyRoles =
                context.BS__EMS_COMPANY_ROLE_USERS.Where(x => x.USERID == userId).Select(x => x.ROLEID).Distinct();
            var userRoles = context.BS__EMS_USER_ROLES.Where(x => x.USERID == userId).Select(x => x.ROLEID).Distinct();

            var trackedRoles = new List<decimal>();
            foreach (var item in companyRoles)
            {
                if (!trackedRoles.Contains(item))
                {
                    trackedRoles.Add(item);

                }
            }

            foreach (var item in userRoles)
            {
                if (!trackedRoles.Contains(item))
                {
                    trackedRoles.Add(item);
                }
            }

            roles = GetRolesByIds(trackedRoles);

            return roles;
        }

        [Trace]
        public bool IsRoleAvailable(int userId, int roleId)
        {
            var companyRolesAny = context.BS__EMS_COMPANY_ROLE_USERS.Any(x => x.USERID == userId && x.ROLEID == roleId);
            var userRolesAny = context.BS__EMS_USER_ROLES.Any(x => x.USERID == userId && x.ROLEID == roleId);
            if (companyRolesAny || userRolesAny) return true;
            return false;
        }

        public async Task<UserProfileDTO> GetUserProfileInfoAsync(int userId, int roleId, int companyId, string suid, CancellationToken token = default)
        {
            var dto = await context.BS__EMS_USERS.AsNoTracking()
                .Where(u => u.USERID == userId)
                .Select(u => new UserProfileDTO
                {
                    CapTableAnalyticsEnabled = u.ENABLECAPTABLEANALYTICS == "Y",
                    UserEmail = u.BS__EMS_CONTACT_INFO.EMAILADDRESS,

                    RoleName = context.BS__EMS_ROLES.Where(x => x.ROLEID == roleId && x.ACTIVE == "Y")
                        .Select(x => x.ROLENAME).FirstOrDefault(),

                    RoleCount = u.BS__EMS_USER_ROLE.Where(ur => ur.BS__EMS_ROLE.COMPANYREQUIRED != "Y")
                        .Select(ur => ur.ROLEID).Distinct().Count() + context.BS__EMS_COMPANY_ROLE_USERS
                            .Where(cru => cru.USERID == u.USERID).Select(cru => cru.ROLEID).Distinct().Count(),

                    CompanyCount = context.BS__EMS_COMPANY_ROLE_USERS
                        .Where(cru => cru.USERID == userId)
                        .Select(cru => cru.COMPANYID)
                        .Distinct()
                        .Count(),

                    RefreshTimestamp = OracleFunctions.F_EMS_GET_LAST_REFRESH_TIMESTAMP(),

                    ReadonlyMenusForRole = context.EMS_VIEW_ROUTE_SECURITY
                        .Where(x => x.ROLEID == roleId && x.VISIBLE != "N" && x.ISREADONLY == "Y")
                        .Select(x => x.ROUTE).OrderBy(x => x).ToList(),

                    ShowClassicExperienceSwitcher = context.BS__EMS_COMPANY_ROLES
                        .Any(cr => cr.COMPANYID == companyId && cr.ROLEID == roleId && cr.ENABLECLASSICUX.ToUpper() == "Y"),

                    CertentSupport = u.BS__EMS_USER_ROLE.Any(ur => ur.ROLEID == (int)RoleEnum.System_Administrator),

                    CertentEmployee = roleId == (int)RoleEnum.System_Administrator
                        || u.BS__EMS_CONTACT_INFO.EMAILADDRESS.ToUpper().Contains("@CERTENT.COM")
                        || u.BS__EMS_CONTACT_INFO.EMAILADDRESS.ToUpper().Contains("@EASIADMIN.COM")
                        || context.BS__EMS_COMPANY_ROLE_USERS.Any(x => x.COMPANYID == 0 && x.USERID == userId),

                    ShowChangePasswordLink = !context.BS__EMS_WEB_SITE_SESSION_SSO.Where(x => x.SUID == suid)
                        .Join(context.EMS_SSO_PROVIDERS, x => x.UNIQUENAMEIDENTIFIER, x => x.UNIQUENAMEIDENTIFIER,
                            (a, b) => b.ISENABLED).Any(x => x == "Y"),

                    BrokerPartner = context.PARTINT_ISSUERS
                        .Where(pi => pi.COMPANYID == companyId && pi.PARTINT_PARTNER != null)
                        .Select(pi => new BrokerPartnerDTO
                        {
                            CompanyId = pi.PARTINT_PARTNER.COMPANYID,
                            CompanyName = pi.PARTINT_PARTNER.BS__EMS_COMPANY.COMPANYNAME
                        })
                        .FirstOrDefault(),

                    EnableAuditUI = context.BS__EMS_COMPANIES.Where(x => x.COMPANYID == companyId)
                        .Any(x => x.EMS_COMPANY_EXTENDED.ENABLEAUDITUI.ToUpper() == "Y"),

                    EnableStatisticalVolatality = context.BS__EMS_COMPANIES.Where(x => x.COMPANYID == companyId)
                        .Any(x => x.EMS_COMPANY_EXTENDED.HIDESTATISTICALVOLATILITY == "N"),

                    ExerciseAgreementType = context.BS__EMS_COMPANIES.Where(x => x.COMPANYID == companyId)
                        .Select(c => c.EMS_COMPANY_EXTENDED.EXERCISEAGREEMENTTYPE).FirstOrDefault(),

                    SetFMVWithDBJob = context.BS__EMS_COMPANIES.Where(x => x.COMPANYID == companyId)
                        .Any(c => c.SETFMVWITHDBJOB == "Y"),

                    // Forklifted from CompanyRepository.GetMaxPlanSharePrecision
                    SharePrecision = ((int?)context.BS__EMS_STOCK_OPTION_PLANS.Where(x => x.BS__EMS_SECURITIES.COMPANYID == companyId)
                        .Max(x => (int)x.SHAREPRECISION)) ?? 0,
                })
                .FirstOrDefaultAsync(token);

            // Adding Masking Restriction Settings
            dto.MaskingRestrictions = new List<string>();
            dto.AccessRestrictionConfigurations = new List<AccessRestrictionConfigurationDTO>();

            // Groups
            var groups = context.EMS_EQUITYHOLDER_MASK_USER_MAPPING
                        .Join(context.EMS_EQUITYHOLDER_MASK_ENTITY,
                            mum => mum.MASKID,
                            me => me.MASKID,
                            (mum, me) => new { mum, me })
                        .Where(x => x.me.COMPANYID == companyId && x.mum.USERID == userId)
                        .Join(context.EMS_EQUITYHOLDER_MASK_GROUP_VALUE,
                            x => x.mum.MASKID,
                            fv => fv.MASKID,
                            (x, fv) => new { x.mum, x.me, fv })
                        .Join(context.EMS_EQUITYHOLDER_MASK_GROUP,
                            x => x.fv.GROUPID,
                            f => f.GROUPID,
                            (x, f) => new
                            {
                                component = "g_" + f.NAME,
                                id = f.GROUPID,
                                type = AccessRestrictionComponentType.Group.ToString(),
                                restriction = x.fv.RESTRICTIONVALUE == "r" ? AccessRestrictionType.Mask.ToString() : AccessRestrictionType.Readonly.ToString()
                            })
                        .Distinct()
                        .ToList();
            dto.MaskingRestrictions.AddRange(groups.Select(g => g.component));
            dto.AccessRestrictionConfigurations.AddRange(groups.Select(g => new AccessRestrictionConfigurationDTO
            {
                Id = g.id,
                ComponentType = g.type,
                RestrictionType = g.restriction
            }));

            // Fields
            var fields = context.EMS_EQUITYHOLDER_MASK_USER_MAPPING
                        .Join(context.EMS_EQUITYHOLDER_MASK_ENTITY,
                            mum => mum.MASKID,
                            me => me.MASKID,
                            (mum, me) => new { mum, me })
                        .Where(x => x.me.COMPANYID == companyId && x.mum.USERID == userId)
                        .Join(context.EMS_EQUITYHOLDER_MASK_FIELD_VALUE,
                            x => x.mum.MASKID,
                            fv => fv.MASKID,
                            (x, fv) => new { x.mum, x.me, fv })
                        .Join(context.EMS_EQUITYHOLDER_MASK_FIELD.Where(x => x.GROUPID == 11 || x.GROUPID == 12 || x.GROUPID == 13 || x.GROUPID == 14 || x.GROUPID == 82),//GroupId-82 represent to Name group which include FirstName, LastName & MiddleName under profile hierarchy.
                            x => x.fv.FIELDID,
                            f => f.FIELDID,
                            (x, f) => new
                            {
                                component = "f_" + f.DISPLAYNAME
                            })
                        .Distinct()
                        .ToList();
            dto.MaskingRestrictions.AddRange(fields.Select(f => f.component));

            var accessRestrictionFields = context.EMS_EQUITYHOLDER_MASK_USER_MAPPING
                        .Join(context.EMS_EQUITYHOLDER_MASK_ENTITY,
                            mum => mum.MASKID,
                            me => me.MASKID,
                            (mum, me) => new { mum, me })
                        .Where(x => x.me.COMPANYID == companyId && x.mum.USERID == userId)
                        .Join(context.EMS_EQUITYHOLDER_MASK_FIELD_VALUE,
                            x => x.mum.MASKID,
                            fv => fv.MASKID,
                            (x, fv) => new { x.mum, x.me, fv })
                        .Join(context.EMS_EQUITYHOLDER_MASK_FIELD,
                            x => x.fv.FIELDID,
                            f => f.FIELDID,
                            (x, f) => new
                            {
                                id = f.FIELDID,
                                type = AccessRestrictionComponentType.Field.ToString(),
                                restriction = x.fv.RESTRICTIONVALUE == "r" ? AccessRestrictionType.Mask.ToString() : AccessRestrictionType.Readonly.ToString()
                            })
                        .Distinct()
                        .ToList();
            dto.AccessRestrictionConfigurations.AddRange(accessRestrictionFields.Select(f => new AccessRestrictionConfigurationDTO
            {
                Id = f.id,
                ComponentType = f.type,
                RestrictionType = f.restriction
            }));


            // Equityholder Attributes
            var equityHolderAttributes = context.EMS_EQUITYHOLDER_MASK_USER_MAPPING
                        .Join(context.EMS_EQUITYHOLDER_MASK_ENTITY,
                            mum => mum.MASKID,
                            me => me.MASKID,
                            (mum, me) => new { mum, me })
                        .Where(x => x.me.COMPANYID == companyId && x.mum.USERID == userId)
                        .Join(context.EMS_EQUITYHOLDER_MASK_ATTRIBUTE_VALUE,
                            x => x.mum.MASKID,
                            fv => fv.MASKID,
                            (x, fv) => new { x.mum, x.me, fv })
                        .Join(context.EMS_EQUITYHOLDER_ATTRIBUTE,
                            x => x.fv.EQUITYHOLDERATTRIBUTEID,
                            f => f.ID,
                            (x, f) => "pa_" + f.ATTRIBUTENAME)
                        .Distinct()
                        .ToList();
            dto.MaskingRestrictions.AddRange(equityHolderAttributes);

            return dto;
        }

        [Trace]
        public int GetRoleCount(int userId)
        {
            var userRolesWithCompany =
                context.BS__EMS_COMPANY_ROLE_USERS
                    .Where(x => x.USERID == userId)
                    .Select(x => x.ROLEID)
                    .Distinct();
            var userRolesWithoutCompany =
                context.BS__EMS_USER_ROLES
                    .Where(x => x.USERID == userId && x.BS__EMS_ROLE.COMPANYREQUIRED != "Y")
                    .Select(x => x.ROLEID)
                    .Except(userRolesWithCompany)
                    .Distinct();

            int roleCount = userRolesWithCompany.Count() + userRolesWithoutCompany.Count();
            return roleCount;
        }

        [Trace]
        public string GetUserEmail(int userId)
        {
            return context.BS__EMS_USERS.FirstOrDefault(x => x.USERID == userId)?.BS__EMS_CONTACT_INFO?.EMAILADDRESS;
        }

        [Trace]
        public int GetWebsiteSessionTimeout(string suid)
        {
            int timeout = ConfigurationManager.AppSettings["DefaultTimeout"].ToInt();
            var session = context.BS__EMS_WEB_SITE_SESSIONS.FirstOrDefault(x => x.SUID == suid);
            if (session?.COMPANYID == null) return timeout;

            var t = context.EMS_WEB_SITE_TIMEOUTS.FirstOrDefault(a => a.COMPANYID == session.COMPANYID);
            if (t == null) return timeout;
            return (int)(t.TIMEOUTMINUTES * 60);



        }

        [Trace]
        public bool SaveRefreshToken(string tokenId, byte[] authTicket, DateTime issued, DateTime expires)
        {
            // does this token already exist?
            var existingToken = context.EMS_OAUTH_REFRESH_TOKENS.FirstOrDefault(x => x.TOKENID == tokenId);
            if (existingToken != null)
            {
                context.EMS_OAUTH_REFRESH_TOKENS.Remove(existingToken);
                context.SaveChanges();
            }

            var newToken = new EMS_OAUTH_REFRESH_TOKEN
            {
                TOKENID = tokenId,
                AUTHENTICATIONTICKET = authTicket,
                ISSUED = issued,
                EXPIRES = expires
            };

            context.EMS_OAUTH_REFRESH_TOKENS.Add(newToken);
            try
            {
                context.SaveChanges();
            }
            catch (Exception ex)
            {
                log.Error(ex, "Unable to save refresh token for id of {RefreshTokenId}", tokenId);
                return false;
            }

            return true;
        }

        [Trace]
        public byte[] RetrieveRefreshToken(string tokenId)
        {
            var authTicket = context.EMS_OAUTH_REFRESH_TOKENS.FirstOrDefault(x => x.TOKENID == tokenId);
            if (authTicket != null)
            {
                var refreshToken = authTicket.AUTHENTICATIONTICKET;
                context.EMS_OAUTH_REFRESH_TOKENS.Remove(authTicket);
                context.SaveChanges();
                return refreshToken;
            }
            return null;
        }

        [Trace]
        public bool ResetUserRole(string suid)
        {
            // get the session we need to modify
            var websiteSession = context.BS__EMS_WEB_SITE_SESSIONS.FirstOrDefault(x => x.SUID == suid);
            if (websiteSession == null) return false;

            // zero out what HAS to be changed, even if this attempt fails.
            websiteSession.ROLEID = null;
            websiteSession.COMPANYID = 0;
            websiteSession.TIMESTAMP = DateTime.Now;
            websiteSession.LASTMODDATETIME = DateTime.Now;
            if (websiteSession.LOGFLAG == "Y") websiteSession.LOGFLAG = "N";
            context.SaveChanges();

            return true;
        }

        [Trace]
        public bool AssignRoleToUser(string suid, int roleId)
        {
            // get the session we need to modify
            var websiteSession = context.BS__EMS_WEB_SITE_SESSIONS.FirstOrDefault(x => x.SUID == suid);
            if (websiteSession == null) return false;

            websiteSession.ROLEID = roleId;

            var role = context.BS__EMS_ROLES.FirstOrDefault(x => x.ROLEID == roleId && x.ACTIVE == "Y");
            if (role != null)
            {
                websiteSession.PARENTROLEID = role.PARENTROLEID;
                if (role.ROLENAME == "SA For User Management")
                {
                    websiteSession.SECURITYLEVEL = 2;
                }
                else if (role.ROLENAME == "ESPP Integrator")
                {
                    websiteSession.SECURITYLEVEL = 10;
                }
                else if (role.ROLENAME == "Partner API")
                {
                    websiteSession.SECURITYLEVEL = 2;
                }
                else if (role.ROLENAME == "Dashboard Editor")
                {
                    websiteSession.SECURITYLEVEL = 10;
                }
            }

            if (websiteSession.LOGFLAG == "Y") websiteSession.LOGFLAG = "N";
            context.SaveChanges();

            return true;
        }

        [Trace]
        public UserSession FindUserSessionDetailBySUID(string suid)
        {
            UserSession session = new UserSession(this, _companyRepository, _legacyRepository, suid);
            if (string.IsNullOrEmpty(suid)) return session;
            var websiteSession = context.BS__EMS_WEB_SITE_SESSIONS
                .Where(x => x.SUID == suid)
                .Select(x => new
                {
                    SessionId = x.SESSIONID,
                    UserId = x.USERID,
                    LoginId = x.BS__EMS_USER.LOGINID,
                    PasswordMustchange = x.BS__EMS_USER.PASSWORDMUSTCHANGE == "Y",
                }).FirstOrDefault();
            if (websiteSession == null || !websiteSession.UserId.HasValue) return session;

            // the rest of the session properties are loaded on demand
            session.Id = websiteSession.SessionId.ToInt();
            session.UserId = websiteSession.UserId.Value.ToInt();
            session.LoginId = websiteSession.LoginId;
            session.PasswordMustChange = websiteSession.PasswordMustchange;

            return session;
        }

        [Trace]
        public async Task<UserSessionDTO> GetUserSession(string suid, CancellationToken ct = default)
        {
            var query = context.BS__EMS_WEB_SITE_SESSIONS.AsExpandable()
                .Where(x => x.SUID == suid && x.USERID.HasValue && x.BS__EMS_USER.LOGINID != null)
                .Select(x => new UserSessionDTO
                {
                    SUID = x.SUID,
                    UserId = (int)x.USERID,
                    LoginId = x.BS__EMS_USER.LOGINID,
                    IsSsoEnabled = x.BS__EMS_USER.SSOENABLED.ToUpper().Equals("Y"),

                    BrokerPartner = context.PARTINT_ISSUERS
                        .Where(i => i.COMPANYID == x.COMPANYID && i.PARTINT_PARTNER != null)
                        .Select(o => new BrokerPartnerDTO()
                        {
                            CompanyId = o.PARTINT_PARTNER.COMPANYID,
                            CompanyName = o.PARTINT_PARTNER.BS__EMS_COMPANY.COMPANYNAME
                        }).FirstOrDefault(),

                    Role = UserDal.RoleSelector.Invoke(x.BS__EMS_ROLE),
                    ParentRole = UserDal.RoleSelector.Invoke(context.BS__EMS_ROLES.FirstOrDefault(r => r.ROLEID == x.PARENTROLEID)),
                    Company = UserDal.CompanySelector.Invoke(context.BS__EMS_COMPANIES.FirstOrDefault(c => c.COMPANYID == x.COMPANYID)),

                    ProxyCompany = new BasicCompanyDTO()
                    {
                        Id = (int?)x.BS__EMS_WEB_SITE_SESSION_VAR.Where(v => v.KEY.Equals("PROXY_COMPANYID"))
                            .Select(v => OracleFunctions.F_EMS_TO_NUMBER(v.VALUE)).FirstOrDefault() ?? 0,
                        CompanyName = default,
                        ClientCompanyId = default,
                    },
                    ProxyEquityHolder = new ProxyEquityHolderDTO()
                    {
                        Id = (int?)x.BS__EMS_WEB_SITE_SESSION_VAR.Where(v => v.KEY.Equals("PROXY_EQUITYHOLDERID"))
                            .Select(v => OracleFunctions.F_EMS_TO_NUMBER(v.VALUE)).FirstOrDefault() ?? 0,
                    },
                });

            var result = await query.FirstOrDefaultAsync(ct);

            if (result.ProxyCompany.Id != default)
            {
                result.ProxyCompany = await context.BS__EMS_COMPANIES.Where(x => x.COMPANYID == result.ProxyCompany.Id)
                    .AsExpandable().Select(UserDal.CompanySelector).FirstOrDefaultAsync(ct);
            }

            if (result.ProxyEquityHolder.Id != default)
            {
                result.ProxyEquityHolder = await context.EMS_EQUITYHOLDERS.Where(x => x.EQUITYHOLDERID == result.ProxyEquityHolder.Id)
                    .AsExpandable().Select(UserDal.EquityHolderSelector).FirstOrDefaultAsync(ct);
            }

            return result;
        }

        [Trace]
        public UserSessionUIDetailDTO GetAccountUI(string suid, int roleId, int companyId)
        {
            var query = context.BS__EMS_WEB_SITE_SESSIONS
                .Where(x => x.SUID == suid && x.BS__EMS_USER.LOGINID != null)
                .Select(x => new UserSessionUIDetailDTO()
                {
                    SUID = x.SUID,
                    SessionID = (int)x.SESSIONID,

                    IsEmployeeOnly = context.BS__EMS_COMPANY_ROLE_USERS
                        .Where(x1 => x1.USERID == x.USERID)
                        .Select(x2 => x2.COMPANYID)
                        .Distinct()
                        .Count() == 1
                        && context.BS__EMS_COMPANY_ROLE_USERS
                        .Where(x1 => x1.USERID == x.USERID)
                        .Select(x1 => x1.ROLEID)
                        .Distinct()
                        .Count() == 1
                        && context.BS__EMS_COMPANY_ROLE_USERS
                        .Where(x1 => x1.USERID == x.USERID)
                        .Select(x1 => x1.ROLEID)
                        .Distinct()
                        .FirstOrDefault() == (int)RoleEnum.Employee,

                    HasMultipleRoles = context.BS__EMS_COMPANY_ROLE_USERS
                        .Where(x1 => x1.USERID == x.USERID)
                        .Select(x1 => x1.ROLEID)
                        .Union(context.BS__EMS_USER_ROLES
                            .Where(x1 => x1.USERID == x.USERID && x1.BS__EMS_ROLE.COMPANYREQUIRED != "Y")
                            .Select(x1 => x1.ROLEID))
                        .Distinct()
                        .Count() > 1,

                    HasMultipleCompanies = context.BS__EMS_COMPANY_ROLE_USERS
                        .Count(x1 => x1.USERID == x.USERID) > 1,

                    HasInvestorViewRole = context.BS__EMS_USER_ROLES.Any(x1 => x1.USERID == x.USERID
                        && (x1.ROLEID == (int)RoleEnum.InvestorAdmin
                         || x1.ROLEID == (int)RoleEnum.InvestorPartner
                         || x1.ROLEID == (int)RoleEnum.InvestorSysAdmin
                         || x1.ROLEID == (int)RoleEnum.InvestorAssociate)),

                    HasSection16Role = context.BS__EMS_COMPANY_ROLE_USERS.Any(x1 => x1.USERID == x.USERID
                        && (x1.ROLEID == (int)RoleEnum.Section_16_Filer
                         || x1.ROLEID == (int)RoleEnum.Section_16_Setup)),

                    SociousReturnURL = x.BS__EMS_WEB_SITE_SESSION_VAR
                        .Where(v => v.KEY == "RETURNURL")
                        .Select(v => v.VALUE)
                        .FirstOrDefault(),

                    IsUXFlagSet = roleId == (int)RoleEnum.DEVELOPER_OPERATIONS
                               || roleId == (int)RoleEnum.SA_FOR_USER_MANAGEMENT
                               || roleId == (int)RoleEnum.ESPP_INTEGRATOR
                               || roleId == (int)RoleEnum.DashboardEditor
                               || context.BS__EMS_COMPANY_ROLES.Any(
                                   r => r.COMPANYID == companyId
                                     && r.ROLEID == roleId
                                     && r.USENEWUX.ToUpper() == "Y"),

                    IsSSOEnabled = x.BS__EMS_USER.SSOENABLED.ToUpper() == "Y",
                    PasswordMustChange = x.BS__EMS_USER.PASSWORDMUSTCHANGE.ToUpper() == "Y",
                    UseLegacyParticipantPortal = false,
                });

            var result = query.FirstOrDefault();
            return result;
        }

        [Trace]
        public ISaveResult LogLogin(SessionValues session, string url, string browserinfo, string reportCode)
        {
            var sessionInfo = context.BS__EMS_WEB_SITE_SESSIONS.FirstOrDefault(a => a.SESSIONID == session.SessionID);

            if (sessionInfo == null) return ResultErrorFactory.GetErrorResult("Session not found.");

            sessionInfo.URL = url;
            sessionInfo.REPORTCODE = reportCode;
            sessionInfo.PARENTROLEID = sessionInfo.PARENTROLEID;
            sessionInfo.BROWSERINFO = browserinfo;
            sessionInfo.TIMESTAMP = DateTime.Now;
            sessionInfo.LOGFLAG = "Y";

            int rc = context.SaveChanges();

            return new SaveResult(rc);
        }

        [Trace]
        public ICollection<int> GetAvailableProxyEquityHolderIds(int proxyCompanyId)
        {
            var proxyEquityHolderIds = new List<int>();
            var matches = context.EMS_EQUITYHOLDERS.Where(x => x.COMPANYID == proxyCompanyId).Select(x => new
            {
                EquityHolderId = x.EQUITYHOLDERID
            });
            foreach (var item in matches)
            {
                proxyEquityHolderIds.Add((int)item.EquityHolderId);
            }
            return proxyEquityHolderIds;
        }

        [Trace]
        public ICollection<int> GetAvailableProxyEquityHolderIdsByBroker(int companyId, int proxyCompanyId, int userId)
        {
            var availableIds = new List<int>();

            var baseIds = from e in context.EMS_EQUITYHOLDERS
                          from d in context.EMS_EQUITYHOLDER_DATA
                          from cb in context.EMS_COMPANY_BROKERS
                          from cr in context.EMS_COMP_BROKER_REL_SETTINGS
                          where
                          //brokerid in sys (participant.vb), but company is used? See webservice.asmx line 197.
                          cb.BROKERID == companyId
                          && cb.COMPANYID == proxyCompanyId
                          && cb.COMPANYID == e.COMPANYID
                          && cb.COMPANYBROKERID == cr.COMPANYBROKERID
                          && cr.DEFAULTBROKER == "Y"
                          && e.EQUITYHOLDERID == d.EQUITYHOLDERID
                          && cr.BROKERPARTICIPANTGROUPID == (d.SECTION16INSIDER == "N" ? 1 : 2)
                          && !context.EMS_PARTICIPANT_ADVISORS.Any(x => x.EQUITYHOLDERID == e.EQUITYHOLDERID)
                          &&
                          d.ASOFDATE ==
                          (e.EMS_EQUITYHOLDER_DATA.Where(
                                  x => x.ASOFDATE <= DateTime.Now && x.EQUITYHOLDERID == e.EQUITYHOLDERID)
                              .Max(x => x.ASOFDATE))
                          select new
                          {
                              Id = e.EQUITYHOLDERID
                          };
            foreach (var id in baseIds)
            {
                availableIds.Add(id.Id.ToInt());
            }

            if (userId != 0)
            {
                var newIds =
                    context.EMS_PARTICIPANT_ADVISORS.Where(
                        x =>
                            x.EMS_EQUITYHOLDER.COMPANYID == companyId &&
                            x.ADVISORID == userId).Select(x => new
                            {
                                Id = x.EQUITYHOLDERID
                            });
                availableIds.AddRange(newIds.ToList().Select(id => id.Id.ToInt()));
            }
            else
            {
                var newIds =
                    context.EMS_PARTICIPANT_ADVISORS.Where(x => x.BROKERID == companyId)
                        .Select(x => new
                        {
                            Id = x.EQUITYHOLDERID
                        });

                availableIds.AddRange(newIds.ToList().Select(id => (int)id.Id));
            }

            return availableIds;
        }

        [Trace]
        public bool AssignCompanyToUser(string suid, int companyId)
        {
            // get the session we need to modify
            var websiteSession = context.BS__EMS_WEB_SITE_SESSIONS.FirstOrDefault(x => x.SUID == suid);
            if (websiteSession == null) return false;

            websiteSession.TIMESTAMP = DateTime.Now;
            websiteSession.LASTMODDATETIME = DateTime.Now;
            websiteSession.COMPANYID = companyId;
            if (websiteSession.LOGFLAG == "Y") websiteSession.LOGFLAG = "N";
            context.SaveChanges();

            return true;
        }

        [Trace]
        public ICollection<EquityHolder> GetAvailableProxyEquityHolders(List<int> idCollection, string searchTerm,
            int limit)
        {
            try
            {
                if (string.IsNullOrEmpty(searchTerm)) return new List<EquityHolder>();
                if (idCollection == null || idCollection.Count == 0) return new List<EquityHolder>();
                List<decimal> searchIds = idCollection.Select(id => id.ToDecimal()).ToList();

                //DEVNOTE: null is unable to map to empty string or string.empty inside lambda expression. Hence mapping to empty character Bug 27586
                // materialize the indexable entities first. 
                var matchedEntities =
                    context.EMS_EQUITYHOLDERS.Where(x => searchIds.Contains(x.EQUITYHOLDERID)).Select(x => new
                    {
                        FirstName = x.FIRSTNAME ?? " ",
                        LastName = x.LASTNAME ?? " ",
                        EqhCode = x.EQUITYHOLDERCODE ?? " ",
                        OwnerName = x.OWNERNAME ?? " ",
                        Id = x.EQUITYHOLDERID
                    }).ToList();
                if (matchedEntities.Count == 0) return new List<EquityHolder>();

                // now search with tolower() in memory, as that breaks Oracle indexing
                string searchableTerm = searchTerm.ToLower();
                var filteredEntities =
                    matchedEntities.Where(
                        x => x.FirstName != null && x.LastName != null && x.EqhCode != null && x.OwnerName != null &&
                             (x.FirstName.ToLower().Contains(searchableTerm) ||
                              x.LastName.ToLower().Contains(searchableTerm) ||
                              x.OwnerName.ToLower().Contains(searchableTerm) ||
                              x.EqhCode.ToLower().Contains(searchableTerm))).Take(limit).ToList();

                var mappedEntities = new List<EquityHolder>();
                //mapping back to empty string because of issue mentioned earlier. 
                foreach (var entity in filteredEntities)
                {
                    var eqh = new EquityHolder();
                    eqh.Id = entity.Id.ToInt();
                    eqh.FirstName = entity.FirstName == " " ? "" : entity.FirstName;
                    eqh.LastName = entity.LastName == " " ? "" : entity.LastName;
                    eqh.EquityHolderCode = entity.EqhCode == " " ? "" : entity.EqhCode;
                    eqh.OwnerName = entity.OwnerName == " " ? "" : entity.OwnerName;
                    mappedEntities.Add(eqh);
                }
                return mappedEntities;
            }
            catch (Exception ex)
            {
                log.Error(ex, "Unable to retrieve proxy equityholders");
                return new List<EquityHolder>();
            }

        }

        [Trace]
        public SSOProvider GetSSOProvider(int companyId)
        {
            var provider = new SSOProvider();

            var providerDetails = context.EMS_SSO_PROVIDERS.FirstOrDefault(x => x.COMPANYID == companyId);
            if (providerDetails != null)
            {
                return HydrateProvider(providerDetails);
            }

            return provider;
        }

        [Trace]
        public SSOProvider GetSSOProvider(string liveSUID)
        {
            var provider = new SSOProvider();
            var idEntity = context.BS__EMS_WEB_SITE_SESSION_SSO.FirstOrDefault(x => x.SUID == liveSUID);
            if (idEntity == null) return provider;
            string identifier = idEntity.UNIQUENAMEIDENTIFIER;

            var providerDetails = context.EMS_SSO_PROVIDERS.FirstOrDefault(x => x.UNIQUENAMEIDENTIFIER == identifier);
            if (providerDetails != null)
            {
                return HydrateProvider(providerDetails);
            }

            return provider;
        }

        [Trace]
        public int GetSSOCompanyID(string issuer)
        {
            int companyId = 0;
            var entity = context.EMS_SSO_PROVIDERS.FirstOrDefault(x => x.UNIQUENAMEIDENTIFIER == issuer);
            if (entity != null) companyId = (int)entity.COMPANYID;
            return companyId;
        }

        [Trace]
        public bool CheckSSO(string loginId)
        {
            decimal ssoCount =
                context.Database.SqlQuery<decimal>("select pkg_ems_sso.F_SSO_IS_USER(:LoginID) from dual", loginId)
                    .FirstOrDefault();
            if (ssoCount == 0) return false;
            return true;
        }

        [Trace]
        public bool CheckEmployeeOnlyRole(decimal userId)
        {
            var companies = context.BS__EMS_COMPANY_ROLE_USERS.Where(x => x.USERID == userId).Select(x => new
            {
                CompanyId = x.COMPANYID,
                RoleId = x.ROLEID
            }).ToList();
            var uniqueCompanies = companies.Select(x => x.CompanyId).Distinct().ToList();
            if (uniqueCompanies.Count == 1)
            {
                var roles = companies.Select(x => x.RoleId).Distinct().ToList();
                if (roles.Count == 1)
                {
                    var uniqueRole = roles.First();
                    RoleEnum role = (RoleEnum)uniqueRole;
                    if (role == RoleEnum.Employee) return true;
                }
                return false;
            }
            return false;
        }

        [Trace]
        public bool ShouldUseLegacyPortal(decimal userId, int companyId)
        {
            if (companyId == 0)
            {
                var companies = context.BS__EMS_COMPANY_ROLE_USERS.Where(x => x.USERID == userId).Select(x => new
                {
                    CompanyID = x.COMPANYID
                }).Distinct();
                if (companies.Count() == 1)
                {
                    companyId = (int)companies.First().CompanyID;
                    var company = context.EMS_COMPANY_EXTENDED.FirstOrDefault(x => x.COMPANYID == companyId);
                    if (company != null)
                    {
                        decimal pptChoice = company.PPTPORTALCHOICE;
                        if (pptChoice == 2) return false;
                        return true;
                    }
                }
                // more than 1 company? we need more info to see about using the new portal. default to old.
                return true;
            }

            var entity = context.EMS_COMPANY_EXTENDED.FirstOrDefault(x => x.COMPANYID == companyId);
            if (entity != null)
            {
                decimal pptChoice = entity.PPTPORTALCHOICE;
                if (pptChoice == 2) return false;
            }
            return true;
        }

        [Trace]
        public int GetParticipantCompanyId(string loginId)
        {
            var userId = context.BS__EMS_USERS.Where(x => x.LOGINID == loginId).Select(x => x.USERID).FirstOrDefault();
            var uniqueCompanies =
                context.BS__EMS_COMPANY_ROLE_USERS.Where(x => x.USERID == userId)
                    .Select(x => x.COMPANYID)
                    .Distinct()
                    .ToList();
            return uniqueCompanies.Count == 1 ? (int)uniqueCompanies.First() : 0;
        }

        [Trace]
        public SSOCertificate GetPrivateCertificate(int privateCertID)
        {
            var cert = new SSOCertificate();

            string password =
                context.Database.SqlQuery<string>(
                    "SELECT DECRYPT(PASSWORD) FROM ems_sso_private_certificate WHERE PRIVATECERTID = :PRIVATECERTID",
                    privateCertID).FirstOrDefault();
            byte[] data =
                context.Database.SqlQuery<byte[]>(
                    "SELECT CERTIFICATEDATA FROM ems_sso_private_certificate WHERE PRIVATECERTID = :PRIVATECERTID",
                    privateCertID).FirstOrDefault();

            cert.Id = privateCertID.ToInt();
            cert.PrivateKey = data;
            cert.PrivateKeyPassword = password;

            return cert;
        }

        [Trace]
        public bool HasSAMLTokenBeenUsed(string tokenString)
        {
            var count = context.EMS_SSO_TOKEN_TRACKING.Count(x => x.UNIQUETOKEN == tokenString);
            return count > 0;
        }

        [Trace]
        public void SaveSAMLToken(string tokenString)
        {
            var newToken = new EMS_SSO_TOKEN_TRACKING();
            newToken.UNIQUETOKEN = tokenString;
            context.EMS_SSO_TOKEN_TRACKING.Add(newToken);
            context.SaveChanges();
        }

        [Trace]
        public string GetLoginIdByAccount(string accountNumber, int companyId)
        {
            var p1 = new OracleParameter("ACCOUNTNUMBER", accountNumber);
            var p2 = new OracleParameter("COMPANYID", companyId);
            var parameters = new object[] { p1, p2 };

            string loginId =
                context.Database.SqlQuery<string>(
                    " select u.loginid from ems_participant_advisor a, ems_equityholder e, bs__ems_user u where e.equityholderid = a.equityholderid and crypt(:ACCOUNTNUMBER) = accountnumber and e.companyid = :COMPANYID and e.userid = u.userid ",
                    parameters).FirstOrDefault();

            return loginId;
        }

        [Trace]
        public string LookupFederatedLoginId(string federationUserId, string providerUniqueId)
        {
            var p1 = new OracleParameter("in_provideruniqueid", providerUniqueId);
            var p2 = new OracleParameter("in_federationid", federationUserId);
            var p3 = new OracleParameter("out_loginid", OracleDbType.Varchar2, ParameterDirection.Output);
            p3.Size = 1000;

            var parameters = new object[] { p1, p2, p3 };

            // must use raw SQL as we are calling a sequence incrementer which EF doesn't support
            context.Database.ExecuteSqlCommand(
                "BEGIN pkg_ems_sso.SP_SSO_FED_LOGIN_LOOKUP(in_provideruniqueid => :in_provideruniqueid,in_federationid => :in_federationid,out_loginid => :out_loginid);END;",
                parameters);

            return p3.Value != null ? p3.Value.ToString() : "";
        }

        [Trace]
        public int MapFederatedCompanyId(string federationCompany)
        {
            var entity = context.BS__EMS_COMPANIES.FirstOrDefault(x => x.CLIENTCOMPANYID == federationCompany);
            if (entity != null)
            {
                return entity.COMPANYID.ToInt();
            }
            return 0;
        }

        [Trace]
        public string MapFederatedLoginId(int companyId, string federationUser)
        {
            var entity =
                context.EMS_EQUITYHOLDERS.FirstOrDefault(
                    x => x.COMPANYID == companyId && x.EQUITYHOLDERCODE == federationUser);
            return entity != null ? entity.BS__EMS_USER.LOGINID : "";
        }

        [Trace]
        public string MapFederatedLoginInByBroker(int companyId, string accountNumber)
        {
            var p1 = new OracleParameter("ACCOUNTNUMBER", accountNumber);
            var p2 = new OracleParameter("COMPANYID", companyId);
            var parameters = new object[] { p1, p2 };
            string loginId =
                context.Database.SqlQuery<string>(
                    "select u.loginid from ems_participant_advisor a, ems_equityholder e, bs__ems_user u where e.equityholderid = a.equityholderid and crypt(:ACCOUNTNUMBER) = accountnumber and e.companyid = :COMPANYID and e.userid = u.userid ",
                    parameters).FirstOrDefault();
            return loginId;
        }

        [Trace]
        public bool VerifySSOCompanyRelation(int ssoCompanyId, int companyId)
        {
            var p1 = new OracleParameter("PROVCOMP", ssoCompanyId);
            var p2 = new OracleParameter("COMP", companyId);
            var parameters = new object[] { p1, p2 };

            var count =
                context.Database.SqlQuery<decimal>(
                    "SELECT count(*) FROM EMS_SSO_COMPANY_RELATION WHERE PROVIDERCOMPANYID = :PROVCOMP AND COMPANYID = :COMP",
                    parameters).FirstOrDefault();
            return count > 0;
        }

        [Trace]
        public bool VerifySSOUserRelation(string loginId, int providerId)
        {
            var p1 = new OracleParameter("LOGINID", loginId);
            var p2 = new OracleParameter("PROVIDERID", providerId);
            var parameters = new object[] { p1, p2 };

            var count =
                context.Database.SqlQuery<decimal>(
                    "select PKG_EMS_SSO.F_USER_PROVIDER_RELATIONSHIP(PKG_EMS_SSO.F_GET_USERID(:LOGINID), :PROVIDERID) from dual",
                    parameters).FirstOrDefault();
            return count > 0;
        }

        [Trace]
        public string GetPassword(string loginId)
        {
            var password =
                context.Database.SqlQuery<string>(
                        "SELECT DECRYPT(PASSWORD) FROM BS__EMS_USER WHERE UPPER(LOGINID) = :LOGINID", loginId)
                    .FirstOrDefault() ??
                context.Database.SqlQuery<string>(
                        "SELECT DECRYPT(PASSWORD) FROM BS__EMS_USER WHERE UPPER(LOGINID) = :LOGINID", loginId.ToUpper())
                    .FirstOrDefault();
            return password;
        }

        [Trace]
        public SSOUserCompanyRelations GetSsoUserCompanyRelations(string loginId, string issuer)
        {

            var p1 = new OracleParameter("in_LoginID", loginId);
            var p2 = new OracleParameter("in_ProviderUniqueID", issuer);
            var p3 = new OracleParameter("out_AdminCount", OracleDbType.Double, ParameterDirection.Output);
            var p4 = new OracleParameter("out_RoleCount", OracleDbType.Double, ParameterDirection.Output);
            var p5 = new OracleParameter("out_RoleID", OracleDbType.Double, ParameterDirection.Output);
            var p6 = new OracleParameter("out_CompanyCount", OracleDbType.Double, ParameterDirection.Output);
            var p7 = new OracleParameter("out_CompanyID", OracleDbType.Double, ParameterDirection.Output);
            var p8 = new OracleParameter("out_ProviderID", OracleDbType.Double, ParameterDirection.Output);

            var parameters = new object[] { p1, p2, p3, p4, p5, p6, p7, p8 };

            // must use raw SQL as we are calling a sequence incrementer which EF doesn't support
            context.Database.ExecuteSqlCommand(
                "BEGIN PKG_EMS_SSO.GET_USER_COMPANY_RELATIONS(in_loginid => :in_loginid,in_provideruniqueid => :in_provideruniqueid,out_admincount => :out_admincount,out_rolecount => :out_rolecount,out_roleid => :out_roleid,out_companycount => :out_companycount,out_companyid => :out_companyid,out_providerid => :out_providerid);END;",
                parameters);

            var relations = new SSOUserCompanyRelations();
            if (p3.Value != null) relations.AdminRoleCount = p3.Value.ToInt();
            if (p4.Value != null) relations.RoleCount = p4.Value.ToInt();
            if (p5.Value != null) relations.SingleRoleID = p5.Value.ToInt();
            if (p6.Value != null) relations.CompanyCount = p6.Value.ToInt();
            if (p7.Value != null) relations.SingleCompanyID = p7.Value.ToInt();
            if (p8.Value != null) relations.ProviderID = p8.Value.ToInt();

            return relations;
        }

        /// <summary>
        /// Registers the SSO session and returns the session ID
        /// </summary>
        /// <param name="suid"></param>
        /// <param name="issuer"></param>
        /// <param name="companyId"></param>
        /// <returns></returns>
        [Trace]
        public int RegisterSSOSession(string suid, string issuer, int companyId)
        {
            var regularSession = context.BS__EMS_WEB_SITE_SESSIONS.FirstOrDefault(x => x.SUID == suid);
            if (regularSession == null) return 0;

            var session = new BS__EMS_WEB_SITE_SESSION_SSO
            {
                SESSIONID = regularSession.SESSIONID,
                UNIQUENAMEIDENTIFIER = issuer,
                SUID = suid,
                COMPANYID = companyId,
                LASTMODDATETIME = DateTime.Now
            };

            context.BS__EMS_WEB_SITE_SESSION_SSO.Add(session);

            decimal userId = regularSession.USERID ?? 0;
            if (userId != 0)
            {
                var user = context.BS__EMS_USERS.FirstOrDefault(x => x.USERID == userId);
                if (user != null)
                {
                    user.PASSWORDMUSTCHANGE = "N";
                    user.SSOENABLED = "Y";
                }
            }

            context.SaveChanges();
            return regularSession.SESSIONID.ToInt();
        }

        [Trace]
        public string RegisterManualSession(string loginId, int maxLogins, int passwordExpireDays, string ipAddress)
        {
            var userObj = context.BS__EMS_USERS.FirstOrDefault(x => x.LOGINID.ToUpper() == loginId.ToUpper());
            if (userObj == null) return "";
            decimal userId = userObj.USERID;
            DateTime lastPasswordMod = userObj.PASSWORDMODIFIEDDATE ?? DateTime.Now;
            bool passwordMustChange = DateTime.Now.AddDays(passwordExpireDays.ToInt() * -1) > lastPasswordMod;
            bool accountDisabled = userObj.ACCOUNTDISABLED == "Y";

            if (accountDisabled) return "disabled";

            var suid = SUIDGenerator.GenerateSuid();

            // TODO - this is duplicated in EM.Identity. Need to centralize
            var p1 = new OracleParameter("SITEID", "4");
            var p2 = new OracleParameter("SUID", suid);
            var p3 = new OracleParameter("URL", "SSO");
            var p4 = new OracleParameter("IPADDRESS", ipAddress);
            var p5 = new OracleParameter("BROWSERINFO", "REDIRECT FROM NEW SITE");
            var p6 = new OracleParameter("USERID", userId);
            var p7 = new OracleParameter("LOGGEDINFLAG", "Y");
            var p8 = new OracleParameter("SECURITYLEVEL", "0");

            var parameters = new object[] { p1, p2, p3, p4, p5, p6, p7, p8 };

            // must use raw SQL as we are calling a sequence incrementer which EF doesn't support
            context.Database.ExecuteSqlCommand(
                "INSERT INTO BS__EMS_WEB_SITE_SESSION (SessionID, WebSiteLayoutID, SUID, URL, TimeStamp, RemoteIPAddress, BrowserInfo, UserID,LoggedInFlag,SecurityLevel) SELECT SEQ_EMS_WEB_SITE_SESSIONID.NextVal, :SITEID, :SUID, :URL, SYSDATE, :IPADDRESS, :BROWSERINFO, :USERID, :LOGGEDINFLAG, :SECURITYLEVEL FROM DUAL",
                parameters);

            userObj.LASTLOGIN = DateTime.Now;
            userObj.UNSUCCESSFULLOGINATTEMPTS = 0;
            userObj.PASSWORDMUSTCHANGE = passwordMustChange ? "Y" : "N";

            context.SaveChanges();

            // log out stale sessions
            var sessionObj = context.BS__EMS_WEB_SITE_SESSIONS.FirstOrDefault(x => x.SUID == suid);
            if (sessionObj != null)
            {
                decimal sessionId = sessionObj.SESSIONID;
                context.Database.ExecuteSqlCommand("BEGIN pkg_ems_sso.SP_LOGOUT_STALE_SESSIONS(:sessionId);END;",
                    sessionId);
            }

            return suid;
        }

        [Trace]
        public void UpdateFailedManualSession(string loginId, int maxLogins)
        {
            loginId = loginId.ToUpper();
            var userObj = context.BS__EMS_USERS.FirstOrDefault(x => x.LOGINID.ToUpper() == loginId);
            if (userObj == null) return;
            decimal currentFailures = userObj.UNSUCCESSFULLOGINATTEMPTS ?? 0;

            userObj.UNSUCCESSFULLOGINATTEMPTS++;
            userObj.LASTMODDATETIME = DateTime.Now;

            if (currentFailures + 1 >= maxLogins)
            {
                userObj.ACCOUNTDISABLED = "Y";
            }

            context.SaveChanges();
        }

        [Trace]
        public void LogoutStaleSSOSessions(string suid)
        {
            var session = context.BS__EMS_WEB_SITE_SESSIONS.FirstOrDefault(x => x.SUID == suid);
            if (session != null)
            {
                decimal sessionId = session.SESSIONID;
                context.Database.ExecuteSqlCommand("BEGIN PKG_EMS_SSO.SP_LOGOUT_STALE_SESSIONS(:SESSIONID);END;",
                    sessionId);
            }
        }

        [Trace]
        public string GetCommunityEncryptionKey()
        {
            var entity = context.EMS_APP_DEPLOYMENTS.FirstOrDefault(x => x.KEYNAME == "COMMUNITY_ENCRYPT_KEY");
            if (entity == null) return "";
            return entity.KEYVALUE;
        }

        /// <summary>
        /// Returns the federated companyID for the user after registration
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="companyId"></param>
        /// <returns></returns>
        [Trace]
        public int RegisterCommunityUser(int userId, int companyId)
        {
            var existingUser = context.EMS_SSO_COMMUNITY_USERS.FirstOrDefault(x => x.USERID == userId);
            if (existingUser == null)
            {
                var newUser = new EMS_SSO_COMMUNITY_USER();
                newUser.DATECREATED = DateTime.Now;
                newUser.USERID = userId;
                newUser.COMPANYID = companyId;
                context.EMS_SSO_COMMUNITY_USERS.Add(newUser);
                context.SaveChanges();
                return companyId;
            }
            return existingUser.COMPANYID.ToInt();
        }

        [Trace]
        public NetSuiteMapping GetNetSuiteMapping(int userId, int roleId, int companyId)
        {
            var entity = (from u in context.BS__EMS_USERS
                          from c in context.BS__EMS_CONTACT_INFO
                          where u.CONTACTINFOID == c.CONTACTINFOID
                                && u.USERID == userId
                          select new
                          {
                              email = c.EMAILADDRESS,
                              count =
                              context.EMS_SSO_MAPS.Count(
                                  x => x.ROLEID == roleId && x.COMPANYID == companyId && x.SSOPARTNER == "NETSUITE")
                          }).FirstOrDefault();

            if (entity == null) return new NetSuiteMapping();

            var mapping = new NetSuiteMapping();
            mapping.EmailAddress = entity.email;
            mapping.MappingCount = entity.count;

            return mapping;
        }

        [Trace]
        public void SetNetSuiteMapping(int userId, int roleId, int companyId, string email, string netSuiteRole)
        {
            // do we already have a mapping?
            var existingMapping = context.EMS_SSO_MAPS.FirstOrDefault(x => x.USERID == userId);
            if (existingMapping != null)
            {
                existingMapping.COMPANYID = companyId;
                existingMapping.ROLEID = roleId;
                existingMapping.SSOPARTNER = "NETSUITE";
                existingMapping.SSOLOGIN = email;
                existingMapping.SSOROLE = netSuiteRole;
                existingMapping.LASTMODUSERID = userId;
                existingMapping.LASTMODDATETIME = DateTime.Now;
                context.SaveChanges();
                return;
            }

            var mapping = new EMS_SSO_MAP();
            mapping.USERID = userId;
            mapping.COMPANYID = companyId;
            mapping.ROLEID = roleId;
            mapping.SSOPARTNER = "NETSUITE";
            mapping.SSOLOGIN = email;
            mapping.SSOROLE = netSuiteRole;
            mapping.LASTMODUSERID = userId;
            mapping.LASTMODDATETIME = DateTime.Now;

            context.EMS_SSO_MAPS.Add(mapping);
            context.SaveChanges();
        }

        [Trace]
        public List<UserMessage> GetUserMessages(int userId, int roleId, int companyId)
        {
            // using raw ADO due to ODP parameter binding problem that affects EF
            var messages = new List<UserMessage>();
            using (var conn = new OracleConnection(context.Database.Connection.ConnectionString))
            {
                conn.Open();
                var cmdtext =
                    "select e.emailid as EmailId, e.userid as UserId, e.lastmoddatetime as LastUpdate, cr.cancellationreason as Subject, c.companyname AS CompanyName, pkg_ems_option_exercise.exercisesequenceno(o.exerciseid) as ExerciseSequenceNumber, f_ems_equityholder_name(o.equityholderid,'H') Name, pkg_ems_equityholder.equityholdercode(o.equityholderid) as EquityHolderCode, o.ordsequenceno as OrderSequenceNumber from ems_workflow_queue q, ems_workflow_email e, ems_order o,  ems_exercise_order_canc_reason cr, bs__ems_company c  where q.transactionid = o.orderid and e.workflowqueueid = q.workflowqueueid  and o.cancellationreasonid=cr.cancellationreasonid  and e.hasbeenread = 'N' and o.companyid=c.companyid and e.messagetypeid= 2  and e.userid = :userid and ( (:roleid in (6, 10) and e.roleid in (6,10)) or (e.roleid = :roleid and e.companyid = :companyid))";
                var cmd = new OracleCommand(cmdtext, conn);
                cmd.BindByName = true; // <-- this is key
                var p1 = new OracleParameter("userid", userId);
                var p2 = new OracleParameter("roleid", roleId);
                var p3 = new OracleParameter("companyid", companyId);
                cmd.Parameters.Add(p1);
                cmd.Parameters.Add(p2);
                cmd.Parameters.Add(p3);
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    var msg = new UserMessage();
                    msg.EmailId = reader.GetValue(0).ToInt();
                    msg.UserId = reader.GetValue(1).ToInt();
                    msg.LastUpdate = reader.GetValue(2).ToDateTime();
                    msg.Subject = reader.GetValue(3).ToString();
                    msg.CompanyName = reader.GetValue(4).ToString();
                    msg.ExerciseSequenceNumber = reader.GetValue(5).ToString();
                    msg.Name = reader.GetValue(6).ToString();
                    msg.EquityHolderCode = reader.GetValue(7).ToString();
                    msg.OrderSequenceNumber = reader.GetValue(8).ToString();
                    messages.Add(msg);
                }
                reader.Close();
                conn.Close();
            }

            return messages;
        }

        [Trace]
        public void MakeUserMessageAsRead(int emailId, int userId)
        {
            var workflowItem =
                context.EMS_WORKFLOW_EMAILS.FirstOrDefault(x => x.EMAILID == emailId && x.USERID == userId);
            if (workflowItem != null)
            {
                workflowItem.HASBEENREAD = "Y";
                workflowItem.LASTMODDATETIME = DateTime.Now;
                context.SaveChanges();
            }

        }

        [Trace]
        public void SetSecurityLevel(string suid, int securityLevel)
        {
            var session = context.BS__EMS_WEB_SITE_SESSIONS.FirstOrDefault(x => x.SUID == suid);
            if (session != null)
            {
                session.SECURITYLEVEL = securityLevel;
                if (session.LOGFLAG == "Y") session.LOGFLAG = "N";
                context.SaveChanges();

            }
        }

        [Trace]
        public LegacySecurityLevel GetSecurityLevel(int userId, int roleId, int companyId)
        {
            var entity =
                context.BS__EMS_COMPANY_ROLE_USERS.FirstOrDefault(
                    x => x.ROLEID == roleId && x.COMPANYID == companyId && x.USERID == userId);
            if (entity != null)
            {
                if (entity.SECURITYLEVEL == 1) return LegacySecurityLevel.Read;
                if (entity.SECURITYLEVEL == 2) return LegacySecurityLevel.ReadWrite;
                if (entity.SECURITYLEVEL == 10) return LegacySecurityLevel.ReadWriteDelete;
            }
            return LegacySecurityLevel.None;
        }

        [Trace]
        public string ForgotPassword(string loginId, string currentUrl)
        {
            string outMessage;

            // security reasons. do not allow User Enumeration 
            if (!IsUserExist(loginId))
                return ResetPasswordSuccessMessage;

            loginId = loginId.ToUpper();
            var idParam = new OracleParameter(":InLoginID", OracleDbType.Varchar2, ParameterDirection.Input);
            idParam.Value = loginId;
            idParam.Size = 50;

            var newPasswordHyperlink = GenerateAccountResetPasswordUrl(currentUrl, loginId);
            var resetPasswordParam = new OracleParameter(":ResetPasswordUrl", OracleDbType.Varchar2, ParameterDirection.Input);
            resetPasswordParam.Size = newPasswordHyperlink.Length;
            resetPasswordParam.Value = newPasswordHyperlink;

            var loginUrl = GenerateAccountLoginUrl(currentUrl);
            var LoginParam = new OracleParameter(":LogInUrl", OracleDbType.Varchar2, ParameterDirection.Input);
            LoginParam.Size = loginUrl.Length;
            LoginParam.Value = loginUrl;

            var contactUsEmailParam = new OracleParameter(":ContactUsEmail", OracleDbType.Varchar2, ParameterDirection.Input);
            contactUsEmailParam.Size = ContactUsEmail.Length;
            contactUsEmailParam.Value = ContactUsEmail;

            var fromEmailParam = new OracleParameter(":FromEmail", OracleDbType.Varchar2, ParameterDirection.Input);
            fromEmailParam.Size = FromEmail.Length;
            fromEmailParam.Value = FromEmail;

            var outParam = new OracleParameter(":OutMessage", OracleDbType.Varchar2, ParameterDirection.Output);
            outParam.Size = 3000;

            try
            {
                context.Database.ExecuteSqlCommand(
                    "BEGIN pkg_ems_user.sp_forgot_password_reset_link(inloginid => :inloginid,resetpasswordurl => :resetpasswordurl, loginurl => :loginurl, contactusemail => :contactusemail, fromemail=> :fromemail, outmessage => :outmessage); END;",
                    idParam, resetPasswordParam, LoginParam, contactUsEmailParam, fromEmailParam, outParam
                );

                outMessage = outParam.Value.ToString();
            }
            catch (Exception ex)
            {
                log.Error(ex, "Unable to process password reset");
                outMessage =
                    "An error occurred resetting your password. Please contact your administrator for further assistance.";
            }

            // PL SQL return empty string as "null"; empty string = success
            if (outMessage == string.Empty || outMessage == "null")
                return ResetPasswordSuccessMessage;

            log.Error("Reset password error: {message}", outMessage);

            // Show only secess message; to prevent user enumeration
            return ResetPasswordSuccessMessage;
        }

        [Trace]
        public bool IsUserExist(string loginId)
        {
            return GetUserByLoginId(loginId).Any();
        }

        [Trace]
        public ISaveResult ChangePassword(string loginId, string newPassword)
        {
            loginId = loginId.ToUpper();
            var user = GetUserByLoginId(loginId).First();

            var result = (SaveResult)ChnageUserPassword(newPassword, user);
            context.SaveChanges();

            return result;
        }

        [Trace]
        public bool PasswordMustChange(string loginId)
        {
            loginId = loginId.ToUpper();
            var user = context.BS__EMS_USERS.FirstOrDefault(x => x.LOGINID.ToUpper() == loginId);
            if (user == null) return false;
            return user.PASSWORDMUSTCHANGE == "Y";
        }

        [Trace]
        public List<string> AllowableIPAddresses(int roleId, int companyId)
        {
            var validIPs =
                context.EMS_ALLOWABLE_LOGIN_IP_ADDR.Where(x => x.COMPANYID == companyId && x.ROLEID == roleId)
                    .Select(x => x.ALLOWABLELOGINIPADDRESS.ToUpper())
                    .ToList();
            return validIPs;
        }

        [Trace]
        public bool IsSessionExpired(string suid)
        {
            var session = context.BS__EMS_WEB_SITE_SESSIONS.FirstOrDefault(x => x.SUID == suid);
            if (session?.SESSIONEXPDATETIME != null)
            {
                if (session.SESSIONEXPDATETIME > DateTime.Now) return false;
            }
            return true;
        }

        [Trace]
        public bool IsUXFlagSet(string suid)
        {
            var websiteSession = context.BS__EMS_WEB_SITE_SESSIONS.Where(x => x.SUID == suid).Select(x => new
            {
                RoleId = x.ROLEID,
                CompanyId = x.COMPANYID
            }).FirstOrDefault();
            if (websiteSession == null) return false;

            // check to see if we should render the new UX
            if (websiteSession.RoleId != 0)
            {
                var role = context.BS__EMS_ROLES.FirstOrDefault(a => a.ROLEID == websiteSession.RoleId);

                if (role != null && new[] { "Developer Operations", "SA For User Management", "ESPP Integrator", "Dashboard Editor" }.Contains(role.ROLENAME))
                    return true;
            }
            if (websiteSession.RoleId != 0 && websiteSession.CompanyId != 0)
            {
                var uxFlag =
                    context.BS__EMS_COMPANY_ROLES.Where(
                            x => x.COMPANYID == websiteSession.CompanyId && x.ROLEID == websiteSession.RoleId)
                        .Select(x => x.USENEWUX)
                        .FirstOrDefault();
                return uxFlag == "Y";
            }
            return false;
        }

        [Trace]
        public void LogoutOtherSessions(string suid, string loginId)
        {
            try
            {
                var otherSessions =
                    context.BS__EMS_WEB_SITE_SESSIONS.Where(x => x.SUID != suid && x.BS__EMS_USER.LOGINID == loginId)
                        .ToList();
                if (otherSessions.Count > 0)
                {
                    context.BS__EMS_WEB_SITE_SESSIONS.RemoveRange(otherSessions);
                    context.SaveChanges();
                }

            }
            catch (Exception ex)
            {
                log.Error(ex, "Unable to logout other sessions for SUID {Suid}", suid);
            }
        }

        [Trace]
        public bool UpdateSessionTimestamp(string suid)
        {
            if (suid == null) throw new ArgumentNullException(nameof(suid));

            // This method uses a raw SQL query to directly update the database bypassing
            // Entity Framework for performance and functionality reasons (e.g., leveraging `SYSDATE`).
            var p0 = new OracleParameter("suid", suid);
            var sql = @"update BS__EMS_WEB_SITE_SESSION
                           set TIMESTAMP = sysdate,
                               LASTMODDATETIME = sysdate,
                               LOGFLAG = 'N'
                         where SUID = :suid
                           and SESSIONEXPDATETIME > sysdate";

            var recordsChanged = context.Database.ExecuteSqlCommand(sql, p0);
            return recordsChanged > 0; // recordsChanged is 0 when session expired or not found
        }

        [Trace]
        public ICollection<Company> GetAvailableCompanies(int userId, int roleId)
        {
            var companies = new List<Company>();

            var matched =
                context.BS__EMS_COMPANY_ROLE_USERS.Where(
                    x =>
                        x.ROLEID == roleId && x.USERID == userId &&
                        x.BS__EMS_COMPANY_ROLE.BS__EMS_COMPANY.CLIENTCOMPANYID != null)
                    .Select(x => new
                    {
                        Id = x.BS__EMS_COMPANY_ROLE.BS__EMS_COMPANY.COMPANYID,
                        Name = x.BS__EMS_COMPANY_ROLE.BS__EMS_COMPANY.COMPANYNAME,
                        ClientCompanyId = x.BS__EMS_COMPANY_ROLE.BS__EMS_COMPANY.CLIENTCOMPANYID,
                        TickerSymbol = x.BS__EMS_COMPANY_ROLE.BS__EMS_COMPANY.TICKERSYMBOL
                    })
                    .ToList();
            var trackedIds = new List<decimal>();
            foreach (var kvp in matched)
            {
                //TODO - use automapper
                if (!trackedIds.Contains(kvp.Id) && !string.IsNullOrWhiteSpace(kvp.Name))
                {
                    companies.Add(new Company()
                    {
                        Id = kvp.Id.ToInt(),
                        CompanyName = kvp.Name,
                        ClientCompanyId = kvp.ClientCompanyId,
                        FixSettings = new FixSettings() { FixTickerSymbol = kvp.TickerSymbol }
                    });
                }
                trackedIds.Add(kvp.Id);
            }

            return companies;
        }

        [Trace]
        public int GetCompanyCount(int userId, int roleId)
        {
            var count = context.BS__EMS_COMPANY_ROLE_USERS.Count(x => x.ROLEID == roleId && x.USERID == userId);
            return count;
        }

        [Trace]
        public bool IsCompanyAvailable(int userId, int roleId, int companyId)
        {
            var matchedAny =
                context.BS__EMS_COMPANY_ROLE_USERS.Any(
                    x => x.ROLEID == roleId &&
                    x.USERID == userId &&
                    x.COMPANYID == companyId);

            if (companyId == CertentCompanyId && roleId != 2)
            {
                var adminAllowed = context.EMS_CERTENT_INTERNAL_USERS.Where(x => x.USERID == userId)
                    .Select(x => x.ALLOWADMINACCESS)
                    .FirstOrDefault() == "Y";
                if (!adminAllowed) return false;
            }

            return matchedAny;
        }

        [Trace]
        public CompanyAccessResult GetCompanyAccess(int userId, int roleId, string tickerSymbol, out int companyId)
        {
            if (string.IsNullOrWhiteSpace(tickerSymbol))
            {
                companyId = default;
                return CompanyAccessResult.NotFound;
            }
            companyId = context.BS__EMS_COMPANIES
                .Where(x => x.TICKERSYMBOL != null && x.TICKERSYMBOL.Trim().ToUpper() == tickerSymbol.Trim().ToUpper())
                .Select(x => x.COMPANYID)
                .FirstOrDefault().ToInt();
            if (companyId == default) return CompanyAccessResult.NotFound;
            return IsCompanyAvailable(userId, roleId, companyId) ? CompanyAccessResult.Authorized : CompanyAccessResult.Forbidden;
        }

        [Trace]
        public CompanyAccessResult GetCompanyAccess(int userId, int roleId, int equityHolderId, out int? companyId)
        {
            companyId = context.EMS_EQUITYHOLDERS.Where(x => x.EQUITYHOLDERID == equityHolderId).Select(x => x.COMPANYID).FirstOrDefault()?.ToInt();
            if (!companyId.HasValue) return CompanyAccessResult.NotFound;
            return IsCompanyAvailable(userId, roleId, companyId.Value) ? CompanyAccessResult.Authorized : CompanyAccessResult.Forbidden;
        }

        [Trace]
        public ICollection<Company> GetAvailableProxyCompaniesBySUID(string suid, int roleId)
        {
            var proxyCompanies = new List<Company>();
            RoleEnum role = (RoleEnum)roleId;
            decimal csrReadOnlyRoleId = ((int)RoleEnum.CSR_Read_Only).ToDecimal();

            // fish out the userID based on suid
            var session = context.BS__EMS_WEB_SITE_SESSIONS.FirstOrDefault(x => x.SUID == suid);
            if (session == null || !session.USERID.HasValue || !session.COMPANYID.HasValue) return proxyCompanies;
            if (session.COMPANYID == 0) return proxyCompanies;
            var userId = session.USERID.Value;
            var companyId = session.COMPANYID.Value;

            var trackedIds = new List<decimal>();
            // get the available proxy companies
            var basicProxies = (from c in context.BS__EMS_COMPANIES
                                from u in context.BS__EMS_COMPANY_ROLE_USERS
                                where c.COMPANYID == u.COMPANYID
                                      && u.USERID == userId
                                      && u.ROLEID == csrReadOnlyRoleId
                                select c).ToList();
            foreach (var item in basicProxies)
            {
                if (!trackedIds.Contains(item.COMPANYID))
                {
                    // abbreviated mapping
                    var company = new Company()
                    {
                        Id = item.COMPANYID.ToInt(),
                        CompanyName = item.COMPANYNAME
                    };
                    proxyCompanies.Add(company);
                }
                trackedIds.Add(item.COMPANYID);
            }

            if (role == RoleEnum.Broker_CSR)
            {
                var advisorProxies = from c in context.BS__EMS_COMPANIES
                                     from e in context.EMS_EQUITYHOLDERS
                                     from pa in context.EMS_PARTICIPANT_ADVISORS
                                     from u in context.BS__EMS_USERS
                                     where e.EQUITYHOLDERID == pa.EQUITYHOLDERID
                                           && pa.ADVISORID == u.USERID
                                           && u.USERID == userId
                                           && e.COMPANYID == c.COMPANYID
                                     select c;
                foreach (var item in advisorProxies.ToList())
                {
                    if (!trackedIds.Contains(item.COMPANYID))
                    {
                        // abbreviated mapping
                        var company = new Company()
                        {
                            Id = item.COMPANYID.ToInt(),
                            CompanyName = item.COMPANYNAME
                        };
                        proxyCompanies.Add(company);
                    }
                    trackedIds.Add(item.COMPANYID);
                }
            }

            var csrProxies = from c in context.BS__EMS_COMPANIES
                             from u in context.BS__EMS_COMPANY_ROLE_USERS
                             from cb in context.EMS_COMPANY_BROKERS
                             from cr in context.EMS_COMP_BROKER_REL_SETTINGS
                             where cb.BROKERID == companyId
                                   && c.COMPANYID == cb.COMPANYID
                                   && cb.COMPANYBROKERID == cr.COMPANYBROKERID
                                   && cr.DEFAULTBROKER == "Y"
                                   && u.COMPANYID == cb.BROKERID
                                   && u.USERID == userId
                                   && u.ROLEID == roleId
                             select c;
            foreach (var item in csrProxies.ToList())
            {
                if (!trackedIds.Contains(item.COMPANYID))
                {
                    // abbreviated mapping
                    var company = new Company()
                    {
                        Id = item.COMPANYID.ToInt(),
                        CompanyName = item.COMPANYNAME
                    };
                    proxyCompanies.Add(company);
                }
                trackedIds.Add(item.COMPANYID);
            }

            return proxyCompanies;


        }

        [Trace]
        public void ClearLogiSessionIdAndDataDiscoverySessionId(string suid)
        {
            var session = context.BS__EMS_WEB_SITE_SESSIONS.FirstOrDefault(x => x.SUID == suid);
            if (session != null)
            {
                if (session.LOGISESSIONID.HasValue && session.LOGISESSIONID != Guid.Empty)
                    session.LOGISESSIONID = null;
                if (session.DATADISCOVERYSESSIONID.HasValue && session.DATADISCOVERYSESSIONID != Guid.Empty)
                    session.DATADISCOVERYSESSIONID = null;
                context.SaveChanges();
            }
        }

        #region User account Details

        [Trace]
        public int CountAllUserAccounts(int companyId, Dictionary<string, List<string>> filters)
        {
            var predicate = PredicateBuilder.True<BS__EMS_COMPANY_ROLE_USER>();
            predicate = predicate.And(x => x.COMPANYID == companyId);

            if (filters != null)
            {
                var filterPredicate = BuildUserAccountFilterPredicate(filters);
                predicate = predicate.And(filterPredicate);
            }

            var users =
                context.BS__EMS_USERS.Where(
                    u =>
                        !context.BS__EMS_USER_ROLES.Where(r => new[] { 1m, 3m, 5m, 9m, 110m }.Contains(r.ROLEID))
                            .Any(r => r.USERID == u.USERID));

            //get user account details
            var count1 = (from cru in context.BS__EMS_COMPANY_ROLE_USERS.AsExpandable().Where(predicate)
                          join u in users on cru.USERID equals u.USERID
                          join r in context.BS__EMS_ROLES on cru.ROLEID equals r.ROLEID
                          join s in context.BS__EMS_SECURITY_LEVELS on cru.SECURITYLEVEL equals s.SECURITYLEVEL
                          join ci in context.BS__EMS_CONTACT_INFO on u.CONTACTINFOID equals ci.CONTACTINFOID
                          select cru.USERID).Count();

            var count2 = (from cru in context.BS__EMS_COMPANY_ROLE_USERS.AsExpandable().Where(predicate)
                          join u in users on cru.USERID equals u.USERID
                          join r in context.BS__EMS_ROLES on cru.ROLEID equals r.ROLEID
                          join s in context.BS__EMS_SECURITY_LEVELS on cru.SECURITYLEVEL equals s.SECURITYLEVEL
                          join eq in context.EMS_EQUITYHOLDERS on new { A = u.USERID, B = cru.COMPANYID } equals
                          new { A = (decimal)eq.USERID, B = (decimal)eq.COMPANYID }
                          select cru.USERID).Count();

            var count = count1 + count2;
            return count;

        }

        /// <summary>
        /// get user accounts
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="pageSize"></param>
        /// <param name="page"></param>
        /// <param name="filters"></param>
        /// <param name="sortColumn"></param>
        /// <param name="sortDescending"></param>
        /// <returns></returns>
        [Trace]
        public List<UserAccount> GetUserAccounts(int companyId, int pageSize, int page, Dictionary<string, List<string>> filters = null, string sortColumn = "UserId", bool sortDescending = false)
        {
            var predicate = PredicateBuilder.True<BS__EMS_COMPANY_ROLE_USER>();
            predicate = predicate.And(x => x.COMPANYID == companyId);

            var sort = ParseUserAccountSortColumn(sortColumn);

            if (filters != null)
            {
                var filterPredicate = BuildUserAccountFilterPredicate(filters);
                predicate = predicate.And(filterPredicate);
            }

            var userAccounts = QueryUserAccounts(pageSize, page, predicate, sort, sortDescending);
            return userAccounts;
        }

        /// <summary>
        /// Gets full name. First checks equity holder table then if no record is found it checks contact info table.
        /// </summary>
        /// <returns></returns>
        [Trace]
        public string GetFullUserName(string loginId, int companyId)
        {
            string fullName = "";
            var userId = context.BS__EMS_USERS.FirstOrDefault(x => x.LOGINID.Equals(loginId.ToUpper()))?.USERID;
            if (userId != null)
            {
                var equityHolder = _equityHolderRepository.FindByUserId(userId.ToInt(), companyId, DateTime.Now);
                if (equityHolder?.FirstName != null && equityHolder?.LastName != null)
                {
                    fullName = equityHolder.FirstName + " " + equityHolder.LastName;
                }
                else
                {
                    var entity = (from u in context.BS__EMS_USERS
                                  from c in context.BS__EMS_CONTACT_INFO
                                  where u.CONTACTINFOID == c.CONTACTINFOID
                                        && u.USERID == userId
                                  select new
                                  {
                                      c.FIRSTNAME,
                                      c.LASTNAME
                                  }).FirstOrDefault();
                    if (entity != null)
                    {
                        fullName = entity.FIRSTNAME + " " + entity.LASTNAME;
                    }
                }
            }

            return fullName;
        }

        /// <summary>
        /// Gets name from userId. First checks equity holder table then if no record is found it checks contact info table.
        /// </summary>
        /// <returns></returns>
        [Trace]
        public string GetFullUserName(int userId, int companyId)
        {
            var equityHolder = _equityHolderRepository.FindByUserId(userId.ToInt(), companyId, DateTime.Now);
            if (equityHolder?.FirstName != null && equityHolder?.LastName != null)
                return equityHolder.FirstName + " " + equityHolder.LastName;

            var entity = (from u in context.BS__EMS_USERS
                          from c in context.BS__EMS_CONTACT_INFO
                          where u.CONTACTINFOID == c.CONTACTINFOID
                                && u.USERID == userId
                          select new
                          {
                              c.FIRSTNAME,
                              c.LASTNAME
                          }).FirstOrDefault();
            if (entity != null)
                return entity.FIRSTNAME + " " + entity.LASTNAME;

            var entityUser = (from u in context.BS__EMS_USERS
                              where u.USERID == userId
                              select new
                              {
                                  u.LOGINID
                              }).FirstOrDefault();

            return entityUser != null ? entityUser.LOGINID : userId.ToString();
        }

        /// <summary>
        /// query user accounts
        /// </summary>
        /// <param name="pageSize"></param>
        /// <param name="page"></param>
        /// <param name="predicate"></param>
        /// <param name="sortColumn"></param>
        /// <param name="sortDescending"></param>
        /// <returns></returns>
        [Trace]
        private List<UserAccount> QueryUserAccounts(int pageSize, int page, Expression<Func<BS__EMS_COMPANY_ROLE_USER, bool>> predicate, string sortColumn = "UserId", bool sortDescending = false)
        {

            var users =
                context.BS__EMS_USERS.Where(
                    u =>
                        !context.BS__EMS_USER_ROLES.Where(r => new[] { 1m, 3m, 5m, 9m, 110m }.Contains(r.ROLEID))
                            .Any(r => r.USERID == u.USERID));

            //get user account details
            var userAccounts1 = from cru in context.BS__EMS_COMPANY_ROLE_USERS.AsExpandable().Where(predicate)
                                join u in users on cru.USERID equals u.USERID
                                join r in context.BS__EMS_ROLES on cru.ROLEID equals r.ROLEID
                                join s in context.BS__EMS_SECURITY_LEVELS on cru.SECURITYLEVEL equals s.SECURITYLEVEL
                                join ci in context.BS__EMS_CONTACT_INFO on u.CONTACTINFOID equals ci.CONTACTINFOID
                                join ual in context.EMS_USER_AT_LARGE on u.USERID equals ual.USERID into ul
                                from userAtLarge in ul.DefaultIfEmpty()
                                join eq in context.EMS_EQUITYHOLDERS on u.USERID equals eq.USERID into eq
                                from equityHolder in eq.DefaultIfEmpty()
                                select new
                                {
                                    UserId = u.USERID,
                                    UalUserId = userAtLarge == null ? 0 : userAtLarge.USERID,
                                    LoginId = u.LOGINID,
                                    CompanyId = cru.COMPANYID,
                                    FullName = "",
                                    FirstName = ci.FIRSTNAME,
                                    LastName = ci.LASTNAME,
                                    MiddleInitial = ci.MIDDLEINITIAL,
                                    LastLogin = u.LASTLOGIN,
                                    RoleName = r.ROLENAME,
                                    RoleId = cru.ROLEID,
                                    SSOEnabled = u.SSOENABLED,
                                    SecurityLevel = s.NAME,
                                    AccountDisabled = u.ACCOUNTDISABLED,
                                    AccountPermanentDisabled = u.ACCOUNTPERMANENTDISABLED,
                                    PasswordModifiedDate = u.PASSWORDMODIFIEDDATE,
                                    PasswordNeverExpires = u.PASSWORDNEVEREXPIRES,
                                    PasswordMustChange = u.PASSWORDMUSTCHANGE,
                                    PasswordRestrictedFlag = u.PASSWORDNEVEREXPIRES,
                                    EquityHolderCode = equityHolder.EQUITYHOLDERCODE,
                                };

            //get user account details
            var userAccounts2 = from cru in context.BS__EMS_COMPANY_ROLE_USERS.AsExpandable().Where(predicate)
                                join u in users on cru.USERID equals u.USERID
                                join r in context.BS__EMS_ROLES on cru.ROLEID equals r.ROLEID
                                join s in context.BS__EMS_SECURITY_LEVELS on cru.SECURITYLEVEL equals s.SECURITYLEVEL
                                join eq in context.EMS_EQUITYHOLDERS on new { A = u.USERID, B = cru.COMPANYID } equals
                                new { A = (decimal)eq.USERID, B = (decimal)eq.COMPANYID }
                                select new
                                {
                                    UserId = u.USERID,
                                    UalUserId = 0m,
                                    LoginId = u.LOGINID,
                                    CompanyId = cru.COMPANYID,
                                    FullName = OracleFunctions.F_EMS_EQUITYHOLDER_NAME(eq.EQUITYHOLDERID, "A", null, null),
                                    FirstName = "",
                                    LastName = "",
                                    MiddleInitial = "",
                                    LastLogin = u.LASTLOGIN,
                                    RoleName = r.ROLENAME,
                                    RoleId = cru.ROLEID,
                                    SSOEnabled = u.SSOENABLED,
                                    SecurityLevel = s.NAME,
                                    AccountDisabled = u.ACCOUNTDISABLED,
                                    AccountPermanentDisabled = u.ACCOUNTPERMANENTDISABLED,
                                    PasswordModifiedDate = u.PASSWORDMODIFIEDDATE,
                                    PasswordNeverExpires = u.PASSWORDNEVEREXPIRES,
                                    PasswordMustChange = u.PASSWORDMUSTCHANGE,
                                    PasswordRestrictedFlag = u.PASSWORDNEVEREXPIRES,
                                    EquityHolderCode = eq.EQUITYHOLDERCODE,
                                };

            var entities = userAccounts1.Concat(userAccounts2).Sort(sortColumn, sortDescending);
            //var entities = userAccounts1.Sort(sortColumn, sortDescending);

            var allUserAccounts = entities.Skip(pageSize * (page - 1)).Take(pageSize).ToList();

            //initialize list of user accounts
            var userAccounts = new List<UserAccount>();
            var translator = new UserAccountsYesNoTranslator();

            //iterate through the resultset 1 and add to the list
            foreach (var ua in allUserAccounts)
            {
                var userAccount = new UserAccount
                {
                    Id = ua.UserId.ToInt(),
                    UalUserId = ua.UalUserId,
                    LoginId = ua.UalUserId == 0 ? ua.LoginId : "******",
                    CompanyId = ua.CompanyId,
                    FullName = string.IsNullOrWhiteSpace(ua.FullName) ?
                        $"{ua.LastName}, {ua.FirstName}{(string.IsNullOrEmpty(ua.MiddleInitial) || string.IsNullOrWhiteSpace(ua.MiddleInitial.Trim()) ? string.Empty : $" {ua.MiddleInitial}.")}" :
                        ua.FullName,
                    LastLogin = ua.LastLogin,
                    RoleName = ua.RoleName,
                    RoleId = ua.RoleId,
                    SSOEnabled = translator.TranslateUserAccountsYesNo(ua.SSOEnabled),
                    SecurityLevel = ua.SecurityLevel,
                    AccountDisabled = translator.TranslateUserAccountsYesNo(ua.AccountDisabled),
                    AccountPermanentDisabled = translator.TranslateUserAccountsYesNo(ua.AccountPermanentDisabled),
                    PasswordModifiedDate = ua.PasswordModifiedDate,
                    PasswordNeverExpires = translator.TranslateUserAccountsYesNo(ua.PasswordNeverExpires),
                    PasswordMustChange = translator.TranslateUserAccountsYesNo(ua.PasswordMustChange),
                    PasswordRestrictedFlag = translator.TranslateUserAccountsYesNo(ua.PasswordRestrictedFlag),
                    EquityHolderCode = ua.EquityHolderCode,
                };

                userAccounts.Add(userAccount);
            }

            //return a list of user accounts
            return userAccounts;

        }

        /// <summary>
        /// parse sort column for seslect
        /// </summary>
        /// <param name="sortCol"></param>
        /// <returns></returns>
        [Trace]
        private string ParseUserAccountSortColumn(string sortCol)
        {
            if (sortCol == "name") return "FullName";
            if (sortCol == "equityholderCode") return "EquityHolderCode";
            if (sortCol == "displayLoginId") return "LoginId";
            if (sortCol == "password") return "UserId";
            if (sortCol == "roleName") return "RoleName";
            if (sortCol == "securityLevel") return "SecurityLevel";
            if (sortCol == "status") return "UserId";
            if (sortCol == "lastLogin") return "LastLogin";
            if (sortCol == "ssoEnabled") return "SSOEnabled";
            if (sortCol == "passwordMustChange") return "PasswordMustChange";
            if (sortCol == "accountDisabled") return "AccountDisabled";
            return "UserId";
        }

        /// <summary>
        /// build predicate
        /// </summary>
        /// <param name="filters"></param>
        /// <returns></returns>
        [Trace]
        private Expression<Func<BS__EMS_COMPANY_ROLE_USER, bool>> BuildUserAccountFilterPredicate(Dictionary<string, List<string>> filters)
        {
            var predicate = PredicateBuilder.True<BS__EMS_COMPANY_ROLE_USER>();
            var translator = new UserAccountsYesNoTranslator();

            if (filters.ContainsKey("name") && filters["name"].Count > 0)
            {
                var searchItem = filters["name"].FirstOrDefault()?.ToLower();

                var orPredicate = PredicateBuilder.False<BS__EMS_COMPANY_ROLE_USER>();

                orPredicate =
                    orPredicate.Or(
                        x =>
                            context.EMS_EQUITYHOLDERS.Where(a => x.USERID == a.USERID)
                                .Select(a => OracleFunctions.F_EMS_EQUITYHOLDER_NAME(a.EQUITYHOLDERID, "A", null, null))
                                .Any(a => a.ToLower().Contains(searchItem)));

                orPredicate =
                    orPredicate.Or(
                        x =>
                            (context.BS__EMS_USERS.Where(a => x.USERID == a.USERID)
                                .Join(context.BS__EMS_CONTACT_INFO, user => user.CONTACTINFOID,
                                    contact => contact.CONTACTINFOID,
                                    (user, contact) => new { contact.LASTNAME, contact.FIRSTNAME, contact.MIDDLEINITIAL }))
                            .Any(
                                a =>
                                    a.LASTNAME.ToLower().Contains(searchItem) ||
                                    a.FIRSTNAME.ToLower().Contains(searchItem) ||
                                    a.MIDDLEINITIAL.ToLower().Contains(searchItem)));

                predicate = predicate.And(orPredicate);
            }

            if (filters.ContainsKey("equityholderCode") && filters["equityholderCode"].Count > 0)
            {
                var searchItem = filters["equityholderCode"].FirstOrDefault()?.ToLower();
                predicate = predicate.And(x => context.EMS_EQUITYHOLDERS.Where(a => x.USERID == a.USERID).Select(a => a.EQUITYHOLDERCODE.ToLower()).Any(a => a.Contains(searchItem)));
            }

            if (filters.ContainsKey("displayLoginId") && filters["displayLoginId"].Count > 0)
            {
                var searchItem = filters["displayLoginId"].FirstOrDefault()?.ToLower();
                predicate = predicate.And(x => context.BS__EMS_USERS.Where(a => x.USERID == a.USERID).Select(a => a.LOGINID.ToLower()).Any(a => a.Contains(searchItem)));
            }

            if (filters.ContainsKey("password") && filters["password"].Count > 0)
            {
                predicate = predicate.And(x => context.BS__EMS_USERS.Where(a => x.USERID == a.USERID).Select(a => a.PASSWORD).Any(a => a == null));
            }

            if (filters.ContainsKey("roleName") && filters["roleName"].Count > 0)
            {
                var searchItem = filters["roleName"].FirstOrDefault()?.ToLower();
                predicate = predicate.And(x => context.BS__EMS_ROLES.Where(a => x.ROLEID == a.ROLEID).Select(a => a.ROLENAME).Any(a => a.ToLower().Contains(searchItem)));
            }

            if (filters.ContainsKey("securityLevel") && filters["securityLevel"].Count > 0)
            {
                var searchItem = filters["securityLevel"].FirstOrDefault()?.ToLower();
                predicate = predicate.And(x => x.BS__EMS_SECURITY_LEVEL.NAME.ToLower().Contains(searchItem));
            }

            if (filters.ContainsKey("status") && filters["status"].Count > 0)
            {
                var searchItems = filters["status"].ToList();
                var orPredicate = PredicateBuilder.False<BS__EMS_COMPANY_ROLE_USER>();
                foreach (var searchItem in searchItems)
                {
                    var item = searchItem.GetValueFromDescription<UserAccountStatus>();
                    switch (item)
                    {
                        case UserAccountStatus.Active:
                            orPredicate =
                                orPredicate.Or(
                                    x =>
                                        context.BS__EMS_USERS.Where(a => x.USERID == a.USERID)
                                            .Select(a => new { a.PASSWORDMUSTCHANGE, a.PASSWORDMODIFIEDDATE, a.ACCOUNTDISABLED, a.ACCOUNTPERMANENTDISABLED })
                                            .Any(a => a.PASSWORDMUSTCHANGE == "N" && a.PASSWORDMODIFIEDDATE != null && a.ACCOUNTDISABLED == "N" && a.ACCOUNTPERMANENTDISABLED == "N"));

                            break;
                        case UserAccountStatus.Locked:
                            orPredicate =
                                orPredicate.Or(
                                    x =>
                                        context.BS__EMS_USERS.Where(a => x.USERID == a.USERID)
                                            .Select(a => new { a.PASSWORDMUSTCHANGE, a.PASSWORDMODIFIEDDATE, a.ACCOUNTDISABLED, a.ACCOUNTPERMANENTDISABLED })
                                            .Any(a => a.ACCOUNTDISABLED == "Y" && a.ACCOUNTPERMANENTDISABLED == "N"));
                            break;

                        case UserAccountStatus.Disabled:
                            orPredicate =
                                orPredicate.Or(
                                    x =>
                                        context.BS__EMS_USERS.Where(a => x.USERID == a.USERID)
                                            .Any(a => a.ACCOUNTPERMANENTDISABLED == "Y"));
                            break;

                        case UserAccountStatus.Reset:
                            orPredicate =
                                orPredicate.Or(
                                    x =>
                                        context.BS__EMS_USERS.Where(a => x.USERID == a.USERID)
                                            .Select(a => new { a.PASSWORDMUSTCHANGE, a.PASSWORDNEVEREXPIRES, a.ACCOUNTDISABLED, a.ACCOUNTPERMANENTDISABLED })
                                            .Any(a => a.PASSWORDMUSTCHANGE == "Y" && a.PASSWORDNEVEREXPIRES == "N" && a.ACCOUNTDISABLED == "N" && a.ACCOUNTPERMANENTDISABLED == "N"));

                            break;
                        case UserAccountStatus.New:
                            orPredicate =
                                orPredicate.Or(
                                    x =>
                                        context.BS__EMS_USERS.Where(a => x.USERID == a.USERID)
                                            .Select(a => new { a.PASSWORDMUSTCHANGE, a.PASSWORDMODIFIEDDATE, a.ACCOUNTDISABLED, a.ACCOUNTPERMANENTDISABLED })
                                            .Any(a => a.PASSWORDMUSTCHANGE == "Y" && a.PASSWORDMODIFIEDDATE == null && a.ACCOUNTDISABLED == "N" && a.ACCOUNTPERMANENTDISABLED == "N"));
                            break;
                        default:
                            orPredicate = orPredicate.Or(x => true);
                            break;
                    }
                }
                predicate = predicate.And(orPredicate);
            }


            if (filters.ContainsKey("lastLogin") && filters["lastLogin"].Count == 2)
            {
                var startDate = string.IsNullOrEmpty(filters["lastLogin"][0]) ? new DateTime(1900, 1, 1) : filters["lastLogin"][0].ToDateTime().Date;
                var endDate = string.IsNullOrEmpty(filters["lastLogin"][1]) ? DateTime.Now.Date : filters["lastLogin"][1].ToDateTime().Date;

                predicate = predicate.And(x => context.BS__EMS_USERS.Where(a => x.USERID == a.USERID).Select(a => a.LASTLOGIN).Any(a => a >= startDate && a <= endDate));
            }

            if (filters.ContainsKey("ssoEnabled") && filters["ssoEnabled"].Count > 0)
            {
                var searchItems = filters["ssoEnabled"].ToList();
                var codes = new List<string>();
                foreach (var searchItem in searchItems)
                {
                    var item = searchItem.GetValueFromDescription<UserAccountsYesNo>();
                    var code = translator.TranslateUserAccountsYesNo(item);
                    codes.Add(code);
                }
                predicate = predicate.And(x => context.BS__EMS_USERS.Where(a => x.USERID == a.USERID).Select(a => a.SSOENABLED).Any(a => codes.Contains(a)));
            }

            if (filters.ContainsKey("passwordMustChange") && filters["passwordMustChange"].Count > 0)
            {
                var searchItems = filters["passwordMustChange"].ToList();
                var codes = new List<string>();
                foreach (var searchItem in searchItems)
                {
                    var item = searchItem.GetValueFromDescription<UserAccountsYesNo>();
                    var code = translator.TranslateUserAccountsYesNo(item);
                    codes.Add(code);
                }
                predicate = predicate.And(x => context.BS__EMS_USERS.Where(a => x.USERID == a.USERID).Select(a => a.PASSWORDMUSTCHANGE).Any(a => codes.Contains(a)));
            }

            if (filters.ContainsKey("accountDisabled") && filters["accountDisabled"].Count > 0)
            {
                var searchItems = filters["accountDisabled"].ToList();
                var codes = new List<string>();
                foreach (var searchItem in searchItems)
                {
                    var item = searchItem.GetValueFromDescription<UserAccountsYesNo>();
                    var code = translator.TranslateUserAccountsYesNo(item);
                    codes.Add(code);
                }
                predicate = predicate.And(x => context.BS__EMS_USERS.Where(a => x.USERID == a.USERID).Any(a => codes.Contains(a.ACCOUNTDISABLED) || codes.Contains(a.ACCOUNTPERMANENTDISABLED)));
            }


            return predicate;
        }


        /// <summary>
        /// save changes to user accounts
        /// </summary>
        /// <param name="userAccounts"></param>
        /// <param name="companyId"></param>
        /// <param name="lastModifiedUserId"></param>
        /// <returns></returns>
        [Trace]
        public ISaveResult UpdateUserAccounts(List<SimpleUserAccount> userAccounts, int companyId, int lastModifiedUserId)
        {
            //initizlise save result object
            var result = new SaveResult();

            //initialize translator
            var translator = new UserAccountsYesNoTranslator();

            //begin transaction
            using (var trans = context.Database.BeginTransaction())
            {
                try
                {
                    //for each user in user accounts list
                    userAccounts.ForEach(u =>
                    {
                        var user = context.BS__EMS_USERS.FirstOrDefault(a => a.USERID == u.Id);
                        //modify changes from the UI
                        if (user != null)
                        {
                            user.ACCOUNTDISABLED = translator.TranslateUserAccountsYesNo(u.AccountDisabled);
                            user.ACCOUNTPERMANENTDISABLED = translator.TranslateUserAccountsYesNo(u.AccountPermanentDisabled);
                            user.PASSWORDMUSTCHANGE = translator.TranslateUserAccountsYesNo(u.PasswordMustChange);
                            user.SSOENABLED = translator.TranslateUserAccountsYesNo(u.SSOEnabled);
                            user.LASTMODUSERID = lastModifiedUserId;
                            user.LASTMODDATETIME = DateTime.Now;
                        }
                    });

                    //save changes
                    result.RecordsChanged += context.SaveChanges();
                    trans.Commit();
                }
                catch (Exception ex)
                {
                    //catch and log exception
                    log.Error(ex, "Failed to make changes to user accounts");
                    result.Errors.Add("Database error during save operation.");
#if DEBUG
                    result.Errors.Add(ex.Message);
#endif
                    //rollback transaction
                    trans.Rollback();
                }
            }

            //return results
            return result;
        }

        /// <summary>
        /// get user account target
        /// </summary>
        /// <param name="comapnyId"></param>
        /// <returns></returns>
        [Trace]
        public UserAccountOptions GetUserAccountOptions(int comapnyId)
        {
            //get options for user accounts
            var options = new UserAccountOptions
            {
                NotificationTarget = GetNotificationTarget()//,
                                                            //StatusFilter = GetStatusFilter()
            };

            //return options
            return options;
        }

        /// <summary>
        /// Checks is Salesforce SAML SSO enabled
        /// </summary>
        /// <param name="userId"></param>
        /// <returns>True if Salesforce SSO enable or false if NetSuite SSO enable.</returns>
        [Trace]
        public bool IsSalesforceSamlSSOEnabled(int userId)
        {
            return context.BS__EMS_USERS.FirstOrDefault(x => x.USERID == userId)?.SUPPORTCASEPROVIDER == "S";
        }

        /// <summary>
        /// send notification
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="filterUserIds"></param>
        /// <param name="companyId"></param>
        /// <param name="fromEmailAddress"></param>
        /// <param name="subject"></param>
        /// <param name="emailBody"></param>
        /// <param name="targetGroup"></param>
        /// <returns></returns>
        [Trace]
        public ISaveResult SendNotification(
            List<int> filterUserIds,
            int companyId,
            string fromEmailAddress,
            string subject,
            string emailBody,
            string targetGroup,
            string currentUrl
        )
        {
            var result = new SaveResult();

            var status = "SUCCCESS";

            if (targetGroup.Equals("S"))
            {
                if (filterUserIds.Any())
                {
                    filterUserIds.ForEach(userId =>
                    {
                        //get users for user id and company id
                        var user =
                            context.BS__EMS_USERS.Where(a => a.USERID == userId)
                                .Join(context.EMS_EQUITYHOLDERS.Where(a => a.COMPANYID == companyId), u => u.USERID,
                                    e => e.USERID, (u, e) => new
                                    {
                                        FirstName = e.FIRSTNAME,
                                        LastName = e.LASTNAME,
                                        LoginId = u.LOGINID,
                                        Password = u.PASSWORD,
                                        Email = e.EMAILADDRESS
                                    }).ToList();


                        if (user.Any())
                        {
                            user.ForEach(u =>
                            {
                                //initiate email body
                                var newBody = emailBody;

                                //replace first name
                                newBody = newBody.IndexOf("[[firstname]]", StringComparison.Ordinal) > -1
                                    ? newBody.Replace("[[firstname]]", u.FirstName)
                                    : newBody;

                                //replace login Id
                                newBody = newBody.IndexOf("[[loginid]]", StringComparison.Ordinal) > -1
                                    ? newBody.Replace("[[loginid]]", u.LoginId)
                                    : newBody;

                                //replace password
                                newBody = newBody.IndexOf("[[resetPasswordLink]]", StringComparison.Ordinal) > -1
                                    ? newBody.Replace("[[resetPasswordLink]]",
                                    GenerateAccountResetPasswordHyperlink(currentUrl, u.LoginId))
                                    : newBody;

                                //send email
                                status = _workflowRepository.SendEmail(u.Email, fromEmailAddress, subject, newBody, newBody,
                                    null, 1, companyId, null, null);

                                //check status
                                if (!status.Equals("SUCCCESS"))
                                {
                                    result.AddError(status);
                                }
                                else
                                {
                                    result.RecordsChanged += 1;
                                }

                            });
                        }
                    });
                }
            }
            else
            {
                //if target group is other than selected user then send notification
                status = _workflowRepository.SendLoginPasswordNotification(fromEmailAddress, subject, emailBody,
                    targetGroup, companyId);

                //check status
                if (!status.Equals("SUCCCESS"))
                {
                    result.AddError(status);
                }
                else
                {
                    result.RecordsChanged += 1;
                }
            }

            //return result
            return result;
        }


        #region proxy participant search for login screen
        /// <summary>
        /// get a list of equityholder for broker csr role
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="proxyCompanyId"></param>
        /// <param name="userId"></param>
        /// <param name="searchTerm"></param>
        /// <param name="limit"></param>
        /// <returns></returns>
        [Trace]
        public List<EquityHolder> GetAvailableProxyEquityHoldersByBroker(int companyId, int proxyCompanyId, int userId, string searchTerm, int limit)
        {

            var searchText = searchTerm.ToLower();

            var equityholders = from e in context.EMS_EQUITYHOLDERS
                                from d in context.EMS_EQUITYHOLDER_DATA
                                from cb in context.EMS_COMPANY_BROKERS
                                from cr in context.EMS_COMP_BROKER_REL_SETTINGS
                                where cb.BROKERID == companyId
                                      && cb.COMPANYID == proxyCompanyId
                                      && cb.COMPANYID == e.COMPANYID
                                      && cb.COMPANYBROKERID == cr.COMPANYBROKERID
                                      && cr.DEFAULTBROKER == "Y"
                                      && e.EQUITYHOLDERID == d.EQUITYHOLDERID
                                      && cr.BROKERPARTICIPANTGROUPID == (d.SECTION16INSIDER == "N" ? 1 : 2)
                                      && !context.EMS_PARTICIPANT_ADVISORS.Any(x => x.EQUITYHOLDERID == e.EQUITYHOLDERID)
                                      && d.ASOFDATE == e.EMS_EQUITYHOLDER_DATA
                                          .Where(x => x.ASOFDATE <= DateTime.Now && x.EQUITYHOLDERID == e.EQUITYHOLDERID)
                                          .Max(x => x.ASOFDATE)
                                select e.EQUITYHOLDERID;

            var advisors = userId != 0
                ? from advisor in context.EMS_PARTICIPANT_ADVISORS
                  join e in context.EMS_EQUITYHOLDERS on advisor.EQUITYHOLDERID equals e.EQUITYHOLDERID
                  where e.COMPANYID == proxyCompanyId
                        && advisor.ADVISORID == userId
                  select e.EQUITYHOLDERID
                : from advisor in context.EMS_PARTICIPANT_ADVISORS
                  join e in context.EMS_EQUITYHOLDERS on advisor.EQUITYHOLDERID equals e.EQUITYHOLDERID
                  where advisor.BROKERID == companyId
                  select e.EQUITYHOLDERID;

            var combinedlist = equityholders.Concat(advisors);

            var finalResult = from c in combinedlist
                              join eq in context.EMS_EQUITYHOLDERS on new { A = c } equals new { A = eq.EQUITYHOLDERID }
                              where eq.COMPANYID == proxyCompanyId && (eq.LASTNAME.ToLower().Contains(searchText) ||
                                                                       eq.FIRSTNAME.ToLower().Contains(searchText) ||
                                                                       eq.EQUITYHOLDERCODE.ToLower().Contains(searchText) ||
                                                                       eq.OWNERNAME.ToLower().Contains(searchText))
                              select new
                              {
                                  FirstName = eq.FIRSTNAME ?? " ",
                                  LastName = eq.LASTNAME ?? " ",
                                  EqhCode = eq.EQUITYHOLDERCODE ?? " ",
                                  Id = eq.EQUITYHOLDERID
                              };

            var filteredEntities = finalResult.OrderBy(a => a.LastName).ThenBy(a => a.FirstName).ThenBy(a => a.EqhCode).ToList();


            var mappedEntities = new List<EquityHolder>();
            //mapping back to empty string because of issue mentioned earlier. 
            foreach (var entity in filteredEntities)
            {
                var eqh = new EquityHolder();
                eqh.Id = entity.Id.ToInt();
                eqh.FirstName = entity.FirstName == " " ? "" : entity.FirstName;
                eqh.LastName = entity.LastName == " " ? "" : entity.LastName;
                eqh.EquityHolderCode = entity.EqhCode == " " ? "" : entity.EqhCode;
                mappedEntities.Add(eqh);
            }
            return mappedEntities;
        }

        /// <summary>
        /// get participant for csr role
        /// </summary>
        /// <param name="proxyCompanyId"></param>
        /// <param name="searchTerm"></param>
        /// <param name="limit"></param>
        /// <returns></returns>
        [Trace]
        public List<EquityHolder> GetAvailableProxyEquityHoldersByCompany(int proxyCompanyId, string searchTerm, int limit)
        {
            var searchText = searchTerm.ToLower();

            var matches = context.EMS_EQUITYHOLDERS.Where(x => x.COMPANYID == proxyCompanyId).Where(x =>
                x.LASTNAME.ToLower().Contains(searchText) || x.FIRSTNAME.ToLower().Contains(searchText) ||
                x.EQUITYHOLDERCODE.ToLower().Contains(searchText) || x.OWNERNAME.ToLower().Contains(searchText)).Select(
                e => new
                {
                    FirstName = e.FIRSTNAME ?? " ",
                    LastName = e.LASTNAME ?? " ",
                    EqhCode = e.EQUITYHOLDERCODE ?? " ",
                    Id = e.EQUITYHOLDERID
                });

            var filteredEntities = matches.OrderBy(a => a.LastName).ThenBy(a => a.FirstName).ThenBy(a => a.EqhCode).ToList();

            var mappedEntities = new List<EquityHolder>();
            foreach (var entity in filteredEntities)
            {
                var eqh = new EquityHolder();
                eqh.Id = entity.Id.ToInt();
                eqh.FirstName = entity.FirstName == " " ? "" : entity.FirstName;
                eqh.LastName = entity.LastName == " " ? "" : entity.LastName;
                eqh.EquityHolderCode = entity.EqhCode == " " ? "" : entity.EqhCode;
                mappedEntities.Add(eqh);
            }
            return mappedEntities;
        }
        #endregion proxy participant search for login screen


        /// <summary>
        /// get notificaton target for drop down
        /// </summary>
        /// <returns></returns>
        [Trace]
        private Dictionary<string, string> GetNotificationTarget()
        {
            var data = new Dictionary<string, string>
            {
                {"R", "Reset Accounts"},
                {"N", "New Accounts"},
                {"B", "Both New and Reset Accounts"},
                {"S", "Selected Users"}
            };
            return data;
        }

        /// <summary>
        /// get status filter for drop down
        /// </summary>
        /// <returns></returns>
        [Trace]
        private Dictionary<string, string> GetStatusFilter()
        {
            var data = new Dictionary<string, string>
            {
                {"Active", "Active"},
                {"Locked", "Locked"},
                {"New", "New"},
                {"Reset", "Reset"}
            };
            return data;
        }


        #endregion User account Details

        [Trace]
        private SSOLocationType DecodeLocationType(string location)
        {
            switch (location)
            {
                case "ATTRIBUTE":
                    return SSOLocationType.SAMLAttribute;
                case "ISSUER":
                    return SSOLocationType.SAMLIssuer;
                case "SUBJECT":
                    return SSOLocationType.SAMLSubject;
                default:
                    return SSOLocationType.Unknown;
            }
        }

        [Trace]
        private SSOImplementationType DecodeImplementationType(string implementation)
        {
            switch (implementation)
            {
                case "SAML":
                    return SSOImplementationType.SAML;
                case "STOCKCROSS":
                    return SSOImplementationType.StockCross;
                default:
                    return SSOImplementationType.Unknown;
            }
        }

        [Trace]
        private SSOEncryptionMethodType DecodeEncryptionType(string encryption)
        {
            switch (encryption)
            {
                case "X509":
                    return SSOEncryptionMethodType.X509;
                case "BLOWFISH":
                    return SSOEncryptionMethodType.Blowfish;
                default:
                    return SSOEncryptionMethodType.Unknown;
            }
        }

        [Trace]
        private SSOFederationMapFieldType DecodeFederationMapFieldType(string federation)
        {
            switch (federation)
            {
                case "EQUITYHOLDERCODE":
                    return SSOFederationMapFieldType.EquityholderCode;
                case "ACCOUNTNUMBER":
                    return SSOFederationMapFieldType.ParticipantsBrokerAccountNumber;
                case "LOGINID":
                    return SSOFederationMapFieldType.LoginID;
                default:
                    return SSOFederationMapFieldType.Unknown;
            }
        }

        [Trace]
        private SSOProvider HydrateProvider(EMS_SSO_PROVIDER providerDetails)
        {
            var provider = new SSOProvider();
            provider.Issuer = providerDetails.UNIQUENAMEIDENTIFIER;
            provider.IsSSOEnabled = providerDetails.ISENABLED == "Y";
            provider.IsPrivateProvider = providerDetails.ISPRIVATEPROVIDERFLAG == "Y";
            provider.PrivateCertID = (providerDetails.PRIVATECERTID ?? 0).ToInt();
            provider.AuthFailURL = providerDetails.AUTHFAILURL;

            provider.UserLocation = DecodeLocationType(providerDetails.LOCATIONOFUSER.ToUpper());
            provider.CompanyLocation = DecodeLocationType(providerDetails.LOCATIONOFCOMPANY.ToUpper());
            provider.EncryptionMethodType = DecodeEncryptionType(providerDetails.ENCRYPTIONMETHOD.ToUpper());
            provider.ImplementationType = DecodeImplementationType(providerDetails.IMPLEMENTATION.ToUpper());
            string federation = providerDetails.FEDERATIONIDEASIFIELD ?? "";
            provider.FederationMapFieldType = DecodeFederationMapFieldType(federation.ToUpper());

            provider.SecondsUntilTokenExpiration = providerDetails.SECONDSUNTILTOKENEXPIRES ?? 0;
            provider.CertificateString = providerDetails.CERTIFICATE;
            provider.CompanyId = providerDetails.COMPANYID.ToInt();
            provider.AttributeNameContainingCompany = providerDetails.COMPANYATTRIBUTENAME;
            provider.AttributeNameContainingRole = providerDetails.ROLEATTRIBUTENAME;
            provider.AttributeNameContainingUser = providerDetails.USERATTRIBUTENAME;

            provider.IdentityProviderUrl = providerDetails.IDENTITYPROVIDERURL;
            provider.SessionEndUrl = providerDetails.SESSIONENDURL;

            return provider;
        }

        [Trace]
        private bool SetPassword(BS__EMS_USER user, string password)
        {
            var p1 = new OracleParameter("password", password);
            var p2 = new OracleParameter("loginid", user.LOGINID.ToUpper());
            var parameters = new object[] { p1, p2 };
            var result = context.Database.ExecuteSqlCommand("UPDATE BS__EMS_USER SET PASSWORD = CRYPT(:password) WHERE UPPER(LOGINID) = :loginid", parameters);
            if (result > 0) return true;

            return false;
        }

        [Trace]
        private List<Role> GetRolesByIds(List<decimal> ids)
        {
            var roles = new List<Role>();
            var entities = context.BS__EMS_ROLES.Where(x => ids.Contains(x.ROLEID) && x.ACTIVE == "Y").ToList();
            foreach (var entity in entities)
            {
                var role = MapFromEntity(entity);
                roles.Add(role);
            }
            return roles;
        }

        [Trace]
        private Role MapFromEntity(BS__EMS_ROLE entity)
        {
            return entity == null
                ? new Role(this)
                : new Role(this)
                {
                    Active = "Y".Equals(entity.ACTIVE, StringComparison.OrdinalIgnoreCase),
                    CompanyRequired = "Y".Equals(entity.COMPANYREQUIRED, StringComparison.OrdinalIgnoreCase),
                    Id = entity.ROLEID.ToInt(),
                    ParentRoleId = (entity.PARENTROLEID ?? 0).ToInt(),
                    ProxyCompanyRequired = "Y".Equals(entity.PROXYCOMPANYREQUIRED, StringComparison.OrdinalIgnoreCase),
                    ProxyEquityHolderRequired = "Y".Equals(entity.PROXYEQUITYHOLDERIDREQUIRED, StringComparison.OrdinalIgnoreCase),
                    Name = entity.ROLENAME,
                    StandardRole = "Y".Equals(entity.STANDARDROLE, StringComparison.OrdinalIgnoreCase)
                };
        }

        [Trace]
        public bool IsUserSA(int userId)
        {
            bool isUserSA = false;
            var result =
                context.Database.SqlQuery<int>(
                    "SELECT count(*) FROM bs__ems_user_role ur WHERE Userid=:userid AND ur.roleid=1", userId);
            var count = result.FirstOrDefault();
            if (count > 0)
            {
                isUserSA = true;
            }

            return isUserSA;
        }

        [Trace]
        public bool IsCapTableAnalyticsEnabled(int userId)
        {
            return context.BS__EMS_USERS.Where(o => o.USERID == userId)
                .Select(o => o.ENABLECAPTABLEANALYTICS == "Y").FirstOrDefault();
        }

        [Trace]
        public static string LogSsoParamName(System.Reflection.MethodInfo method, int index)
        {
            string retVal = string.Empty;
            if (method != null && method.GetParameters().Length > index)
                retVal = method.GetParameters()[index].Name;
            return retVal;
        }

        [Trace]
        public void LogSsoUpdate(
                       int ID,
                       String Provider = "",
                       int? ProviderID = null,
                       int? CompanyID = null,
                       int? EquityHolderID = null,
                       String PostSAML = null,
                       String LoginID = null,
                       String FedMap = null,
                       String CertificateAssertion = null,
                       String CertificateResponse = null,
                       String CertificateEncrypt = null,
                       String AttributeCompany = null,
                       String AttributeRole = null,
                       String AttributeParticipant = null,
                       Boolean? AssertionSigned = null,
                       Boolean? ResponseSigned = null,
                       Boolean? AssertionVerified = null,
                       Boolean? ResponseVerified = null,
                       Boolean? AssertionEncrypted = null,
                       Boolean? PostSuccess = null
                       )
        {
            try
            {
                log.ForContext("SsoLogValues", new { ProviderID, EquityHolderID, AttributeCompany, AttributeRole, AttributeParticipant, AssertionSigned, ResponseSigned, AssertionVerified, ResponseVerified, AssertionEncrypted }, true)
                    .Debug("SSO update: ID = {SsoLogId}, Provider = {Provider}, CompanyID = {CompanyId}, PostSuccess = {PostSuccess}", ID, Provider, CompanyID, PostSuccess);

                if (ID < 1) return;
                string strSQL = string.Empty;
                var objParams = new object[0];
                var parameters = new List<OracleParameter>();

                // Lets add this to a dictionary so value can be used when we need the ":" (colon)
                System.Reflection.MethodInfo methodInfo = GetType().GetMethod("LogSsoUpdate");
                if (logSsoBindings.Count < 1)
                {
                    int i = 0;
                    string sParam = string.Empty;
                    while ((sParam = LogSsoParamName(methodInfo, i++)) != string.Empty)
                    {
                        if (!logSsoBindings.ContainsKey(sParam))
                            logSsoBindings.Add(sParam, string.Format("IN{0} => :{1}", sParam, sParam));
                    }
                }

                // Is our dictionary ready to deliver the colons? 
                if (logSsoBindings.Count > 0)
                {

                    string strParam = string.Format("{0}", logSsoBindings["ID"]);
                    parameters.Add(new OracleParameter { ParameterName = "ID", Value = ID });
                    if (!string.IsNullOrWhiteSpace(Provider)) { strParam = string.Format("{0}, {1}", strParam, logSsoBindings["Provider"]); parameters.Add(new OracleParameter { ParameterName = "Provider", Value = Provider }); }
                    if (ProviderID.HasValue) { strParam = string.Format("{0}, {1}", strParam, logSsoBindings["ProviderID"]); parameters.Add(new OracleParameter { ParameterName = "ProviderID", Value = ProviderID }); }
                    if (CompanyID.HasValue) { strParam = string.Format("{0}, {1}", strParam, logSsoBindings["CompanyID"]); parameters.Add(new OracleParameter { ParameterName = "CompanyID", Value = CompanyID }); }
                    if (EquityHolderID.HasValue) { strParam = string.Format("{0}, {1}", strParam, logSsoBindings["EquityHolderID"]); parameters.Add(new OracleParameter { ParameterName = "EquityHolderID", Value = EquityHolderID }); }
                    if (!string.IsNullOrWhiteSpace(PostSAML)) { strParam = string.Format("{0}, {1}", strParam, logSsoBindings["PostSAML"]); parameters.Add(new OracleParameter { ParameterName = "PostSAML", Value = PostSAML }); }
                    if (!string.IsNullOrWhiteSpace(LoginID)) { strParam = string.Format("{0}, {1}", strParam, logSsoBindings["LoginID"]); parameters.Add(new OracleParameter { ParameterName = "LoginID", Value = LoginID }); }
                    if (!string.IsNullOrWhiteSpace(FedMap)) { strParam = string.Format("{0}, {1}", strParam, logSsoBindings["FedMap"]); parameters.Add(new OracleParameter { ParameterName = "FedMap", Value = FedMap }); }
                    if (!string.IsNullOrWhiteSpace(CertificateAssertion)) { strParam = string.Format("{0}, {1}", strParam, logSsoBindings["CertificateAssertion"]); parameters.Add(new OracleParameter { ParameterName = "CertificateAssertion", Value = CertificateAssertion }); }
                    if (!string.IsNullOrWhiteSpace(CertificateResponse)) { strParam = string.Format("{0}, {1}", strParam, logSsoBindings["CertificateResponse"]); parameters.Add(new OracleParameter { ParameterName = "CertificateResponse", Value = CertificateResponse }); }
                    if (!string.IsNullOrWhiteSpace(CertificateEncrypt)) { strParam = string.Format("{0}, {1}", strParam, logSsoBindings["CertificateEncrypt"]); parameters.Add(new OracleParameter { ParameterName = "CertificateEncrypt", Value = CertificateEncrypt }); }
                    if (!string.IsNullOrWhiteSpace(AttributeCompany)) { strParam = string.Format("{0}, {1}", strParam, logSsoBindings["AttributeCompany"]); parameters.Add(new OracleParameter { ParameterName = "AttributeCompany", Value = AttributeCompany }); }
                    if (!string.IsNullOrWhiteSpace(AttributeRole)) { strParam = string.Format("{0}, {1}", strParam, logSsoBindings["AttributeRole"]); parameters.Add(new OracleParameter { ParameterName = "AttributeRole", Value = AttributeRole }); }
                    if (!string.IsNullOrWhiteSpace(AttributeParticipant)) { strParam = string.Format("{0}, {1}", strParam, logSsoBindings["AttributeParticipant"]); parameters.Add(new OracleParameter { ParameterName = "AttributeParticipant", Value = AttributeParticipant }); }
                    if (AssertionSigned.HasValue) { strParam = string.Format("{0}, {1}", strParam, logSsoBindings["AssertionSigned"]); parameters.Add(new OracleParameter { ParameterName = "AssertionSigned", Value = (AssertionSigned == true ? 1 : 0) }); }
                    if (ResponseSigned.HasValue) { strParam = string.Format("{0}, {1}", strParam, logSsoBindings["ResponseSigned"]); parameters.Add(new OracleParameter { ParameterName = "ResponseSigned", Value = (ResponseSigned == true ? 1 : 0) }); }
                    if (AssertionVerified.HasValue) { strParam = string.Format("{0}, {1}", strParam, logSsoBindings["AssertionVerified"]); parameters.Add(new OracleParameter { ParameterName = "AssertionVerified", Value = (AssertionVerified == true ? 1 : 0) }); }
                    if (ResponseVerified.HasValue) { strParam = string.Format("{0}, {1}", strParam, logSsoBindings["ResponseVerified"]); parameters.Add(new OracleParameter { ParameterName = "ResponseVerified", Value = (ResponseVerified == true ? 1 : 0) }); }
                    if (AssertionEncrypted.HasValue) { strParam = string.Format("{0}, {1}", strParam, logSsoBindings["AssertionEncrypted"]); parameters.Add(new OracleParameter { ParameterName = "AssertionEncrypted", Value = (AssertionEncrypted == true ? 1 : 0) }); }
                    if (PostSuccess.HasValue) { strParam = string.Format("{0}, {1}", strParam, logSsoBindings["PostSuccess"]); parameters.Add(new OracleParameter { ParameterName = "PostSuccess", Value = (PostSuccess == true ? 1 : 0) }); }
                    strSQL = string.Format("begin pkg_ems_sso.log_update({0}); end;", strParam);
                    //objParams = new object[] { parameters.ToArray<OracleParameter>() };
                    objParams = (object[])parameters.ToArray<OracleParameter>();
                    context.Database.ExecuteSqlCommand(strSQL, objParams);
                }
            }
            catch (Exception ex)
            {
                log.Error(ex, "Error in {MethodName}: {ExceptionMessage}", nameof(LogSsoUpdate), ex.Message);
            }

            //var sql = "pkg_ems_sso.log_update(logentry, message) values(:inLogEntry, :inMessage)";
            //var p1 = new OracleParameter { ParameterName = "inLogEntry", Value = DateTime.Now };
            //var p2 = new OracleParameter { ParameterName = "inMessage", Value = $"{sessionIdentifier} - Log - {message}" };
            //var parameters = new object[] { p1, p2 };
            //context.Database.ExecuteSqlCommand(sql, parameters);
        }

        [Trace]
        public ISaveResult ResetPassword(string loginId, string resetPasswordToken, string newPassword)
        {
            var result = new SaveResult();
            var user = GetUserByLoginId(loginId).First();

            // Made intentioanlly; To prevent token brutforce;
            if (user.RESETPASSWORDKEY != resetPasswordToken)
            {
                log.Error($"Reset password attempt with wrong token; LoginId: {loginId}; Token: {resetPasswordToken}");
                return result;
            }

            var resetResult = ChnageUserPassword(newPassword, user);
            user.RESETPASSWORDKEY = null;
            user.RESETPASSWORDKEYGENERATEDATE = null;

            context.SaveChanges();
            return resetResult;
        }

        [Trace]
        public async Task<bool> CheckForMultipleCompanyAccess(int userId, int roleId)
        {
            var result =
                await context.BS__EMS_COMPANY_ROLE_USERS
                    .Where(
                        x =>
                            x.ROLEID == roleId && x.USERID == userId &&
                            x.BS__EMS_COMPANY_ROLE.BS__EMS_COMPANY.CLIENTCOMPANYID != null)
                    .OrderBy(x => x.USERID).Skip(1).AnyAsync();

            return result;
        }

        [Trace]
        private IQueryable<BS__EMS_USER> GetUserByLoginId(string loginId)
        {
            return context.BS__EMS_USERS.Where(u => u.LOGINID.ToLower() == loginId.ToLower());
        }

        [Trace]
        private string GenerateAccountResetPasswordUrl(string currentUrl, string loginId)
        {
            var token = GenerateAccountResetPasswordToken(loginId);
            return string.Format(ResetPasswordLink, currentUrl, token);
        }

        [Trace]
        private string GenerateAccountResetPasswordHyperlink(string currentUrl, string loginId)
        {
            var newPasswordLink = GenerateAccountResetPasswordUrl(currentUrl, loginId);
            return $"<a href=\"{newPasswordLink}\">{newPasswordLink}</a>";
        }

        [Trace]
        private string GenerateAccountLoginUrl(string currentUrl)
        {
            return string.Format(LoginLink, currentUrl);
        }

        [Trace]
        private string GenerateAccountResetPasswordToken(string loginId)
        {
            var token = string.Empty;

            using (RandomNumberGenerator rng = RandomNumberGenerator.Create())
            {
                // 46 bytes = string of 64 character length
                byte[] tokenData = new byte[46];
                rng.GetBytes(tokenData);

                token = Convert.ToBase64String(tokenData);
            }

            var user = GetUserByLoginId(loginId).First();
            user.RESETPASSWORDKEY = token;
            user.RESETPASSWORDKEYGENERATEDATE = DateTime.UtcNow;
            context.SaveChanges();

            return token;
        }

        [Trace]
        private ISaveResult ChnageUserPassword(string newPassword, BS__EMS_USER user)
        {
            var result = new SaveResult();

            var success = SetPassword(user, newPassword);
            if (!success)
            {
                result.Errors.Add(PasswordResetResult.NotFound);
                return result;
            }

            user.PASSWORDMUSTCHANGE = "N";
            user.PASSWORDMODIFIEDDATE = DateTime.Now;

            // update the password history. max rememberance is 24 passwords
            int maxPasswords = 24;
            var loginId = user.LOGINID.ToUpper();
            context.Database.ExecuteSqlCommand(
                "INSERT INTO BS__EMS_USER_PASSWORDS (USERID, PASSWORDDATE, PASSWORD) VALUES ( (SELECT USERID FROM BS__EMS_USER WHERE UPPER(LOGINID) = :LOGINID), SYSDATE, CRYPT(:NEWPASSWORD))",
                loginId,
                newPassword
            );

            context.Database.ExecuteSqlCommand(
                "DELETE FROM BS__EMS_USER_PASSWORDS WHERE (USERID, PASSWORDDATE) NOT IN (SELECT USERID, PASSWORDDATE FROM (SELECT * FROM BS__EMS_USER_PASSWORDS WHERE USERID = (SELECT USERID FROM BS__EMS_USER WHERE UPPER(LOGINID) = :LOGINID) ORDER BY PASSWORDDATE DESC) WHERE ROWNUM <= :ROWNUMBER) AND USERID = (SELECT USERID FROM BS__EMS_USER WHERE UPPER(LOGINID) = :LOGINID) ",
                loginId,
                maxPasswords
            );

            return result;
        }
        /*
Public Sub LogUpdate(
ID As Integer,
Optional ByVal Provider As String = "",
Optional ByVal ProviderID As Nullable(Of Integer) = CType(Nothing, Integer?),
Optional ByVal CompanyID As Nullable(Of Integer) = CType(Nothing, Integer?),
Optional ByVal EquityHolderID As Nullable(Of Integer) = CType(Nothing, Integer?),
Optional ByVal PostSAML As String = "",
Optional ByVal LoginID As String = "",
Optional ByVal FedMap As String = "",
Optional ByVal CertificateSignature As String = "",
Optional ByVal CertificateResponse As String = "",
Optional ByVal CertificateEncrypt As String = "",
Optional ByVal AttributeCompany As String = "",
Optional ByVal AttributeRole As String = "",
Optional ByVal AttributeParticipant As String = "",
Optional ByVal AssertionSigned As Nullable(Of Boolean) = CType(Nothing, Boolean?),
Optional ByVal ResponseSigned As Nullable(Of Boolean) = CType(Nothing, Boolean?),
Optional ByVal AssertionVerified As Nullable(Of Boolean) = CType(Nothing, Boolean?),
Optional ByVal ResponseVerified As Nullable(Of Boolean) = CType(Nothing, Boolean?),
Optional ByVal AssertionEncrypted As Nullable(Of Boolean) = CType(Nothing, Boolean?),
Optional ByVal PostSuccess As Nullable(Of Boolean) = CType(Nothing, Boolean?)
)

Try
DBCmd.CommandType = CommandType.StoredProcedure
DBCmd.CommandText = "pkg_ems_sso.log_update"
DBCmd.Parameters.Clear()
DBCmd.Parameters.Add("INID", OracleType.Number).Value = ID
If (Not String.IsNullOrEmpty(Provider)) Then DBCmd.Parameters.Add("INProvider", OracleType.VarChar, 4000).Value = Provider
If (ProviderID.HasValue) Then DBCmd.Parameters.Add("INProviderID", OracleType.Number).Value = ProviderID
If (CompanyID.HasValue) Then DBCmd.Parameters.Add("INCompanyID", OracleType.Number).Value = CompanyID
If (EquityHolderID.HasValue) Then DBCmd.Parameters.Add("INEquityHolderID", OracleType.Number).Value = EquityHolderID
If (Not String.IsNullOrEmpty(PostSAML)) Then DBCmd.Parameters.Add("INPostSAML", OracleType.Clob).Value = PostSAML
If (Not String.IsNullOrEmpty(LoginID)) Then DBCmd.Parameters.Add("INLoginID", OracleType.VarChar, 50).Value = LoginID
If (Not String.IsNullOrEmpty(FedMap)) Then DBCmd.Parameters.Add("INFedMap", OracleType.VarChar, 2000).Value = FedMap

If (Not String.IsNullOrEmpty(CertificateSignature)) Then DBCmd.Parameters.Add("INCertificateSignature", OracleType.Clob).Value = CertificateSignature
If (Not String.IsNullOrEmpty(CertificateResponse)) Then DBCmd.Parameters.Add("INCertificateResponse", OracleType.Clob).Value = CertificateResponse
If (Not String.IsNullOrEmpty(CertificateEncrypt)) Then DBCmd.Parameters.Add("INCertificateEncrypt", OracleType.Clob).Value = CertificateEncrypt

If (Not String.IsNullOrEmpty(AttributeCompany)) Then DBCmd.Parameters.Add("INAttributeCompany", OracleType.VarChar, 200).Value = AttributeCompany
If (Not String.IsNullOrEmpty(AttributeRole)) Then DBCmd.Parameters.Add("INAttributeRole", OracleType.VarChar, 200).Value = AttributeRole
If (Not String.IsNullOrEmpty(AttributeParticipant)) Then DBCmd.Parameters.Add("INAttributeParticipant", OracleType.VarChar, 200).Value = AttributeParticipant

If (AssertionSigned.HasValue) Then DBCmd.Parameters.Add("INAssertionSigned", OracleType.Number).Value = IIf(CType(AssertionSigned, Boolean) = True, 1, 0)
If (ResponseSigned.HasValue) Then DBCmd.Parameters.Add("INResponseSigned", OracleType.Number).Value = IIf(CType(ResponseSigned, Boolean) = True, 1, 0)
If (AssertionVerified.HasValue) Then DBCmd.Parameters.Add("INAssertionVerified", OracleType.Number).Value = IIf(CType(AssertionVerified, Boolean) = True, 1, 0)
If (ResponseVerified.HasValue) Then DBCmd.Parameters.Add("INResponseVerified", OracleType.Number).Value = IIf(CType(ResponseVerified, Boolean) = True, 1, 0)
If (AssertionEncrypted.HasValue) Then DBCmd.Parameters.Add("INAssertionEncrypted", OracleType.Number).Value = IIf(CType(AssertionEncrypted, Boolean) = True, 1, 0)

If (PostSuccess.HasValue) Then DBCmd.Parameters.Add("INPostSuccess", OracleType.Number).Value = IIf(CType(PostSuccess, Boolean) = True, 1, 0)

' Save ID for Log Entry Updates via PKG_EMS_SSO.LOG_UPDATE
DBCmd.ExecuteNonQuery()
DBCmd.CommandType = CommandType.Text
Catch ex As Exception
End Try
End Sub
*/

    }
}
