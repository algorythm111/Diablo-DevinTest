using System;
using System.Globalization;
using System.Linq;
using System.Security.Claims;
using System.Security.Principal;
using EM.Entities;
using Microsoft.AspNet.Identity;
using Datadog.Trace.Annotations;

namespace EM.Identity.Claims
{
    public static class ClaimsExtensions
    {
        [Trace]
        public static ClaimsIdentity Enrich(this ClaimsIdentity identity)
        {
            var idClaim = identity.Claims.FirstOrDefault(x => x.Type == CustomClaimTypes.SUID);
            if (idClaim != null)
            {
                using (var context = new OracleContext())
                {
                    // suid & ip are always in the base claim collection, no need to set
                    string suid = idClaim.Value;
                    var sessionUser = context.BS__EMS_WEB_SITE_SESSIONS.Select(x=>new 
                    {   x.SUID,
                        USERID = x.USERID ?? 0,
                        x.SESSIONID,
                        ROLEID = x.ROLEID ?? 0,
                        COMPANYID = x.COMPANYID ?? 0,
                        BROKERID = (decimal?)context.EMS_CONNECTOR_COMPANY.Where(y=>y.COMPANYID == x.COMPANYID).Max(y=>y.EMS_CONNECTOR.COMPANYID) ?? 0,
                        BROKERINTERFACEID = x.BROKERINTERFACEID ?? 0,
                        SECURITYLEVEL = x.SECURITYLEVEL ?? 0,
                        x.BS__EMS_USER.LOGINID,
                        PARENTROLEID = x.BS__EMS_ROLE.PARENTROLEID ?? 0,
                        SessionVars = x.BS__EMS_WEB_SITE_SESSION_VAR,
                        LOGISESSIONID = x.LOGISESSIONID != null ? x.LOGISESSIONID : Guid.Empty,
                        DATADISCOVERYSESSIONID = x.DATADISCOVERYSESSIONID != null ? x.DATADISCOVERYSESSIONID : Guid.Empty

                    }).FirstOrDefault(x => x.SUID == suid);
                     
                    if (sessionUser == null) return identity;

                    // this should generally be already present, but derive from suid if not
                    if (identity.HasClaim(x => x.Type == ClaimTypes.NameIdentifier))
                        identity.RemoveClaim(identity.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier));
                    identity.AddClaim(new Claim(ClaimTypes.NameIdentifier,sessionUser.USERID.ToString(CultureInfo.InvariantCulture)));

                    if (identity.HasClaim(x => x.Type == CustomClaimTypes.Session))
                        identity.RemoveClaim(identity.Claims.FirstOrDefault(x => x.Type == CustomClaimTypes.Session));
                    identity.AddClaim(new Claim(CustomClaimTypes.Session, sessionUser.SESSIONID.ToString(CultureInfo.InvariantCulture)));

                    // role ID
                    if (identity.HasClaim(x => x.Type == ClaimTypes.Role))
                        identity.RemoveClaim(identity.Claims.FirstOrDefault(x => x.Type == ClaimTypes.Role));
                    identity.AddClaim(new Claim(ClaimTypes.Role, sessionUser.ROLEID.ToString()));
                    // company ID
                    if (identity.HasClaim(x => x.Type == CustomClaimTypes.Company))
                        identity.RemoveClaim(identity.Claims.FirstOrDefault(x => x.Type == CustomClaimTypes.Company));
                    identity.AddClaim(new Claim(CustomClaimTypes.Company, sessionUser.COMPANYID.ToString()));
                    // broker ID
                    if (identity.HasClaim(x => x.Type == CustomClaimTypes.Broker))
                        identity.RemoveClaim(identity.Claims.FirstOrDefault(x => x.Type == CustomClaimTypes.Broker));
                    identity.AddClaim(new Claim(CustomClaimTypes.Broker, sessionUser.BROKERID.ToString()));
                    // broker interface ID
                    if (identity.HasClaim(x => x.Type == CustomClaimTypes.BrokerInterface))
                        identity.RemoveClaim(identity.Claims.FirstOrDefault(x => x.Type == CustomClaimTypes.BrokerInterface));
                    identity.AddClaim(new Claim(CustomClaimTypes.BrokerInterface, sessionUser.BROKERINTERFACEID.ToString()));
                    // security level
                    if (identity.HasClaim(x => x.Type == CustomClaimTypes.SecurityLevel))
                        identity.RemoveClaim(identity.Claims.FirstOrDefault(x => x.Type == CustomClaimTypes.SecurityLevel));
                    identity.AddClaim(new Claim(CustomClaimTypes.SecurityLevel, sessionUser.SECURITYLEVEL.ToString()));
                    // loginid
                    if (identity.HasClaim(x => x.Type == CustomClaimTypes.LoginID))
                        identity.RemoveClaim(identity.Claims.FirstOrDefault(x => x.Type == CustomClaimTypes.LoginID));
                    identity.AddClaim(new Claim(CustomClaimTypes.LoginID, sessionUser.LOGINID));
                    // parent role id
                    if (identity.HasClaim(x => x.Type == CustomClaimTypes.ParentRoleID))
                        identity.RemoveClaim(identity.Claims.FirstOrDefault(x => x.Type == CustomClaimTypes.ParentRoleID));
                    identity.AddClaim(new Claim(CustomClaimTypes.ParentRoleID, sessionUser.PARENTROLEID.ToString(CultureInfo.InvariantCulture)));

                    // proxy equityholder id
                    var proxyEqhSessionVar = sessionUser.SessionVars.FirstOrDefault(x => x.SESSIONID == sessionUser.SESSIONID && x.KEY == "PROXY_EQUITYHOLDERID");
                    if (proxyEqhSessionVar != null)
                    {
                        if (identity.HasClaim(x => x.Type == CustomClaimTypes.ProxyEquityHolderID))
                            identity.RemoveClaim(identity.Claims.FirstOrDefault(x => x.Type == CustomClaimTypes.ProxyEquityHolderID));
                        identity.AddClaim(new Claim(CustomClaimTypes.ProxyEquityHolderID, proxyEqhSessionVar.VALUE));
                    }

                    // proxy company id
                    var proxyCompanySessionVar = sessionUser.SessionVars.FirstOrDefault(x => x.SESSIONID == sessionUser.SESSIONID && x.KEY == "PROXY_COMPANYID");
                    if (proxyCompanySessionVar != null)
                    {
                        if (identity.HasClaim(x => x.Type == CustomClaimTypes.ProxyCompanyID))
                            identity.RemoveClaim(identity.Claims.FirstOrDefault(x => x.Type == CustomClaimTypes.ProxyCompanyID));
                        identity.AddClaim(new Claim(CustomClaimTypes.ProxyCompanyID, proxyCompanySessionVar.VALUE));
                    }

                    // Logi session Id
                    if (sessionUser.LOGISESSIONID != null)
                    {
                        if (identity.HasClaim(x => x.Type == CustomClaimTypes.LogiSessionId))
                            identity.RemoveClaim(identity.Claims.FirstOrDefault(x => x.Type == CustomClaimTypes.LogiSessionId));
                        identity.AddClaim(new Claim(CustomClaimTypes.LogiSessionId, sessionUser.LOGISESSIONID == Guid.Empty ? "" : sessionUser.LOGISESSIONID.ToString()));
                    }
                    // Data Discovery Session Id
                    if (sessionUser.DATADISCOVERYSESSIONID != null)
                    {
                        if (identity.HasClaim(x => x.Type == CustomClaimTypes.DataDiscoverySessionId))
                            identity.RemoveClaim(identity.Claims.FirstOrDefault(x => x.Type == CustomClaimTypes.DataDiscoverySessionId));
                        identity.AddClaim(new Claim(CustomClaimTypes.DataDiscoverySessionId, sessionUser.DATADISCOVERYSESSIONID == Guid.Empty ? "" : sessionUser.DATADISCOVERYSESSIONID.ToString()));
                    }
                }
            }

