using EM.BusinessLogic.DomainServices;
using EM.Entities;
using EM.Entities.DataAccess;
using EM.Entities.Helpers;
using EM.Entities.Repositories;
using EM.Identity;
using EM.Identity.Claims;
using EM.LegacyBridge;
using EM.Services.Enums;
using EM.Services.Helpers;
using EM.Utilities.Extensions;
using EM.Utilities.Helpers;
using Microsoft.AspNet.Identity.Owin;
using Microsoft.Owin.Security;
using Microsoft.Owin.Security.OAuth;
using Datadog.Trace.Annotations;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Web;

namespace EM.Services.Providers
{
    /// <summary>
    /// Handles the distribution of Bearer tokens and validates username/passwords
    /// </summary>
    public class AuthorizationServerProvider : OAuthAuthorizationServerProvider
    {
        private static readonly Serilog.ILogger Log = Serilog.Log.ForContext<AuthorizationServerProvider>();
        private readonly string _publicClientId;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="publicClientId">Future use for supporting 3rd parties</param>
        public AuthorizationServerProvider(string publicClientId)
        {
            if (publicClientId == null)
            {
                throw new ArgumentNullException(nameof(publicClientId));
            }

            _publicClientId = publicClientId;
        }

        /// <summary>
        /// This is where we validate user creds and construct tokens
        /// </summary>
        /// <param name="context"></param>
        /// <returns></returns>
        [Trace]
        public override async Task GrantResourceOwnerCredentials(OAuthGrantResourceOwnerCredentialsContext context)
        {
            Log.Debug("Received login request from {UserName}", context.UserName);

            if (string.IsNullOrWhiteSpace(context.UserName) || string.IsNullOrWhiteSpace(context.Password))
            {
                context.Rejected();
                return;
            }
            Log.Debug("Beginning token issuance sequence for {UserName}", context.UserName);

            var userManager = context.OwinContext.GetUserManager<EMUserManager>();

            var signIn = new SignInHelper(userManager);
            var status = await signIn.PasswordSignin(context.UserName, context.Password);
            
            Log.Debug("Sign-in status is {SignInStatus}", status);

            if (status == SignInStatusExtended.Failure)
            {
                context.SetError(SignInError.Failure, "Invalid user name or password.");
                return;
            }

            if (status == SignInStatusExtended.LockedOut || status == SignInStatusExtended.PermanentDisabled)
            {
                context.SetError(SignInError.Disabled, "Account is disabled. Contact your administrator.");
                return;
            }

            if (status == SignInStatusExtended.PasswordMustChange)
            {
                context.SetError(SignInError.PasswordMustChange, "Password must be changed.");
                return;
            }

            if (status == SignInStatusExtended.TemporaryPasswordExpired)
            {
                context.SetError(SignInError.TemporaryPasswordExpired, "Temporary password has expired.");
                return;
            }

            // register vanity url
            RegisterVanityUrl(context.Request.Uri);

            ClaimsIdentity oAuthIdentity = await signIn.GenerateClaimsIdentity(OAuthDefaults.AuthenticationType);

            // grab our IP
            var ipAddress = context.Request.GetClientIpAddress();
            if (string.IsNullOrEmpty(ipAddress))
            {
                context.SetError(SignInError.UnknownIp, "Cannot determine your IP address");
                return;
            }

            // get a suid
            var suid = SUIDGenerator.GenerateSuid();

            // see if an overridden IP is passed in
            string clientIp = "";
            context.Request.Body.Position = 0;
            string body = new StreamReader(context.Request.Body).ReadToEnd();
            var collection = HttpUtility.ParseQueryString(body);
            if (collection["client_ip"] != null)
            {
                clientIp = collection["client_ip"];
            }


            // add the SUID as a claim
            oAuthIdentity.AddClaim(new Claim(CustomClaimTypes.SUID, suid));
            oAuthIdentity.AddClaim(new Claim(CustomClaimTypes.IP, ipAddress));
            if (clientIp != "") oAuthIdentity.AddClaim(new Claim(CustomClaimTypes.ClientIP, clientIp));

            var session = new Session();
            session.RegisterOracleSession(suid, oAuthIdentity, context.Request.Uri.AbsoluteUri, string.IsNullOrEmpty(clientIp) ? ipAddress : clientIp);

            // register ourself in the old system
            var legacySession = new LegacySession();
            var oldCookie = legacySession.CreateEncryptedSUIDCookie(suid, context.Request.Uri.Host);

            // add our bridge cookie, legacy style!
            // must use HttpContext for legacy encoding (which is a bad thing). Enabling OWIN path as well.
            if (HttpContext.Current != null)
            {
                HttpContext.Current.Response.Cookies.Add(oldCookie);
            }
            else
            {
                context.Response.Cookies.Append(oldCookie.Name, oldCookie.Value);
            }

            using (var repo = new LegacyRepository(new OracleContext()))
            {
                var registrationVars = new Dictionary<string, string>();
                registrationVars.Add("VALIDIPADDRESS", "Y");
                registrationVars.Add("PROXY_EQUITYHOLDER_USERID", oAuthIdentity.GetUserID(false));
                repo.RegisterMultipleSessionVars(suid, registrationVars, false);
            }

            // update the token expiration to 1 day. 
            context.Options.AccessTokenExpireTimeSpan = new TimeSpan(1, 0, 0, 0);

            // TODO - once sys is decommissioned, read the below
            // The below is disabled until such time as the sys project goes away. We are now treating tokens the same as SUID cookies
            // in that they don't expire and we are relying on the database to handle expiration.

            //using (var oracleContext = new OracleContext())
            //{
            //    using (var repo = new UserRepository(oracleContext, new CompanyRepository(oracleContext),
            //            new EquityHolderRepository(new OracleContext()), new LegacyRepository(new OracleContext())))
            //    {
            //        var helper = new TokenHelper(repo);
            //        decimal bearerTokenTTL = helper.GetBearerTokenTimeout(suid);
            //        context.Options.AccessTokenExpireTimeSpan = new TimeSpan(0, 0, 0, bearerTokenTTL.ToInt());
            //    }
            //}

            // wipe out any other logged in sessions
            //using (var oracleContext = new OracleContext())
            //{
            //    using (
            //        var userRepo = new UserRepository(oracleContext, new CompanyRepository(oracleContext),
            //                new EquityHolderRepository(oracleContext), new LegacyRepository(oracleContext)))
            //    {
            //        var idClaim = oAuthIdentity.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier) ?? new Claim("null", "0");
            //        int userID = idClaim.Value.ToInt();
            //        var loginId =
            //            oracleContext.BS__EMS_USERS.Where(x => x.USERID == userID)
            //                .Select(x => x.LOGINID)
            //                .FirstOrDefault();
            //        //userRepo.LogoutOtherSessions(suid,loginId);
            //    }
            //}

            // check if we have 1 role or 1 company, and assign them if so
            using (var oracleContext = new OracleContext())
            {
                using (var legacyRepo = new LegacyRepository(oracleContext))
                using (var userRepo = new UserRepository(oracleContext, new CompanyRepository(oracleContext, new BrokerRepository(oracleContext),
                    new SchemaPropertiesRepository(oracleContext), new FeatureRepository(oracleContext)),
                    new EquityHolderRepository(oracleContext, new BrokerRepository(oracleContext), new FeatureRepository(oracleContext), new UserManagementRepository(oracleContext), new LongSharesQueryFactory(oracleContext, new LongSharesEnumTranslator())), legacyRepo, new WorkflowRepository(oracleContext, new ConnectorRepository(oracleContext))))
                {
                    var userSession = userRepo.FindUserSessionDetailBySUID(suid);
                    var availableRoles = userRepo.GetAvailableRolesForSignIn(userSession.UserId);
                    if (availableRoles.Count == 1)
                    {
                        if (availableRoles.First().Id == 2)
                        {
                            var companyResult = userSession.AssignParticipantCompanyRole(null);
                            if (companyResult != "Success")
                            {
                                if (companyResult == "CompanySuspended")
                                {
                                    context.SetError(SignInError.CompanySuspended, "Your company is currently suspended. Please contact Certent Customer Support.");
                                    return;
                                }
                                if (companyResult == "NoAccess")
                                {
                                    context.SetError(SignInError.NoAccess, "Invalid user sesson.");
                                    return;
                                }
                                if (companyResult == "MissingRole")
                                {
                                    context.SetError(SignInError.MissingRole, "Unable to set participant settings.");
                                    return;
                                }
                            }
                        }
                        else
                        {
                            userSession.AssignRole(availableRoles.First().Id);
                        }
                    }
                }
            }



            // set the community URL
            if (collection["community"] != null)
            {
                using (var repo = new LegacyRepository(new OracleContext()))
                {
                    repo.RegisterSessionVar(suid, "RETURNURL", collection["community"]);
                }
            }

            AuthenticationProperties properties = CreateProperties(signIn.User.UserName, suid, ipAddress, clientIp);
            AuthenticationTicket ticket = new AuthenticationTicket(oAuthIdentity, properties);
            context.Validated(ticket);
            context.Request.Context.Authentication.SignIn(oAuthIdentity);
            
            if (HttpContext.Current != null)
            {
                Log.Debug("Response cookie names: {CookieNames}", string.Join(", ", HttpContext.Current.Response.Cookies.AllKeys));
            }
            
            Log.Information("Token issuance sequence complete for {UserName}", context.UserName);
        }



