using System;
using System.Threading.Tasks;
using System.Web;
using EM.Entities;
using EM.Entities.DataAccess;
using EM.Entities.Helpers;
using EM.Entities.Repositories;
using EM.Entities.Repositories.Validation;
using EM.LegacyBridge;
using EM.Services.Helpers;
using EM.Services.Security;
using Microsoft.Owin.Security;
using Microsoft.Owin.Security.Infrastructure;
using NewRelic.Api.Agent;

namespace EM.Services.Providers
{
    /// <summary>
    /// Handles plumbing for refresh tokens
    /// </summary>
    public class RefreshTokenProvider : IAuthenticationTokenProvider
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// Creates a refresh token that can be used exactly once.
        /// </summary>
        /// <param name="context"></param>
        /// <returns></returns>
#pragma warning disable 1998
        [Transaction]
        public async Task CreateAsync(AuthenticationTokenCreateContext context)
#pragma warning restore 1998
        {
            var guid = Guid.NewGuid().ToString();

            using (var oracleContext = new OracleContext())
            {
                using (var repo = new UserRepository(oracleContext, new CompanyRepository(oracleContext, new BrokerRepository(oracleContext),
                    new SchemaPropertiesRepository(oracleContext), new FeatureRepository(oracleContext)),
                        new EquityHolderRepository(oracleContext,new EquityHolderValidationRepository(oracleContext), new BrokerRepository(oracleContext), new FeatureRepository(oracleContext),new LongSharesQueryFactory(oracleContext,new LongSharesEnumTranslator())),
                        new LegacyRepository(new OracleContext()), new WorkflowRepository(oracleContext)))
                {
                    try
                    {
                        string suid = context.Ticket.Properties.Dictionary["suid"] ?? "";
                        
                        // TODO - once the sys project is decommissioned, update the expiration to a proper time as we will be adding this layer of security
                        var refreshTokenProperties = new AuthenticationProperties(context.Ticket.Properties.Dictionary)
                        {
                            IssuedUtc = context.Ticket.Properties.IssuedUtc,
                            ExpiresUtc = DateTime.UtcNow.AddDays(1)
                        };
                        var refreshTokenTicket = new AuthenticationTicket(context.Ticket.Identity, refreshTokenProperties);
                        var serializedTicket = TicketHelper.SerializeTicket(refreshTokenTicket);

                        // send back the SUID legacy cookie
                        var legacySession = new LegacySession();
                        var oldCookie = legacySession.CreateEncryptedSUIDCookie(suid, context.Request.Uri.Host);
                        // must use HttpContext for legacy encoding (which is a bad thing). Enabling OWIN path as well.
                        if (HttpContext.Current != null)
                        {
                            HttpContext.Current.Response.Cookies.Add(oldCookie);
                        }
                        else
                        {
                            context.Response.Cookies.Append(oldCookie.Name, oldCookie.Value);
                        }

                        repo.SaveRefreshToken(guid, serializedTicket, refreshTokenProperties.IssuedUtc.Value.LocalDateTime, refreshTokenProperties.ExpiresUtc.Value.LocalDateTime);

                        // store only the hash?
                        context.SetToken(guid);
                    }
                    catch (Exception ex)
                    {
                        log.Error("Unable to create refresh token",ex);
                    }
                    
                }
            }

        }

        /// <summary>
        /// When we receive a request to turn a refresh token into a new access token.
        /// </summary>
        /// <param name="context"></param>
        /// <returns></returns>
#pragma warning disable 1998
        [Transaction]
        public async Task ReceiveAsync(AuthenticationTokenReceiveContext context)
#pragma warning restore 1998
        {
            using (var oracleContext = new OracleContext())
            {
                using (var repo = new UserRepository(oracleContext, new CompanyRepository(oracleContext, new BrokerRepository(oracleContext),
                    new SchemaPropertiesRepository(oracleContext), new FeatureRepository(oracleContext)),
                    new EquityHolderRepository(oracleContext, new EquityHolderValidationRepository(oracleContext), new BrokerRepository(oracleContext), new FeatureRepository(oracleContext),new LongSharesQueryFactory(oracleContext,new LongSharesEnumTranslator())),
                    new LegacyRepository(oracleContext), new WorkflowRepository(oracleContext)))
                {
                    var serializedTicket = repo.RetrieveRefreshToken(context.Token);
                    if (serializedTicket == null)
                    {
                        context.Response.StatusCode = 403;
                        context.Response.ReasonPhrase = "Invalid refresh token";
                        return;
                    }
                    var ticket = TicketHelper.DeserializeTicket(serializedTicket);

                    try
                    {
                        if (ticket != null)
                        {
                            // is our IP the same?
                            var identity = ticket.Identity;
                            var sessionVars = identity.CreateSessionValues();
                            if (sessionVars.SessionID == 0)
                            {
                                context.Response.StatusCode = 403;
                                context.Response.ReasonPhrase = "Invalid refresh token";
                                return;
                            }


                            string currentIp = context.Request.RemoteIpAddress;
                            var validator = new IPValidator(repo);
                            bool valid = validator.IPVerified(sessionVars.IPAddress, sessionVars.ClientIPAddress, currentIp, sessionVars.CompanyID, sessionVars.RoleID);
                            if (!valid)
                            {
                                // if the check fails, remove the token and throw it away. re-login will be required.
                                context.Response.StatusCode = 403;
                                context.Response.ReasonPhrase = "Invalid refresh token";
                                return;
                            }

                            var refresher = new OracleSessionRefresher();
                            refresher.Refresh(sessionVars.SUID);

                            context.SetTicket(ticket);
                        }
                    }
                    catch (Exception ex)
                    {
                        log.Error("Unable to generate refresh token. Likely expired.",ex);
                    }
                    
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="context"></param>
        [Transaction]
        public async void Create(AuthenticationTokenCreateContext context)
        {
            await CreateAsync(context);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="context"></param>
        [Transaction]
        public async void Receive(AuthenticationTokenReceiveContext context)
        {
            await ReceiveAsync(context);
        }
    }
}