using AutoMapper;
using Certent.EM.Logging;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.Enums;
using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Features.Interface;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Validation;
using EM.BusinessLogic.Users;
using EM.BusinessLogic.Users.Enums;
using EM.BusinessLogic.Users.Validation;
using EM.DTO;
using EM.DTO.Common;
using EM.DTO.Companies;
using EM.DTO.Log;
using EM.DTO.Users;
using EM.Identity.Claims;
using EM.LegacyBridge;
using EM.Services.Attributes;
using EM.Services.Helpers;
using EM.Services.Security;
using EM.Utilities.Extensions;
using FluentValidation;
using Microsoft.Extensions.Logging;
using Microsoft.Owin.Security;
using Microsoft.Owin.Security.DataHandler;
using Microsoft.Owin.Security.OAuth;
using Newtonsoft.Json.Linq;
using Serilog;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Reflection;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Description;
using System.Xml;

namespace EM.Services.Controllers
{
    /// <summary>
    /// Handles authentication.
    /// </summary>
    [RoutePrefix("account")]
    public class AccountController : BaseController
    {
        private const string SECURITY_ADMIN_ROLE_NAME = "Security Admin - Restrictions";
        private const string SECURITY_ADMIN_FLAG_CODE = "SecurityAdminRestriction";
        private readonly IUserRepository _userRepo;
        private readonly ICompanyRepository _companyRepo;
        private readonly ILegacyRepository _legacyRepository;
        private readonly IPathProvider _pathProvider;
        private readonly ISiteRepository _siteRepo;
        private readonly ISchemaPropertiesRepository _schemaPropertiesRepository;
        private readonly IFeatureService _featureService;
        private readonly IFeatureRepository _featureRepository;
        private readonly IUserValidationRepository _userValidationRepository;
        private readonly ILogger<AccountController> _logger;

        /// <summary>
        /// Default ctor that requires dependencies
        /// </summary>
        public AccountController(IUserRepository userRepository,
            ICompanyRepository companyRepository,
            ILegacyRepository legacyRepository,
            IPathProvider pathProvider,
            ISiteRepository siteRepository,
            ISchemaPropertiesRepository schemaPropertiesRepository,
            IFeatureService featureService,
            IFeatureRepository featureRepository,
            ILogger<AccountController> logger,
            IUserValidationRepository userValidationRepository)
        {
            _userRepo = userRepository;
            _companyRepo = companyRepository;
            _legacyRepository = legacyRepository;
            _pathProvider = pathProvider;
            _siteRepo = siteRepository;
            _schemaPropertiesRepository = schemaPropertiesRepository;
            _featureService = featureService;
            _featureRepository = featureRepository;
            _logger = logger;
            _userValidationRepository = userValidationRepository;
        }


        /// <summary>
        /// Endpoint for SAML based SSO logins. SYS should be receiving the initial SAML request, and should unpack the XML and send it here for processing.
        /// </summary>
        /// <returns></returns>
        /// <param name="xml">Unpacked XML from original request to sys</param>
        /// <param name="clientIp">IP address as reporting by the browser, not calling server side code</param>
        /// <param name="ssoLogId"></param>
        /// <response code="200">OK</response>
        /// <response code="400">Error</response>
        [Route("sso/saml")]
        [HttpPost]
        [AllowAnonymous]
        [ResponseType(typeof(SSOSignInResultDTO))]
        [Trace]
        public HttpResponseMessage SSOSAMLLogin([FromBody] string xml, string clientIp, int ssoLogId)
        {
            using (_logger.CreateContext(cb => cb.WithProperty("SSoLogId", ssoLogId)))
            {
                using (_logger.CreateContext(cb => cb.WithPii()))
                {
                    _logger.LogDebug("SAML SSO attempt starting with xml of {SsoRequestXml}", xml);
                }

                if (string.IsNullOrEmpty(xml))
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest,
                        SSOSignInResult.NO_SAML_RESPONSE.ToString());

                var messageCount = 0;

                XmlElement parsedXml;
                try
                {
                    var doc = new XmlDocument();
                    doc.PreserveWhitespace = true;
                    doc.LoadXml(xml);
                    parsedXml = doc.DocumentElement;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Unable to parse XML");
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, SSOSignInResult.NO_SAML_RESPONSE.ToString());
                }

                var clientIpWithoutPort = clientIp.RemovePortFromIpAddress();

                var packagedResult = new SSOSignInResultDTO();
                var ssoSession = new SSOSession(_userRepo, _companyRepo, _legacyRepository, _schemaPropertiesRepository);

                var result = ssoSession.SAMLSignIn(parsedXml, clientIpWithoutPort, ssoLogId);
                if (result != SSOSignInResult.SUCCESS)
                {
                    Log.Debug($"SSO sign-in failed. Result: {result}, Error Code: {ssoLogId}", ssoLogId);
                    _userRepo.LogSsoUpdate(ssoLogId, PostSuccess: false);
                    packagedResult.UnauthorizedURL = ssoSession.UnauthorizedURL;
                    packagedResult.Message = result.ToString();
                    return Request.CreateResponse(HttpStatusCode.BadRequest, packagedResult);
                }

                // generate a token response + cookies
                var tokenResponse = CreateTokens(ssoSession.SUID, ssoSession.LoginId, clientIpWithoutPort);

                var legacySession = new LegacySession();
                var oldCookie = legacySession.CreateEncryptedSUIDCookie(ssoSession.SUID, Request.RequestUri.Host);
                var oldCookieHeader = new CookieHeaderValue(oldCookie.Name, oldCookie.Value)
                {
                    HttpOnly = true
                };


                packagedResult.Message = result.ToString();
                packagedResult.TokenResponse = tokenResponse;

                var response = Request.CreateResponse(HttpStatusCode.OK, packagedResult);

                response.Headers.AddCookies(new[] { oldCookieHeader });

