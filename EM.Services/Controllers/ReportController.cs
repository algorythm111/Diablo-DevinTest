using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Reflection;
using System.Text;
using System.Web.Http;
using System.Web.Http.Description;
using RazorEngine;
using RazorEngine.Templating;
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

namespace EM.Services.Controllers
{
    /// <summary>
    /// 
    /// </summary>
    [RoutePrefix("reports")]
    public class ReportController : BaseController
    {
        private static readonly log4net.ILog log =
            log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        private readonly IReportRepository _reportRepository;

        /// <summary>
        /// ctor for DI
        /// </summary>
        /// <param name="reportRepository"></param>
        public ReportController(IReportRepository reportRepository)
        {
            _reportRepository = reportRepository;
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
        public HttpResponseMessage GetAllAvailableReports()
        {
            var reports = _reportRepository.GetAllAvailableReports(SessionVars.CompanyID, SessionVars.RoleID,
                SessionVars.UserID);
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
        public HttpResponseMessage GetQuickLookURL(string reportCode)
        {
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

            var dto = new PrimitiveDTO() {Value = url};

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
        public HttpResponseMessage Search(string filter, string value)
        {
            if (value == null || !(new[] {"1", "A", "2", "F", "3", "G", "P"}).Contains(filter))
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
        public HttpResponseMessage GetReport(string reportCode)
        {
            var report = _reportRepository.GetReport(SessionVars.CompanyID, SessionVars.RoleID, SessionVars.UserID,
                reportCode);

            if (report != null)
            {
                var dtos = Mapper.Map<ReportDTO>(report);
                var response = Request.CreateResponse(dtos);
                return response;
            }
            else
            {
                var errorController = new ErrorController();

                return errorController.Handle404();
                //var errResult = new SaveResult();
                //errResult.Errors.Add("Report not found.");
                //var errResponse = Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
                //return errResponse;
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
        public HttpResponseMessage SaveCustomReport([FromBody]CustomInteractiveReport customReport)
        {
            var result = _reportRepository.SaveCustomInteractiveReport(customReport, SessionVars.CompanyID, SessionVars.UserID);
            var sr = new SaveResult();
            var response = Request.CreateResponseMessage(sr);
            return response;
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
        public HttpResponseMessage UpdateFavoriteReport(ReportDTO report)
        {
            var bo = Mapper.Map<Report>(report);
            var result = _reportRepository.UpdateFavoriteReport(SessionVars.CompanyID, SessionVars.RoleID,
                SessionVars.UserID, bo.ReportCode, bo.IsFavorite);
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
        public HttpResponseMessage UpdateCategorizationOptions(string reportCode, ReportOptionsDTO options)
        {
            var bo = Mapper.Map<ReportOptions>(options);
            var result = _reportRepository.UpdateCategorizationOptions(SessionVars.CompanyID, reportCode, bo);
            var response = Request.CreateResponse(result);
            return response;
        }

        ///// <summary>
        ///// 
        ///// </summary>
        ///// <param name="reportType"></param>
        ///// <param name="filterGraph"></param>
        ///// <returns></returns>
        //[HttpPost]
        //[SkipURLCheck]
        //public HttpResponseMessage RunReport(int reportType, ReportFilterGraphDTO filterGraph)
        //{
        //    if (!new [] { 1,2,3 }.Contains(reportType))
        //        return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Report Type not supported");

        //    var bo = Mapper.Map<ReportFilterGraph>(filterGraph);
        //    var runReport = _reportRepository.RunReport(SessionVars.SUID, SessionVars.RoleID, SessionVars.UserID, SessionVars.CompanyID, (ReportType) reportType, bo) as ReportResult;

        //    var reportFormat = reportType == 1 ?
        //        filterGraph.Filters.FirstOrDefault(x => x.FilterCode == "ReportType")?.ReportFilterItems.First().Id ??
        //        "html"
        //        :"html";
        //    if (reportFormat == "csv")
        //    {
        //        var result = new HttpResponseMessage(HttpStatusCode.OK);
        //        result.Content = new ByteArrayContent(System.Text.Encoding.UTF8.GetBytes(runReport.StringData)); //new StringContent(runReport.CSVData);
        //        result.Content.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
        //        result.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment") { FileName = runReport.Report.CsvFileName };
        //        return result;
        //    }

        //    var response = Request.CreateResponse(runReport);
        //    return response;
        //}

        /// <summary>
        /// 
        /// </summary>
        /// <param name="filterGraph"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("standard")]
        [ResponseType(typeof(ReportResultDTO))]
        [SkipReadOnlyCheck]
        public HttpResponseMessage RunStandardReport(ReportFilterGraphDTO filterGraph)
        {
            var bo = Mapper.Map<ReportFilterGraph>(filterGraph);

            var reportResponseFormat = filterGraph.Filters.FirstOrDefault(x => x.FilterCode == "ReportType")?.ReportFilterItems.First().Id ?? "html";

            var runReport =
                _reportRepository.RunStandardReport(SessionVars.SUID, SessionVars.RoleID, SessionVars.UserID,
                    SessionVars.CompanyID, ReportType.Standard, bo, reportResponseFormat) as ReportResult;
            var dtoReport = Mapper.Map<ReportResultDTO>(runReport);

            var result = new HttpResponseMessage(HttpStatusCode.OK);
            if (reportResponseFormat.Equals("csv") || reportResponseFormat.Equals("txt"))
            {
                result.Content = new ByteArrayContent(System.Text.Encoding.UTF8.GetBytes(dtoReport.StringData));
                result.Content.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
                result.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment")
                {
                    FileName =
                        reportResponseFormat.Equals("csv") ? dtoReport.Report.CsvFileName : dtoReport.Report.TxtFileName
                };
                return result;
            }

            var response = Request.CreateResponse(dtoReport);
            return response;

            #region razor

            //result = new HttpResponseMessage(HttpStatusCode.OK);

            ////string template = File.ReadAllText("/Views/standardReport.cshtml");
            ////var razorHtml = Engine.Razor.RunCompile(template, "standardReportTemplate", typeof(ReportResult), result);

            //var razorHtml = RenderPartialViewToString($"{Request.RequestUri}/HtmlTemplates/", "standardReport", "_StandardReport.cshtml", runReport);
            //result.Content = new StringContent(razorHtml);
            //result.Content.Headers.ContentType = new MediaTypeHeaderValue("text/html");

            //return result;

            #endregion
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


        private static string RenderPartialViewToString<T>(string templatePath, string templateName, string viewName, T model)
        {
            var template = File.ReadAllText(Path.Combine(templatePath, viewName));
            var renderedText = Engine.Razor.RunCompile(template, templateName, typeof(T), model);
            return renderedText;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="filterGraph"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("interactive")]
        [ResponseType(typeof(ReportResult))]
        [SkipReadOnlyCheck]
        public HttpResponseMessage RunInteractiveReport(ReportFilterGraphDTO filterGraph)
        {
            var bo = Mapper.Map<ReportFilterGraph>(filterGraph);
            var runReport =
                _reportRepository.RunInteractiveReport(SessionVars.SUID, SessionVars.RoleID, SessionVars.UserID,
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
                log.Error("Error while mapping dto to bo ", ex);
                result.Errors.Add("Error while updating the Batch Report. ");
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }

            result = batchReport.Save(_reportRepository, SessionVars.CompanyID, SessionVars.RoleID);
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
                log.Error("Error while mapping dto to bo ", ex);
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }

            result = batchReport.Save(_reportRepository, SessionVars.CompanyID, SessionVars.RoleID);
            return Request.CreateResponse(result);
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

        #endregion

        #region batch report entry

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("batch/report")]
        [ResponseType(typeof(MetaData<List<SimpleReportDTO>>))]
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
                log.Error("Error while mapping dto to bo ", ex);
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
        public HttpResponseMessage GetBatchQueue()
        {
            var jobs = _reportRepository.GetBatchQueue(SessionVars.CompanyID, SessionVars.RoleID);
            var dtos = Mapper.Map<List<BatchReportQueueEntryDTO>>(jobs);
            var response = Request.CreateResponseMessage(dtos);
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
        public HttpResponseMessage SubmitBatch(int batchReportId, SubmitBatch submitBatch)
        {
            if(batchReportId != submitBatch.BatchReportId)
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Report Type not supported");

            var result = submitBatch.Submit(_reportRepository, SessionVars.RoleID, SessionVars.UserID, SessionVars.CompanyID);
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
                log.Error("Error while mapping dto to bo ", ex);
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
        public HttpResponseMessage DeleteFile(int jobId, int batchType)
        {
            var result = _reportRepository.DeleteFile(SessionVars.CompanyID, jobId, batchType);
            var response = Request.CreateResponse(result);
            return response;
        }

        #endregion
    }
}
