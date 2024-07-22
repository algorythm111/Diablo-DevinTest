using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net.Http;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Description;
using System.Xml;
using AutoMapper;
using EM.BusinessLogic.Enums;
using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Features.Interface;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Menus;
using EM.BusinessLogic.NetSuite;
using EM.DTO;
using EM.DTO.Menus;
using EM.Entities;
using EM.Services.Attributes;
using EM.Services.Helpers;
using EM.Utilities.Extensions;
using NewRelic.Api.Agent;

namespace EM.Services.Controllers
{
    /// <summary>
    /// Dynamic menu handling controller
    /// </summary>
    [RoutePrefix("menu")]
    public class MenuController : BaseController
    {
        private static readonly Serilog.ILogger _logger = Serilog.Log.ForContext<MenuController>();
        private readonly ISiteRepository _siteRepository;
        private readonly IBrokerRepository _brokerRepository;
        private readonly IFeatureService _featureService;
        private readonly IFeatureRepository _featureRepository;
        private readonly IUserRepository _userRepo;
        private readonly ICompanyRepository _companyRepository;

        /// <summary>
        /// Default ctor
        /// </summary>
        public MenuController(
            ISiteRepository siteRepository,
            IBrokerRepository brokerRepository,
            IFeatureService featureService,
            IFeatureRepository featureRepository,
            ICompanyRepository companyRepository,
            IUserRepository _userRepository)
            : base()
        {
            _siteRepository = siteRepository;
            _brokerRepository = brokerRepository;
            _featureService = featureService;
            _featureRepository = featureRepository;
            _userRepo = _userRepository;
            _companyRepository = companyRepository;
        }

