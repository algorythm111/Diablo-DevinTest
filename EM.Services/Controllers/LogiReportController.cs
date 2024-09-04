using AutoMapper;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.DTO;
using EM.DTO.Reports;
using EM.Services.Attributes;
using EM.Services.Controllers.LogiApiControllers;
using EM.Services.Helpers;
using EM.Utilities.Extensions;
using NewRelic.Api.Agent;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Web.Http;
using System.Web.Http.Description;
using System.Web.Script.Serialization;

namespace EM.Services.Controllers
{
    /// <summary>
    /// This controller is used for Logi Symphony Report Generation
    /// </summary>
    [RoutePrefix("reports/logi")]
    public class LogiReportController : BaseController
    {
        private static readonly Serilog.ILogger log = Serilog.Log.ForContext<LogiReportController>();

        private readonly ILogiReportRepository _logiReportRepository;

        /// <summary>
        /// ctor for DI
        /// </summary>
        /// <param name="logiReportRepository"></param>
        public LogiReportController(ILogiReportRepository logiReportRepository)
        {
            _logiReportRepository = logiReportRepository;
        }

        /// <summary>
        /// Get details for Customize Logi report
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        [HttpPost]
        [Route("customize")]
        [ResponseType(typeof(string))]
        [SkipURLCheck]
        [Transaction(Web = true)]
        public HttpResponseMessage GetCustomizeLogiReport()
        {
            LogiReportDTO response = new LogiReportDTO();
            response.SessionId = SessionVars.SUID;
            response.CompanyId = SessionVars.CompanyID;
            response.LogiLogonTokenId = GetLogiDundasLogonToken();
            response.LogiReportId = null;
            response.LogiBaseUrl = ConfigurationManager.AppSettings.Get("LogiBaseUrl");

            return Request.CreateResponse(response);
        }

        /// <summary>
        /// Get details for Generate Logi report
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        [HttpPost]
        [Route("generate")]
        [ResponseType(typeof(string))]
        [SkipURLCheck]
        [Transaction(Web = true)]
        public HttpResponseMessage GetGenerateLogiReport()
        {
            LogiReportDTO response = new LogiReportDTO();
            response.SessionId = SessionVars.SUID;
            response.CompanyId = SessionVars.CompanyID;
            response.LogiLogonTokenId = GetLogiDundasLogonToken();
            response.LogiReportId = null;
            response.LogiBaseUrl = ConfigurationManager.AppSettings.Get("LogiBaseUrl");

            return Request.CreateResponse(response);
        }

        /// <summary>
        /// Gets a list of all available Logi reports
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("allLogiReports")]
        [ResponseType(typeof(MetaData<List<LogiReportDTO>>))]
        [Transaction(Web = true)]
        [AllowAnonymous]
        public HttpResponseMessage GetAllLogiReports()
        {
            var reports = _logiReportRepository.GetAllLogiReports(SessionVars.CompanyID,SessionVars.RoleID,SessionVars.UserID);
            var dtos = Mapper.Map<List<LogiReportDTO>>(reports);
            var response = Request.CreateResponseMessage(dtos);
            return response;
        }

        ///<summary>
        /// Get Trusted Access Token for Composer Embedding
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        [HttpGet]
        [Route("trustedAccessToken")]
        [ResponseType(typeof(string))]
        [SkipURLCheck] // report code is string and will break route lookup. protection is done in repo       
        [Transaction(Web = true)]
        public HttpResponseMessage GetVDDTrustedAccessToken()
        {
            LogiVDDTokenDTO response = GetLogiVDDLogonToken();
            response.SessionId = SessionVars.SUID;
            response.CompanyId = SessionVars.CompanyID;
            response.LogiVDDUrl = ConfigurationManager.AppSettings.Get("LogiBaseUrl") + ConfigurationManager.AppSettings.Get("LogiDiscoveryPath");

            return Request.CreateResponse(response);
        }

