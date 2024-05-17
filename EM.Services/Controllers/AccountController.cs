using AutoMapper;
using Certent.EM.Logging;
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
using NewRelic.Api.Agent;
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
        [Transaction(Web = true)]
        public HttpResponseMessage SSOSAMLLogin([FromBody] string xml, string clientIp, int ssoLogId)
        {
            using(_logger.CreateContext(cb => cb.WithProperty("SSoLogId", ssoLogId)))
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


                var packagedResult = new SSOSignInResultDTO();
                var ssoSession = new SSOSession(_userRepo, _companyRepo, _legacyRepository, _schemaPropertiesRepository);

                ssoSession.SetSessionIdentifier(ssoLogId, messageCount);
                var result = ssoSession.SAMLSignIn(parsedXml, clientIp, ssoLogId);
                if (result != SSOSignInResult.SUCCESS)
                {
                    Log.Debug($"SSO sign-in failed. Result: {result}, Error Code: {ssoLogId}", ssoLogId);
                    _userRepo.LogSsoUpdate(ssoLogId, PostSuccess: false);
                    packagedResult.UnauthorizedURL = ssoSession.UnauthorizedURL;
                    packagedResult.Message = result.ToString();
                    return Request.CreateResponse(HttpStatusCode.BadRequest, packagedResult);
                }

                // generate a token response + cookies
                var tokenResponse = CreateTokens(ssoSession.SUID, ssoSession.LoginId, clientIp);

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
        [Transaction(Web = true)]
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
        [Transaction(Web = true)]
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
        [Transaction(Web = true)]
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
        [Transaction(Web = true)]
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
        [Transaction(Web = true)]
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
        [Transaction(Web = true)]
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
        [Transaction(Web = true)]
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
        [Transaction(Web = true)]
        public HttpResponseMessage GetRoles()
        {
            var roles = _userRepo.GetAvailableRolesForSignIn(SessionVars.UserID);
            var cleanRoles = roles.Where(role => role.Validate().IsValid).ToList();

            var dtos = Mapper.Map<List<RoleDTO>>(cleanRoles);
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
        [Transaction(Web = true)]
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
        [Transaction(Web = true)]
        public HttpResponseMessage GetCompanies(int roleID = 0)
        {
            int theRoleID = roleID;
            if (roleID.Equals(0))
            {
                theRoleID = SessionVars.RoleID;
            }

            try
            {
                var companies = _userRepo.GetAvailableCompanies(SessionVars.UserID, theRoleID);
                var projectedCompanies = companies.ToDictionary(company => company.Id, company => company.CompanyName);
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
        [Transaction(Web = true)]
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
        [Transaction(Web = true)]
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
        [Transaction(Web = true)]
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
        [Transaction(Web = true)]
        public HttpResponseMessage ChooseParticipantCompanyRole()
        {
            var session = _userRepo.FindUserSessionDetailBySUID(SessionVars.SUID);
            if (!session.Validate().IsValid)
                //return Request.CreateErrorResponse(HttpStatusCode.Forbidden, "Invalid user sesson");
                return Request.CreateResponse(HttpStatusCode.OK, true);
            var success = session.AssignParticipantCompanyRole(Request.Headers.Authorization.Parameter);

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
        [Transaction(Web = true)]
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
        [Transaction(Web = true)]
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
        [Transaction(Web = true)]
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
        [Transaction(Web = true)]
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
        [Transaction(Web = true)]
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
        [Transaction(Web = true)]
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
        [Transaction(Web = true)]
        public HttpResponseMessage ChooseProxyEquityHolder([FromBody] int equityHolderId)
        {
            _logger.LogDebug("Proxy equityholder assignment of {equityHolderId} from user ID of {UserId}", equityHolderId, SessionVars.UserID);
            var session = _userRepo.FindUserSessionDetailBySUID(SessionVars.SUID);
            if (!session.Validate().IsValid)
                return Request.CreateErrorResponse(HttpStatusCode.Forbidden, "Invalid user sesson");
            var success = session.AssignProxyEquityHolder(equityHolderId, Request.Headers.Authorization.Parameter);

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
        [Transaction(Web = true)]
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
        [Transaction(Web = true)]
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
        [Transaction(Web = true)]
        public HttpResponseMessage GetAccount()
        {
            _logger.LogDebug("Getting current session info");
            var user = _userRepo.FindUserSessionDetailBySUID(SessionVars.SUID);
            if (string.IsNullOrEmpty(user.LoginId))
            {
                _logger.LogDebug("Session info not found");
                return Request.CreateErrorResponse(HttpStatusCode.Forbidden, "Cannot retrieve user");
            }
            _logger.LogDebug("Returning session info for user {UserId}", user.UserId);
            
            var dto = Mapper.Map<UserSessionDTO>(user);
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
        [Transaction(Web = true)]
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
        [Transaction(Web = true)]
        public HttpResponseMessage GetAccountUI()
        {
            _logger.LogDebug("Checking UI settings");
            var user = _userRepo.FindUserSessionFullDetailBySUID(SessionVars.SUID);
            if (string.IsNullOrEmpty(user.LoginId)) return Request.CreateErrorResponse(HttpStatusCode.Forbidden, "Cannot retrieve user");
            var dto = Mapper.Map<UserSessionUIDetailDTO>(user);
            dto.SessionID = SessionVars.SessionID;
            dto.IsEmployeeOnly = _userRepo.CheckEmployeeOnlyRole(SessionVars.UserID);
            dto.IsUXFlagSet = SessionVars.AdvisorCompanyId > 0
                ? _userRepo.IsUXFlagSet(SessionVars.RoleID, SessionVars.AdvisorCompanyId)
                : _userRepo.IsUXFlagSet(SessionVars.RoleID, SessionVars.CompanyID);
            var roleCount = _userRepo.GetRoleCount(SessionVars.UserID);
            dto.HasMultipleRoles = roleCount > 1;
            var companies = _userRepo.GetCompanies(SessionVars.UserID);
            dto.HasInvestorViewRole = _userRepo.HasInvestorRole(SessionVars.UserID);
            dto.HasSection16Role = _userRepo.HasSection16Role(SessionVars.UserID);
            dto.HasMultipleCompanies = companies.Count > 1;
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
        [Transaction(Web = true)]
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
        [Transaction(Web = true)]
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
        [Transaction(Web = true)]
        public async Task<HttpResponseMessage> GetCurrentProfile(CancellationToken token)
        {
            var companyId = SessionVars.CompanyID;
            var dto = new UserProfileDTO();
            var role = _userRepo.GetRoleById(SessionVars.RoleID);

            dto.UserId = SessionVars.UserID;
            dto.RoleId = SessionVars.RoleID;
            dto.ProxyCompanyId = SessionVars.ProxyCompanyID;
            dto.ProxyEquityholderId = SessionVars.ProxyEquityHolderID;
            dto.Suid = SessionVars.SUID;
            dto.UserName = SessionVars.LoginID;
            dto.BrokerId = SessionVars.BrokerID;
            dto.SecurityLevel = SessionVars.SecurityLevel;
            dto.DefaultSchema = ConfigurationManager.AppSettings["DefaultSchema"];
            dto.RoleName = role.Name;
            dto.ConfigCompanyName = ConfigurationManager.AppSettings["CompanyName"];
            dto.Version = Assembly.GetExecutingAssembly().GetName().Version.ToString();

            var siteProfile = await _siteRepo.GetSiteProfileInfoAsync(companyId, SessionVars.RoleID, token);

            dto.ReadonlyMenusForRole = siteProfile.ReadonlyMenusForRole;
            dto.ShowClassicExperienceSwitcher = siteProfile.ShowClassicExperienceSwitcher;

            var userProfile = await _userRepo.GetUserProfileInfoAsync(SessionVars.UserID, token);

            dto.CertentSupport = userProfile.CertentSupport;
            dto.RoleCount = userProfile.RoleCount;
            dto.UserEmail = userProfile.UserEmail;

            dto.ShowChangePasswordLink = !_userRepo.GetSSOProvider(SessionVars.SUID)?.IsSSOEnabled ?? true;
            dto.CertentEmployee = _userRepo.IsCertentEmployee(SessionVars.UserID);

            var companyProfile = await _companyRepo.GetCompanyProfileInfoAsync(companyId, SessionVars.UserID, token);

            dto.CompanyCount = companyProfile.CompanyCount;
            dto.EnableAuditUI = companyProfile.EnableAuditUI;
            dto.SharePrecision = companyProfile.SharePrecision;
            dto.ShowPIU = companyProfile.ShowPIU;
            dto.PreClearanceEnabled = companyProfile.PreClearanceEnabled;
            dto.ForeignExchangeRateEnabled = companyProfile.ForeignExchangeRateEnabled;
            dto.EsppTradeRestrictionsEnabled = companyProfile.EsppTradeRestrictionsEnabled;
            dto.EnableStatisticalVolatality = companyProfile.EnableStatisticalVolatality;
            dto.CapTableAnalyticsEnabled = companyProfile.CapTableAnalyticsEnabled && 
                userProfile.CapTableAnalyticsEnabled;
            dto.ExerciseAgreementType = companyProfile.ExerciseAgreementType;
            dto.UtxEnabled = companyProfile.UtxEnabled;
            dto.SetFMVWithDBJob = companyProfile.SetFMVWithDBJob;
            dto.FasOrIrsfExpenseRewrite = companyProfile.FasOrIrsfExpenseRewrite;

            dto.Company = Mapper.Map<BasicCompanyDTO>(_companyRepo.GetBasicCompanyById(companyId));

            dto.AccessibleMenus = _featureService.FilterAccessibleMenus(companyId, 
                _siteRepo.GetAccessibleMenus(SessionVars.RoleID, this.SessionVars.CompanyID, SessionVars.UserID));
            dto.EnabledFeatures = _featureService.GetUserProfileFeatures(companyId);

            dto.EnablePendo = _schemaPropertiesRepository
                .GetSchemaPropertyValueByName("ENABLE_PENDO", "ON")
                .Equals("ON", StringComparison.InvariantCultureIgnoreCase);
            dto.EnableSeedCapital = _schemaPropertiesRepository
                .GetSchemaPropertyValueByName("ENABLE_SEED_CAPITAL", "ON")
                .Equals("ON", StringComparison.InvariantCultureIgnoreCase);
            dto.EnableTotango = _schemaPropertiesRepository
                .GetSchemaPropertyValueByName("ENABLE_TOTANGO", "OFF")
                .Equals("ON", StringComparison.InvariantCultureIgnoreCase);
            dto.EnableDocumentManagement = _schemaPropertiesRepository
                .GetSchemaPropertyValueByName("ENABLE_PRIVATE_MARKET", "OFF")
                .Equals("ON", StringComparison.InvariantCultureIgnoreCase) &&
                    _featureRepository.IsFeatureEnabled(FeatureCode.DocumentManagement, companyId).Enabled;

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
        [Transaction(Web = true)]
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
        [Transaction(Web = true)]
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
        [Transaction(Web = true)]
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
