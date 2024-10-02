using System.Collections.Generic;
using System.Net.Http;
using System.Security.Claims;
using System.Security.Principal;
using System.Web.Http.Controllers;
using EM.BusinessLogic.Enums;
using EM.BusinessLogic.Users;
using EM.Identity.Claims;
using EM.Utilities.Extensions;
using NewRelic.Api.Agent;

namespace EM.Services.Helpers
{
    /// <summary>
    /// Helpers to get session data in/out of a HTTP
    /// </summary>
    public static class SessionExtensions
    {
        /// <summary>
        /// Fetches the SessionVars that have been loaded into the request from the BuildClaimsAttribute (part of BaseController)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [Transaction]
        public static SessionValues LoadSessionValues(this HttpRequestMessage request)
        {

            var sessionVars = new SessionValues();
            object varObj;
            if (request.Properties.TryGetValue("SessionVars", out varObj))
            {
                sessionVars = (SessionValues) varObj;
            }
            return sessionVars;
        }

        /// <summary>
        /// Rehydrates session variables based on your SUID claim in your HTTP context
        /// </summary>
        /// <param name="actionContext"></param>
        /// <returns></returns>
        [Transaction]
        public static SessionValues CreateSessionValues(this HttpActionContext actionContext)
        {
            var id = actionContext.RequestContext.Principal.Identity as ClaimsIdentity;
            if (id == null) return new SessionValues();

            // see if the session values have already been loaded from an earlier filter
            var sessionVars = actionContext.Request.LoadSessionValues();
            if (string.IsNullOrEmpty(sessionVars.SUID))
            {
                sessionVars = LoadValues(id);
                actionContext.Request.Properties.Add("SessionVars",sessionVars);
            }
            
            return sessionVars;
        }

        /// <summary>
        /// Returns a copy of the <see cref="SessionValues"/> object but without the Login ID and IP addresses
        /// </summary>
        /// <param name="sessionValues"></param>
        /// <returns></returns>
        [Transaction]
        public static SessionValues StripPii(this SessionValues sessionValues)
        {
            return new SessionValues
            {
                AdvisorCompanyId = sessionValues.AdvisorCompanyId,
                SessionID = sessionValues.SessionID,
                UserID = sessionValues.UserID,
                SUID = sessionValues.SUID,
                CompanyID = sessionValues.CompanyID,
                RoleID = sessionValues.RoleID,
                ParentRoleID = sessionValues.ParentRoleID,
                BrokerID = sessionValues.BrokerID,
                BrokerCompanyID = sessionValues.BrokerCompanyID,
                BrokerInterfaceID = sessionValues.BrokerInterfaceID,
                SecurityLevel = sessionValues.SecurityLevel,
                EquityHolderID = sessionValues.EquityHolderID,
                LoginID = "",
                ProxyEquityHolderID = sessionValues.ProxyEquityHolderID,
                ProxyCompanyID = sessionValues.ProxyCompanyID,
                IPAddress = "",
                ClientIPAddress = "",
                AccessiblePaths = new List<string>(sessionValues.AccessiblePaths),
                LogiSessionId = sessionValues.LogiSessionId,
            };
        }

        /// <summary>
        /// Rehydrates session variables based on your SUID claim in a supplied idenitty
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Transaction]
        public static SessionValues CreateSessionValues(this IIdentity id)
        {
            var claimsIdentity = id as ClaimsIdentity;
            var sessionVars = LoadValues(claimsIdentity);
            return sessionVars;
        }