        /// <summary>
        /// Gets a list of all available Logi reports
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("logiReportCategorization")]
        [ResponseType(typeof(MetaData<List<ReportCatagoryDTO>>))]
        [Transaction(Web = true)]
        [AllowAnonymous]
        public HttpResponseMessage getLogiReportCategorization()
        {
            var categories = _logiReportRepository.GetLogiCategorizationOptions();
            var dtos = Mapper.Map<List<ReportCatagoryDTO>>(categories);
            var response = Request.CreateResponseMessage(dtos);
            return response;
        }

        /// <summary>
        /// This function calls Logi Dundas API with credential to get Logon Token Id so that Dundas Report can be loaded directly.
        /// </summary>
        /// <returns></returns>
        private string GetLogiDundasLogonToken()
        {
            var logOnTokenOptions =
                new
                {
                    //Note: These values were removed from constant file as per review comment.
                    //Also these are hard coded for short period of time since these will be actually coming from Logi Dundas Logon Api.
                    accountName = "rswaminathan_power",
                    password = "P@ssword1",
                };

            // Create the REST logon endpoint URI.
            UriBuilder uriBuilder = new UriBuilder(ConfigurationManager.AppSettings.Get("LogiBaseUrl") + "/managed");
            uriBuilder.Path = uriBuilder.Path.TrimEnd('/') + "/api/LogOn/Token/";
            Uri logonEndpoint = uriBuilder.Uri;

            // Create string used in request body.
            JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
            string logOnTokenOptionsAsString =
                javaScriptSerializer.Serialize(logOnTokenOptions);

            // Create the HttpWebRequest.
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(logonEndpoint);
            request.Method = "POST";
            request.UseDefaultCredentials = true;
            request.ContentType = "application/json";
            request.ContentLength = logOnTokenOptionsAsString.Length;

            // Write the request body to the stream.
            using (StreamWriter requestWriter = new StreamWriter(request.GetRequestStream(), System.Text.Encoding.ASCII))
            {
                requestWriter.Write(logOnTokenOptionsAsString);
            }

            // Send the request and get the response.
            string responseString;
            using (WebResponse webResponse = request.GetResponse())
            {
                Stream webStream = webResponse.GetResponseStream();
                using (StreamReader responseReader = new StreamReader(webStream))
                {
                    responseString = responseReader.ReadToEnd();
                }
            }

            // Process the response.
            Dictionary<string, object> responseData =
                (Dictionary<string, object>)javaScriptSerializer.Deserialize(responseString, typeof(object));

            string logOnFailureReason = responseData["logOnFailureReason"].ToString();
            string message = responseData["message"].ToString();

            if (logOnFailureReason != "None")
            {
                // Logon error.
                throw new Exception(logOnFailureReason + ": " + message);
            }

            // Authentication successful - return the logon token.
            Guid logOnToken = new Guid(responseData["logOnToken"].ToString());
            return logOnToken.ToString();
        }

        /// <summary>
        /// This function calls Logi Visual Data Discovery API with credential to get Logon Token so that Composer can be loaded directly.
        /// </summary>
        /// <returns></returns>
        private LogiVDDTokenDTO GetLogiVDDLogonToken()
        {
            var logOnOptions =
                new
                {
                    //Note: These values were removed from constant file as per review comment.
                    //Also these are hard coded for short period of time since these will be actually coming from Logi VDD Trusted access token Api.
                    username = "akhilketha.admin",
                    account = "Visual Data Discovery"
                };
            // Create the REST logon endpoint URI.
            UriBuilder uriBuilder = new UriBuilder(ConfigurationManager.AppSettings.Get("LogiBaseUrl") + "/discovery/");
            uriBuilder.Path = uriBuilder.Path.TrimEnd('/') + "/api/trusted-access/pull/tokens";
            Uri logonEndpoint = uriBuilder.Uri;

            // Create string used in request body.
            JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
            string logOnTokenOptionsAsString =
                javaScriptSerializer.Serialize(logOnOptions);

            // Create the HttpWebRequest.
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(logonEndpoint);
            byte[] bytes = Encoding.UTF8.GetBytes(ConfigurationManager.AppSettings.Get("LogiDiscoveryClientId") + ":" + ConfigurationManager.AppSettings.Get("LogiDiscoveryClientSecret"));
            string encryptedCredentials = Convert.ToBase64String(bytes);
            request.Method = "POST";
            request.Headers.Add("Authorization", "Basic " + encryptedCredentials);
            request.ContentType = "application/vnd.composer.v3+json";
            request.ContentLength = logOnTokenOptionsAsString.Length;

            // Write the request body to the stream.
            using (StreamWriter requestWriter = new StreamWriter(request.GetRequestStream(), System.Text.Encoding.ASCII))
            {
                requestWriter.Write(logOnTokenOptionsAsString);
            }

            // Send the request and get the response.
            string responseString;
            using (WebResponse webResponse = request.GetResponse())
            {
                Stream webStream = webResponse.GetResponseStream();
                using (StreamReader responseReader = new StreamReader(webStream))
                {
                    responseString = responseReader.ReadToEnd();
                }
            }

            // Process the response.
            Dictionary<string, object> responseData =
                (Dictionary<string, object>)javaScriptSerializer.Deserialize(responseString, typeof(object));

            return new LogiVDDTokenDTO() { TrustedAccessToken = responseData["access_token"].ToString(), ExpiringIn = responseData["expires_in"].ToInt() };

        }

    }
}