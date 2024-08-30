using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Reflection;
using System.Web.Http;
using System.Web.Http.Description;
using System.Xml;
using AutoMapper;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Reports;
using EM.DTO;
using EM.DTO.Common;
using EM.DTO.Reports;
using EM.Entities.Results;
using EM.Services.Attributes;
using EM.Services.Helpers;
using EM.BusinessLogic.Reports.Enums;
using EM.NCalc;
using System.Web;
using Newtonsoft.Json;
using System.Net.Http.Formatting;
using Newtonsoft.Json.Serialization;
using System.Text.RegularExpressions;
using NewRelic.Api.Agent;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using System.Configuration;
using System.Text;
using EM.Utilities.Extensions;

namespace EM.Services.Controllers
{
    /// <summary>
    /// 
    /// </summary>
    [RoutePrefix("reports")]
    public class ReportController : BaseController
    {
        private static readonly Serilog.ILogger log = Serilog.Log.ForContext<ReportController>();

        private readonly IReportRepository _reportRepository;
        // Below line added by Shravan 
        private readonly ILegacyRepository _legacyRepository;
        private readonly ICompanyRepository _companyRepository;
        private readonly IUserRepository _userRepository;

        /// <summary>
        /// ctor for DI
        /// </summary>
        /// <param name="reportRepository"></param>
        /// <param name="legacyRepository"></param>
        /// <param name="companyRepository"></param>
        /// <param name="userRepository"></param>
        public ReportController(IReportRepository reportRepository, ILegacyRepository legacyRepository, ICompanyRepository companyRepository, IUserRepository userRepository)
        {
            _reportRepository = reportRepository;
            _legacyRepository = legacyRepository;
            _companyRepository = companyRepository;
            _userRepository = userRepository;
        }