        [Trace]
        private static SessionValues LoadValues(ClaimsIdentity id)
        {
            var enrichedId = id.Enrich();
            var sessionVars = new SessionValues
            {
                SUID = id.GetSUID().ToUpper(),
                IPAddress = id.GetIP().ToUpper(),
                ClientIPAddress = id.GetClientIP().ToUpper(),
                SessionID = enrichedId.GetSessionID(false).ToInt(),
                UserID = enrichedId.GetUserID(false).ToInt(),
                CompanyID = enrichedId.GetCompanyID(false).ToInt(),
                RoleID = enrichedId.GetRoleID(false).ToInt(),
                SecurityLevel = enrichedId.GetSecurityLevel(false).ToInt(),
                BrokerID = enrichedId.GetBrokerID(false).ToInt(),
                BrokerInterfaceID = enrichedId.GetBrokerInterfaceID(false).ToInt(),
                EquityHolderID = enrichedId.GetEquityHolderID(false).ToInt(),
                LoginID = enrichedId.GetLoginID(false),
                ProxyEquityHolderID = enrichedId.GetProxyEquityHolderID(false).ToInt(),
                ProxyCompanyID = enrichedId.GetProxyCompanyID(false).ToInt(),
                BrokerCompanyID = enrichedId.GetBrokerCompanyID(false).ToInt(),
                ParentRoleID = enrichedId.GetParentRoleID(false).ToInt(),
                LogiSessionId = enrichedId.GetLogiSessionID(false)
            };

            // Adjust session company ID value if current role is the "New Advisor" role
            //   this is done to ensure API calls are done in the context
            //   of the proxy company as opposed to the Advisor company
            if (sessionVars.RoleID == (int)RoleEnum.NewAdvisor) {
                sessionVars.AdvisorCompanyId = sessionVars.CompanyID;
                sessionVars.CompanyID = sessionVars.ProxyCompanyID;
            }

            return sessionVars;
        }

