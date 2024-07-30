using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;
using EM.DTO;
using EM.DTO.Users;
using EM.LegacyBridge;
using NewRelic.Api.Agent;

namespace EM.UI.MVC.Helpers
{
    public class LegacyRedirectHelper
    {
        private readonly string _apiPath;
        private readonly string _bearerToken;

        public LegacyRedirectHelper(string apiPath, string bearerToken)
        {
            _apiPath = apiPath;
            _bearerToken = bearerToken;
        }

        [Transaction]
        public ActionResult DetermineRedirect(bool isEmployeeOnly,
            bool useLegacyPortal,
            HttpRequestBase request,
            int sessionId,
            bool isSSO,
            bool hasMultipleRoles,
            bool hasMultipleCompanies = false,
            bool useNewLook = false,
            bool hasInvestorViewRole = false,
            bool hasSection16Role = false,
            string investorViewUrl = null,
            string section16PortalUrl = null)
        {

            string suid = LegacySession.ReadEncryptedSUIDCookie(request);
            var baseUri = request.Url.GetLeftPart(UriPartial.Authority);

            if ((isEmployeeOnly || isSSO) && !hasMultipleRoles)
            {
                var api = new API(_apiPath, _bearerToken, request.Cookies);


                // lock in the employee role/company for this session
                HttpStatusCode code;
                var roleParams = new List<KeyValuePair<string, string>>();
                api.CallMethod<bool>("account/participant", HttpMethod.Post, out code, roleParams);

                if (useLegacyPortal)
                {
                    var legacyLocation = baseUri + ConfigurationManager.AppSettings["DEFAULT_EMPLOYEE_PAGE"];
                    var legacyUri = new Uri(legacyLocation);
                    var actualLegacyUrl = legacyUri.AbsolutePath + "?suid=" + suid;
                    return new RedirectResult(actualLegacyUrl);
                }

                var newLocation = baseUri + ConfigurationManager.AppSettings["NEW_PPT_PORTAL"];
                var newUri = new Uri(newLocation);
                var actualNewUrl = $"{newUri.AbsolutePath}?sessionid={sessionId}";
                return new RedirectResult(actualNewUrl);
            }

            if (hasMultipleRoles || hasMultipleCompanies)
            {
                RouteValueDictionary newRouting = new RouteValueDictionary();
                newRouting.Add("Area", "");
                newRouting.Add("Controller", "Account");
                newRouting.Add("Action", "SignInProfile");
                return new RedirectToRouteResult(newRouting);
            }

            if (hasInvestorViewRole && !string.IsNullOrEmpty(investorViewUrl))
            {
                var fullUrl = baseUri + investorViewUrl + "?token=" + _bearerToken;
#if DEBUG
                fullUrl = investorViewUrl + "?token=" + _bearerToken;
#endif
                return new RedirectResult(fullUrl);
            }

            if (useNewLook)
            {
                RouteValueDictionary newRouting = new RouteValueDictionary();
                newRouting.Add("Area", string.Empty);
                newRouting.Add("Controller", "Angular");
                newRouting.Add("Action", "Index");
                return new RedirectToRouteResult(newRouting);
            }

            var defaultLocation = baseUri + ConfigurationManager.AppSettings["DEFAULT_LEGACY_PAGE"];
            var defaultLocationUri = new Uri(defaultLocation);
            var defaultLocationUriActualLegacyUrl = defaultLocationUri.AbsolutePath + "?suid=" + suid;
            return new RedirectResult(defaultLocationUriActualLegacyUrl);
        }

