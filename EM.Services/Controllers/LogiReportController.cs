using AutoMapper;
using Datadog.Trace.Annotations;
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
using EM.Services.Security;
using EM.Utilities.Extensions;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Description;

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
        private const string LOGI_BASE_URL = "LogiBaseUrl";
        private const string LOGI_TOKEN_TIMEOUT = "LogiTokenTimeout";
        private const string BADREQUEST_INPUTISINVALID = "Input is invalid.";

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="logiReportRepository"></param>
        /// <param name="logiReportService"></param>
        /// <param name="logiAccountService"></param>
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
        [Trace]
        public HttpResponseMessage GetInfoForLogiReport()
        {
            LogiReport response = new LogiReport();
            response.SessionId = SessionVars.SUID;
            response.CompanyId = SessionVars.CompanyID;
            response.LogiBaseUrl = ConfigurationManager.AppSettings.Get(LOGI_BASE_URL);
            response.LogiTokenTimeout = (!string.IsNullOrEmpty(ConfigurationManager.AppSettings.Get(LOGI_TOKEN_TIMEOUT)) ?
                      ConfigurationManager.AppSettings.Get(LOGI_TOKEN_TIMEOUT).ToInt() :
                      300) * 1000;
            return Request.CreateResponse(response);
        }

        /// <summary>
        /// Get details for Generate Logi report
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        [HttpGet]
        [Route("infoForLogiReport/{logiReportId}")]
        [ResponseType(typeof(string))]
        [SkipURLCheck]
        [Trace]
        [ReportRestrictionFilter]
        public HttpResponseMessage GetInfoForLogiReport(string logiReportId)
        {
            if (!string.IsNullOrEmpty(logiReportId))
            {
                LogiReport response = _logiReportRepository.GetLogiReportDetails(logiReportId, SessionVars.CompanyID, SessionVars.RoleID, SessionVars.UserID);
                //Assigning basic things like session id and url etc. which is not coming from DB.
                response.SessionId = SessionVars.SUID;
                response.CompanyId = SessionVars.CompanyID;
                response.LogiBaseUrl = ConfigurationManager.AppSettings.Get(LOGI_BASE_URL);
                response.LogiTokenTimeout = (!string.IsNullOrEmpty(ConfigurationManager.AppSettings.Get(LOGI_TOKEN_TIMEOUT)) ?
                          ConfigurationManager.AppSettings.Get(LOGI_TOKEN_TIMEOUT).ToInt() :
                          300) * 1000;

                return Request.CreateResponse(response);
            }
            return Request.CreateErrorResponse(HttpStatusCode.BadRequest, BADREQUEST_INPUTISINVALID);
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
        [Trace]
        [SkipURLCheck]
        public HttpResponseMessage GetAllLogiReports()
        {
            var reports = _logiReportRepository.GetAllLogiReports(SessionVars.CompanyID, SessionVars.RoleID, SessionVars.UserID);
            var dtos = Mapper.Map<List<LogiReportDTO>>(reports);
            var response = Request.CreateResponseMessage(dtos);
            return response;
        }

        /// <summary>
        /// Gets a list of all available Logi reports
        /// </summary>
        /// <param name="categoryId"></param>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPost]
        [Route("logiReportCategoySubCategory/{categoryId:int?}")]
        [ResponseType(typeof(MetaData<List<ReportCategoryDTO>>))]
        [Trace]
        [SkipURLCheck]
        public HttpResponseMessage GetLogiReportCatSubCat(int? categoryId = null)
        {
            var categories = _logiReportRepository.GetLogiReportCatSubCat(categoryId);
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
        [Trace]
        [SkipURLCheck]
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
        /// Updates Custom Report category and subcategory
        /// </summary>
        /// <param name="report"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("updateCustomReportCatSubcat")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        [SkipURLCheck]
        public HttpResponseMessage UpdateCustomReportCatSubcat(LogiReport report)
        {
            report.UserId = SessionVars.UserID;
            report.CompanyId = SessionVars.CompanyID;
            report.Role = (RoleEnum)SessionVars.RoleID;
            var result = _logiReportRepository.UpdateCustomReportCatSubcat(report);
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
        [Trace]
        [SkipURLCheck]
        public HttpResponseMessage DeleteLogiReport(string logiReportId)
        {

            var result = _logiReportRepository.DeleteCustomReport(logiReportId);
            if (result.Successful) return Request.CreateResponse(result);
            return Request.CreateErrorResponse(HttpStatusCode.BadRequest, string.Join("|", result.Errors));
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
        [Trace]
        public HttpResponseMessage UpdateFavoriteReport(LogiReportDTO report)
        {
            var bo = Mapper.Map<LogiReport>(report);
            var result = _logiReportRepository.UpdateFavoriteReport(SessionVars.CompanyID, SessionVars.RoleID,
                SessionVars.UserID, bo.ReportId, bo.IsFavorite);
            if (result.Successful) return Request.CreateResponse(result);
            return Request.CreateErrorResponse(HttpStatusCode.BadRequest, string.Join("|", result.Errors));
        }

        /// <summary>
        /// Returns all reports from Logi Managed Dashboard by calling multiple Logi API's
        /// </summary>
        /// <returns>session id</returns>
        /// <response code="200">OK</response>
        /// <response code="400">Errors encountered when creating the account.</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("allReportsFromManaged")]
        [ResponseType(typeof(string))]
        [Trace]
        [SkipURLCheck]
        public async Task<HttpResponseMessage> GetAllReportsFromManagedDashboard()
        {
            //Getting Default Project (EquityManagement) Id.
            LogiProjectDataDto projectData = await _logiAccountService.GetDefaultProject();
            var result = await _logiReportService.GetAllReportsFromManagedDashboard(new LogiProjectDTO(projectData.Id),
                SessionVars.LogiSessionId, SessionVars.UserID, SessionVars.CompanyID, SessionVars.RoleID);

            if (result != null && result.IsSuccess) return Request.CreateResponse(result);
            return Request.CreateErrorResponse(HttpStatusCode.BadRequest, string.Join("|", result?.Errors?.FirstOrDefault()?.ExceptionMessage));
        }

        /// <summary>
        /// Check if this attribute exist on Logi Dashboards or Reports
        /// </summary>
        /// <returns>session id</returns>
        /// <response code="200">OK</response>
        /// <response code="400">Errors encountered when creating the account.</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("checkAttributeExist")]
        [ResponseType(typeof(LogiCheckAttributeDto))]
        [Trace]
        [SkipURLCheck]
        public async Task<HttpResponseMessage> CheckAttributeExist(string attributeName)
        {
            //Getting Default Project (EquityManagement) Id.
            LogiProjectDataDto projectData = await _logiAccountService.GetDefaultProject();
            var result = await _logiReportService.CheckAttributeExist(new LogiGetProjectItemsOptions() { ProjectId = projectData.ProjectId }, attributeName, SessionVars.CompanyID);
            return Request.CreateResponse(result);
        }
    }
}