            return identity;
        }

        [Trace]
        public static string GetSUID(this IIdentity identity)
        {
            var claimsIdentity = identity as ClaimsIdentity;
            // no need to enrich the SUID claim as it is always present due to Bearer token
            var suid = claimsIdentity.FindFirstValue(CustomClaimTypes.SUID) ?? "";
            return suid;
        }

        [Trace]
        public static string GetIP(this IIdentity identity)
        {
            var claimsIdentity = identity as ClaimsIdentity;
            var ip = claimsIdentity.FindFirstValue(CustomClaimTypes.IP) ?? "";
            return ip;
        }

        [Trace]
        public static string GetClientIP(this IIdentity identity)
        {
            var claimsIdentity = identity as ClaimsIdentity;
            var ip = claimsIdentity.FindFirstValue(CustomClaimTypes.ClientIP) ?? "";
            return ip;
        }

        [Trace]
        public static string GetSessionID(this IIdentity identity, bool enrich = true)
        {
            var claimsIdentity = identity as ClaimsIdentity;
            if (enrich) claimsIdentity.Enrich();
            var companyId = claimsIdentity.FindFirstValue(CustomClaimTypes.Session) ?? "";
            return companyId;
        }

        [Trace]
        public static string GetUserID(this IIdentity identity, bool enrich = true)
        {
            var claimsIdentity = identity as ClaimsIdentity;
            if (enrich) claimsIdentity.Enrich();
            var userid = claimsIdentity.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
            return userid;
        }