        /// <summary>
        /// Gets a list of all available reports
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("")]
        [ResponseType(typeof(MetaData<List<ReportDTO>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetAllAvailableReports()
        {
            var reports = _reportRepository.GetAllAvailableReports(SessionVars.CompanyID, SessionVars.RoleID,
                SessionVars.UserID);
            var dtos = Mapper.Map<List<ReportDTO>>(reports);
            var response = Request.CreateResponseMessage(dtos);
            return response;
        }

        /// <summary>
        /// Gets a list of all available reports for cap analytics.
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("analytics")]
        [ResponseType(typeof(MetaData<List<ReportDTO>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetAllAvailableReportsForCapAnalytics()
        {
            var reports = _reportRepository.GetAllAvailableReports(SessionVars.CompanyID, SessionVars.RoleID,
                SessionVars.UserID, true);
            var dtos = Mapper.Map<List<ReportDTO>>(reports);
            var response = Request.CreateResponseMessage(dtos);
            return response;
        }

        /// <summary>
        /// Gets the quicklook URL in the help system
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("quicklook/{reportCode}")]
        [SkipURLCheck]
        [ResponseType(typeof(string))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetQuickLookURL(string reportCode)
        {
            if (string.IsNullOrEmpty(reportCode) || !Regex.IsMatch(reportCode, "^[a-zA-Z\\d$._-]+$"))
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Incorrect report code");
            }
            var assembly = Assembly.GetExecutingAssembly();
            var resourceName = "EM.Services.Mappings.Help.EM_alias.flali";

            var mappingFile = new XmlDocument();
            bool loaded = false;
            using (Stream stream = assembly.GetManifestResourceStream(resourceName))
            {
                if (stream != null)
                {
                    mappingFile.Load(stream);
                    loaded = true;
                }
            }

            var url = "~/help/default.htm";
            if (loaded)
            {
                var node = mappingFile.SelectSingleNode($"/CatapultAliasFile/Map[@Name='{reportCode}']");
                if (node?.Attributes != null) url = node.Attributes["Link"].Value;
            }

            var dto = new PrimitiveDTO() { Value = url };

            var response = Request.CreateResponse(dto);
            return response;
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="filter"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("search/{filter}/{value}")]
        [ResponseType(typeof(MetaData<List<ReportFilterItemDTO>>))]
        [SkipURLCheck]
        [Transaction(Web = true)]
        public HttpResponseMessage Search(string filter, string value)
        {
            if (value == null || !(new[] { "1", "A", "2", "F", "3", "G", "P","C" }).Contains(filter))
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Incorrect filter name");

            var items = _reportRepository.SearchFilterItems(SessionVars.CompanyID, filter, value);
            var dtos = Mapper.Map<List<ReportFilterItemDTO>>(items);
            var response = Request.CreateResponseMessage(dtos);
            return response;
        }

        /// <summary>
        /// Gets a report by report code
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("{reportCode}")]
        [ResponseType(typeof(ReportDTO))]
        [SkipURLCheck] // report code is string and will break route lookup. protection is done in repo       
        [Transaction(Web = true)]
        public HttpResponseMessage GetReport(string reportCode)
        {
            var report = _reportRepository.GetReport(SessionVars.CompanyID, SessionVars.RoleID, SessionVars.UserID,
                reportCode);

            if (report != null)
            {
                var dtos = Mapper.Map<ReportDTO>(report);
                var response = Request.CreateResponse(dtos);
                HttpContext.Current.Response.Cache.SetNoStore();
                return response;
            }
            else
            {
                var errorController = new ErrorController();
                if (_reportRepository.IsDeletedReport(SessionVars.CompanyID, SessionVars.RoleID, SessionVars.UserID, reportCode))
                {
                    return Request.CreateResponse("DELETED");
                }

                return errorController.Handle404();

            }
        }

        /// <summary>3
        /// Gets a list of all available reports that are favorited
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("favorite")]
        [ResponseType(typeof(MetaData<List<ReportDTO>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetFavoriteReports()
        {
            var reports = _reportRepository.GetFavoriteReports(SessionVars.CompanyID, SessionVars.RoleID,
                SessionVars.UserID);
            var dtos = Mapper.Map<List<ReportDTO>>(reports);
            var response = Request.CreateResponseMessage(dtos);
            return response;
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="customReport"></param>
        /// <returns></returns>
        [HttpPut]
        [Route("interactive")]
        [ResponseType(typeof(SaveResult))]
        [Transaction(Web = true)]
        public HttpResponseMessage SaveCustomReport([FromBody]CustomInteractiveReport customReport)
        {
            var result = _reportRepository.SaveCustomInteractiveReport(customReport, SessionVars.CompanyID, SessionVars.UserID, SessionVars.RoleID);
            var sr = new SaveResult();
            var response = Request.CreateResponseMessage(sr);
            return response;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="customReport"></param>
        /// <returns></returns>
        [HttpPut]
        [Route("interactivev1")]
        [ResponseType(typeof(SaveResult))]
        [Transaction(Web = true)]
        public HttpResponseMessage SaveCustomReportV1([FromBody]CustomInteractiveReport customReport)
        {
            var result = _reportRepository.SaveCustomInteractiveReportV1(customReport, SessionVars.CompanyID, SessionVars.UserID, SessionVars.RoleID);
            var sr = new SaveResult();
            var response = Request.CreateResponseMessage(sr);
            return response;
        }

        [HttpGet]
        [Route("KeepAlive")]
        [Transaction(Web = true)]
        public bool KeepAlive()
        {
            return true;
        }

        [HttpGet]
        [Route("DeleteReport/{reportCode}")]
        [SkipURLCheck]
        [ResponseType(typeof(ISaveResult))]
        [Transaction(Web = true)]
        public HttpResponseMessage DeleteReport(string reportCode)
        {
            var report = _reportRepository.GetReport(SessionVars.CompanyID, SessionVars.RoleID, SessionVars.UserID,
                reportCode);

            if (report != null)
            {
                var result = _reportRepository.DeleteReport(report);
                return Request.CreateResponse(result);
            }
            else
            {
                var errorController = new ErrorController();

                return errorController.Handle404();

            }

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
        public HttpResponseMessage UpdateFavoriteReport(ReportDTO report)
        {
            var bo = Mapper.Map<Report>(report);
            var result = _reportRepository.UpdateFavoriteReport(SessionVars.CompanyID, SessionVars.RoleID,
                SessionVars.UserID, bo.ReportCode, bo.IsFavorite);
            if (result.Successful) return Request.CreateResponse(result);
            return Request.CreateErrorResponse(HttpStatusCode.BadRequest, string.Join("|", result.Errors));
        }

        /// <summary>
        /// Updates a report's hide formulas in excel status
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [Route("formulasinexcel")]
        [SkipReadOnlyCheck]
        [Transaction(Web = true)]
        public HttpResponseMessage UpdateHideFormulasInExcel(ReportDTO report)
        {
            var bo = Mapper.Map<Report>(report);
            var result = _reportRepository.UpdateHideFormulasInExcel(SessionVars.CompanyID, SessionVars.RoleID,
                SessionVars.UserID, bo.ReportCode, bo.IsHideFormulasInExcel);
            if (result.Successful) return Request.CreateResponse(result);
            return Request.CreateErrorResponse(HttpStatusCode.BadRequest, string.Join("|", result.Errors));
        }

        /// <summary>
        /// Gets a list of all available reports that have been run recently
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("recent")]
        [ResponseType(typeof(MetaData<List<ReportDTO>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetRecentReports()
        {
            var reports = _reportRepository.GetRecentReports(SessionVars.CompanyID, SessionVars.RoleID,
                SessionVars.UserID);
            var dtos = Mapper.Map<List<ReportDTO>>(reports);
            var response = Request.CreateResponseMessage(dtos);
            return response;
        }

        /// <summary>
        /// Gets a graph of all available filters with options
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("filters/{reportCode}")]
        [SkipURLCheck] // report code is string and will break route lookup. protection is done in repo
        [ResponseType(typeof(ReportFilterGraphDTO))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetFilters(string reportCode)
        {
            var filterGraph = _reportRepository.GetFilters(SessionVars.CompanyID, reportCode, SessionVars.RoleID, SessionVars.UserID);
            var dto = Mapper.Map<ReportFilterGraphDTO>(filterGraph);
            var response = Request.CreateResponse(dto);
            return response;
        }

        /// <summary>
        /// Gets filter options for form 3921 or 3922
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("formreportfilters/{reportCode}")]
        [SkipURLCheck]
        [ResponseType(typeof(FormReportFilterDTO))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetFormReportFilters(string reportCode)
        {
            var formReportFilter = _reportRepository.GetFormReportFilters(SessionVars.CompanyID, SessionVars.RoleID, reportCode);
            var dto = Mapper.Map<FormReportFilterDTO>(formReportFilter);
            var response = Request.CreateResponse(dto);
            return response;
        }


        /// <summary>
        /// Gets a list of all options for all reports for this company. Frequency, Audiences, and Types
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("options")]
        [ResponseType(typeof(ReportOptionsDTO))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetCategorizationOptions()
        {
            var options = _reportRepository.GetCategorizationOptions(SessionVars.CompanyID);
            var dto = Mapper.Map<ReportOptionsDTO>(options);
            var response = Request.CreateResponse(dto);
            return response;
        }

        /// <summary>
        /// Updates the categorization options for a particular report
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [Route("options/{reportCode}")]
        [SkipURLCheck] // report code is string and will break route lookup. protection is done in repo
        [ResponseType(typeof(SaveResult))]
        [Transaction(Web = true)]
        public HttpResponseMessage UpdateCategorizationOptions(string reportCode, ReportOptionsDTO options)
        {
            var bo = Mapper.Map<ReportOptions>(options);
            var result = _reportRepository.UpdateCategorizationOptions(SessionVars.CompanyID, reportCode, bo);
            var response = Request.CreateResponse(result);
            return response;
        }

        //Method added by Shravan 22-Oct-18 for submitting run standard job to que
        /// <summary>
        /// 
        /// </summary>
        /// <param name="filterGraph"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("standard")]
        [ResponseType(typeof(ReportResultDTO))]
        [SkipReadOnlyCheck]
        [Transaction(Web = true)]
        public HttpResponseMessage RunStandardReport(ReportFilterGraphDTO filterGraph)
        {
            var starttime = DateTime.Now;
            var bo = Mapper.Map<ReportFilterGraph>(filterGraph);
            var response = new HttpResponseMessage();
            ISaveResult runReport = new SaveResult();

            try
            { 
                runReport =
                    _reportRepository.RunStandardReport(SessionVars.SUID, SessionVars.RoleID, SessionVars.UserID,
                        SessionVars.CompanyID, ReportType.Standard, bo, "html");
            }
            catch
            {
                if (filterGraph.ReportCode == "Break_Point_Analyzer"
                    || filterGraph.ReportCode == "Outcome_Scenarios"
                    || filterGraph.ReportCode == "Personal_Outcome_Analysis"
                    || filterGraph.ReportCode == "PIU_EXIT_TABLE_DETAIL"
                    || filterGraph.ReportCode == "PIU_EXIT_TABLE_SUMMARY"
                    ) 
                { 
                    runReport.Errors.Add("Cap Control Configuration Error");
                }
            }

            response = Request.CreateResponse(runReport);

            return response;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="filterGraph"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("interactivestandard")]
        [ResponseType(typeof(ReportResultDTO))]
        [SkipReadOnlyCheck]
        [Transaction(Web = true)]
        public HttpResponseMessage RunInteractiveStandardReport(ReportFilterGraphDTO filterGraph)
        {
            var filters = Mapper.Map<ReportFilterGraph>(filterGraph);

            var report = _reportRepository.GetReport(SessionVars.CompanyID, SessionVars.RoleID, SessionVars.UserID,
                filterGraph.ReportCode);

            var customReportCode = _reportRepository.GenerateCapAnalyticsReportCode(report.ReportCode);

            var customReport = new CustomInteractiveReport {
                ReportTitle = report.Name,
                ReportCode = report.ReportCode,
                IsCreateNew = true,
                UserCode = customReportCode,
                ReportCategory = report.CategoryId.HasValue ? report.CategoryId.ToString() : string.Empty,
                ReportSubCategory = report.SubCategoryId.HasValue ? report.SubCategoryId.Value : default,
                CapAnalyticsRelative = true
            };

            var saveCustomResult = _reportRepository.SaveCustomInteractiveReport(customReport, SessionVars.CompanyID, SessionVars.UserID, SessionVars.RoleID);
            if (!saveCustomResult.Successful)
            {
                return Request.CreateResponse(saveCustomResult);
            }

            filters.ReportCode = customReportCode;

            var runReport = _reportRepository.RunStandardReport(SessionVars.SUID, SessionVars.RoleID, SessionVars.UserID,
                SessionVars.CompanyID, ReportType.Standard, filters, "html");

            var response = Request.CreateResponse(runReport);
            return response;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="filterGraph"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("standardv1")]
        [ResponseType(typeof(ReportResultDTO))]
        [SkipReadOnlyCheck]
        [Transaction(Web = true)]
        public HttpResponseMessage RunStandardReportV1(ReportFilterGraphDTO filterGraph)
        {
            var bo = Mapper.Map<ReportFilterGraph>(filterGraph);

            var reportResponseFormat = filterGraph.Filters.FirstOrDefault(x => x.FilterCode == "ReportType")?.ReportFilterItems.First().Id ?? "html";

            var runReport =
                _reportRepository.RunStandardReportV1(SessionVars.SUID, SessionVars.RoleID, SessionVars.UserID,
                    SessionVars.CompanyID, ReportType.Standard, bo, reportResponseFormat) as ReportResult;
            var dtoReport = Mapper.Map<ReportResultDTO>(runReport);

            var result = new HttpResponseMessage(HttpStatusCode.OK);
            if (reportResponseFormat.Equals("csv") || reportResponseFormat.Equals("csv") ||reportResponseFormat.Equals("txt"))
            {
                result.Content = new ByteArrayContent(System.Text.Encoding.UTF8.GetBytes(dtoReport.StringData));
                result.Content.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
                result.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment")
                {
                    FileName =
                        reportResponseFormat.Equals("csv") ? dtoReport.Report.CsvFileName : (reportResponseFormat.Equals("ccsv") ? dtoReport.Report.CcsvFileName : dtoReport.Report.TxtFileName)
                };
                return result;
            }

            var response = Request.CreateResponse(dtoReport);
            return response;
        }

        /// <summary>
        /// Cancel batch report job
        /// </summary>
        /// <param name="filter"></param>
        /// <returns>HttpResponseMessage</returns>
        [Route("batch/CancelReport")]
        [HttpPost]
        [ResponseType(typeof(ReportPoolingResultDTO))]
        [SkipURLCheck]
        [Transaction(Web = true)]
        public HttpResponseMessage CancelReport(ReportPoolingtFilterDTO filter)
        {
            var batchJob = _reportRepository.GetBatchReportJobByBatchId(SessionVars.CompanyID, filter.BatchId);
            if (batchJob == null) return Request.CreateResponse(HttpStatusCode.NotFound);
            var result = _reportRepository.CancelBatchReportJob(batchJob.Id);
            return Request.CreateResponse(result);
        }
        //Method added by Shravan 22-Oct-18 for submitting run standard job to que
        /// <summary>
        /// 
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        [Route("batch/runpoolreport")]
        [HttpPost]
        [ResponseType(typeof(ReportPoolingResultDTO))]
        [SkipURLCheck]
        [Transaction(Web = true)] 
        public HttpResponseMessage RunPoolReport(ReportPoolingtFilterDTO filter)
        {
            var starttime = DateTime.Now;
            string reportType = filter.ReportType;
            bool done = false;

            var batchJob = _reportRepository.GetBatchReportJobByBatchId(SessionVars.CompanyID, filter.BatchId);
            var dto = new ReportPoolingResultDTO();

            dto.RunTime = starttime;
            dto.RecordsCount = 0;
            dto.TotalRunTimestr = "00:00:00";


            if (batchJob != null)
            {
                var batchId = batchJob.Id;
                var jobStatusCode = batchJob.JobStatusCode;

                bool showParametersOnReports = _reportRepository.GetParametersOnReport(SessionVars.CompanyID, batchId);

                switch (jobStatusCode)
                {
                    case "P":
                        dto.JobStatus = "Preparing print request...";
                        break;
                    case "R":
                    case "R0":
                    case "R1":
                    case "R2":
                    case "R3":
                        dto.JobStatus = "Building report data...";
                        break;
                    case "D":
                        dto.JobStatus = "Report Request Cancelled";
                        break;
                    case "C":
                        dto.JobStatus = "Completed without errors";
                        break;
                    case "C0":
                        dto.JobStatus = "Sending to print queue...";
                        break;
                    case "C1":
                        dto.JobStatus = "Creating main report...";
                        break;
                    case "C2":
                        dto.JobStatus = "Creating additional report...";
                        break;
                    case "F":
                    case "F0":
                    case "F1":
                    case "F2":
                    case "F3":
                        dto.JobStatus = "Failed to process.";
                        done = true;
                        break;
                    case "CE":
                        dto.JobStatus = "Completed with errors.";
                        done = true;
                        break;
                    case "N1":
                    case "N2":
                    case "N3":
                        dto.JobStatus = "Report returned no data.";
                        done = true;
                        break;
                    default:
                        dto.JobStatus = "Loading...";
                        break;
                }
                if (jobStatusCode == "C" || jobStatusCode == "CE") //Completed job
                {
                    int reportFormat = 0;

                    if (reportType.ToLower() == "pdf")
                        reportFormat = 1;
                    else if (reportType.ToLower() == "csv")
                    {
                        if (showParametersOnReports)
                            reportFormat = 8;
                        else
                            reportFormat = 2;
                    }
                    else if (reportType.ToLower() == "html")
                        reportFormat = 3;
                    else if (reportType.ToLower() == "xlsx")
                        reportFormat = 4;
                    else if (reportType.ToLower() == "tsv" || reportType.ToLower() == "txt")
                    {
                        if (showParametersOnReports)
                            reportFormat = 9;
                        else
                            reportFormat = 5;
                    }
                    else if (reportType.ToLower() == "ccsv")
                        if (showParametersOnReports)
                            reportFormat = 10;
                        else
                            reportFormat = 6;
                    else if (reportType.ToLower() == "xxlsx")
                        reportFormat = 7;

                    var reportFile = _reportRepository.DownloadFile(SessionVars.CompanyID, batchId, reportFormat);
                    dto = Mapper.Map<ReportPoolingResultDTO>(reportFile);
                    dto.IsJobCompleted = true;

                }
                else if (done)
                {
                    dto.IsJobCompleted = true;
                    dto.RecordsCount = _reportRepository.GetRecordsProcessedCount(batchId);
                    dto.TotalRunTimestr = _reportRepository.GetJobRunTime(batchId);
                }
                else
                    dto.IsJobCompleted = false;
            } else
            {
                dto.JobStatus = "Waiting on print job...";
                done = true;
            }
            dto.RunTime = DateTime.Now;
            var response = Request.CreateResponse(dto);
            return response;

            }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="formReportFilter"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("form")]
        [ResponseType(typeof(ReportResultDTO))]
        [SkipReadOnlyCheck]
        [Transaction(Web = true)]
        public HttpResponseMessage RunFormReport(FormReportFilterDTO formReportFilter)
        {
            var bo = Mapper.Map<FormReportFilter>(formReportFilter);

            var runReport =
                _reportRepository.RunFormReport(SessionVars.SessionID, SessionVars.RoleID, SessionVars.UserID,
                    SessionVars.CompanyID, bo) as ReportResult;
            var dtoReport = Mapper.Map<ReportResultDTO>(runReport);
            var response = Request.CreateResponse(dtoReport);
            return response;
        }

        //////////////Below method added by Shravan 25-Jul-18
        /// <summary>
        /// 
        /// </summary>
        /// <param name="filterGraph"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("interactive")]
        [ResponseType(typeof(ReportResult))]
        [SkipReadOnlyCheck]
        [Transaction(Web = true)]
        public HttpResponseMessage RunInteractiveReport(ReportFilterGraphDTO filterGraph)
        {
            var bo = Mapper.Map<ReportFilterGraph>(filterGraph);

            var runReport =
                _reportRepository.RunInteractiveReport(SessionVars.SUID, SessionVars.RoleID, SessionVars.UserID,
                    SessionVars.CompanyID, ReportType.Interactive, bo, null) as ReportResult;

            var dtoReport = Mapper.Map<InteractiveReportResultDTO>(runReport);

            if (dtoReport.Report.InteractiveData != null)
            {

                _legacyRepository.RemoveSessionVar(SessionVars.SessionID, runReport.Report.ReportCode);
                _legacyRepository.RegisterSessionVar(SessionVars.SUID, runReport.Report.ReportCode, JsonConvert.SerializeObject(dtoReport));

                var currentInteractiveData = JsonConvert.DeserializeObject<dynamic>(dtoReport.Report.InteractiveData);
                if (currentInteractiveData != null)
                {
                    var customCols = currentInteractiveData.customJqxState.computedColumns;
                    if (customCols != null)
                    {
                        customCols = Convert.ToString(customCols);
                        List<ComputedColumnDTO> compCols = JsonConvert.DeserializeObject<List<ComputedColumnDTO>>(customCols);
                        dtoReport = GenerateComputedColumn(compCols, runReport.Report.ReportCode, true);
                    }

                    //Reorder Columns
                    if (currentInteractiveData.customJqxState != null)
                    {
                        var customJqxState = JsonConvert.DeserializeObject<dynamic>(Convert.ToString(currentInteractiveData.customJqxState));
                        if (customJqxState != null)
                        {
                            var colOrder = JsonConvert.DeserializeObject<dynamic>(Convert.ToString(customJqxState.columnreorder));

                            foreach (var order in colOrder)
                            {
                                var columnToResetOrder = dtoReport.ColumnInformation.FirstOrDefault(t => t.SqlColumnName.ToLower() == ((string)order.elName).ToLower());

                                if (columnToResetOrder != null)
                                {
                                    columnToResetOrder.OrderIndex = Convert.ToInt16((string)order.elIndex);
                                }
                            }
                        }
                    }
                }
            }

            dtoReport.ColumnInformation = dtoReport.ColumnInformation.OrderBy(x => x.OrderIndex).ToList();
            _legacyRepository.RemoveSessionVar(SessionVars.SessionID, runReport.Report.ReportCode);
            _legacyRepository.RegisterSessionVar(SessionVars.SUID, runReport.Report.ReportCode, JsonConvert.SerializeObject(dtoReport));

            var response = Request.CreateResponse(dtoReport);
            return response;

        }


        //Method added by Shravan 26-Oct-18  
        /// <summary>
        /// 
        /// </summary>
        /// <param name="customCol"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("computedcolumn")]
        [ResponseType(typeof(ReportResult))]
        [SkipURLCheck]
        [Transaction(Web = true)]
        public HttpResponseMessage ComputedColumn([FromBody]ComputedColumnDTO customCol)
        {
            InteractiveReportResultDTO dto = new InteractiveReportResultDTO();

            dto.Errors = new List<string>();

            if (CheckValidExpression(customCol))
            {
                List<ComputedColumnDTO> cols = new List<ComputedColumnDTO>();
                cols.Add(customCol);

                dto = GenerateComputedColumn(cols, cols[0].ReportCode, false);
            }
            else
            {
                dto.Errors.Add("Invalid expression");
            }

            var response = Request.CreateResponse(dto);
            //To prevent camel case. Since RunInteractive method output is in Pascal Case.
            var objectContent = response.Content as ObjectContent;
            if (objectContent != null)
            {
                var jsonMediaTypeFormatter = new JsonMediaTypeFormatter
                {
                    SerializerSettings ={
                        ContractResolver = new  DefaultContractResolver()
                    }
                };
                response.Content = new ObjectContent(objectContent.ObjectType, objectContent.Value, jsonMediaTypeFormatter);
            }

            return response;
        }


        //Method added by Shravan 26-Oct-18  
        /// <summary>
        /// 
        /// </summary>
        /// <param name="customCol"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("deletecomputedcolumn")]
        [ResponseType(typeof(string))]
        [SkipURLCheck]
        [Transaction(Web = true)]
        public HttpResponseMessage DeleteComputedColumn([FromBody]ComputedColumnDTO customCol)
        {
            InteractiveReportResultDTO dto = new InteractiveReportResultDTO();

            if (customCol.SqlColumnName != null)
            {
                string cachedResult = _legacyRepository.ReadSessionVar(SessionVars.SessionID, customCol.ReportCode);
                dto = Mapper.Map<InteractiveReportResultDTO>(JsonConvert.DeserializeObject<ReportResult>(cachedResult));

                if (dto != null)
                {
                    var colToRemove = dto.ColumnInformation.FirstOrDefault(t => t.SqlColumnName == customCol.SqlColumnName);
                    dto.ColumnInformation.Remove(colToRemove);

                    DataSet dsReportDataSource = JsonConvert.DeserializeObject<DataSet>(dto.StringData).Copy();

                    if (dsReportDataSource != null && dsReportDataSource.Tables.Count > 0)
                    {
                        dsReportDataSource.Tables[0].Columns.Remove(colToRemove.SqlColumnName);

                        dto.StringData = JsonConvert.SerializeObject(dsReportDataSource, Newtonsoft.Json.Formatting.Indented);
                    }

                    _legacyRepository.RemoveSessionVar(SessionVars.SessionID, customCol.ReportCode);
                    _legacyRepository.RegisterSessionVar(SessionVars.SUID, customCol.ReportCode, JsonConvert.SerializeObject(dto));
                    var response = Request.CreateResponse("success");

                    return response;
                }
                else
                {
                    var response = Request.CreateResponse("failed");
                    return response;
                }
            }
            else
            {

                var response = Request.CreateResponse("failed");
                return response;
            }
        }

        //Method added by Shravan 14-Oct-18
        [Trace]
        private InteractiveReportResultDTO GenerateComputedColumn(List<ComputedColumnDTO> customCol, string reportCode, bool isFirstLoad)
        {
            InteractiveReportResultDTO dto = new InteractiveReportResultDTO();
            try
            {
                string cachedResult = _legacyRepository.ReadSessionVar(SessionVars.SessionID, reportCode);


                dto = Mapper.Map<InteractiveReportResultDTO>(JsonConvert.DeserializeObject<ReportResult>(cachedResult));
                customCol = customCol.OrderBy(t => t.PosIndex).ToList();

                if (dto != null)
                {
                    if (!isFirstLoad)
                    {
                        //ReOrder column to latest positions
                        for (int i = 0; i < customCol[0].ColumnOrder.Count; i++)
                        {
                            var columnToResetOrder = dto.ColumnInformation.FirstOrDefault(t => t.SqlColumnName.ToLower() == customCol[0].ColumnOrder[i].elName.ToLower());

                            if (columnToResetOrder != null)
                            {
                                columnToResetOrder.OrderIndex = customCol[0].ColumnOrder[i].elIndex;
                            }
                        }
                    }

                    dto.ColumnInformation = dto.ColumnInformation.OrderBy(x => x.OrderIndex).ToList();

                    dto.Errors = new List<string>();
                    DataSet dsReportData = JsonConvert.DeserializeObject<DataSet>(dto.StringData).Copy();

                    if (dsReportData != null && dsReportData.Tables.Count > 0)
                    {
                        for (int d = 0; d < customCol.Count; d++)
                        {
                            if (!string.IsNullOrEmpty(customCol[d].Formula) && !string.IsNullOrEmpty(customCol[d].ColumnName) && !string.IsNullOrEmpty(customCol[d].ReportCode))
                            {
                                customCol[d].Formula = GetDependentFormula(customCol, customCol[d].Formula);
                                #region r1

                                dto.Errors = new List<string>(); //This will allow next computed to add even if there is failure in previous column
                                string formatedSqlName = Regex.Replace(customCol[d].ColumnName, @"[^0-9a-zA-Z]+", "_");

                                if (string.IsNullOrEmpty(formatedSqlName))
                                    dto.Errors.Add("SQL Column name cannot be empty.");

                                if (dto.ColumnInformation.Any(t => t.ColumnHeading.ToLower() == customCol[d].ColumnName.ToLower()) && !customCol[d].IsEdit)
                                    dto.Errors.Add("Column Name already exists.");

                                if (dto.ColumnInformation.Any(t => t.SqlColumnName.ToLower() == formatedSqlName.ToLower()) && !customCol[d].IsEdit)
                                    dto.Errors.Add("Column Name already exists.");

                                if (dto.Errors.Count == 0)
                                {
                                    if (customCol[d].Formula.IndexOf("\"") > -1)
                                        customCol[d].Formula = customCol[d].Formula.Replace("\"", "'");

                                    if (customCol[d].Formula.ToUpper().IndexOf(" AND ") > -1 || customCol[d].Formula.ToLower().IndexOf(" OR ") > -1 || customCol[d].Formula.ToLower().IndexOf(" NOT ") > -1)
                                        customCol[d].Formula = customCol[d].Formula.Replace(" AND ", " and ").Replace(" OR ", " or ").Replace(" NOT ", " not ");

                                    Expression e = new Expression(customCol[d].Formula, EvaluateOptions.IgnoreCase);

                                    if (!e.HasErrors())
                                    {
                                        string predictedColumnTypeCode = "txt";
                                        string predictedAlignmentCode = "L";
                                        string newComputedColumnName = "";

                                        Type predictedDataType = typeof(string);

                                        //Generate unique ColumnName
                                        if (string.IsNullOrEmpty(customCol[d].SqlColumnName))
                                        {
                                            newComputedColumnName = Regex.Replace(customCol[d].ColumnName, @"[^0-9a-zA-Z]+", "_");

                                            newComputedColumnName = newComputedColumnName.ToLower();

                                            customCol[d].SqlColumnName = newComputedColumnName;
                                        }
                                        else
                                            newComputedColumnName = customCol[d].SqlColumnName;


                                        if (!dsReportData.Tables[0].Columns.Contains(newComputedColumnName))
                                            dsReportData.Tables[0].Columns.Add(newComputedColumnName, typeof(string));


                                        //Set Default type
                                        predictedDataType = "".GetType();
                                        double[] arrrunningsum = {0};
                                        for (int j = 0; j < dsReportData.Tables[0].Rows.Count; j++)
                                        {
                                            e.EvaluateParameter += delegate (string name, ParameterArgs args)
                                            {
                                                args.Result = dsReportData.Tables[0].Rows[j][name];
                                                switch (dto.ColumnInformation.FirstOrDefault(t => t.SqlColumnName.ToLower() == name.ToLower()).ColumnTypeCode.Substring(0, 3))
                                                {
                                                    case "dat":
                                                        {
                                                            predictedDataType = typeof(DateTime);

                                                            if (!string.IsNullOrEmpty(dsReportData.Tables[0].Rows[j][name].ToString()))
                                                                args.Result = Convert.ToDateTime(dsReportData.Tables[0].Rows[j][name]);
                                                            else
                                                                args.Result = dsReportData.Tables[0].Rows[j][name];
                                                        }
                                                        break;

                                                    case "dec":
                                                        {
                                                            predictedDataType = typeof(decimal);
                                                            if (!string.IsNullOrEmpty(dsReportData.Tables[0].Rows[j][name].ToString()))
                                                                args.Result = Convert.ToDecimal(IsNumeric(dsReportData.Tables[0].Rows[j][name].ToString()) ? dsReportData.Tables[0].Rows[j][name] : 0);
                                                            else if (string.IsNullOrEmpty(dsReportData.Tables[0].Rows[j][name].ToString()))
                                                                args.Result = "0.00";
                                                            else
                                                                args.Result = dsReportData.Tables[0].Rows[j][name];
                                                        }
                  
                                                        break;

                                                    case "cur":
                                                        {
                                                            predictedDataType = typeof(float);

                                                            if (!string.IsNullOrEmpty(dsReportData.Tables[0].Rows[j][name].ToString()))
                                                                args.Result = Convert.ToDecimal(IsNumeric(dsReportData.Tables[0].Rows[j][name].ToString()) ? dsReportData.Tables[0].Rows[j][name] : 0);
                                                            else if (string.IsNullOrEmpty(dsReportData.Tables[0].Rows[j][name].ToString()))
                                                                args.Result = "0.00";
                                                            else
                                                                args.Result = dsReportData.Tables[0].Rows[j][name];
                                                        }

                                                        break;

                                                    default:
                                                        predictedDataType = typeof(string);
                                                        break;
                                                }


                                            };

                                            try
                                            {
                                                object objResult = e.Evaluate();
                                                //Type t = e.DataType;
                                                if (customCol[d].Formula.Contains("&") && !string.IsNullOrEmpty(objResult.ToString()))
                                                {
                                                    objResult = objResult.ToString().Replace(" 12:00:00 AM", "");
                                                }

                                                if (objResult.GetType().Name == "DateTime" && objResult != null && !customCol[d].FunctionName.Contains("NOW"))
                                                    dsReportData.Tables[0].Rows[j][newComputedColumnName] = Convert.ToDateTime(objResult).ToString("MM/dd/yyyy");
                                                else
                                                {
                                                    if (customCol[d].FunctionName.Contains("RUNNING_SUM"))
                                                    {
                                                        arrrunningsum[0] = arrrunningsum[0] + Convert.ToDouble(objResult);
                                                        dsReportData.Tables[0].Rows[j][newComputedColumnName] = objResult = arrrunningsum[0];
                                                    }
                                                    else  
                                                        dsReportData.Tables[0].Rows[j][newComputedColumnName] = objResult;
                                                }
                                                   

                                            }
                                            catch (Exception)
                                            {
                                                dsReportData.Tables[0].Rows[j][newComputedColumnName] = "";
                                            }
                                        }

                                        //Try setting data type of the Column. Default is string
                                        try
                                        {
                                            dsReportData.Tables[0].Columns[newComputedColumnName].DataType = predictedDataType;
                                        }
                                        catch
                                        {
                                        }

                                        if (customCol[d].FunctionName == "Advanced")
                                        {
                                            if (customCol[d].Formula.Contains("&"))
                                            {
                                                predictedDataType = typeof(string);
                                            }
                                            else if (customCol[d].Formula.StartsWith("ADD_DAY") || customCol[d].Formula.StartsWith("ADD_MONTH") ||
                                                                                         customCol[d].Formula.StartsWith("ADD_QUARTER") || customCol[d].Formula.StartsWith("ADD_WEEK") ||
                                                                                         customCol[d].Formula.StartsWith("ADD_YEAR") ||
                                                                                         customCol[d].Formula.StartsWith("TODAY") || customCol[d].Formula.StartsWith("NOW"))
                                            {
                                                predictedDataType = typeof(DateTime);
                                            }
                                            else if (customCol[d].Formula.StartsWith("DIFF_DAY") || customCol[d].Formula.StartsWith("DIFF_MONTH") ||
                                                                                        customCol[d].Formula.StartsWith("DIFF_QUARTER") || customCol[d].Formula.StartsWith("DIFF_WEEK") ||
                                                                                        customCol[d].Formula.StartsWith("DIFF_YEAR") || customCol[d].Formula.StartsWith("WEEK") ||
                                                                                        customCol[d].Formula.StartsWith("WEEKDAY") || customCol[d].Formula.StartsWith("YEAR") || customCol[d].Formula.StartsWith("DAY")
                                                                                        || customCol[d].Formula.StartsWith("MONTH") || customCol[d].Formula.StartsWith("QUARTER"))
                                            {

                                                predictedDataType = typeof(Int64);
                                            }
                                        }
                                        else
                                        {
                                            if (customCol[d].FunctionName.Contains("ADD_DAY") || customCol[d].FunctionName.Contains("ADD_MONTH") ||
                                                                                        customCol[d].FunctionName.Contains("ADD_QUARTER") || customCol[d].FunctionName.Contains("ADD_WEEK") ||
                                                                                        customCol[d].FunctionName.Contains("ADD_YEAR") ||
                                                                                        customCol[d].FunctionName.Contains("TODAY") || customCol[d].FunctionName.Contains("NOW"))
                                            {
                                                predictedDataType = typeof(DateTime);
                                            }
                                            else if (customCol[d].FunctionName.Contains("DIFF_DAY") || customCol[d].FunctionName.Contains("DIFF_MONTH") ||
                                                                                        customCol[d].FunctionName.Contains("DIFF_QUARTER") || customCol[d].FunctionName.Contains("DIFF_WEEK") ||
                                                                                        customCol[d].FunctionName.Contains("DIFF_YEAR") || customCol[d].FunctionName.Contains("WEEK") ||
                                                                                        customCol[d].FunctionName.Contains("WEEKDAY") || customCol[d].FunctionName.Contains("YEAR") || customCol[d].FunctionName.Contains("DAY")
                                                                                        || customCol[d].FunctionName.Contains("MONTH") || customCol[d].FunctionName.Contains("QUARTER"))
                                            {

                                                predictedDataType = typeof(Int64);
                                            }
                                        }

                                        if (customCol[d].FunctionName.Contains("IN") || customCol[d].FunctionName.Contains("BETWEEN") || customCol[d].FunctionName.Contains("LIKE") || customCol[d].FunctionName.Contains("ISNULL") || customCol[d].FunctionName.Contains("NOTNULL") || predictedDataType == typeof(string))
                                        {
                                            predictedColumnTypeCode = "txt";
                                            predictedAlignmentCode = "L";
                                        }
                                        else if (customCol[d].FunctionName.Contains("NOW"))
                                        {
                                            predictedColumnTypeCode = "time";
                                            predictedAlignmentCode = "C";
                                        }

                                        else if (predictedDataType == typeof(DateTime))
                                        {
                                            predictedColumnTypeCode = "dat";
                                            predictedAlignmentCode = "R";
                                        }
                                        else if (predictedDataType == typeof(int) || predictedDataType == typeof(Int16) || predictedDataType == typeof(Int32) || predictedDataType == typeof(Int64))
                                        {
                                            predictedColumnTypeCode = "num";
                                            predictedAlignmentCode = "R";
                                        }
                                        else if (predictedDataType == typeof(decimal) || predictedDataType == typeof(double) || predictedDataType == typeof(int))
                                        {
                                            predictedColumnTypeCode = "dec2";
                                            predictedAlignmentCode = "R";
                                        }
                                        else if (predictedDataType == typeof(float))
                                        {
                                            predictedColumnTypeCode = "cur";
                                            predictedAlignmentCode = "R";
                                        }
                                        else
                                        {
                                            predictedColumnTypeCode = "txt";
                                            predictedAlignmentCode = "C";
                                        }
                                        //}


                                        if (!dto.ColumnInformation.Any(t => t.SqlColumnName == customCol[d].SqlColumnName))
                                        {
                                            if (!string.IsNullOrEmpty(newComputedColumnName))
                                            {
                                                dto.ColumnInformation.Add(new ReportColumnInformationDTO()
                                                {
                                                    SqlColumnName = newComputedColumnName,
                                                    ColumnHeading = customCol[d].ColumnName,
                                                    ColumnTypeCode = predictedColumnTypeCode,
                                                    ShowOnReport = true,
                                                    OrderIndex = customCol[d].PosIndex,
                                                    ColumnAlignmentCode = predictedAlignmentCode,
                                                    IsComputedColumn = true,
                                                    FunctionName = customCol[d].FunctionName,
                                                    Formula = customCol[d].Formula
                                                });
                                            }
                                            else
                                                dto.Errors.Add("SQL Column Name cannot be empty.");
                                        }
                                        else
                                        {
                                            var editedCol = dto.ColumnInformation.FirstOrDefault(t => t.SqlColumnName == customCol[d].SqlColumnName);
                                            editedCol.ColumnTypeCode = predictedColumnTypeCode;
                                            editedCol.ColumnAlignmentCode = predictedAlignmentCode;
                                            editedCol.FunctionName = customCol[d].FunctionName;
                                            editedCol.Formula = customCol[d].Formula;
                                            editedCol.IsComputedColumn = true;
                                        }


                                    }
                                    else
                                        dto.Errors.Add(e.Error);
                                }

                                #endregion
                            }
                            else
                                dto.Errors.Add("ReportCode, ColumnName & Formula cannot be null.");
                        }


                        dto.StringData = JsonConvert.SerializeObject(dsReportData, Newtonsoft.Json.Formatting.Indented);

                        DataView dv = new DataView(dsReportData.Tables[0]);

                        DataTable dt = dv.ToTable(dto.Report.ReportCode, false, dto.ColumnInformation.Where(t => t.ShowOnReport).Select(t => t.SqlColumnName).ToArray());

                        DataSet dsDisplayableReportData = new DataSet();
                        dsDisplayableReportData.Tables.Add(dt);

                        dto.ReportData = JsonConvert.SerializeObject(dsDisplayableReportData, Newtonsoft.Json.Formatting.Indented);

                        dto.ColumnInformation = dto.ColumnInformation.OrderBy(x => x.OrderIndex).ToList();

                        if (!isFirstLoad)
                        {

                            _legacyRepository.RemoveSessionVar(SessionVars.SessionID, reportCode);
                            _legacyRepository.RegisterSessionVar(SessionVars.SUID, reportCode, JsonConvert.SerializeObject(dto));

                        }
                    }
                    else
                        dto.Errors.Add("Unable to generate computed column. Please re-run the report and try again.");
                }
                else
                    dto.Errors.Add("Unable to generate computed column. Please re-run the report and try again.");

            }
            catch (Exception ex)
            {
                dto.Errors.Add(ex.Message);
            }
            return dto;
        }

        [Trace]
        private static bool IsNumeric(string s)
        {
            double Result;
            return double.TryParse(s, out Result);  // TryParse routines were added in Framework version 2.0.
        }

        [Trace]
        private static string GetDependentFormula(List<ComputedColumnDTO> computedColumns, string formula)
        {
            string finalFormula = formula;
            string dependentFormula = "";

            formula = formula.Replace("\"", "'");

            if (formula.ToUpper().IndexOf(" AND ") > -1 || formula.ToLower().IndexOf(" OR ") > -1 || formula.ToLower().IndexOf(" NOT ") > -1)
                formula = formula.Replace(" AND ", " and ").Replace(" OR ", " or ").Replace(" NOT ", " not ");


            List<string> extractedParameters = new List<string>();
            Expression expression = new Expression(formula);
            Random random = new Random();

            expression.EvaluateFunction += delegate (string name, FunctionArgs args)
            {
                args.EvaluateParameters();
                args.Result = random.Next(1, 100);
            };
            expression.EvaluateParameter += delegate (string name, ParameterArgs args)
            {
                extractedParameters.Add(name);
                args.Result = random.Next(1, 100);
            };
            expression.Evaluate();

            foreach (var columnname in extractedParameters)
            {
                var dependentCol = computedColumns.FirstOrDefault(x => x.SqlColumnName == columnname && x.Formula != formula);
                dependentFormula = "";

                if (dependentCol != null)
                {
                    dependentFormula = GetDependentFormula(computedColumns, dependentCol.Formula);
                    finalFormula = finalFormula.Replace("[" + columnname + "]", "(" + dependentFormula + ")");//.Replace("[" + columnname + "]", "(" + dependentFormula + ")");
                }
            }
            return finalFormula;
        }

        //Method added by Shravan 26-Oct-18  
        /// <summary>
        /// 
        /// </summary>
        /// <param name="customCol"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("validateexpression")]
        [ResponseType(typeof(bool))]
        [SkipURLCheck]
        [Transaction(Web = true)]
        public HttpResponseMessage ValidateExpression([FromBody]ComputedColumnDTO customCol)
        {
            var response = Request.CreateResponse(CheckValidExpression(customCol));
            return response;
        }

        [Trace]
        private bool CheckValidExpression(ComputedColumnDTO customCol)
        {
            bool IsValid = false;
            try
            {
                if (customCol.Formula.IndexOf("\"") > -1)
                    customCol.Formula = customCol.Formula.Replace("\"", "'");

                if (customCol.Formula.ToUpper().IndexOf(" AND ") > -1 || customCol.Formula.ToLower().IndexOf(" OR ") > -1 || customCol.Formula.ToLower().IndexOf(" NOT ") > -1)
                    customCol.Formula = customCol.Formula.Replace(" AND ", " and ").Replace(" OR ", " or ").Replace(" NOT ", " not ");

                if (string.IsNullOrEmpty(customCol.Formula))
                    IsValid = false;
                else
                {
                    Expression e = new Expression(customCol.Formula, EvaluateOptions.IgnoreCase);
                    IsValid = !e.HasErrors();

                    //Test existance of specified columns name in report columns
                    if (IsValid && customCol.FunctionName == "Advanced")
                    {
                        string cachedResult = _legacyRepository.ReadSessionVar(SessionVars.SessionID, customCol.ReportCode);

                        var dto = Mapper.Map<InteractiveReportResultDTO>(JsonConvert.DeserializeObject<ReportResult>(cachedResult));


                        if (dto != null)
                        {

                            if (customCol.Formula.IndexOf("\"") > -1)
                                customCol.Formula = customCol.Formula.Replace("\"", "'");

                            if (customCol.Formula.ToUpper().IndexOf(" AND ") > -1 || customCol.Formula.ToLower().IndexOf(" OR ") > -1 || customCol.Formula.ToLower().IndexOf(" NOT ") > -1)
                                customCol.Formula = customCol.Formula.Replace(" AND ", " and ").Replace(" OR ", " or ").Replace(" NOT ", " not ");

                            string formulaWithSampleData = customCol.Formula;
                            List<string> parameters = new List<string>();
                            Expression expression = new Expression(customCol.Formula);
                            Random random = new Random();

                            expression.EvaluateFunction += delegate (string name, FunctionArgs args)
                            {
                                args.EvaluateParameters();
                                args.Result = random.Next(1, 100);
                            };
                            expression.EvaluateParameter += delegate (string name, ParameterArgs args)
                            {
                                parameters.Add(name);
                                args.Result = random.Next(1, 100);
                            };
                            try
                            {
                                expression.Evaluate();
                            }
                            catch
                            {
                            }

                            foreach (var columnname in parameters)
                            {
                                var column = dto.ColumnInformation.FirstOrDefault(t => t.SqlColumnName.ToLower() == columnname.ToLower());

                                if (column != null)
                                {
                                    formulaWithSampleData = formulaWithSampleData.Replace("[" + columnname + "]", "'" + GetSampleData(column.ColumnTypeCode) + "'");
                                }
                                else
                                {
                                    IsValid = false;
                                    formulaWithSampleData = "";
                                    break;
                                }
                            }

                            //Test expression with sample data
                            try
                            {
                                Expression expressionSampleData = new Expression(formulaWithSampleData, EvaluateOptions.IgnoreCase);
                                if (!e.HasErrors())
                                {
                                    expressionSampleData.Evaluate();
                                    IsValid = true;
                                }
                                else
                                    IsValid = false;
                            }
                            catch
                            {
                                IsValid = false;
                            }
                        }
                    }
                }
            }
            catch
            {
                IsValid = false;
            }
            return IsValid;
        }


        //Method added by Shravan
        [Trace]
        private string GetSampleData(string columnTypeCodde)
        {
            string sampledata = "1";

            switch (columnTypeCodde.Substring(0, 3))
            {
                case "tex":
                    sampledata = "1";//"certent"
                    break;
                case "SSN":
                case "num":
                    sampledata = "1";
                    break;
                case "dat":
                    sampledata = DateTime.Now.ToString("dd-MMM-yyyy");
                    break;
                case "tim":
                    sampledata = DateTime.Now.ToString("dd-MMM-yyyy HH:mm:ss");
                    break;
                case "dec":
                case "cur":
                    sampledata = "1.11";
                    break;
            }

            return sampledata;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="filterGraph"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("interactivev1")]
        [ResponseType(typeof(ReportResult))]
        [SkipReadOnlyCheck]
        [Transaction(Web = true)]
        public HttpResponseMessage RunInteractiveReportV1(ReportFilterGraphDTO filterGraph)
        {
            var bo = Mapper.Map<ReportFilterGraph>(filterGraph);
            var runReport =
                _reportRepository.RunInteractiveReportV1(SessionVars.SUID, SessionVars.RoleID, SessionVars.UserID,
                    SessionVars.CompanyID, ReportType.Standard, bo) as ReportResult;
            runReport.InteractiveData.SUID = SessionVars.SUID;
            var response = Request.CreateResponse(runReport);
            return response;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="filterGraph"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("handsfree")]
        [ResponseType(typeof(ISaveResult))]
        [SkipReadOnlyCheck]
        [Transaction(Web = true)]
        public HttpResponseMessage RunHandsFreeReport(ReportFilterGraphDTO filterGraph)
        {
            var bo = Mapper.Map<ReportFilterGraph>(filterGraph);
            var runReport =
                _reportRepository.RunHandsFreeReport(SessionVars.SUID, SessionVars.RoleID, SessionVars.UserID,
                    SessionVars.CompanyID, ReportType.HandsFree, bo);

            var response = Request.CreateResponse(runReport);
            return response;
        }

        /// <summary>
        /// Gets the specified criteria for a given report
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("criteria/{reportCode}/{criteriaName}")]
        [SkipURLCheck] // report code is string and will break route lookup. protection is done in repo
        [ResponseType(typeof(ReportCriteriaDTO))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetReportCriteria(string reportCode, string criteriaName)
        {
            var options = _reportRepository.GetReportCriteria(SessionVars.CompanyID, criteriaName);
            var dto = Mapper.Map<ReportCriteriaDTO>(options);
            var response = Request.CreateResponse(dto);
            return response;
        }

        /// <summary>
        /// Gets the available criteria options for this report
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("criteria/{reportCode}")]
        [SkipURLCheck] // report code is string and will break route lookup. protection is done in repo
        [ResponseType(typeof(MetaData<List<ReportCriteriaDTO>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetAllReportCriteria(string reportCode)
        {
            var options = _reportRepository.GetReportCriteria(SessionVars.CompanyID, reportCode);
            var dtos = Mapper.Map<List<ReportCriteriaDTO>>(options);
            var response = Request.CreateResponseMessage(dtos);
            return response;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="reportCode"></param>
        /// <param name="criteriaName"></param>
        /// <param name="filterGraph"></param>
        /// <returns></returns>
        [HttpPut]
        [Route("criteria/{reportCode}/{criteriaName}")]
        [SkipURLCheck] // report code is string and will break route lookup. protection is done in repo
        [ResponseType(typeof(SaveResult))]
        [Transaction(Web = true)]
        public HttpResponseMessage SaveCriteria(string reportCode, string criteriaName, ReportFilterGraph filterGraph)
        {
            if (reportCode != filterGraph.ReportCode || string.IsNullOrEmpty(reportCode) ||
                string.IsNullOrEmpty(criteriaName))
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Report Type not supported");
            }

            var result = _reportRepository.SaveReportCriteria(SessionVars.CompanyID, reportCode, criteriaName, filterGraph);
            var response = Request.CreateResponseMessage(result);
            return response;
        }

        #region batch reporting

        #region batch reports

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("batch")]
        [ResponseType(typeof(MetaData<List<BatchReportDTO>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetBatchReports()
        {
            var batches = _reportRepository.GetAllBatchReports(SessionVars.CompanyID, SessionVars.RoleID);
            var dtos = Mapper.Map<List<BatchReportDTO>>(batches);
            var response = Request.CreateResponseMessage(dtos);
            return response;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="batchReportId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("batch/{batchReportId:int}")]
        [ResponseType(typeof(BatchReportDTO))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetBatchReportDetail(int batchReportId)
        {
            var batch = _reportRepository.GetBatchReportById(SessionVars.CompanyID, batchReportId);
            var dto = Mapper.Map<BatchReportDTO>(batch);
            var response = Request.CreateResponseMessage(dto);
            return response;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("batch")]
        [ResponseType(typeof(SaveResult))]
        [SkipReadOnlyCheck]
        [Transaction(Web = true)]
        public HttpResponseMessage CreateBatchReport(BatchReportDTO dto)
        {
            BatchReport batchReport;
            ISaveResult result = new SaveResult();
            try
            {
                batchReport = Mapper.Map<BatchReport>(dto);
            }
            catch (Exception ex)
            {
                log.Error(ex, "Error while mapping dto to bo ");
                result.Errors.Add("Error while updating the Batch Report. ");
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }

            result = batchReport.Save(_reportRepository, _companyRepository, SessionVars.CompanyID, SessionVars.RoleID);
            return Request.CreateResponse(result);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="batchReportId"></param>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPut]
        [Route("batch/{batchReportId:int}")]
        [ResponseType(typeof(SaveResult))]
        [SkipReadOnlyCheck]
        [Transaction(Web = true)]
        public HttpResponseMessage SaveBatchReport(int batchReportId, BatchReportDTO dto)
        {
            BatchReport batchReport;
            ISaveResult result = new SaveResult();

            if (batchReportId != dto.Id)
            {
                result.Errors.Add("Id mismatch!");
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }

            try
            {
                batchReport = Mapper.Map<BatchReport>(dto);
            }
            catch (Exception ex)
            {
                log.Error(ex, "Error while mapping dto to bo ");
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }

            result = batchReport.Save(_reportRepository, _companyRepository, SessionVars.CompanyID, SessionVars.RoleID);
            return Request.CreateResponse(result);
        }

        /// <summary>
        /// Set type flags on all batch entries of batch report 
        /// </summary>
        /// <param name="batchReportId"></param>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("batch/{batchReportId:int}/types")]
        [ResponseType(typeof(SaveResult))]
        [SkipReadOnlyCheck]
        [Transaction(Web = true)]
        public HttpResponseMessage SaveBatchReportsTypes(int batchReportId, [FromBody]BatchReportTypesDTO dto)
        {
            ISaveResult result = _reportRepository.SaveBatchReportTypes(batchReportId, dto, SessionVars.CompanyID);

            if (!result.Successful)
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);

            var response = Request.CreateResponse(result);
            return response;
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="batchReportId"></param>
        /// <returns></returns>
        [HttpDelete]
        [Route("batch/{batchReportId:int}")]
        [ResponseType(typeof(SaveResult))]
        [SkipReadOnlyCheck]
        [Transaction(Web = true)]
        public HttpResponseMessage DeleteBatchReport(int batchReportId)
        {
            var result = _reportRepository.DeleteBatchReport(batchReportId, SessionVars.UserID);
            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }
            var response = Request.CreateResponse(result);
            return response;
        }

        /// <summary>
        /// Creates a copy of the specified batch report with an automatically generated name.
        /// If the original report has an associated schedule, it is *not* copied to the new one.
        /// </summary>
        /// <param name="batchReportId">ID of the batch report to copy</param>
        /// <returns></returns>
        [HttpPost]
        [Route("batch/{batchReportId:int}/copy")]
        [ResponseType(typeof(ISaveResult))]
        [SkipReadOnlyCheck]
        [Transaction(Web = true)]
        public HttpResponseMessage CopyBatchReport(int batchReportId)
        {
            var result = _reportRepository.CopyBatchReport(batchReportId, SessionVars.CompanyID, SessionVars.UserID);
            return CreateResponseFromResult(result);
        }

        #endregion

        #region batch report entry

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("batch/report")]
        [ResponseType(typeof(MetaData<List<SimpleReportDTO>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetAllReports()
        {
            var rpts = _reportRepository.QueryReportsSimple(SessionVars.CompanyID, SessionVars.RoleID, SessionVars.UserID);
            var dtos = Mapper.Map<List<SimpleReportDTO>>(rpts);
            return Request.CreateResponseMessage(dtos);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="batchReportEntryId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("batch/report/{batchReportEntryId:int}")]
        [ResponseType(typeof(BatchReportEntryDTO))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetBatchReportEntryDetails(int batchReportEntryId)
        {
            var rpt = _reportRepository.GetBatchReportEntryDetails(SessionVars.CompanyID, batchReportEntryId);
            var dto = Mapper.Map<BatchReportEntryDTO>(rpt);
            return Request.CreateResponseMessage(dto);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="batchReportEntryId"></param>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPut]
        [Route("batch/report/{batchReportEntryId:int}")]
        [SkipReadOnlyCheck]
        [Transaction(Web = true)]
        public HttpResponseMessage UpdateBatchReportEntry(int batchReportEntryId, BatchReportEntryDTO dto)
        {
            BatchReportEntry batchReportEntry;
            ISaveResult result = new SaveResult();

            if (batchReportEntryId != dto.Id)
            {
                result.Errors.Add("Id mismatch");
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }

            try
            {
                batchReportEntry = Mapper.Map<BatchReportEntry>(dto);
            }
            catch (Exception ex)
            {
                log.Error(ex, "Error while mapping dto to bo ");
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }

            result = batchReportEntry.Save(_reportRepository, SessionVars.CompanyID, SessionVars.RoleID, SessionVars.UserID);
            return Request.CreateResponse(result);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="batchReportEntryId"></param>
        /// <param name="reportCode"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("batch/{batchReportEntryId:int}/report")]
        [ResponseType(typeof(ISaveResult))]
        [SkipReadOnlyCheck]
        [Transaction(Web = true)]
        public HttpResponseMessage AddReportToBatch(int batchReportEntryId, [FromBody] string reportCode)
        {
            var result = _reportRepository.AddBatchReportEntry(batchReportEntryId, reportCode, false);
            var response = Request.CreateResponseMessage(result);
            return response;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="batchReportEntryId"></param>
        /// <param name="reportCode"></param>
        /// <returns></returns>
        [HttpDelete]
        [Route("batch/{batchReportEntryId}/report/{reportCode}")]
        [SkipURLCheck]
        [ResponseType(typeof(ISaveResult))]
        [SkipReadOnlyCheck]
        [Transaction(Web = true)]
        public HttpResponseMessage DeleteReportToBatch(int batchReportEntryId, string reportCode)
        {
            var result = _reportRepository.DeleteBatchReportEntry(batchReportEntryId, reportCode);
            var response = Request.CreateResponseMessage(result);
            return response;
        }


        #endregion

        #region batch report queue
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("batch/queue")]
        [ResponseType(typeof(MetaData<List<BatchReportQueueEntryDTO>>))]
        [Transaction(Web = true)]
        public async Task<HttpResponseMessage> GetBatchQueue(int pageNum, int pageSize)
        {
            var (totalRecordsCount, result) = await _reportRepository.GetBatchQueue(SessionVars.CompanyID, SessionVars.RoleID, pageNum, pageSize);
            var dtos = Mapper.Map<List<BatchReportQueueEntryDTO>>(result);
            var response = Request.CreateResponseMessage(dtos, totalRecordsCount);
            return response;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="batchReportJobId"></param>
        /// <returns></returns>
        [HttpDelete]
        [Route("batch/queue/{batchReportJobId:int}")]
        [ResponseType(typeof(SaveResult))]
        [SkipReadOnlyCheck]
        [Transaction(Web = true)]
        public HttpResponseMessage DeleteBatchReportJob(int batchReportJobId)
        {
            var result = _reportRepository.DeleteBatchReportJob(batchReportJobId, SessionVars.UserID);
            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }
            var response = Request.CreateResponse(result);
            return response;
        }

        /// <summary>
        /// Gets a list of batch report jobs for a particular date range
        /// THIS NEEDS TO BE DEPRECATED IN FAVOR OF THE NEW BatchReportQueueEntry BO that contains all the corresponding properties!
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("batch/jobs")]
        [ResponseType(typeof(MetaData<List<BatchReportJobDTO>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetBatchReportJobs(DateTime startDate, DateTime endDate)
        {
            var jobs = _reportRepository.GetBatchReportJobs(SessionVars.CompanyID, startDate, endDate);
            var dtos = Mapper.Map<List<BatchReportJobDTO>>(jobs);
            var response = Request.CreateResponseMessage(dtos);
            return response;
        }

        #endregion

        #region batch submit
        /// <summary>
        /// get batch submit options
        /// </summary>
        /// <param name="batchReportId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("batch/{batchReportId:int}/submit")]
        [ResponseType(typeof(SubmitBatchOptionsDTO))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetOptions(int batchReportId)
        {
            var options = _reportRepository.GetOptions(SessionVars.CompanyID, batchReportId);
            var dto = Mapper.Map<SubmitBatchOptionsDTO>(options);
            var response = Request.CreateResponseMessage(dto);
            return response;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="batchReportId"></param>
        /// <param name="submitBatch"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("batch/{batchReportId:int}/submit")]
        [ResponseType(typeof(ISaveResult))]
        [SkipReadOnlyCheck]
        [Transaction(Web = true)]
        public HttpResponseMessage SubmitBatch(int batchReportId, SubmitBatch submitBatch)
        {
            if (batchReportId != submitBatch.BatchReportId)
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Report Type not supported");

            var result = submitBatch.Submit(_reportRepository, _companyRepository, SessionVars.RoleID, SessionVars.UserID, SessionVars.CompanyID);
            return Request.CreateResponse(result);
        }

        #endregion

        #region batch schedule
        /// <summary>
        /// 
        /// </summary>
        /// <param name="batchReportId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("batch/schedule/{batchReportId:int}")]
        [ResponseType(typeof(ScheduleBatchOptionsDTO))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetScheduleOptions(int batchReportId)
        {
            var options = _reportRepository.GetScheduleOptions(SessionVars.CompanyID, batchReportId);
            var dto = Mapper.Map<ScheduleBatchOptionsDTO>(options);
            var response = Request.CreateResponse(dto);
            return response;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="batchReportId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("batch/{batchReportId:int}/schedule")]
        [ResponseType(typeof(BatchReportScheduleDTO))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetSchedule(int batchReportId)
        {
            var bo = _reportRepository.GetBatchReportSchedule(SessionVars.CompanyID, batchReportId);
            var dto = Mapper.Map<BatchReportScheduleDTO>(bo);
            var response = Request.CreateResponse(dto);
            return response;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="batchReportId"></param>
        /// <param name="scheduleId"></param>
        /// <param name="state"></param>
        /// <returns></returns>
        [HttpPut]
        [Route("batch/{batchReportId:int}/schedule/{scheduleId:int}")]
        [ResponseType(typeof(ISaveResult))]
        [SkipReadOnlyCheck]
        [Transaction(Web = true)]
        public HttpResponseMessage UpdateScheduleState(int batchReportId, int scheduleId, [FromBody]int state)
        {
            var result = _reportRepository.UpdateScheduleState(batchReportId, scheduleId, state);
            var response = Request.CreateResponse(result);
            return response;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="batchReportId"></param>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("batch/{batchReportId:int}/schedule")]
        [ResponseType(typeof(ISaveResult))]
        [SkipReadOnlyCheck]
        [Transaction(Web = true)]
        public HttpResponseMessage UpdateSchedule(int batchReportId, BatchReportScheduleDTO dto)
        {
            BatchReportSchedule bo;
            ISaveResult result = new SaveResult();
            try
            {
                bo = Mapper.Map<BatchReportSchedule>(dto);
            }
            catch (Exception ex)
            {
                log.Error(ex, "Error while mapping dto to bo ");
                result.Errors.Add("Error while updating the batch schedule. ");
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }

            result = bo.Save(_reportRepository, SessionVars.CompanyID, SessionVars.UserID, SessionVars.RoleID, batchReportId);
            return Request.CreateResponse(result);
        }
        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="jobId"></param>
        /// <param name="batchType"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("batch/file/{jobId:int}/{batchType:int}")]
        [ResponseType(typeof(byte[]))]
        [Transaction(Web = true)]
        public HttpResponseMessage DownloadFile(int jobId, int batchType)
        {
            var document = _reportRepository.DownloadFile(SessionVars.CompanyID, jobId, batchType);

            var response = new HttpResponseMessage(HttpStatusCode.OK);

            var fileName = !string.IsNullOrEmpty(document.FileName) ? document.FileName.Replace(" ", "_") : "";
            var contentType = !string.IsNullOrEmpty(document.ContentType) ? document.ContentType : "application/octet-stream";

            if (!string.IsNullOrEmpty(fileName))
                contentType = $"{contentType}";

            response.Content = new ByteArrayContent(document.DocumentData);
            response.Content.Headers.ContentType = new MediaTypeHeaderValue(contentType);
            response.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment");
            response.Content.Headers.ContentDisposition.FileName = fileName;

            return response;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="jobId"></param>
        /// <param name="batchType"></param>
        /// <returns></returns>
        [HttpDelete]
        [Route("batch/file/{jobId:int}/{batchType:int}")]
        [ResponseType(typeof(SaveResult))]
        [SkipReadOnlyCheck]
        [Transaction(Web = true)]
        public HttpResponseMessage DeleteFile(int jobId, int batchType)
        {
            var result = _reportRepository.DeleteFile(SessionVars.CompanyID, jobId, batchType);
            var response = Request.CreateResponse(result);
            return response;
        }

        #endregion


        #region New Report Builder

        /// <summary>
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("builder/buildableReports")]
        [SkipURLCheck]
        [ResponseType(typeof(MetaData<List<ReportFilterItemDTO>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetBuildableReports()
        {
            var result = _reportRepository.GetBuildableReports(SessionVars.CompanyID, SessionVars.RoleID);
            var dto = Mapper.Map<List<ReportFilterItemDTO>>(result);
            return Request.CreateResponse(dto);
        }


        /// <summary>
        /// </summary>
        /// <param name="reportCode"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("builder/reportDetails/{reportCode}")]
        [SkipURLCheck]
        [ResponseType(typeof(ReportDetailsDTO))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetReportDetails(string reportCode)
        {
            var result = _reportRepository.GetReportDetails(SessionVars.CompanyID, SessionVars.RoleID, reportCode);
            var dto = Mapper.Map<ReportDetailsDTO>(result);
            var response = Request.CreateResponse(dto);
            return response;
        }


        #endregion`


        #region LogiReport

        /// <summary>
        /// Get details for Customize Logi report
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        [HttpPost]
        [Route("logi/customize")]
        [ResponseType(typeof(string))]
        [SkipURLCheck] // report code is string and will break route lookup. protection is done in repo       
        [Transaction(Web = true)]
        public HttpResponseMessage GetCustomizeLogiReport()
        {
            LogiReportDTO response = new LogiReportDTO();
            response.SessionId = SessionVars.SUID;
            response.CompanyId = SessionVars.CompanyID;
            response.LogonToken = GetLogiDundasLogonToken();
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
        [Route("logi/generate")]
        [ResponseType(typeof(string))]
        [SkipURLCheck] // report code is string and will break route lookup. protection is done in repo       
        [Transaction(Web = true)]
        public HttpResponseMessage GetGenerateLogiReport()
        {
            LogiReportDTO response = new LogiReportDTO();
            response.SessionId = SessionVars.SUID;
            response.CompanyId = SessionVars.CompanyID;
            response.LogonToken = GetLogiDundasLogonToken();
            response.LogiReportId = null;
            response.LogiBaseUrl = ConfigurationManager.AppSettings.Get("LogiBaseUrl");

            return Request.CreateResponse(response);
        }

        /// <summary>
        /// Get details for Customize Logi report
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        [HttpPost]
        [Route("logi/trustedAccessToken")]
        [ResponseType(typeof(string))]
        [SkipURLCheck] // report code is string and will break route lookup. protection is done in repo       
        [Transaction(Web = true)]
        public HttpResponseMessage GetVDDTrustedAccessToken()
        {
            LogiVDDTokenDTO response = GetLogiVDDLogonToken();
            response.SessionId = SessionVars.SUID;
            response.CompanyId = SessionVars.CompanyID;
            response.LogiVDDUrl = ConfigurationManager.AppSettings.Get("LogiBaseUrl")+ ConfigurationManager.AppSettings.Get("LogiDiscoveryPath");

            return Request.CreateResponse(response);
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
            UriBuilder uriBuilder = new UriBuilder(ConfigurationManager.AppSettings.Get("LogiBaseUrl") + ConfigurationManager.AppSettings.Get("LogiDiscoveryPath"));
            uriBuilder.Path = uriBuilder.Path.TrimEnd('/') + "/api/trusted-access/pull/tokens";
            Uri logonEndpoint = uriBuilder.Uri;

            // Create string used in request body.
            JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
            string logOnTokenOptionsAsString =
                javaScriptSerializer.Serialize(logOnOptions);

            // Create the HttpWebRequest.
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(logonEndpoint);
            byte[] bytes = Encoding.UTF8.GetBytes(ConfigurationManager.AppSettings.Get("LogiDiscoveryClientId") +":"+ ConfigurationManager.AppSettings.Get("LogiDiscoveryClientSecret"));
            string encryptedCredentials = Convert.ToBase64String(bytes);
            request.Method = "POST";
            request.Headers.Add("Authorization","Basic "+ encryptedCredentials);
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

        /// <summary>
        /// Gets a list of all available Logi reports
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("reportsAllLogi")]
        [ResponseType(typeof(MetaData<List<ReportDTO>>))]
        [Transaction(Web = true)]
        [AllowAnonymous]
        public HttpResponseMessage GetAllLogiReports()
        {
            var reports = _reportRepository.GetAllLogiReports(SessionVars.CompanyID, SessionVars.RoleID,
                SessionVars.UserID);
            var dtos = Mapper.Map<List<ReportDTO>>(reports);
            var response = Request.CreateResponseMessage(dtos);
            return response;
        }
        #endregion
    }
}