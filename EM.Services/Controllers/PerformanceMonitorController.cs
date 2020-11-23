using EM.BusinessLogic.Interfaces.Persistence;
using EM.DTO;
using System;
using System.Collections.Generic;
using System.Web.Http;
using System.Web.Http.Description;
using EM.BusinessLogic.PerformanceMonitor;
using System.Net.Http;
using EM.Services.Helpers;
using Newtonsoft.Json;
using NewRelic.Api.Agent;

namespace EM.Services.Controllers
{
    /// <summary>
    /// 
    /// </summary>
    [RoutePrefix("PerformanceMonitor")]
    public class PerformanceMonitorController : BaseController
    {
        private readonly IMetricsRepository _metricsRepository;
        /// <summary>
        /// Default constructor
        /// </summary>
        /// <param name="metricsRepository"></param>
        public PerformanceMonitorController(IMetricsRepository metricsRepository)
        {
            _metricsRepository = metricsRepository;
        }
        /// <summary>
        /// Gets a list of the cacheloads.
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("cacheloads")]
        [ResponseType(typeof(MetaData<List<BdbiCacheLoads>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage getCacheLoads(int pageNum, DateTime? start, DateTime? end)
        {
            var cacheloads = _metricsRepository.getCacheLoads(pageNum, start, end);
            var response = Request.CreateResponseMessage(cacheloads);
            return response;
        }
        /// <summary>
        /// Gets a list of the dailydetail.
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("dailydetail")]
        [ResponseType(typeof(MetaData<List<BdbiDailyDetail>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage getDailyDetail(int pageNum, DateTime? start, DateTime? end)
        {
            var dailydetail = _metricsRepository.getDailyDetail(pageNum, start, end);
            var response = Request.CreateResponseMessage(dailydetail);
            return response;
        }

        /// <summary>
        /// Gets a list of Broker names.
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("brokernames")]
        [ResponseType(typeof(MetaData<List<String>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage getBrokerNames()
        {
            var brokerNames = _metricsRepository.getBrokerNames();
            var response = Request.CreateResponseMessage(brokerNames);
            return response;
        }

        /// <summary>
        /// Gets a list of Company names.
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("companynames")]
        [ResponseType(typeof(MetaData<List<String>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage getCompanyNames(int connectorTypeId)
        {
            var companyNames = _metricsRepository.getCompanyNames(connectorTypeId);
            var response = Request.CreateResponseMessage(companyNames);
            return response;
        }

        /// <summary>
        /// Gets a list of the daily detail for broker on selected days.
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("brokeractivitydailydetail")]
        [ResponseType(typeof(MetaData<List<BdbiBrokerActivityDailyDetail>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage getBrokerActivityDailyDetail(int pageNum, [FromUri] string selectedBrokerNames, [FromUri] string selectedDays = "")
        {
            var deserializedBrokerNames = JsonConvert.DeserializeObject<Dictionary<string, List<String>>>(selectedBrokerNames) ??
              new Dictionary<string, List<String>>();

            var deserializedSelectedDays = JsonConvert.DeserializeObject<Dictionary<string, List<DateTime?>>>(selectedDays) ??
              new Dictionary<string, List<DateTime?>>();

            var brokerActivityDailyDetail = _metricsRepository.getBrokerActivityDailyDetail(pageNum, deserializedBrokerNames["brokerNames"], deserializedSelectedDays["dates"]);
            var response = Request.CreateResponseMessage(brokerActivityDailyDetail);
            return response;
        }

        /// <summary>
        /// Gets a list of the daily detail issuer activity
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("hrpcactivity")]
        [ResponseType(typeof(MetaData<List<BdbiHrpcActivity>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage getHrpcActivity(int pageNum, DateTime? start, DateTime? end)
        {
            var hrpcActivity = _metricsRepository.getHrpcActivity(pageNum, start, end);
            var response = Request.CreateResponseMessage(hrpcActivity);
            return response;
        }

        /// <summary>
        /// Gets a list of the daily detail for companies on selected days.
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("dailydetailforcompaniesonselecteddays")]
        [ResponseType(typeof(MetaData<List<BdbiDailyDetail>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage getDailyDetailForCompaniesOnSelectedDays(int pageNum, int timeFrom, int timeTo, [FromUri] string selectedCompanyNames, [FromUri] string selectedDays = "", DateTime? endDay = null )
        {
            var deserializedComapaniesNames = JsonConvert.DeserializeObject<Dictionary<string, List<String>>>(selectedCompanyNames) ??
              new Dictionary<string, List<String>>();

            var deserializedSelectedDays = JsonConvert.DeserializeObject<Dictionary<string, List<DateTime?>>>(selectedDays) ??
              new Dictionary<string, List<DateTime?>>();

            var dailydetailforcompaniesonselecteddays = _metricsRepository.getDailyDetailForCompaniesOnSelectedDays(pageNum, timeFrom, timeTo, deserializedComapaniesNames["companyNames"], deserializedSelectedDays["dates"], endDay);
            var response = Request.CreateResponseMessage(dailydetailforcompaniesonselecteddays);
            return response;
        }

        /// <summary>
        /// Gets a list of the dailysummary.
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("dailysummary")]
        [ResponseType(typeof(MetaData<List<BdbiDailySummary>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage getDailySummary(int pageNum)
        {
            var dailysummary = _metricsRepository.getDailySummary(pageNum);
            var response = Request.CreateResponseMessage(dailysummary);
            return response;
        }

        /// <summary>
        /// Gets a list of the filetransfers.
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("filetransfers")]
        [ResponseType(typeof(MetaData<List<BdbiFileTransfers>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage getFileTransfers(int pageNum)
        {
            var filetransfers = _metricsRepository.getFileTransfers(pageNum);
            var response = Request.CreateResponseMessage(filetransfers);
            return response;
        }

        /// <summary>
        /// TFS token for dashboard. 
        /// TODO : use oauth with a speacial user
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("tfstoken")]
        [ResponseType(typeof(string))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetTfsToken()
        {
            return Request.CreateResponseMessage(
                "Z3NpbmdoOm9qNWZldmtqNGJwajdnNm5id3pmbHFhcnFrc2JzbTRjc3M3MjVraDJlNzZqNG41ZWJwNHE=");
        }
    }
}