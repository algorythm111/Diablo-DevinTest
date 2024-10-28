using System;
using System.Linq;
using System.Security.Claims;
using EM.Entities;
using EM.Utilities.Extensions;
using Oracle.ManagedDataAccess.Client;
using Datadog.Trace.Annotations;
using System.Security.Policy;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace EM.Identity
{
    /// <summary>
    /// Custom logic to interface with existing Oracle based session management.
    /// </summary>
    public class Session
    {
        private static readonly Serilog.ILogger log = Serilog.Log.ForContext<Session>();

        [Trace]
        public bool RegisterOracleSession(string suid, ClaimsIdentity userIdentity, string url, string clientIpAddress)
        {
            try
            {
                using (var context = new OracleContext())
                {
                    var idClaim = userIdentity.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier) ??
                                  new Claim("null", "0");
                    var isAuth = userIdentity.IsAuthenticated ? "Y" : "N";

                    int userID = idClaim.Value.ToInt();
                    var securityLevel = 0;

                    var p1 = new OracleParameter("SITEID", "4");                    
                    var p2 = new OracleParameter("SUID", suid);
                    var p3 = new OracleParameter("URL", url);
                    var p4 = new OracleParameter("IPADDRESS", clientIpAddress);
                    var p5 = new OracleParameter("BROWSERINFO", "REDIRECT FROM NEW SITE");
                    var p6 = new OracleParameter("USERID", userID);
                    var p7 = new OracleParameter("LOGGEDINFLAG", isAuth);
                    var p8 = new OracleParameter("SECURITYLEVEL", securityLevel);

                    var parameters = new object[] { p1, p2, p3, p4, p5, p6, p7, p8 };

                    // must use raw SQL as we are calling a sequence incrementer which EF doesn't support
                    //we don't need to log audit history here. Audti history is computed only after this statement
                    context.Database.ExecuteSqlCommand(
                        "INSERT INTO BS__EMS_WEB_SITE_SESSION (SessionID, WebSiteLayoutID, SUID, URL, TimeStamp, RemoteIPAddress, BrowserInfo, UserID,LoggedInFlag,SecurityLevel) SELECT SEQ_EMS_WEB_SITE_SESSIONID.NextVal, :SITEID, :SUID, :URL, SYSDATE, :IPADDRESS, :BROWSERINFO, :USERID, :LOGGEDINFLAG, :SECURITYLEVEL FROM DUAL",
                        parameters);
                }
            }
            catch (Exception ex)
            {
                log.Error(ex, "Failed to register Oracle session");
                return false;
            }
            return true;
        }

      
    }

   
}