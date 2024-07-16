using System;
using System.Collections.Generic;
using System.Data;
using System.Net;
using System.Web.Mvc;
using EM.DTO.Reports;
using EM.UI.MVC.Controllers;
using EM.UI.MVC.Helpers;
using EM.UI.MVC.Models.Common;
using EM.Utilities.Extensions;
using Serilog;
using Newtonsoft.Json;
using System.Configuration;
using Oracle.ManagedDataAccess.Client;
using NewRelic.Api.Agent;

namespace EM.UI.MVC.Areas.Reports.Controllers
{
    [RouteArea("Reports")]
    [RoutePrefix("")]
    public class ReportsController : BaseController
    {
        private string _apiPath;
        private string _bearerToken;
        private static readonly List<string> VbReports = new List<string>{"ACCT006","ACCT007","ACCT009","ACCT019","CAP001","CAP002","ACT007"
,"ACCT010","ACCT002","ACT_PARTSTMT_RS","ACT_PARTSTMT_COMP_EMP","ACT_PARTSTMT_RS_EMP","ACT009","CE-CAPITALIZATION-OLD","USER10003174","USER10004668"
,"ACT_PARTSTMT_EX_EMP","ACT_PARTSTMT_COMP","OPT_GRT_TIMING","PART_SUMMARY","ACT_PARTSTMT_EX","ACT_PARTSTMT_EX_EMP","LEG001"};

        public ReportsController()
            : base(Log.Logger.ForContext<ReportsController>())
        { }

        [Route("Index")]
        [Transaction(Web = true)]
        public ActionResult Index()
        {
            var api = new API(HttpContext.GetAPIPath(), HttpContext.GetBearerToken(), HttpContext.Request.Cookies);
            var request = new List<KeyValuePair<string, string>>
            {
                    new KeyValuePair<string, string>("Url", HttpContext?.Request.Url?.ToString()),
                    new KeyValuePair<string, string>("UserAgent", HttpContext?.Request.UserAgent),
                    new KeyValuePair<string, string>("ReportCode", null)
                };
            api.PostDataAsync<SaveResult>("account/log", postValues: request).ConfigureAwait(false);
            return View();
        }

        [Route("Favorites")]
        [Transaction(Web = true)]
        public ActionResult Favorites()
        {
            return View();
        }

        [Route("Recents")]
        [Transaction(Web = true)]
        public ActionResult Recents()
        {
            return View();
        }

        [Route("LaunchReport/{reportCode}")]
        [Transaction(Web = true)]
        public ActionResult LaunchReport(string reportCode)
        {
            var api = new API(HttpContext.GetAPIPath(), HttpContext.GetBearerToken(), HttpContext.Request.Cookies);
            var request = new List<KeyValuePair<string, string>>
            {
                    new KeyValuePair<string, string>("Url", HttpContext?.Request.Url?.ToString()),
                    new KeyValuePair<string, string>("UserAgent", HttpContext?.Request.UserAgent),
                    new KeyValuePair<string, string>("ReportCode", null)
                };
            api.PostDataAsync<SaveResult>("account/log", postValues: request).ConfigureAwait(false);
            return View();
        }

        [Route("LaunchFormReport/{formReportCode}")]
        [Transaction(Web = true)]
        public ActionResult LaunchFormReport(string formReportCde)
        {
            var api = new API(HttpContext.GetAPIPath(), HttpContext.GetBearerToken(), HttpContext.Request.Cookies);
            var request = new List<KeyValuePair<string, string>>
            {
                    new KeyValuePair<string, string>("Url", HttpContext?.Request.Url?.ToString()),
                    new KeyValuePair<string, string>("UserAgent", HttpContext?.Request.UserAgent),
                    new KeyValuePair<string, string>("ReportCode", null)
                };
            api.PostDataAsync<SaveResult>("account/log", postValues: request).ConfigureAwait(false);
            return View();
        }