        [Trace]
        public static string GetLoginID(this IIdentity identity, bool enrich = true)
        {
            var claimsIdentity = identity as ClaimsIdentity;
            if (enrich) claimsIdentity.Enrich();
            var loginid = claimsIdentity.FindFirstValue(CustomClaimTypes.LoginID) ?? "";
            return loginid;
        }

        [Trace]
        public static string GetCompanyID(this IIdentity identity, bool enrich = true)
        {
            var claimsIdentity = identity as ClaimsIdentity;
            if (enrich) claimsIdentity.Enrich();
            var companyId = claimsIdentity.FindFirstValue(CustomClaimTypes.Company) ?? "";
            return companyId;
        }

        [Trace]
        public static string GetRoleID(this IIdentity identity, bool enrich = true)
        {
            var claimsIdentity = identity as ClaimsIdentity;
            if (enrich) claimsIdentity.Enrich();
            var roleId = claimsIdentity.FindFirstValue(ClaimTypes.Role) ?? "";
            return roleId;
        }

        [Trace]
        public static string GetBrokerID(this IIdentity identity, bool enrich = true)
        {
            var claimsIdentity = identity as ClaimsIdentity;
            if (enrich) claimsIdentity.Enrich();
            var brokerId = claimsIdentity.FindFirstValue(CustomClaimTypes.Broker) ?? "";
            return brokerId;
        }

        [Trace]
        public static string GetBrokerInterfaceID(this IIdentity identity, bool enrich = true)
        {
            var claimsIdentity = identity as ClaimsIdentity;
            if (enrich) claimsIdentity.Enrich();
            var brokerInterfaceId = claimsIdentity.FindFirstValue(CustomClaimTypes.BrokerInterface) ?? "";
            return brokerInterfaceId;
        }

        [Trace]
        public static string GetSecurityLevel(this IIdentity identity, bool enrich = true)
        {
            var claimsIdentity = identity as ClaimsIdentity;
            if (enrich) claimsIdentity.Enrich();
            var securityLevel = claimsIdentity.FindFirstValue(CustomClaimTypes.SecurityLevel) ?? "";
            return securityLevel;
        }

        [Trace]
        public static string GetEquityHolderID(this IIdentity identity, bool enrich = true)
        {
            var claimsIdentity = identity as ClaimsIdentity;
            if (enrich) claimsIdentity.Enrich();
            var equityHolderID = claimsIdentity.FindFirstValue(CustomClaimTypes.EquityHolderID) ?? "";
            return equityHolderID;
        }

        [Trace]
        public static string GetProxyEquityHolderID(this IIdentity identity, bool enrich = true)
        {
            var claimsIdentity = identity as ClaimsIdentity;
            if (enrich) claimsIdentity.Enrich();
            var proxyEquityHolderID = claimsIdentity.FindFirstValue(CustomClaimTypes.ProxyEquityHolderID) ?? "";
            return proxyEquityHolderID;
        }

        [Trace]
        public static string GetProxyCompanyID(this IIdentity identity, bool enrich = true)
        {
            var claimsIdentity = identity as ClaimsIdentity;
            if (enrich) claimsIdentity.Enrich();
            var proxyCompany = claimsIdentity.FindFirstValue(CustomClaimTypes.ProxyCompanyID) ?? "";
            return proxyCompany;
        }

        [Trace]
        public static string GetBrokerCompanyID(this IIdentity identity, bool enrich = true)
        {
            var claimsIdentity = identity as ClaimsIdentity;
            if (enrich) claimsIdentity.Enrich();
            var proxyCompany = claimsIdentity.FindFirstValue(CustomClaimTypes.BrokerCompanyID) ?? "";
            return proxyCompany;
        }

        [Trace]
        public static string GetParentRoleID(this IIdentity identity, bool enrich = true)
        {
            var claimsIdentity = identity as ClaimsIdentity;
            if (enrich) claimsIdentity.Enrich();
            var proxyCompany = claimsIdentity.FindFirstValue(CustomClaimTypes.ParentRoleID) ?? "";
            return proxyCompany;
        }

        [Trace]
        public static string GetLogiSessionID(this IIdentity identity, bool enrich = true)
        {
            var claimsIdentity = identity as ClaimsIdentity;
            if (enrich) claimsIdentity.Enrich();
            var logiSessionId = claimsIdentity.FindFirstValue(CustomClaimTypes.LogiSessionId) ?? "";
            return logiSessionId;
        }
    }
}