                _userRepo.LogSsoUpdate(ssoLogId, PostSuccess: true);
                _logger.LogDebug("SAML attempt complete with {SsoResponseMessage}", packagedResult.Message);

                return response;
            }
        }


        /// <summary>
        /// Endpoint for Community SSO logins.
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="401">Login sequence is needed</response>
        [Route("sso/community")]
        [HttpPost]
        [AllowAnonymous]
        [ResponseType(typeof(CommunityResponseDTO))]
        [Trace]
        public HttpResponseMessage SSOCommunityLogin()
        {
            using (_logger.CreateContext(cb => cb.WithPii()))
            {
                var communityResponse = new CommunityResponseDTO();
                communityResponse.ReturnURL = "";
                communityResponse.Reason = SSOCommunityResponseReason.NotLoggedIn;
                string p = _legacyRepository.ReadSessionVar(SessionVars.SUID, "RETURNURL");
                _logger.LogDebug("Community login starting with RETURNURL of {returnUrl}", p);
                if (string.IsNullOrEmpty(p)) return Request.CreateResponse(HttpStatusCode.Unauthorized, communityResponse);

                try
                {
                    if (string.IsNullOrEmpty(SessionVars.SUID)) return Request.CreateResponse(HttpStatusCode.Unauthorized, communityResponse);
                    var userSession = _userRepo.FindUserSessionDetailBySUID(SessionVars.SUID);
                    if (string.IsNullOrEmpty(userSession.SUID)) return Request.CreateResponse(HttpStatusCode.Unauthorized, communityResponse);

                    // filter allowable roles
                    if (userSession.Role.Id != (int)RoleEnum.Stock_Option_Admin && userSession.ParentRole.Id != (int)RoleEnum.Stock_Option_Admin
                        && userSession.ParentRole.Id != (int)RoleEnum.ESPP_Plan_Admin
                        && userSession.ParentRole.Id != (int)RoleEnum.Accounting_Anonymous
                        && userSession.ParentRole.Id != (int)RoleEnum.Batch_Reporting_Only
                        && userSession.ParentRole.Id != (int)RoleEnum.FAS_123_Setup
                        && userSession.ParentRole.Id != (int)RoleEnum.HR_Admin
                        && userSession.ParentRole.Id != (int)RoleEnum.HR_with_Exercises
                        && userSession.ParentRole.Id != (int)RoleEnum.Implementation_Admin
                        && userSession.ParentRole.Id != (int)RoleEnum.Reports_Only)
                    {
                        communityResponse.Reason = SSOCommunityResponseReason.OnlySOALoggedIn;
                        return Request.CreateResponse(HttpStatusCode.Unauthorized, communityResponse);
                    }

                    var community = new CommunitySession(_userRepo, _legacyRepository, userSession);
                    var inputUrl = community.InputReturnURL(p);
                    if (inputUrl == "") return Request.CreateResponse(HttpStatusCode.Unauthorized, communityResponse);

                    _logger.LogDebug("Return URL received from Socious: {inputIrl}", inputUrl);
                    community.Register();
                    var returnUrl = community.ModifiedReturnURL(inputUrl);
                    _logger.LogDebug("Modified return URL: {returnUrl}", returnUrl);

                    communityResponse.Reason = SSOCommunityResponseReason.Success;
                    communityResponse.ReturnURL = returnUrl;

                    var response = Request.CreateResponse(HttpStatusCode.OK, communityResponse);
                    _logger.LogDebug("Community login done with return url of {communityUrl}", communityResponse.ReturnURL);
                    return response;
                }
                catch (Exception ex)
                {
                    _legacyRepository.RemoveSessionVar(SessionVars.SUID, "RETURNURL");
                    _logger.LogWarning(ex, "Login request from community with no existing session");
                    return Request.CreateResponse(HttpStatusCode.Unauthorized, communityResponse);
                }
            }
        }

        /// <summary>
        /// Gets the return URL (if any) for a Community redirect. If something exists here after picking a role,
        /// you should redirect the user to that URL.
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [Route("sso/community")]
        [HttpGet]
        [SkipURLCheck]
        [ResponseType(typeof(MetaData<string>))]
        [Trace]
        public HttpResponseMessage SSOCommunityReturnURL()
        {
            string url = _legacyRepository.ReadSessionVar(SessionVars.SUID, "RETURNURL");
            _legacyRepository.RemoveSessionVar(SessionVars.SUID, "RETURNURL");
            var response = Request.CreateResponse(HttpStatusCode.OK, url);
            return response;
        }

        /// <summary>
        /// Endpoint for Stock Cross SSO logins.
        /// </summary>
        /// <returns></returns>
        /// <param name="hash">Optional query string sent to sys</param>
        /// <param name="clientIp">IP address as reporting by the browser, not calling server side code</param>
        /// <response code="200">OK</response>
        [Route("sso/stockcross")]
        [HttpPost]
        [AllowAnonymous]
        [ResponseType(typeof(SSOSignInResult))]
        [Trace]
        public HttpResponseMessage SSOStockCrossLogin([FromBody] string hash, string clientIp)
        {
            using (_logger.CreateContext(cb => cb.WithPii()))
            {
                _logger.LogDebug("StockCross SSO login started with hash of {hash}", hash);
                var ssoSession = new SSOSession(_userRepo, _companyRepo, _legacyRepository, _schemaPropertiesRepository);
                var result = ssoSession.StockCrossSignIn(hash, Request.GetClientIpAddress());
                if (result != SSOSignInResult.SUCCESS) return Request.CreateErrorResponse(HttpStatusCode.BadRequest, result.ToString());

                // generate a token response + cookies
                var tokenResponse = CreateTokens(ssoSession.SUID, ssoSession.LoginId, clientIp);

                var legacySession = new LegacySession();
                var oldCookie = legacySession.CreateEncryptedSUIDCookie(ssoSession.SUID, Request.RequestUri.Host);
                var oldCookieHeader = new CookieHeaderValue(oldCookie.Name, oldCookie.Value)
                {
                    HttpOnly = true
                };

                var packagedResult = new SSOSignInResultDTO();
                packagedResult.Message = result.ToString();
                packagedResult.TokenResponse = tokenResponse;

                var response = Request.CreateResponse(HttpStatusCode.OK, packagedResult);

                response.Headers.AddCookies(new CookieHeaderValue[] { oldCookieHeader });
                _logger.LogDebug("StockCross SSO login completed with result of {message}", packagedResult.Message);
                return response;
            }
        }

        /// <summary>
        /// Bearer token still lives, but your session is effectively dead.
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [Route("logout")]
        [HttpPost]
        [SkipURLCheck]
        [ResponseType(typeof(MetaData<string>))]
        [Trace]
        public HttpResponseMessage Logout()
        {
            using (_logger.CreateContext(cb => cb.WithPii()))
            {
                _logger.LogDebug("Logout request received from SUID {Suid} for user ID {UserId}", SessionVars.SUID, SessionVars.UserID);

                var ssoProvider = _userRepo.GetSSOProvider(SessionVars.SUID) ?? new SSOProvider();

                _userRepo.ClearSessionEntries(SessionVars.SUID);
                // the Bearer token is STILL VALID until it expires, but the website session table entries are torched
                // so whenever SessionVars are loaded it will fail.
                try
                {
                    Authentication.SignOut(OAuthDefaults.AuthenticationType);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error during logout call from SUID of {suid}", SessionVars.SUID);
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest,
                        $"Error during logout call from SUID of {SessionVars.SUID}");
                }

                var response = Request.CreateResponseMessage(!ssoProvider.IsSSOEnabled ? "regular logoff" : ssoProvider.SessionEndUrl);
                return response;
            }
        }

        /// <summary>
        /// Resets the password for the specified login ID
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [Route("password")]
        [HttpPost]
        [AllowAnonymous]
        [Trace]
        public string ResetPassword([FromBody] string loginId)
        {
            using (_logger.CreateContext(cb => cb.WithPii()))
            {
                _logger.LogDebug("Password reset request received from {LoginId}", loginId);
            }

            var host = Request.RequestUri.DnsSafeHost;
            if (host.Contains("easiadmin"))
            {
                host = host.Replace("easiadmin", "certent");
            }
            string url = Request.RequestUri.Scheme + @"://" + host;
            string message = _userRepo.ForgotPassword(loginId, url);


            _logger.LogDebug("Result from password reset DB call: {message}", message);
            return message;
        }


        /// <summary>
        /// Resets the password for the specified login ID with a known good password
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>        
        [Route("password")]
        [HttpPut]
        [AllowAnonymous]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public HttpResponseMessage ChangePassword([FromBody] ChangePasswordDTO dto)
        {
            var validator = new ChangePasswordDtoValidator(_userValidationRepository);
            var validateResult = validator.Validate(dto);

            if (!validateResult.IsValid)
            {
                return CreateErrorResponse(validateResult);
            }

            var result = _userRepo.ChangePassword(dto.LoginId, dto.ConfirmPassword);
            return Request.CreateResponse(result.Successful ? HttpStatusCode.OK : HttpStatusCode.BadRequest, result);
        }

        /// <summary>
        /// Resets password for the specified login ID.
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>        
        [Route("reset-password")]
        [HttpPut]
        [AllowAnonymous]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public HttpResponseMessage ResetPassword([FromBody] ResetPasswordDTO dto)
        {
            _logger.LogDebug($"Reset password attemt; LoginId: {dto.LoginId};");

            var validator = new ResetPasswordDtoValidator(_userValidationRepository);
            var validateResult = validator.Validate(dto);

            if (!validateResult.IsValid)
            {
                return CreateErrorResponse(validateResult);
            }

            var result = _userRepo.ResetPassword(dto.LoginId, dto.ResetPasswordToken, dto.NewPassword);
            return Request.CreateResponse(result.Successful ? HttpStatusCode.OK : HttpStatusCode.BadRequest, result);
        }

        /// <summary>
        /// Get available roles to your logged in user ID
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK, here is your array of roles</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [Route("role")]
        [HttpGet]
        [ResponseType(typeof(MetaData<List<RoleDTO>>))]
        [SkipURLCheck]
        [Trace]
        public HttpResponseMessage GetRoles()
        {
            var featureFlagName = _userRepo.GetFeatureFlagByName("SecurityAdminRestriction");
            var securityAdminRoleId = _userRepo.GetRoleIdByName("Security Admin - Restrictions");
            var roles = _userRepo.GetAvailableRolesForSignIn(SessionVars.UserID);
            var cleanRoles = roles.Where(role => role.Validate().IsValid).ToList();
            var filteredRoles = new List<Role>();
            foreach (var role in cleanRoles)
            {
                if (role.Id == securityAdminRoleId)
                {
                    var companies = _userRepo.GetAvailableCompanies(SessionVars.UserID, role.Id);
                    bool showRole = companies.Any(c =>
                        _userRepo.IsFeatureFlagEnabledForCompany(featureFlagName, c.Id) &&
                        _userRepo.UserHasRoleInCompany(SessionVars.UserID, role.Id, c.Id));

                    // Add role if conditions are met
                    if (showRole)
                        filteredRoles.Add(role);
                }
                else
                {
                    filteredRoles.Add(role);
                }
            }

            var dtos = Mapper.Map<List<RoleDTO>>(filteredRoles);
            var response = Request.CreateResponseMessage(dtos);
            return response;
        }

        /// <summary>
        /// Select a role that will be stored in your server side session.
        /// </summary>
        /// <param name="roleID">RoleID</param>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>        
        [Route("role")]
        [HttpPost]
        [ResponseType(typeof(bool))]
        [SkipURLCheck]
        [Trace]
        public HttpResponseMessage ChooseRole([FromBody] int roleID)
        {
            _logger.LogDebug("Role assignment of {roleID} from user ID of {userId}", roleID, SessionVars.UserID);
            var session = _userRepo.FindUserSessionDetailBySUID(SessionVars.SUID);
            if (!session.Validate().IsValid)
                return Request.CreateErrorResponse(HttpStatusCode.Forbidden, "Invalid user sesson");
            bool result = session.AssignRole(roleID);
            return result ? Request.CreateResponse(HttpStatusCode.OK, true) : Request.CreateErrorResponse(HttpStatusCode.Forbidden, "You do not have access to this role.");
        }

        /// <summary>
        /// Returns a list of companies available to your logged in user ID and chosen role. This requires you choose a role first
        /// as that will be stored in the server side session.
        /// </summary>
        /// <returns></returns>
        /// <param name="roleID">Optional role ID to constrain output</param>
        /// <response code="200">OK, here is your array of strings</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>        
        [Route("company")]
        [HttpGet]
        [ResponseType(typeof(MetaData<Dictionary<int, string>>))]
        [SkipURLCheck]
        [Trace]
        public HttpResponseMessage GetCompanies(int roleID = 0)
        {
            int theRoleID = roleID == 0 ? SessionVars.RoleID : roleID;

            try
            {
                var companies = _userRepo.GetAvailableCompanies(SessionVars.UserID, theRoleID);
                var featureFlagName = _userRepo.GetFeatureFlagByName("SecurityAdminRestriction");
                var securityAdminRoleId = _userRepo.GetRoleIdByName("Security Admin - Restrictions");

                // Handling for 'Security Admin - Restrictions' role
                if (theRoleID == securityAdminRoleId)
                {
                    companies = companies
                        .Where(c => _userRepo.IsFeatureFlagEnabledForCompany(featureFlagName, c.Id) &&
                                    _userRepo.UserHasRoleInCompany(SessionVars.UserID, theRoleID, c.Id))
                        .ToList();
                }

                var projectedCompanies = companies.ToDictionary(c => c.Id, c => c.CompanyName);
                var response = Request.CreateResponseMessage(projectedCompanies);
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve available companies for role ID of {roleId}", roleID);
                return Request.CreateResponseMessage(new Dictionary<decimal, string>());
            }
        }

        /// <summary>
        /// Returns a list of companies available to your logged in user ID and chosen role. This requires you choose a role first
        /// as that will be stored in the server side session.
        /// </summary>
        /// <returns></returns>
        /// <param name="roleID">Optional role ID to constrain output</param>
        /// <response code="200">OK, here is your array of strings</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>        
        [Route("clientcompany")]
        [HttpGet]
        [ResponseType(typeof(MetaData<Dictionary<int, string>>))]
        [SkipURLCheck]
        [Trace]
        public HttpResponseMessage GetClientCompanies(int roleID = 0)
        {
            int theRoleID = roleID;
            if (roleID.Equals(0))
            {
                theRoleID = SessionVars.RoleID;
            }

            try
            {
                var companies = _userRepo.GetAvailableCompanies(SessionVars.UserID, theRoleID);
                var projectedCompanies = companies.ToDictionary(company => company.Id, company => company.ClientCompanyId);
                var response = Request.CreateResponseMessage(projectedCompanies);
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve available companies for role ID of {roleId}", roleID);
                return Request.CreateResponseMessage(new Dictionary<decimal, string>());
            }

        }

        /// <summary>
        /// Returns a list of company qualifiers available to your logged in user ID and chosen role. This requires you choose a role first
        /// as that will be stored in the server side session.
        /// </summary>
        /// <returns></returns>
        /// <param name="roleID">Optional role ID to constrain output</param>
        /// <response code="200">OK, here is your array of strings</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>        
        [Route("companyqualifier")]
        [HttpGet]
        [ResponseType(typeof(MetaData<ICollection<CompanyQualifierDTO>>))]
        [SkipURLCheck]
        [Trace]
        public HttpResponseMessage GetCompanyQualifiers(int roleID = 0)
        {
            int theRoleID = roleID;
            if (roleID.Equals(0))
            {
                theRoleID = SessionVars.RoleID;
            }
            try
            {
                var companies = _userRepo.GetAvailableCompanies(SessionVars.UserID, theRoleID);
                var dto = Mapper.Map<ICollection<CompanyQualifierDTO>>(companies);
                var response = Request.CreateResponseMessage(dto);
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve available companies for role ID of {roleId}", roleID);
                return Request.CreateResponseMessage(new List<CompanyQualifierDTO>());
            }
        }

        /// <summary>
        /// Choose a company that is available to your logged in user ID and role ID.
        /// </summary>
        /// <returns></returns>
        /// <param name="companyId">CompanyID</param>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>       
        [Route("company")]
        [HttpPost]
        [ResponseType(typeof(bool))]
        [SkipURLCheck]
        [Trace]
        public HttpResponseMessage ChooseCompany([FromBody] int companyId)
        {
            _logger.LogDebug("Company assignment of {CompanyId} from user ID of {UserId}", companyId, SessionVars.UserID);
            var session = _userRepo.FindUserSessionDetailBySUID(SessionVars.SUID);
            if (!session.Validate().IsValid)
                return Request.CreateErrorResponse(HttpStatusCode.Forbidden, "Invalid user session");
            var result = session.AssignCompany(companyId);

            if (result == AssignCompanyResult.Success)
            {
                try
                {
                    session.MapNetSuiteSSO();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Unable to map NetSuite SSO");
                }

                try
                {
                    var synchronizer = new FileSynchronizer("/", _pathProvider);
                    synchronizer.SynchronizeCompanyFiles(SessionVars.CompanyID);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Unable to synchronize company files. SessionVars = {@SessionVars}", SessionVars.StripPii());
                }


                return Request.CreateResponse(HttpStatusCode.OK, true);
            }

            if (result == AssignCompanyResult.CompanySuspended)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, result.ToString());
            }

            return Request.CreateErrorResponse(HttpStatusCode.Forbidden, "You do not have access to this company.");
        }

        /// <summary>
        /// Determine the participant's company/role and attempt to assign it. This will only work for user's that have ONLY the employee role.
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>   
        [Route("participant")]
        [HttpPost]
        [ResponseType(typeof(bool))]
        [SkipURLCheck]
        [Trace]
        public HttpResponseMessage ChooseParticipantCompanyRole()
        {
            var session = _userRepo.FindUserSessionDetailBySUID(SessionVars.SUID);
            if (!session.Validate().IsValid)
                //return Request.CreateErrorResponse(HttpStatusCode.Forbidden, "Invalid user sesson");
                return Request.CreateResponse(HttpStatusCode.OK, true);
            var success = session.AssignParticipantCompanyRole(Request.Headers.GetCookies("Access").FirstOrDefault()?.Cookies.FirstOrDefault(c => c.Name == "Access")?.Values["AccessToken"]);

            //return !success.Equals("Success") ? Request.CreateErrorResponse(HttpStatusCode.Forbidden, "Unable to set participant settings") : Request.CreateResponse(HttpStatusCode.OK, true);
            return Request.CreateResponse(HttpStatusCode.OK, true);
        }

        /// <summary>
        /// Registers a session variable to note any company configuration errors have been acknowledged. 
        /// </summary>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>      
        [Route("validation/errorcompanyack")]
        [HttpPost]
        [ResponseType(typeof(bool))]
        [SkipURLCheck]
        [Trace]
        public HttpResponseMessage AcknowledgeCompanyErrors()
        {
            var session = _userRepo.FindUserSessionDetailBySUID(SessionVars.SUID);
            session.AcknowledgeCompanyConfigErrors();
            return Request.CreateResponse(HttpStatusCode.OK, true);
        }

        /// <summary>
        /// Registers a session variable to note any ESPP configuration errors have been acknowledged. 
        /// </summary>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>      
        [Route("validation/erroresppack")]
        [HttpPost]
        [ResponseType(typeof(bool))]
        [SkipURLCheck]
        [Trace]
        public HttpResponseMessage AcknowledgeESPPErrors()
        {
            var session = _userRepo.FindUserSessionDetailBySUID(SessionVars.SUID);
            session.AcknowledgeESPPConfigErrors();
            return Request.CreateResponse(HttpStatusCode.OK, true);
        }

        /// <summary>
        /// Gets any messages that need to be read by an Advisor or Broker Ops
        /// </summary>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response> 
        [Route("usermessages")]
        [HttpGet]
        [ResponseType(typeof(MetaData<List<UserMessageDTO>>))]
        [SkipURLCheck]
        [Trace]
        public HttpResponseMessage GetUserMessages()
        {
            var messages = _userRepo.GetUserMessages(SessionVars.UserID, SessionVars.RoleID, SessionVars.CompanyID).ToList();
            var dtos = Mapper.Map<List<UserMessageDTO>>(messages);
            return Request.CreateResponseMessage(dtos);
        }

        /// <summary>
        /// Flags a message as being read
        /// </summary>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response> 
        [Route("usermessages")]
        [HttpPost]
        [ResponseType(typeof(bool))]
        [SkipURLCheck]
        [Trace]
        public HttpResponseMessage MarkUserMessageAsRead(int emailId, int userId)
        {
            _userRepo.MakeUserMessageAsRead(emailId, userId);
            return Request.CreateResponse(HttpStatusCode.OK, true);
        }


        /// <summary>
        /// Gets a list of proxy companies available to your currently logged in role
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [Route("proxy/company")]
        [HttpGet]
        [ResponseType(typeof(MetaData<Dictionary<decimal, string>>))]
        [SkipURLCheck]
        [Trace]
        public HttpResponseMessage GetProxyCompanies()
        {
            var companies = _userRepo.GetAvailableProxyCompaniesBySUID(SessionVars.SUID, SessionVars.RoleID);
            var projectedCompanies = companies.ToDictionary(company => company.Id, company => company.CompanyName);
            var response = Request.CreateResponseMessage(projectedCompanies);
            return response;
        }

        /// <summary>
        /// Choose a proxy company that is available to your logged in user ID, role ID, and company ID.
        /// </summary>
        /// <param name="companyId">Proxy CompanyID</param>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>  
        [Route("proxy/company")]
        [HttpPost]
        [SkipURLCheck]
        [Trace]
        public HttpResponseMessage ChooseProxyCompany([FromBody] int companyId)
        {
            _logger.LogDebug("Proxy company assignment of {CompanyId} from user ID of {UserId}", companyId, SessionVars.UserID);
            var session = _userRepo.FindUserSessionDetailBySUID(SessionVars.SUID);
            if (!session.Validate().IsValid)
                return Request.CreateErrorResponse(HttpStatusCode.Forbidden, "Invalid user sesson");
            var result = session.AssignProxyCompany(companyId);
            var success = false;
            if (result == AssignCompanyResult.Success)
            {
                success = true;
                try
                {
                    var synchronizer = new FileSynchronizer("/", _pathProvider);
                    synchronizer.SynchronizeCompanyFiles(SessionVars.CompanyID);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Unable to synchronize company files. SessionVars = {@SessionVars}", SessionVars.StripPii());
                }

            }
            else if (result == AssignCompanyResult.CompanySuspended)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, result.ToString());
            }

            return !success ? Request.CreateErrorResponse(HttpStatusCode.Forbidden, "You do not have access to this company.") : Request.CreateResponse(HttpStatusCode.OK);
        }


        /// <summary>
        /// Choose a proxy equityholder that is available to your logged in user ID, role ID, and company ID.
        /// </summary>
        /// <param name="equityHolderId">Proxy EquityHolderID</param>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>  
        [Route("proxy/equityholder")]
        [HttpPost]
        [SkipURLCheck]
        [Trace]
        public HttpResponseMessage ChooseProxyEquityHolder([FromBody] int equityHolderId)
        {
            _logger.LogDebug("Proxy equityholder assignment of {equityHolderId} from user ID of {UserId}", equityHolderId, SessionVars.UserID);
            var session = _userRepo.FindUserSessionDetailBySUID(SessionVars.SUID);
            if (!session.Validate().IsValid)
                return Request.CreateErrorResponse(HttpStatusCode.Forbidden, "Invalid user sesson");
            var success = session.AssignProxyEquityHolder(equityHolderId, Request.Headers.GetCookies("Access").FirstOrDefault()?.Cookies.FirstOrDefault(c => c.Name == "Access")?.Values["AccessToken"]);

            return success ? Request.CreateResponse(HttpStatusCode.OK) : Request.CreateErrorResponse(HttpStatusCode.Forbidden, "Unauthorized proxy equityholder");
        }

        /// <summary>
        /// Retrieves a list of proxy-able equityholders in a fuzzy search
        /// </summary>
        /// <param name="searchTerm">Equityholder fname/lname or code</param>
        /// <param name="limit">Maximum number to return</param>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response> 
        [Route("proxy/equityholder")]
        [HttpGet]
        [ResponseType(typeof(MetaData<List<ProxyEquityHolderDTO>>))]
        [SkipURLCheck]
        [Trace]
        public HttpResponseMessage GetProxyEquityHolders(string searchTerm, int limit = 100)
        {

            var session = _userRepo.FindUserSessionDetailBySUID(SessionVars.SUID);
            try
            {
                var equityHolders = session.GetAvailableProxyEquityHolders(searchTerm, limit);
                var dtos = Mapper.Map<List<ProxyEquityHolderDTO>>(equityHolders);
                var response = Request.CreateResponseMessage(dtos, equityHolders.Count);
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unable to retrieve proxy equityholders");
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "Unable to retrieve proxy equityholders");
            }
        }

        /// <summary>
        /// Silently sends off a refresh request that updates the timestamp in BS__EMS_WEBSITE_SESSION for your session.
        /// </summary>
        /// <response code="204">No Content - I succeed/fail silently.</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>       
        [Route("refresh")]
        [HttpPost]
        [SkipURLCheck]
        [Trace]
        public HttpResponseMessage RefreshOldSite()
        {
            var refresher = new OracleSessionRefresher();
            refresher.Refresh(SessionVars.SUID);
            var response = Request.CreateResponse(HttpStatusCode.NoContent);
            return response;
        }

        /// <summary>
        /// Gets the current user session
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [Route("")]
        [HttpGet]
        [ResponseType(typeof(UserSessionDTO))]
        [SkipURLCheck]
        [Trace]
        public async Task<HttpResponseMessage> GetAccount(CancellationToken cancellationToken)
        {
            _logger.LogDebug("Getting current session info");
            var dto = await _userRepo.GetUserSession(SessionVars.SUID, cancellationToken);
            if (dto == null)
            {
                _logger.LogDebug("Session info not found");
                return Request.CreateErrorResponse(HttpStatusCode.Forbidden, "Cannot retrieve user");
            }
            _logger.LogDebug("Returning session info for user {UserId}", dto.UserId);

            using (_logger.CreateContext(cb => cb.WithPii()))
            {
                _logger.LogDebug("Session info is {dto}", dto);
            }
            return Request.CreateResponseMessage(dto);
        }

        /// <summary>
        /// Logs out any other active sessions with the current user's login ID
        /// </summary>
        /// <returns></returns>
        /// <response code="204">No content</response>
        [Route("")]
        [HttpPost]
        [SkipURLCheck]
        [Trace]
        public HttpResponseMessage LogoutOtherSessions()
        {

            //_userRepo.LogoutOtherSessions(SessionVars.SUID,SessionVars.LoginID);
            var response = Request.CreateResponse(HttpStatusCode.NoContent);
            return response;
        }

        /// <summary>
        /// Gets the current user session UI specific details
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [Route("ui")]
        [HttpGet]
        [ResponseType(typeof(MetaData<UserSessionUIDetailDTO>))]
        [SkipURLCheck]
        [Trace]
        public HttpResponseMessage GetAccountUI()
        {
            _logger.LogDebug("Checking UI settings");

            var companyId = SessionVars.AdvisorCompanyId > 0 ? SessionVars.AdvisorCompanyId : SessionVars.CompanyID;
            var dto = _userRepo.GetAccountUI(SessionVars.SUID, SessionVars.RoleID, companyId);
            if (dto == null)
            {
                return Request.CreateErrorResponse(HttpStatusCode.Forbidden, "Cannot retrieve user");
            }

#if DEBUG
            dto.InvestorViewUrl = "https://localhost:44334/investor/account/SignInWithEmToken";
            dto.Section16PortalUrl = "https://localhost:44334/section16/account/SignInWithEmToken";
#else
            dto.InvestorViewUrl = "/investor/account/SignInWithEmToken";
            dto.Section16PortalUrl = "/section16/account/SignInWithEmToken";
#endif
            _logger.LogDebug("Returning UI results");
            return Request.CreateResponseMessage(dto);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [Route("log")]
        [HttpPost]
        [ResponseType(typeof(ISaveResult))]
        [SkipURLCheck]
        [Trace]
        public HttpResponseMessage LogLogin(LogRequestDTO request)
        {
            _logger.LogDebug("Saving into ems_website");
            var response = _userRepo.LogLogin(SessionVars, request.Url, request.UserAgent, request.ReportCode);
            return Request.CreateResponse(response);
        }

        /// <summary>
        /// Determines if the chosen role/company pair is enabled for the new UX. 
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        [Route("ux")]
        [HttpGet]
        [ResponseType(typeof(bool))]
        [SkipURLCheck]
        [Trace]
        public HttpResponseMessage CheckForUXFlag()
        {
            var flag = _userRepo.IsUXFlagSet(SessionVars.SUID);
            return Request.CreateResponse(HttpStatusCode.OK, flag);
        }

        /// <summary>
        /// Gets the SessionVars state of the currently logging user
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        [Route("profile")]
        [HttpGet]
        [ResponseType(typeof(UserProfileDTO))]
        [SkipURLCheck]
        [Trace]
        public async Task<HttpResponseMessage> GetCurrentProfile(CancellationToken token)
        {
            var features = await _featureRepository.GetEnabledFeatureCodes(SessionVars.CompanyID, token);
            var dto = await _userRepo.GetUserProfileInfoAsync(SessionVars.UserID, SessionVars.RoleID, SessionVars.CompanyID, SessionVars.SUID, token);
            dto.Company = Mapper.Map<BasicCompanyDTO>(_companyRepo.GetBasicCompanyById(SessionVars.CompanyID));

            // Session
            dto.UserId = SessionVars.UserID;
            dto.RoleId = SessionVars.RoleID;
            dto.ProxyCompanyId = SessionVars.ProxyCompanyID;
            dto.ProxyEquityholderId = SessionVars.ProxyEquityHolderID;
            dto.Suid = SessionVars.SUID;
            dto.UserName = SessionVars.LoginID;
            dto.BrokerId = SessionVars.BrokerID;
            dto.SecurityLevel = SessionVars.SecurityLevel;

            // Config and app
            dto.DefaultSchema = ConfigurationManager.AppSettings["DefaultSchema"];
            dto.ConfigCompanyName = ConfigurationManager.AppSettings["CompanyName"];
            dto.Version = Assembly.GetExecutingAssembly().GetName().Version.ToString();

            // Features and flags
            dto.PreClearanceEnabled = features.Contains(FeatureCode.EnablePreClearance);
            dto.ForeignExchangeRateEnabled = features.Contains(FeatureCode.EnableForeignExchangeRate);
            dto.EnhancedAccountingEnabled = features.Contains(FeatureCode.EnhancedAccounting);
            dto.MergingAndAcquisationEnabled = features.Contains(FeatureCode.MergingAndAcquisation);
            dto.GrantTransfersEnabled = features.Contains(FeatureCode.EnableGrantTransfer);
            dto.EsppTradeRestrictionsEnabled = features.Contains(FeatureCode.EnableEsppTradeRestrictions);
            dto.DividendProcessingNextgenEnabled = features.Contains(FeatureCode.EnableDividendProcessingNextgen);
            dto.CapTableAnalyticsEnabled &= features.Contains(FeatureCode.EnableCapTableAnalytics);
            dto.UtxEnabled = features.Contains(FeatureCode.UniversalTransactionInterface);
            dto.FasOrIrsfExpenseRewrite = features.Contains(FeatureCode.FAS_IFRS_EXPENSE_REWRITE);
            dto.EnableRetirementEligibilityRule = features.Contains(FeatureCode.EnableRetirementEligibilityRule);
            dto.EnabledHybridModel = features.Contains(FeatureCode.PerformanceHybridModel);
            dto.ENABLE_PERIOD_END_CLOSE = features.Contains(FeatureCode.ENABLE_PERIOD_END_CLOSE);
            dto.EnabledTaxGroup = features.Contains(FeatureCode.EnableTaxGroup);
            dto.EnabledTaxRateDriver = features.Contains(FeatureCode.EnableTaxRateDriver);
            dto.EnableEnhancedTermination = features.Contains(FeatureCode.EnhancedTermination);
            dto.EnableCustomExpensingDate = features.Contains(FeatureCode.EnableCustomExpensingDate);
            dto.FungibleSharePoolActivityTracking= features.Contains(FeatureCode.FungibleSharePoolActivityTracking);
            dto.EnhancedFinancialModelling = features.Contains(FeatureCode.EnhancedFinancialModelling);
            dto.EnableEnhancedIsoAdjustment = features.Contains(FeatureCode.EnhancedIsoAdjustment);
            dto.ShowPIU = features.Contains(FeatureCode.ProfitInterestUnits) && _schemaPropertiesRepository
                .GetSchemaPropertyValueByName("ENABLE_PRIVATE_MARKET")
                .Equals("ON", StringComparison.OrdinalIgnoreCase);

            dto.ShowClassicExperienceSwitcher &= _schemaPropertiesRepository
                .GetSchemaPropertyValueByName("LEGACY_LOGIN_TO_DIABLO_REDIRECT")
                .Equals("ON", StringComparison.OrdinalIgnoreCase);

            dto.EnableSeedCapital = _schemaPropertiesRepository
                .GetSchemaPropertyValueByName("ENABLE_SEED_CAPITAL", "ON")
                .Equals("ON", StringComparison.InvariantCultureIgnoreCase);

            dto.EnableTotango = _schemaPropertiesRepository
                .GetSchemaPropertyValueByName("ENABLE_TOTANGO", "OFF")
                .Equals("ON", StringComparison.InvariantCultureIgnoreCase);

            dto.EnableDocumentManagement = _schemaPropertiesRepository
                .GetSchemaPropertyValueByName("ENABLE_PRIVATE_MARKET", "OFF")
                .Equals("ON", StringComparison.InvariantCultureIgnoreCase) &&
                    features.Contains(FeatureCode.DocumentManagement);

            dto.EnableBrokerFIXAwardConnection = features.Contains(FeatureCode.BrokerFIXAwardConnection);
            dto.EnableUseAlternateOutstandingForTransfers = features.Contains(FeatureCode.UseAlternateOutstandingForTransfers);

            // Menus
            var accessibleMenus = await _siteRepo.GetAccessibleMenus(SessionVars.RoleID, SessionVars.CompanyID, SessionVars.UserID, features, dto.EnableAuditUI, dto.CapTableAnalyticsEnabled, token);
            dto.AccessibleMenus = _featureService.FilterAccessibleMenus(SessionVars.CompanyID, accessibleMenus, features);
            dto.EnabledFeatures = _featureService.GetUserProfileFeatures(SessionVars.CompanyID, features);

            return Request.CreateResponse(HttpStatusCode.OK, dto);
        }

        /// <summary>
        /// Gets full name for current user.
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("name")]
        [ResponseType(typeof(string))]
        [SkipURLCheck]
        [Trace]
        public HttpResponseMessage GetUserName()
        {
            var userName = _userRepo.GetFullUserName(SessionVars.LoginID, SessionVars.CompanyID);
            return Request.CreateResponseMessage(userName);
        }

        /// <summary>
        /// this is to check the expiry of the session
        /// </summary>
        /// <returns></returns>
        [Route("sessionexpiry")]
        [HttpGet]
        [ResponseType(typeof(bool))]
        [SkipURLCheck]
        [Trace]
        public HttpResponseMessage IsSessionExpired()
        {
            var expired = _userRepo.IsSessionExpired(SessionVars.SUID);
            return Request.CreateResponse(HttpStatusCode.OK, expired);
        }

        /// <summary>
        /// Checks if a user has access to multiple companies
        /// </summary>
        /// <returns></returns>
        [Route("checkForMultipleCompanyAccess")]
        [HttpGet]
        [ResponseType(typeof(bool))]
        [Trace]
        public async Task<HttpResponseMessage> CheckForMultipleCompanyAccess()
        {
            try
            {
                var value = await _userRepo.CheckForMultipleCompanyAccess(SessionVars.UserID, SessionVars.RoleID);
                var result = new PrimitiveDTO { Value = value };

                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to check if a user with userId = {userId} and roleId = {roleId} has access to multiple companies", SessionVars.UserID, SessionVars.RoleID);
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "Something went wrong. Please try again after some time.");
            }
        }

        /// <summary>
        /// This endpoint returns the anti forgery token
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("antiForgeryToken")]
        [ResponseType(typeof(string))]
        [SkipURLCheck]
        [Trace]
        public HttpResponseMessage AntiForgeryToken()
        {
            var antiForgeryToken = TokenHelper.GetAntiForgeryToken();
            return Request.CreateResponse(HttpStatusCode.OK, antiForgeryToken);
        }

        private IAuthenticationManager Authentication
        {
            get { return Request.GetOwinContext().Authentication; }
        }

        [Trace]
        private JObject CreateTokens(string suid, string userName, string clientIp)
        {
            var helper = new TokenHelper(_userRepo);
            decimal bearerTokenTTL = 86400 + helper.GetBearerTokenTimeout(suid); //86400 is 1 day
            decimal refreshTokenBuffer = ConfigurationManager.AppSettings["RefreshTokenBuffer"].ToInt();
            decimal refreshTokenTTL = bearerTokenTTL + refreshTokenBuffer;

            string ip = Request.GetClientIpAddress();

            DateTimeOffset issuedUTC = DateTime.UtcNow;
            DateTimeOffset expiresUTC = DateTime.UtcNow.Add(TimeSpan.FromSeconds(bearerTokenTTL.ToInt()));
            DateTimeOffset expiresUTCrefresh = expiresUTC.AddSeconds(refreshTokenTTL.ToInt());

            ClaimsIdentity identity = new ClaimsIdentity(OAuthDefaults.AuthenticationType);
            identity.AddClaim(new Claim(CustomClaimTypes.SUID, suid));
            identity.AddClaim(new Claim(CustomClaimTypes.IP, ip));
            identity.AddClaim(new Claim(CustomClaimTypes.ClientIP, clientIp));
            var props = CreateProperties(userName, suid, ip, clientIp, issuedUTC.LocalDateTime, expiresUTC.LocalDateTime);

            var ticket = new AuthenticationTicket(identity, props);
            var ticketFormat = new TicketDataFormat(new MachineKeyDataProtector(new[] { "Access_Token" }));
            var token = ticketFormat.Protect(ticket);

            var refreshTokenProperties = CreateProperties(userName, suid, ip, clientIp, issuedUTC.LocalDateTime, expiresUTCrefresh.LocalDateTime);
            var refreshTokenTicket = new AuthenticationTicket(identity, refreshTokenProperties);
            var serializedTicket = TicketHelper.SerializeTicket(refreshTokenTicket);
            var guid = Guid.NewGuid().ToString();

            _userRepo.SaveRefreshToken(guid, serializedTicket, issuedUTC.LocalDateTime, expiresUTCrefresh.LocalDateTime);

            var tokenResponse = new JObject(
                new JProperty("userName", userName),
                new JProperty("access_token", token),
                new JProperty("token_type", "bearer"),
                new JProperty("expires_in", bearerTokenTTL),
                new JProperty("refresh_token", guid),
                new JProperty("suid", suid),
                new JProperty("ipaddress", ip),
                new JProperty(".issued", issuedUTC.LocalDateTime.ToString(CultureInfo.InvariantCulture)),
                new JProperty(".expires", expiresUTC.LocalDateTime.ToString(CultureInfo.InvariantCulture))
                );

            return tokenResponse;
        }

        [Trace]
        private AuthenticationProperties CreateProperties(string userName, string suid, string ipAddress, string clientIpAddress, DateTime issued, DateTime expires)
        {
            IDictionary<string, string> data = new Dictionary<string, string>
            {
                { "userName", userName },
                { "suid", suid },
                { "ipaddress",ipAddress},
                { "clientipaddress",clientIpAddress},
                { ".issued",issued.ToString(CultureInfo.InvariantCulture) },
                {".expires",expires.ToString(CultureInfo.InvariantCulture)}
            };
            var properties = new AuthenticationProperties(data);
            return properties;
        }

    }
}