        [Route("form")]
        [Transaction(Web = true)]
        public ActionResult FormReport(FormReportFilterDTO filterGraph)
        {
            var dto = new ReportResultDTO();
            _apiPath = HttpContext.GetAPIPath();
            _bearerToken = HttpContext.GetBearerToken();

            try
            {
                var api = new API(_apiPath, _bearerToken, HttpContext.Request.Cookies);
                var resource = "reports/form";

                _logger.Debug("Querying WebApi for resource reports/standard");
                dto = api.SharpPost<ReportResultDTO>(resource, JsonConvert.SerializeObject(filterGraph));
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error getting the dto");
            }
            return View(dto);
        }
        //Method Commented by Shravan 22-Oct-18 and replaced by below new method     
        //[Route("standard")]
        //public ActionResult StandardReport(ReportFilterGraphDTO filterGraph) 
        //{
        //    var dto = new ReportResultDTO();
        //    _apiPath = HttpContext.GetAPIPath();
        //    _bearerToken = HttpContext.GetBearerToken();

        //    try
        //    {
        //        var api = new API(_apiPath, _bearerToken);
        //        var resource = "reports/standard";

        //        Log.Debug("Querying WebApi for resource reports/standard");
        //        dto = api.SharpPost<ReportResultDTO>(resource, JsonConvert.SerializeObject(filterGraph));
        //    }
        //    catch (Exception ex)
        //    {
        //        Log.Error("Error getting the dto" + ex);
        //    }
        //    dto.DataSetFromJSON = !string.IsNullOrEmpty(dto.ReportData) ? JsonConvert.DeserializeObject<DataSet>(dto.ReportData) : new DataSet();

        //    return VbReports.Contains(filterGraph.ReportCode.ToUpper()) ?
        //            View($"{dto.Report.ReportCode}", dto)
        //            : View(dto);
        //}

        //Mehtod added by Shravan 22-Oct-18 for pooling standard report from FTP
        [Route("standard/{batchID}/{reportFormat}")]
        [Transaction(Web = true)]
        public ActionResult StandardReport(int batchID, string reportFormat)
        {
            var dto = new ReportPoolingResultDTO();
            _apiPath = HttpContext.GetAPIPath();
            _bearerToken = HttpContext.GetBearerToken();

            try
            {
                var api = new API(_apiPath, _bearerToken, HttpContext.Request.Cookies);
                var resource = "reports/batch/RunPoolReport";

                _logger.Debug("Querying WebApi for resource reports/standard  pooling ftp");

                ReportPoolingtFilterDTO filter = new ReportPoolingtFilterDTO();
                filter.BatchId = batchID;
                filter.ReportType = reportFormat;
                dto = api.SharpPost<ReportPoolingResultDTO>(resource, JsonConvert.SerializeObject(filter));
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error getting the dto");
            }

            if (dto.DocumentData != null)
            {
                Response.ContentType = "text/html";
                Response.AddHeader("Content-Disposition", new System.Net.Mime.ContentDisposition { Inline = true, FileName = dto.FileName }.ToString());
                //Added as part of CEM-28833 - View on Run time and Number of Records(1020)
                Response.Headers.Add("X-Job-Run-Time", dto.TotalRunTimestr ?? "00:00:00");
                Response.Headers.Add("X-Records-Count", dto.RecordsCount.ToString());
                return File(dto.DocumentData, "text/html");
            }
            else
            {
                return Json(dto);
            }
        }
        [Route("standard/cancel/{batchID}")]
        [Transaction(Web = true)]
        public ActionResult CancelStandardReport(int batchID)
        {
            var dto = new ReportPoolingResultDTO();
            _apiPath = HttpContext.GetAPIPath();
            _bearerToken = HttpContext.GetBearerToken();
            try
            {
                var api = new API(_apiPath, _bearerToken, HttpContext.Request.Cookies);
                var resource = "reports/batch/CancelReport";

                _logger.Debug("Querying WebApi for resource reports/standard/cancel");

                ReportPoolingtFilterDTO filter = new ReportPoolingtFilterDTO();
                filter.BatchId = batchID;
                dto = api.SharpPost<ReportPoolingResultDTO>(resource, JsonConvert.SerializeObject(filter));
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error getting the dto");
            }
            return Json(dto);
        }