        [Transaction]
        public ActionResult DetermineEmRedirect(bool isEmployeeOnly,
            bool useLegacyPortal,
            HttpRequestBase request,
            int sessionId,
            bool isSso,
            bool hasMultipleRoles,
            bool hasMultipleCompanies = false,
            bool useNewLook = false,
            bool hasInvestorViewRole = false,
            bool hasSection16Role = false,
            string investorViewUrl = null,
            string section16PortalUrl = null)
        {

            string suid = LegacySession.ReadEncryptedSUIDCookie(request);
            var baseUri = request.Url.GetLeftPart(UriPartial.Authority);
            var api = new API(_apiPath, _bearerToken, request.Cookies);
            HttpStatusCode code;

            if (isEmployeeOnly && !hasMultipleRoles)
            {

                // lock in the employee role/company for this session
                var roleParams = new List<KeyValuePair<string, string>>();
                api.CallMethod<bool>("account/participant", HttpMethod.Post, out code, roleParams);

                if (useLegacyPortal)
                {
                    var legacyLocation = baseUri + ConfigurationManager.AppSettings["DEFAULT_EMPLOYEE_PAGE"];
                    var legacyUri = new Uri(legacyLocation);
                    var actualLegacyUrl = legacyUri.AbsolutePath + "?suid=" + suid;
                    return new RedirectResult(actualLegacyUrl);
                }
                var newLocation = baseUri + ConfigurationManager.AppSettings["NEW_PPT_PORTAL"];
                var newUri = new Uri(newLocation);
                var actualNewUrl = $"{newUri.AbsolutePath}?sessionid={sessionId}";
                return new RedirectResult(actualNewUrl);
            }

            if (!hasMultipleRoles && !hasMultipleCompanies)
            {
                var roles = api.CallMethod<MetaData<List<RoleDTO>>>("account/role", HttpMethod.Get, out code);

                if (roles.Data.Count == 1)
                {
                    var role = roles.Data.First();

                    var roleResult = api.SharpPost<bool>("account/role", role.Id.ToString());

                    if (roleResult)
                    {
                        var companies = api.CallMethod<MetaData<Dictionary<int, string>>>("account/company", HttpMethod.Get,
                            out code,
                            new List<KeyValuePair<string, string>>
                            {
                                new KeyValuePair<string, string>("roleID", role.Id.ToString())
                            });
                        if (companies.Data.Count == 1)
                        {
                            var company = companies.Data.First();
                            var companyResult = api.SharpPost<bool>("account/company", company.Key.ToString());

                            if (companyResult)
                            {

                                var uxFlag = api.GetData<bool>("account/ux", null, out code);

                                if (uxFlag)
                                {
                                    if (hasSection16Role && !string.IsNullOrEmpty(section16PortalUrl))
                                    {
                                        var fullUrl = baseUri + section16PortalUrl + "?token=" + _bearerToken;
#if DEBUG
                                        fullUrl = section16PortalUrl + "?token=" + _bearerToken;
#endif
                                        return new RedirectResult(fullUrl);
                                    }

                                    RouteValueDictionary newRouting = new RouteValueDictionary
                                    {
                                        {"Area", string.Empty},
                                        {"Controller", "Angular"},
                                        {"Action", "Index"}
                                    };
                                    return new RedirectToRouteResult(newRouting);
                                }

                                return GetDefaultLegacyPage(baseUri, suid);
                            }
                        }
                    }
                }
            }

            if (hasMultipleRoles || hasMultipleCompanies)
            {
                RouteValueDictionary newRouting = new RouteValueDictionary
                {
                    {"Area", ""},
                    {"Controller", "Account"},
                    {"Action", "SignInProfile"}
                };
                return new RedirectToRouteResult(newRouting);
            }

            if (hasInvestorViewRole && !string.IsNullOrEmpty(investorViewUrl))
            {
                var fullUrl = baseUri + investorViewUrl + "?token=" + _bearerToken;
#if DEBUG
                fullUrl = investorViewUrl + "?token=" + _bearerToken;
#endif
                return new RedirectResult(fullUrl);
            }

            if (useNewLook)
            {
                RouteValueDictionary newRouting = new RouteValueDictionary
                {
                    {"Area", string.Empty},
                    {"Controller", "Angular"},
                    {"Action", "Index"}
                };
                return new RedirectToRouteResult(newRouting);
            }

            return GetDefaultLegacyPage(baseUri, suid);
        }

        [Trace]
        private ActionResult GetDefaultLegacyPage(string baseUri, string suid)
        {
            var defaultLocation = baseUri + ConfigurationManager.AppSettings["DEFAULT_LEGACY_PAGE"];
            var defaultLocationUri = new Uri(defaultLocation);
            var defaultLocationUriActualLegacyUrl = defaultLocationUri.AbsolutePath + "?suid=" + suid;
            return new RedirectResult(defaultLocationUriActualLegacyUrl);
        }

        [Transaction]
        public ActionResult RedirectWithBearerToken(
            HttpRequestBase request,
            string url = null)
        {
            var baseUri = request.Url.GetLeftPart(UriPartial.Authority);
            var fullUrl = baseUri + url + "?token=" + _bearerToken;
#if DEBUG
            fullUrl = url + "?token=" + _bearerToken;
#endif
            return new RedirectResult(fullUrl);

        }
    }
}