        /// <summary>
        /// This is where we add additional information into the token
        /// </summary>
        /// <param name="context"></param>
        /// <returns></returns>
        [Trace]
        public override Task TokenEndpoint(OAuthTokenEndpointContext context)
        {
            foreach (KeyValuePair<string, string> property in context.Properties.Dictionary)
            {
                context.AdditionalResponseParameters.Add(property.Key, property.Value);
            }

            return Task.FromResult<object>(null);
        }

        /// <summary>
        /// Used for external login support (not needed today)
        /// </summary>
        /// <param name="context"></param>
        /// <returns></returns>
        [Trace]
        public override Task ValidateClientAuthentication(OAuthValidateClientAuthenticationContext context)
        {
            // Resource owner password credentials does not provide a client ID.
            if (context.ClientId == null)
            {
                context.Validated();
            }

            return Task.FromResult<object>(null);
        }

        /// <summary>
        /// Used for external login support (not needed today)
        /// </summary>
        /// <param name="context"></param>
        /// <returns></returns>
        [Trace]
        public override Task ValidateClientRedirectUri(OAuthValidateClientRedirectUriContext context)
        {
            if (context.ClientId == _publicClientId)
            {
                Uri expectedRootUri = new Uri(context.Request.Uri, "/");

                if (expectedRootUri.AbsoluteUri == context.RedirectUri)
                {
                    context.Validated();

                }
            }
            return Task.FromResult<object>(null);
        }