        [Route("standard")]
        [Transaction(Web = true)]
        public ActionResult StandardReport(ReportFilterGraphDTO filterGraph)
        {
            var dto = new ReportResultDTO();
            _apiPath = HttpContext.GetAPIPath();
            _bearerToken = HttpContext.GetBearerToken();

            try
            {
                var api = new API(_apiPath, _bearerToken, HttpContext.Request.Cookies);
                var resource = "reports/standard";

                _logger.Debug("Querying WebApi for resource reports/standard");
                dto = api.SharpPost<ReportResultDTO>(resource, JsonConvert.SerializeObject(filterGraph));
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error getting the dto");
            }
            if (dto != null)
            {
                dto.DataSetFromJSON = !string.IsNullOrEmpty(dto.ReportData) ? JsonConvert.DeserializeObject<DataSet>(dto.ReportData) : new DataSet();
            }

            return VbReports.Contains(filterGraph.ReportCode.ToUpper()) ?
                View($"{dto.Report.ReportCode}", dto)
                : View(dto);
        }

        [Route("standardv1")]
        [Transaction(Web = true)]
        public ActionResult StandardReportV1(ReportFilterGraphDTO filterGraph)
        {
            var dto = new ReportResultDTO();
            _apiPath = HttpContext.GetAPIPath();
            _bearerToken = HttpContext.GetBearerToken();

            try
            {
                var api = new API(_apiPath, _bearerToken, HttpContext.Request.Cookies);
                var resource = "reports/standardv1";

                _logger.Debug("Querying WebApi for resource reports/standard");
                dto = api.SharpPost<ReportResultDTO>(resource, JsonConvert.SerializeObject(filterGraph));
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error getting the dto");
            }
            if (dto != null)
            {
                dto.DataSetFromJSON = !string.IsNullOrEmpty(dto.ReportData) ? JsonConvert.DeserializeObject<DataSet>(dto.ReportData) : new DataSet();
            }

            return VbReports.Contains(filterGraph.ReportCode.ToUpper()) ?
                View($"{dto.Report.ReportCode}", dto)
                : View(dto);
        }

        /*
        //Method added by Shravan 19-Sep-18
        [Route("interactive")]
        public JsonResult InteractiveReport(ReportFilterGraphDTO filterGraph)
        {
            var dto = new InteractiveReportResultDTO();
            _apiPath = HttpContext.GetAPIPath();
            _bearerToken = HttpContext.GetBearerToken();

            try
            {
                var api = new API(_apiPath, _bearerToken);
                var resource = "reports/interactive";

                Log.Debug("Querying WebApi for resource reports/interactive");
                dto = api.SharpPost<InteractiveReportResultDTO>(resource, JsonConvert.SerializeObject(filterGraph));

                var request = new List<KeyValuePair<string, string>>
                {
                    new KeyValuePair<string, string>("Url", HttpContext?.Request.Url?.ToString()),
                    new KeyValuePair<string, string>("UserAgent", HttpContext?.Request.UserAgent),
                    new KeyValuePair<string, string>("ReportCode", null)
                };
                api.PostDataAsync<SaveResult>("account/log", postValues: request).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                Log.Error("Error getting the dto" + ex);
            }
            return Json(dto);
        }

        [Route("interactivev1")]
        public ActionResult InteractiveReportV1(ReportFilterGraphDTO filterGraph)
        {
            var dto = new ReportResultDTO();
            _apiPath = HttpContext.GetAPIPath();
            _bearerToken = HttpContext.GetBearerToken();

            try
            {
                var api = new API(_apiPath, _bearerToken);
                var resource = "reports/interactivev1";

                Log.Debug("Querying WebApi for resource reports/interactive");
                dto = api.SharpPost<ReportResultDTO>(resource, JsonConvert.SerializeObject(filterGraph));
                var request = new List<KeyValuePair<string, string>>
                {
                        new KeyValuePair<string, string>("Url", HttpContext?.Request.Url?.ToString()),
                        new KeyValuePair<string, string>("UserAgent", HttpContext?.Request.UserAgent),
                        new KeyValuePair<string, string>("ReportCode", null)
                    };
                api.PostDataAsync<SaveResult>("account/log", postValues: request).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                Log.Error("Error getting the dto"+ ex);
            }
            
            return View(dto); 
        }
         */