        /// <summary>
        /// Retrieves the menu structure that is currently in place in the legacy ASP WebForms system. If an .aspx page
        /// is listed, that means the menu item should redirect to the old site.
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>         
        [HttpGet]
        [SkipURLCheck]
        [ResponseType(typeof(MetaData<List<MenuItemDTO>>))]
        [Route("")]
        [Transaction(Web = true)]
        public HttpResponseMessage GetMenuStructure()
        {
            List<MenuItem> headers = _siteRepository.GetMenuItems(SessionVars.SUID, SessionVars.CompanyID);
            var dtos = Mapper.Map<List<MenuItemDTO>>(headers);

            // Add Netsuite Link for Customer Support
            var customerSupport = (from parent in dtos.Where(x => x.Caption.ToLower().Contains("help"))
                                   from child in parent.SubMenuItems
                                   where child.Caption.ToLower().Contains("customer support cases")
                                   select child).FirstOrDefault();

            if (customerSupport != null) customerSupport.Route = GetNetSuiteLink();

            return Request.CreateResponseMessage(dtos);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [SkipURLCheck]
        [ResponseType(typeof(List<string>))]
        [Route("whitelist")]
        [Transaction(Web = true)]
        public async Task<HttpResponseMessage> GetWhiteList(CancellationToken token)
        {
            var features = await _featureRepository.GetEnabledFeatureCodes(SessionVars.CompanyID, token);
            var enableAuditUI = _companyRepository.IsAuditUIEnabled(SessionVars.CompanyID);
            var isCapTableAnalyticsEnabled = features.Contains(FeatureCode.EnableCapTableAnalytics)
                && _userRepo.IsCapTableAnalyticsEnabled(SessionVars.UserID);
            var accessibleMenus = await _siteRepository.GetAccessibleMenus(SessionVars.RoleID, SessionVars.CompanyID, features, enableAuditUI, isCapTableAnalyticsEnabled, token);
            var whiteList = _featureService.FilterAccessibleMenus(SessionVars.CompanyID, accessibleMenus, features);
            return Request.CreateResponse(whiteList);
        }


        /// <summary>
        /// Creates a NetSuite link relative to your login ID.
        /// </summary>
        /// <param name="landingUrl">Optional URL for a landing page in NetSuite</param>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response> 
        [HttpGet]
        [SkipURLCheck]
        [Route("netsuite")]
        [Transaction(Web = true)]
        public string GetNetSuiteLink(string landingUrl = "")
        {
            //const string PartnerID = "3434883";
            //const string DefaultLandingUrl = @"https://system.na3.netsuite.com/app/crm/support/caselist.nl";

            //string url = "https://system.na3.netsuite.com/pages/partners/singlesignon.jsp?pid=" + PartnerID + "&pacct=" + PartnerID;

            var url = NetSuite.GenerateNetSuiteCaseURL(SessionVars.LoginID);

            //if (!string.IsNullOrEmpty(SessionVars.LoginID))
            //{
            //    var nsCrypto = new NetSuiteCrypto();
            //    string authToken = nsCrypto.CreateAuthToken(SessionVars.CompanyID.ToString(CultureInfo.InvariantCulture), SessionVars.LoginID);
            //    url = url + "&a=" + authToken;
            //}


            //if (!string.IsNullOrEmpty(landingUrl))
            //{
            //    url = url + "&landingurl=" + landingUrl;
            //}
            //else
            //{
            //    url = url + "&landingurl=" + DefaultLandingUrl;
            //}
            return url;
        }
        /// <summary>
        ///Check is NetSuite SSO enable or Salesforce SSO.
        /// </summary>
        /// <returns>True if Salesforce SSO enable or false if NetSuite SSO enable.</returns>
        /// <response code="200">IsSalesforceSamlSSOEnabled</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response> 
        [HttpGet]
        [SkipURLCheck]
        [Route("IsSalesforceSamlSSOEnabled")]
        [Transaction(Web = true)]
        public HttpResponseMessage IsSalesforceSamlSSOEnabled()
        {
            return Request.CreateResponse(System.Net.HttpStatusCode.OK, _userRepo.IsSalesforceSamlSSOEnabled(SessionVars.UserID));
        }

        /// <summary>
        /// Creates a Salesforce's SAML response relative to your account.
        /// </summary>
        /// <returns name="samlResponse">Creates a Salesforce's SAML response relative to your account.</returns>
        /// <response code="200">SAMLresponse</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response> 
        [HttpGet]
        [SkipURLCheck]
        [Route("salesforceSAML")]
        [Transaction(Web = true)]
        public HttpResponseMessage GetSalesforceResponse()
        {
            const string issuerIdentifier = "https://certent.com";
            string spNameQualifier = ConfigurationManager.AppSettings.Get("SaleforceSSOEntityID");
            string email = _userRepo.GetUserEmail(SessionVars.UserID);
            string resipientUri = ConfigurationManager.AppSettings.Get("Saleforce_SSO_Url_For_Post");
            string signThumbprint = ConfigurationManager.AppSettings.Get("NetSuite_SSO_Signing_Cert_Thumbprint");

            try
            {
                XmlElement samlResponse = SAMLHelper.CreateResponse(issuerIdentifier, email, spNameQualifier, resipientUri, null, signThumbprint);
                return Request.CreateResponse(System.Net.HttpStatusCode.OK, samlResponse.OuterXml);
            }
            catch (Exception e)
            {
                _logger.Error(e, SAMLHelper.SAML_PREFIX_FOR_LOGGER + "Failed to create Saleforce's SAML Response");
                return Request.CreateResponse(System.Net.HttpStatusCode.Forbidden);
            }

        }

        /// <summary>
        /// Creates a NetSuite's SAML response relative to your account.
        /// </summary>
        /// <returns name="samlResponse">Creates a NetSuite's SAML response relative to your account.</returns>
        /// <response code="200">SAMLresponse</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response> 
        [HttpGet]
        [SkipURLCheck]
        [Route("netsuiteSAML")]
        [Transaction(Web = true)]
        public HttpResponseMessage GetNetSuiteResponse()
        {
            const string issuerIdentifier = "https://www.certent.com/";
            string spNameQualifier = ConfigurationManager.AppSettings.Get("NetSuiteSSOEntityID");
            string email = _userRepo.GetUserEmail(SessionVars.UserID);
            string account = ConfigurationManager.AppSettings.Get("NetSuiteSSOAccountId");
            string resipientUri = ConfigurationManager.AppSettings.Get("NetSuiteRecipientUri");
            string encryptThumbprint = ConfigurationManager.AppSettings.Get("NetSuite_SSO_Encrypting_Cert_Thumbprint");
            string signThumbprint = ConfigurationManager.AppSettings.Get("NetSuite_SSO_Signing_Cert_Thumbprint");

            var attributes = new Dictionary<string, string>();
            attributes.Add("email", email);
            attributes.Add("account", account);
            try
            {
                XmlElement samlResponse = SAMLHelper.CreateResponse(issuerIdentifier, email, spNameQualifier, resipientUri, encryptThumbprint, signThumbprint, attributes);
                return Request.CreateResponse(System.Net.HttpStatusCode.OK, samlResponse.OuterXml);
            }
            catch (Exception e)
            {
                _logger.Error(e, SAMLHelper.SAML_PREFIX_FOR_LOGGER + "Failed to create NetSuite's SAML Response");
                return Request.CreateResponse(System.Net.HttpStatusCode.Forbidden);
            }

        }
        /// <summary>
        /// gets the help link with encrypted query string. probably will not work with angular "pages".
        /// </summary>
        /// <returns></returns>
        /// <response code="200">ok</response>
        /// <response code="403">invalid/missing authorization header. you must present a valid bearer token</response> 
        [HttpGet]
        [SkipURLCheck]
        [Route("help")]
        [Transaction(Web = true)]
        public string GetHelpLink()
        {
            const string baseurl = @"http://help.easiadmin.com/document.php?v=";

            // hard coded since we are only implementing the homepage
            string pagetoken = @"/sys/default.aspx";
            string url = baseurl;

            string payload = "a=" + DateTime.Now.ToUnixEpochTimeMilliSeconds() + "&p=" + pagetoken;
            string rolestring = RoleHelpTranslator((RoleEnum)SessionVars.RoleID);
            if (string.IsNullOrEmpty(rolestring))
            {
                rolestring = RoleHelpTranslator((RoleEnum)SessionVars.ParentRoleID);
            }
            if (!string.IsNullOrEmpty(rolestring))
            {
                payload = payload + "&r=" + rolestring;
            }

            payload = payload + "&u=" + SessionVars.UserID + "&c=" + SessionVars.CompanyID;

            string brokerid;
            string helpencryptionkey;
            using (var context = new OracleContext())
            {
                helpencryptionkey = context.EMS_APP_DEPLOYMENTS.Where(x => x.KEYNAME == "help_encrypt_key").Select(x => x.KEYVALUE).FirstOrDefault();
            }
            brokerid = "12314";// _brokerRepository.GetBrokerById(SessionVars.CompanyID)).ToString(CultureInfo.InvariantCulture);
            if (!string.IsNullOrEmpty(brokerid)) payload = payload + "&b=" + brokerid;

            var crypto = new HeadsetCrypto();
            payload = crypto.HeadsetEncrypt(payload, helpencryptionkey, "1234567890123456", PaddingMode.PKCS7, CipherMode.CFB);

            url = url + payload;
            return url;
        }

        /// <summary>
        /// Gets search results for the old site
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response> 
        [HttpGet]
        [Route("nav")]
        [ResponseType(typeof(MetaData<List<MenuSearchResultDTO>>))]
        [SkipURLCheck]
        [Transaction(Web = true)]
        public HttpResponseMessage GetSearchNavLinks(string searchPrefix, int limit)
        {
            // this will only work correctly on the home page area for now. the old site has specific stuff for specific areas to clean up results.
            var links = _siteRepository.SearchForLinks(SessionVars.SUID, SessionVars.CompanyID, searchPrefix, limit);
            var dtos = Mapper.Map<List<MenuSearchResultDTO>>(links);
            return Request.CreateResponseMessage(dtos);
        }

        [Trace]
        private string RoleHelpTranslator(RoleEnum role)
        {
            if (role == RoleEnum.Section_16_Admin) return "t";
            if (role == RoleEnum.Stock_Option_Admin) return "a";
            if (role == RoleEnum.Employee) return "p";
            if (role == RoleEnum.Advisor) return "v";
            if (role == RoleEnum.ESPP_Plan_Admin) return "e";
            return "";
        }

    }
}