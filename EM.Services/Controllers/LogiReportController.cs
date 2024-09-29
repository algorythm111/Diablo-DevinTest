using AutoMapper;
using EM.BusinessLogic.Enums;
using EM.BusinessLogic.Interfaces.Logi;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Reports;
using EM.DTO;
using EM.DTO.Logi;
using EM.DTO.Reports;
using EM.Entities.Results;
using EM.Services.Attributes;
using EM.Services.Helpers;
using EM.Utilities.Extensions;
using NewRelic.Api.Agent;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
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
        private readonly ILogiReportService _logiReportService;
        private readonly ILogiAccountService _logiAccountService;

        /// <summary>
        /// ctor for DI
        /// </summary>
        /// <param name="logiReportRepository"></param>
        public LogiReportController(ILogiReportRepository logiReportRepository, ILogiReportService logiReportService, ILogiAccountService logiAccountService)
        {
            _logiReportRepository = logiReportRepository;
            _logiReportService = logiReportService;
            _logiAccountService = logiAccountService;
        }

        /// <summary>
        /// Get details for Generate Logi report
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        [HttpGet]
        [Route("infoForLogiReport")]
        [ResponseType(typeof(string))]
        [SkipURLCheck]
        [Transaction(Web = true)]
        public HttpResponseMessage GetInfoForLogiReport()
        {
            LogiReportDTO response = new LogiReportDTO();
            response.SessionId = SessionVars.SUID;
            response.CompanyId = SessionVars.CompanyID;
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
        [SkipURLCheck]      
        [Transaction(Web = true)]
        public HttpResponseMessage GetVddTrustedAccessToken()
        {
            LogiVddTokenDTO response = GetLogiVddLogonToken();
            response.SessionId = SessionVars.SUID;
            response.CompanyId = SessionVars.CompanyID;
            response.LogiVddUrl = ConfigurationManager.AppSettings.Get("LogiBaseUrl") + "/discovery/";

            return Request.CreateResponse(response);
        }

        /// <summary>
        /// Gets a list of all available Logi reports
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("logiReportCategoySubCategory")]
        [ResponseType(typeof(MetaData<List<ReportCategoryDTO>>))]
        [Transaction(Web = true)]
        [AllowAnonymous]
        public HttpResponseMessage GetLogiReportCatSubCat()
        {
            var categories = _logiReportRepository.GetLogiReportCatSubCat();
            var dtos = Mapper.Map<List<ReportCategoryDTO>>(categories);
            var response = Request.CreateResponseMessage(dtos);
            return response;
        }

        /// <summary>
        /// Creates or Updates Custom Report entry in EM
        /// </summary>
        /// <param name="report"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("createOrUpdateCustomReport")]
        [ResponseType(typeof(ISaveResult))]
        [Transaction(Web = true)]
        [AllowAnonymous]
        public HttpResponseMessage CreateorUpdateCustomReport(LogiReport report)
        {
            report.UserId = SessionVars.UserID;
            report.CompanyId = SessionVars.CompanyID;
            report.Role = (RoleEnum)SessionVars.RoleID;
            var result = _logiReportRepository.CreateorUpdateCustomReport(report);
            if (result.Successful) return Request.CreateResponse(result);
            return Request.CreateErrorResponse(HttpStatusCode.BadRequest, string.Join("|", result.Errors));
        }

        /// <summary>
        /// Deletes Custom Report entry in EM
        /// </summary>
        /// <param name="logiReportId"></param>
        /// <returns></returns>
        [HttpDelete]
        [Route("deleteCustomReport/{logiReportId}")]
        [ResponseType(typeof(ISaveResult))]
        [Transaction(Web = true)]
        [AllowAnonymous]
        public HttpResponseMessage DeleteLogiReport(string logiReportId)
        {
            
            var result = _logiReportRepository.DeleteCustomReport(logiReportId);
            if (result.Successful) return Request.CreateResponse(result);
            return Request.CreateErrorResponse(HttpStatusCode.BadRequest, string.Join("|", result.Errors));
        }

        /// <summary>
        /// This function calls Logi Visual Data Discovery API with credential to get Logon Token so that Composer can be loaded directly.
        /// </summary>
        /// <returns></returns>
        private LogiVddTokenDTO GetLogiVddLogonToken()
        {
            var logOnOptions =
                new
                {
                    // these are hard coded for short period of time since these will be actually coming from Logi VDD Trusted access token Api.
                    username = "akhilketha",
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

            return new LogiVddTokenDTO() { TrustedAccessToken = responseData["access_token"].ToString(), ExpiringIn = responseData["expires_in"].ToInt() };

        }

        /// <summary>
        /// Updates a report's favorite status
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [Route("favorite")]
        [ResponseType(typeof(SaveResult))]
        [SkipReadOnlyCheck]
        [Transaction(Web = true)]
        public HttpResponseMessage UpdateFavoriteReport(LogiReportDTO report)
        {
            var bo = Mapper.Map<LogiReport>(report);
            var result = _logiReportRepository.UpdateFavoriteReport(SessionVars.CompanyID, SessionVars.RoleID,
                SessionVars.UserID, bo.ReportId, bo.IsFavorite);
            if (result.Successful) return Request.CreateResponse(result);
            return Request.CreateErrorResponse(HttpStatusCode.BadRequest, string.Join("|", result.Errors));
        }

        /// <summary>
        /// Creates a logi account if not exist. Returns session id.
        /// </summary>
        /// <returns>session id</returns>
        /// <response code="200">OK</response>
        /// <response code="400">Errors encountered when creating the account.</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("allReportsFromManaged")]
        [ResponseType(typeof(string))]
        [Transaction(Web = true)]
        public async Task<HttpResponseMessage> GetAllReportsFromManagedDashboard()
        {
            //Below account call needs to be removed once Gautam finish mapping Logi Session Id in SessionVars
            LogiAccountDto account = new LogiAccountDto(SessionVars.LoginID, SessionVars.UserID, SessionVars.CompanyID,
                                                                       SessionVars.RoleID, SessionVars.SecurityLevel, SessionVars.SUID);
            var resultSession = await _logiAccountService.AccountSession(account);

            //hard code project id, need to fetch it from Gourav's Logi API when created
            Guid projectId = Guid.Parse("7d5bedbb-130b-4f03-855f-ea26b1a2b757");
            LogiProjectDTO projectRequest = new LogiProjectDTO(projectId);
            var result = await _logiReportService.GetAllReportsFromManagedDashboard(projectRequest, resultSession.Result, SessionVars.UserID, SessionVars.CompanyID);

            if (result != null && result.IsSuccess) return Request.CreateResponse(result);
            return Request.CreateErrorResponse(HttpStatusCode.BadRequest, string.Join("|", result?.Errors?.FirstOrDefault()?.ExceptionMessage));
        }
    }
}