        //Method added by Shravan 19-Sep-18
        [Route("interactive")]
        [Transaction(Web = true)]
        public JsonResult InteractiveReport(ReportFilterGraphDTO filterGraph)
        {
            var dto = new InteractiveReportResultDTO();
            _apiPath = HttpContext.GetAPIPath();
            _bearerToken = HttpContext.GetBearerToken();

            try
            {
                var api = new API(_apiPath, _bearerToken, HttpContext.Request.Cookies);
                var resource = "reports/interactive";

                _logger.Debug("Querying WebApi for resource reports/interactive");
                dto = api.SharpPost<InteractiveReportResultDTO>(resource, JsonConvert.SerializeObject(filterGraph));

                var request = new List<KeyValuePair<string, string>>
                {
                        new KeyValuePair<string, string>("Url", HttpContext?.Request.Url?.ToString()),
                        new KeyValuePair<string, string>("UserAgent", HttpContext?.Request.UserAgent),
                        new KeyValuePair<string, string>("ReportCode", null)
                    };
                api.PostDataAsync<SaveResult>("account/log", postValues: request).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error getting the dto");
            }

            var jsonResult = Json(dto);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }

        [Route("interactivev1")]
        [Transaction(Web = true)]
        public ActionResult InteractiveReportV1(ReportFilterGraphDTO filterGraph)
        {
            var dto = new ReportResultDTO();
            _apiPath = HttpContext.GetAPIPath();
            _bearerToken = HttpContext.GetBearerToken();

            try
            {
                var api = new API(_apiPath, _bearerToken, HttpContext.Request.Cookies);
                var resource = "reports/interactivev1";

                _logger.Debug("Querying WebApi for resource reports/interactive");
                dto = api.SharpPost<ReportResultDTO>(resource, JsonConvert.SerializeObject(filterGraph));
                var request = new List<KeyValuePair<string, string>>
                {
                    new KeyValuePair<string, string>("Url", HttpContext?.Request.Url?.ToString()),
                    new KeyValuePair<string, string>("UserAgent", HttpContext?.Request.UserAgent),
                    new KeyValuePair<string, string>("ReportCode", null)
                };
                api.PostDataAsync<SaveResult>("account/log", postValues: request).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error getting the dto");
            }

            return View(dto);
        }

        [Route("loader")]
        [Transaction(Web = true)]
        public ActionResult Loader()
        {

            var api = new API(HttpContext.GetAPIPath(), HttpContext.GetBearerToken(), HttpContext.Request.Cookies);

            var urlReferrer = HttpContext?.Request.UrlReferrer?.ToString();
            var lastIndexOf = urlReferrer != null && urlReferrer.ToLower().Contains("/em/reports/launchreport/")
                ? urlReferrer.LastIndexOf("/", StringComparison.OrdinalIgnoreCase) + 1
                : -1;

            var reportCode = lastIndexOf > 0 ? urlReferrer?.Substring(lastIndexOf) : null;

            var request = new List<KeyValuePair<string, string>>
            {
                    new KeyValuePair<string, string>("Url", HttpContext?.Request.Url?.ToString()),
                    new KeyValuePair<string, string>("UserAgent", HttpContext?.Request.UserAgent),
                    new KeyValuePair<string, string>("ReportCode", reportCode)
                };
            api.PostDataAsync<SaveResult>("account/log", postValues: request).ConfigureAwait(false);
            ViewBag.ActuateJSApiURL = System.Configuration.ConfigurationManager.AppSettings["ActuateJSApiURL"];
            return View();
        }

        [Route("loaderV1")]
        [Transaction(Web = true)]
        public ActionResult LoaderV1()
        {
            var api = new API(HttpContext.GetAPIPath(), HttpContext.GetBearerToken(), HttpContext.Request.Cookies);

            var urlReferrer = HttpContext?.Request.UrlReferrer?.ToString();
            var lastIndexOf = urlReferrer != null && urlReferrer.ToLower().Contains("/em/reports/launchreport/")
                ? urlReferrer.LastIndexOf("/", StringComparison.OrdinalIgnoreCase) + 1
                : -1;

            var reportCode = lastIndexOf > 0 ? urlReferrer?.Substring(lastIndexOf) : null;

            var request = new List<KeyValuePair<string, string>>
            {
                new KeyValuePair<string, string>("Url", HttpContext?.Request.Url?.ToString()),
                new KeyValuePair<string, string>("UserAgent", HttpContext?.Request.UserAgent),
                new KeyValuePair<string, string>("ReportCode", reportCode)
            };
            api.PostDataAsync<SaveResult>("account/log", postValues: request).ConfigureAwait(false);
            ViewBag.ActuateJSApiURL = System.Configuration.ConfigurationManager.AppSettings["ActuateJSApiURL"];
            return View();
        }