        /// <summary>
        /// Loads up properties into the context that will be put into the token
        /// </summary>
        /// <param name="userName"></param>
        /// <param name="suid"></param>
        /// <param name="ipAddress"></param>
        /// <param name="clientIpAddress"></param>
        /// <returns></returns>
        [Trace]
        public static AuthenticationProperties CreateProperties(string userName, string suid, string ipAddress, string clientIpAddress)
        {
            IDictionary<string, string> data = new Dictionary<string, string>
            {
                { "userName", userName },
                { "suid", suid },
                { "ipaddress",ipAddress},
                { "clientipaddress", clientIpAddress}
            };
            return new AuthenticationProperties(data);
        }



        /// <summary>
        /// Used to synchronize files based on vanity URL
        /// </summary>
        /// <param name="uri"></param>
        [Trace]
        private void RegisterVanityUrl(Uri uri)
        {
            try
            {
                var vanityUrl = uri.GetSubdomain();
                if (!vanityUrl.Contains("www") && !vanityUrl.Contains("echo") && !vanityUrl.Contains("localhost") && vanityUrl.Length > 0)
                {
                    using (var oracleContext = new OracleContext())
                    {
                        var companyRepository = new CompanyRepository(oracleContext,
                            new BrokerRepository(oracleContext), new SchemaPropertiesRepository(oracleContext),
                            new FeatureRepository(oracleContext));
                        var userRepository = new UserRepository(oracleContext, companyRepository,
                            new EquityHolderRepository(oracleContext,
                                new BrokerRepository(oracleContext), new FeatureRepository(oracleContext), new UserManagementRepository(oracleContext), new LongSharesQueryFactory(oracleContext, new LongSharesEnumTranslator())),
                            new LegacyRepository(oracleContext), new WorkflowRepository(oracleContext, new ConnectorRepository(oracleContext)));
                        using (var siteRepo = new SiteRepository(oracleContext, userRepository, new FeatureRepository(oracleContext), new SchemaPropertiesRepository(oracleContext)))
                        {
                            if (!siteRepo.IsNameReserved(vanityUrl))
                            {
                                using (var companyRepo = new CompanyRepository(oracleContext, new BrokerRepository(oracleContext), new SchemaPropertiesRepository(oracleContext), new FeatureRepository(oracleContext)))
                                {
                                    var companyId = companyRepo.GetCompanyIdByURL(vanityUrl);
                                    var channelPartnerId = siteRepo.GetChannelPartnerId(vanityUrl);
                                    var synchronizer = new FileSynchronizer("/", new ServerPathProvider());
                                    try
                                    {
                                        synchronizer.SynchronizeCompanyFiles(companyId);
                                        synchronizer.SynchronizeCompanyFiles(channelPartnerId);
                                    }
                                    catch (Exception ex)
                                    {
                                        Log.Warning(ex, "Vanity URL company file sync failed");
                                    }

                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Unable to process vanity URL");
            }

        }
    }
}