        //TODO - review Sean's VB code
        [Trace]
        private static void vb_code_from_sean()
        {

            //    DBCmd.CommandText = "SELECT U.LOGINID, S.SESSIONID, S.WEBSITELAYOUTID, S.USERID, S.ROLEID, S.PARENTROLEID, C.FIRSTNAME, C.LASTNAME, " & _
            //                    "       S.LOGGEDINFLAG, NVL(R.PROXYEQUITYHOLDERIDREQUIRED, 'N') AS PROXYEQUITYHOLDERIDREQUIRED, " & _
            //                    "       S.SECURITYLEVEL, S.COMPANYID, NVL(U.PASSWORDMUSTCHANGE, 'N') AS PASSWORDMUSTCHANGE, " & _
            //                    "       CO.COMPANYNAME, CO.CHANNELPARTNERID," & _
            //                    "       F_EMS_COMPANY_DATE_FORMAT(S.COMPANYID, 2) AS DATEFORMAT, F_EMS_BASE_CURRENCY_SYMBOL(S.COMPANYID) AS CURRENCYFORMAT, " & _
            //                   "       NVL(R.COMPANYREQUIRED, 'N') AS COMPANYREQUIRED, U.CONTACTINFOID " & _
            //                    "  FROM BS__EMS_WEB_SITE_SESSION S, BS__EMS_USER U, BS__EMS_ROLE R, BS__EMS_CONTACT_INFO C, BS__EMS_COMPANY CO " & _
            //                    "  WHERE S.SUID = :SUID " & _
            //                    "   AND U.USERID (+) = S.USERID " & _
            //                    "   AND R.ROLEID (+) = S.ROLEID " & _
            //                    "   AND C.CONTACTINFOID (+) = U.CONTACTINFOID " & _
            //                    "   AND CO.COMPANYID (+) = S.COMPANYID "
            //DBCmd.Parameters.Add(":SUID", OracleType.VarChar, 32).Value = _SUID



            //_WebSiteID = IIf(IsDBNull(DBRdr("WEBSITELAYOUTID")), 0, DBRdr("WEBSITELAYOUTID"))
            //_LoginID = IIf(IsDBNull(DBRdr("LOGINID")), "", DBRdr("LOGINID"))
            //_CompanyRequired = DBRdr("COMPANYREQUIRED")
            //_ParentRoleID = IIf(IsDBNull(DBRdr("PARENTROLEID")), 0, DBRdr("PARENTROLEID"))
            // _IsLoggedIn = IIf(DBRdr("LOGGEDINFLAG") = "Y", True, False)
            // _CompanyName = DBRdr("COMPANYNAME").ToString
            //_ChannelPartnerID = IIf(IsDBNull(DBRdr("CHANNELPARTNERID")), 0, DBRdr("CHANNELPARTNERID"))
            //_PasswordMustChange = IIf(DBRdr("PASSWORDMUSTCHANGE") = "Y", True, False)
            //ContactInfoID = IIf(IsDBNull(DBRdr("CONTACTINFOID")), 0, DBRdr("CONTACTINFOID"))
            // _CurrencySymbol = DBRdr("CURRENCYFORMAT").ToString
            // _Dateformat = DBRdr("DATEFORMAT").ToString
            // 'Changes by SJC 6/27/2007 - stick dateformat in httpcontext for possible use by
            // 'format in Common (can't add this class since that would be recursive).
            // If Not System.Web.HttpContext.Current Is Nothing Then
            //     System.Web.HttpContext.Current.Items.Add("EASI_DATEFORMAT", _Dateformat)
            // End If
            // _UserFirstName = DBRdr("FIRSTNAME").ToString
            // _UserLastName = DBRdr("LASTNAME").ToString
            // SessionFound = True


            //DBCmd.CommandText = "UPDATE BS__EMS_WEB_SITE_SESSION" & _
            //                       "   SET USERID = :USERID," & _
            //                       "       ROLEID = :ROLEID," & _
            //                       "       URL = :URL," & _
            //                       "       PARENTROLEID = :PARENTROLEID," & _
            //                       "       LOGGEDINFLAG = :LOGGEDINFLAG," & _
            //                       "       TIMESTAMP = SYSDATE," & _
            //                       "       LOGFLAG = 'Y', " & _
            //                       "       REPORTCODE = :REPORTCODE " & _
            //                       " WHERE SESSIONID = :SESSIONID"

            //   DBCmd.Parameters.Clear()
            //   DBCmd.Parameters.Add(":USERID", OracleType.Number).Value = IIf(_UserID = 0, DBNull.Value, _UserID)
            //   DBCmd.Parameters.Add(":ROLEID", OracleType.Number).Value = IIf(_RoleID = 0, DBNull.Value, _RoleID)
            //   DBCmd.Parameters.Add(":URL", OracleType.VarChar, 1000).Value = URL
            //   DBCmd.Parameters.Add(":PARENTROLEID", OracleType.Number).Value = IIf(_ParentRoleID = 0, DBNull.Value, _ParentRoleID)
            //   DBCmd.Parameters.Add(":LOGGEDINFLAG", OracleType.Char).Value = IIf(_IsLoggedIn, "Y", "N")
            //   DBCmd.Parameters.Add(":SESSIONID", OracleType.Number).Value = _SessionID

            //   '--- MJE 12/1/2009 getting report code to add to update to website session ----------------------------
            //   If InStr(URL.ToLower(), "/sys/reports/report_page") > 0 _
            //                           And InStr(URL.ToLower(), "/sys/unexpectederror") = 0 Then
            //       DBCmd.Parameters.Add(":reportcode", OracleType.VarChar).Value = GetSessionVar("REPORTCODE")
            //   Else
            //       DBCmd.Parameters.Add(":reportcode", OracleType.VarChar).Value = System.DBNull.Value
            //   End If

            //  If _Page.Request.Path.ToLower() = System.Configuration.ConfigurationManager.AppSettings("LOGIN_PAGE").ToLower() Then
            //    Return True
            //End If

            // ' Allow logged in users access to certain system pages
            //If _IsLoggedIn Then
            //    Select Case _Page.Request.Path.ToLower()
            //        ' Case ConfigurationSettings.AppSettings("HOME_PAGE").ToLower(), _ 'As we shall be reading this entry from the DB
            //        Case System.Configuration.ConfigurationManager.AppSettings("LOGIN_ROLE").ToLower(), _
            //            System.Configuration.ConfigurationManager.AppSettings("LOGIN_COMPANY").ToLower(), _
            //            System.Configuration.ConfigurationManager.AppSettings("LOGIN_IPADDRESS").ToLower(), _
            //            System.Configuration.ConfigurationManager.AppSettings("LOGIN_PROXY_COMPANY").ToLower(), _
            //            System.Configuration.ConfigurationManager.AppSettings("LOGIN_PROXY_EQUITYHOLDER").ToLower(), _
            //            System.Configuration.ConfigurationManager.AppSettings("LOGOUT_PAGE").ToLower(), _
            //            System.Configuration.ConfigurationManager.AppSettings("PASSWORD_EXPIRED_PAGE").ToLower(), _
            //            System.Configuration.ConfigurationManager.AppSettings("CLIENT_LOGOUT_PAGE").ToLower()

            //            Return True
            //    End Select
            //End If


            //    ' Verify user has access to the current page with selected role
            //DBCmd.Parameters.Clear()
            //DBCmd.CommandText = "SELECT MI.MENUID" & _
            //                    "  FROM BS__EMS_MENU_ITEM MI, BS__EMS_ROLE_MENU_ITEM RMI" & _
            //                    " WHERE RTRIM(LTRIM(LOWER(MI.URL))) = :URL " & _
            //                    "   AND RMI.ROLEID = :ROLEID " & _
            //                    "   AND RMI.MENUID = MI.MENUID"
            //DBCmd.Parameters.Add(":ROLEID", OracleType.Number).Value = IIf(_RoleID = 0, DBNull.Value, _RoleID)
            //DBCmd.Parameters.Add(":URL", OracleType.VarChar, 1000).Value = _Page.Request.Path.ToLower()

            //DBRdr = DBCmd.ExecuteReader
            //If Not DBRdr.Read Then
            //    DBRdr.Close()
            //    Return False
            //End If
            //DBRdr.Close()

            //Dim PageSecurityLevel As Long = Secure.None
            //Dim RoleSecurityLevel As Long = Secure.ReadWrite

            //' Use current security level as the default for the Role
            //If _SecurityLevel <> Secure.None Then RoleSecurityLevel = _SecurityLevel

            //' Get the highest level supported by the current page
            //DBCmd.Parameters.Clear()
            //DBCmd.CommandText = "SELECT MAX(SECURITYLEVEL)" & _
            //                    "  FROM (SELECT MIS.SECURITYLEVEL" & _
            //                            "  FROM BS__EMS_MENU_ITEM MI, BS__EMS_MENU_ITEM_SECURITY MIS" & _
            //                            " WHERE RTRIM(LTRIM(LOWER(MI.URL))) = :URL " & _
            //                            "   AND MIS.MENUID = MI.MENUID" & _
            //                            " UNION ALL " & _
            //                            "SELECT 0 FROM DUAL)"
            //DBCmd.Parameters.Add(":URL", OracleType.VarChar, 1000).Value = _Page.Request.Path.ToLower()
            //DBRdr = DBCmd.ExecuteReader
            //If DBRdr.Read Then PageSecurityLevel = DBRdr.GetValue(0)
            //DBRdr.Close()

            //'Added 7/31/2007 - SJC - EquithholderID
            //If CompanyID <> 0 AndAlso UserID <> 0 Then
            //    If Me.ProxyEquityholderIDRequired = "N" Then
            //        'Get Proxy Company ID if previously set.
            //        Dim sql As String
            //        sql = "SELECT VALUE "
            //        sql &= " FROM BS__EMS_WEB_SITE_SESSION_VAR "
            //        sql &= "WHERE SESSIONID = :SESSIONID AND KEY = :KEY "
            //        DBCmd.CommandText = sql
            //        DBCmd.Parameters.Clear()
            //        DBCmd.Parameters.Add(":SESSIONID", OracleType.Number).Value = _SessionID
            //        DBCmd.Parameters.Add(":KEY", OracleType.VarChar, 100).Value = "PROXY_COMPANYID"
            //        DBRdr = DBCmd.ExecuteReader
            //        If DBRdr.Read Then
            //            SetSessionVar("PROXY_COMPANYID", DBRdr.GetValue(0))
            //        Else
            //            ' Fallback to prevent nothing
            //            SetSessionVar("PROXY_COMPANYID", CompanyID)
            //        End If
            //        DBRdr.Close()
            //        'use the same dbcmd object to get proxy userid 
            //        DBCmd.Parameters.Clear()
            //        DBCmd.Parameters.Add(":SESSIONID", OracleType.Number).Value = _SessionID
            //        DBCmd.Parameters.Add(":KEY", OracleType.VarChar, 100).Value = "PROXY_EQUITYHOLDER_USERID"
            //        DBRdr = DBCmd.ExecuteReader
            //        If DBRdr.Read Then
            //            SetSessionVar("PROXY_EQUITYHOLDER_USERID", DBRdr.GetValue(0))
            //        Else
            //            ' Fallback to prevent nothing
            //            SetSessionVar("PROXY_EQUITYHOLDER_USERID", UserID)
            //        End If
            //        DBRdr.Close()
            //    End If

            //    DBCmd.Parameters.Clear()
            //    DBCmd.CommandText = "SELECT EQUITYHOLDERID, FIRSTNAME, MIDDLENAME, LASTNAME FROM EMS_EQUITYHOLDER WHERE COMPANYID=:COMPANYID AND USERID=:USERID"
            //    DBCmd.Parameters.Add(":COMPANYID", OracleType.Number).Value = CompanyID
            //    DBCmd.Parameters.Add(":USERID", OracleType.Number).Value = UserID

            //    DBRdr = DBCmd.ExecuteReader
            //    If DBRdr.Read Then
            //        _EquityholderID = IIf(IsDBNull(DBRdr("EQUITYHOLDERID")), 0, DBRdr("EQUITYHOLDERID"))
            //        SetSessionVar("EQUITYHOLDERID", _EquityholderID)
            //        _EquityholderFirstName = DBRdr("FIRSTNAME").ToString
            //        _EquityholderLastName = DBRdr("LASTNAME").ToString
            //        If Me.ProxyEquityholderIDRequired = "N" Then
            //            SetSessionVar("PROXY_EQUITYHOLDERID", _EquityholderID)
            //            SetSessionVar("PROXY_EQUITYHOLDER_FIRSTNAME", _EquityholderFirstName)
            //            SetSessionVar("PROXY_EQUITYHOLDER_MIDDLENAME", DBRdr("MIDDLENAME").ToString)
            //            SetSessionVar("PROXY_EQUITYHOLDER_LASTNAME", _EquityholderLastName)
            //        End If

            //    End If
            //    DBRdr.Close()
            //End If

            //' Get the role security level if it exists
            //DBCmd.Parameters.Clear()
            //DBCmd.CommandText = "SELECT SECURITYLEVEL" & _
            //                    "  FROM BS__EMS_COMPANY_ROLE_USER" & _
            //                    " WHERE ROLEID = :ROLEID " & _
            //                    "   AND COMPANYID = :COMPANYID " & _
            //                    "   AND USERID = :USERID "
            //DBCmd.Parameters.Add(":USERID", OracleType.Number).Value = _UserID
            //DBCmd.Parameters.Add(":ROLEID", OracleType.Number).Value = _RoleID
            //DBCmd.Parameters.Add(":COMPANYID", OracleType.Number).Value = _CompanyID

            //DBRdr = DBCmd.ExecuteReader
            //If DBRdr.Read Then RoleSecurityLevel = DBRdr.GetValue(0)
            //DBRdr.Close()

            //' If security level has not been set, use Role level
            //If _SecurityLevel = Secure.None Then _SecurityLevel = RoleSecurityLevel

            //' Role security below ReadWrite must be enforced
            //If RoleSecurityLevel < Secure.ReadWrite Then
            //    _SecurityLevel = RoleSecurityLevel
            //End If

            //' Change security level if page does not support it
            //If PageSecurityLevel < _SecurityLevel Then
            //    _SecurityLevel = PageSecurityLevel
            //End If
          
        }
    }
}