        [Route("launcher")]
        [Transaction(Web = true)]
        public ActionResult Launcher()
        {
            var api = new API(HttpContext.GetAPIPath(), HttpContext.GetBearerToken(), HttpContext.Request.Cookies);

            var urlReferrer = HttpContext?.Request.UrlReferrer?.ToString();
            var lastIndexOf = urlReferrer != null && urlReferrer.ToLower().Contains("/em/reports/launchreport/")
                ? urlReferrer.LastIndexOf("/", StringComparison.OrdinalIgnoreCase) + 1
                : -1;

            var reportCode = lastIndexOf > 0 ? urlReferrer?.Substring(lastIndexOf) : null;

            var request = new List<KeyValuePair<string, string>>
            {
                new KeyValuePair<string, string>("Url", HttpContext?.Request.Url?.ToString()),
                new KeyValuePair<string, string>("UserAgent", HttpContext?.Request.UserAgent),
                new KeyValuePair<string, string>("ReportCode", reportCode)
            };
            api.PostDataAsync<SaveResult>("account/log", postValues: request).ConfigureAwait(false);
            return View();
        }

        [Route("launcherV1")]
        [Transaction(Web = true)]
        public ActionResult LauncherV1()
        {
            var api = new API(HttpContext.GetAPIPath(), HttpContext.GetBearerToken(), HttpContext.Request.Cookies);

            var urlReferrer = HttpContext?.Request.UrlReferrer?.ToString();
            var lastIndexOf = urlReferrer != null && urlReferrer.ToLower().Contains("/em/reports/launchreport/")
                ? urlReferrer.LastIndexOf("/", StringComparison.OrdinalIgnoreCase) + 1
                : -1;

            var reportCode = lastIndexOf > 0 ? urlReferrer?.Substring(lastIndexOf) : null;

            var request = new List<KeyValuePair<string, string>>
            {
                new KeyValuePair<string, string>("Url", HttpContext?.Request.Url?.ToString()),
                new KeyValuePair<string, string>("UserAgent", HttpContext?.Request.UserAgent),
                new KeyValuePair<string, string>("ReportCode", reportCode)
            };
            api.PostDataAsync<SaveResult>("account/log", postValues: request).ConfigureAwait(false);
            return View();
        }


        [Route("formlauncher")]
        [Transaction(Web = true)]
        public ActionResult FormLauncher()
        {
            var api = new API(HttpContext.GetAPIPath(), HttpContext.GetBearerToken(), HttpContext.Request.Cookies);
            var request = new List<KeyValuePair<string, string>>
            {
                    new KeyValuePair<string, string>("Url", HttpContext?.Request.Url?.ToString()),
                    new KeyValuePair<string, string>("UserAgent", HttpContext?.Request.UserAgent),
                    new KeyValuePair<string, string>("ReportCode", null)
                };
            api.PostDataAsync<SaveResult>("account/log", postValues: request).ConfigureAwait(false);
            return View();
        }

        [Route("ReportsBuilder")]
        [Transaction(Web = true)]
        public ActionResult ReportsBuilder()
        {
            var companyId = UserSession.Company.Id;
            var host = Request.Url.DnsSafeHost;
            if (IsNewReportBuilder(companyId))
            {
                return View("~/Areas/Reports/Views/ReportBuilder/Index.cshtml");
            }
            else
            {
                var redirectUrl = Request.Url.Scheme + "://" + host + "/sys/reports/ems_report_builder.aspx?suid=" + UserSession.SUID;
                return new RedirectResult(redirectUrl, false);
            }
        }

        [Trace]
        protected bool IsNewReportBuilder(int companyId)
        {
            var result = false;

            var connectionString = ConfigurationManager.ConnectionStrings["OracleContext"]?.ConnectionString;
            if (connectionString != null)
            {
                var sql = $"SELECT HIDENEWREPORTBUILDER FROM EMS_COMPANY_EXTENDED WHERE COMPANYID = :companyId";
                try
                {
                    using (var con = new OracleConnection(connectionString))
                    {
                        con.Open();
                        using (var cmd = new OracleCommand(sql, con))
                        {
                            cmd.Parameters.Add(new OracleParameter("companyId", companyId));
                            var res = cmd.ExecuteScalar();
                            if (res != null) result = res.ToString() == "N";
                        }
                    }
                }
                catch (Exception e)
                {
                    _logger.Error(e, "[ReportBuilder] Error while read EMS_COMPANY_EXTENDED.HIDENEWREPORTBUILDER property");
                }
            }

            return result;
        }

        #region "Dundas Changes"
            [Route("CustomReportBuilder")]
            [Transaction(Web = true)]
            public ActionResult CustomReportBuilder()
            {
                var api = new API(HttpContext.GetAPIPath(), HttpContext.GetBearerToken(), HttpContext.Request.Cookies);
                var request = new List<KeyValuePair<string, string>>
                {
                    new KeyValuePair<string, string>("Url", HttpContext?.Request.Url?.ToString()),
                    new KeyValuePair<string, string>("UserAgent", HttpContext?.Request.UserAgent)
                };
                var companyId = UserSession.Company.Id;
                
                return View("~/Areas/Reports/Views/CustomReportBuilder/Index.cshtml");
            }
        
            [Route("GenerateReport")]
            [Transaction(Web = true)]
            public ActionResult GenerateReport()
            {
                var api = new API(HttpContext.GetAPIPath(), HttpContext.GetBearerToken(), HttpContext.Request.Cookies);
                var request = new List<KeyValuePair<string, string>>
                {
                    new KeyValuePair<string, string>("Url", HttpContext?.Request.Url?.ToString()),
                    new KeyValuePair<string, string>("UserAgent", HttpContext?.Request.UserAgent)
                };
                var companyId = UserSession.Company.Id;
                
                return View("~/Areas/Reports/Views/GenerateReport/Index.cshtml");
            }

            [Route("dundasReport")]
            [Transaction(Web = true)]
            public ActionResult DundasReport()
            {
                var api = new API(HttpContext.GetAPIPath(), HttpContext.GetBearerToken(), HttpContext.Request.Cookies);

                var urlReferrer = HttpContext?.Request.UrlReferrer?.ToString();
                var lastIndexOf = urlReferrer != null && urlReferrer.ToLower().Contains("/em/reports/launchreport/")
                    ? urlReferrer.LastIndexOf("/", StringComparison.OrdinalIgnoreCase) + 1
                    : -1;

                var reportCode = lastIndexOf > 0 ? urlReferrer?.Substring(lastIndexOf) : null;

                var request = new List<KeyValuePair<string, string>>
                {
                    new KeyValuePair<string, string>("Url", HttpContext?.Request.Url?.ToString()),
                    new KeyValuePair<string, string>("UserAgent", HttpContext?.Request.UserAgent),
                    new KeyValuePair<string, string>("ReportCode", reportCode)
                };
                api.PostDataAsync<SaveResult>("account/log", postValues: request).ConfigureAwait(false);
                return View();
        }

        [Route("GenerateReportPartial")]
        [Transaction(Web = true)]
        public ActionResult GenerateReportPartial()
        {
            var api = new API(HttpContext.GetAPIPath(), HttpContext.GetBearerToken(), HttpContext.Request.Cookies);
            var request = new List<KeyValuePair<string, string>>
                {
                    new KeyValuePair<string, string>("Url", HttpContext?.Request.Url?.ToString()),
                    new KeyValuePair<string, string>("UserAgent", HttpContext?.Request.UserAgent)
                };
            var companyId = UserSession.Company.Id;

            return View("~/Areas/Reports/Views/GenerateReportPartial/Index.cshtml");
        }
        #endregion
    }
}