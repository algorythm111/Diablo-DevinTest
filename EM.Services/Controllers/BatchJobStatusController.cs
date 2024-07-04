using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Description;
using AutoMapper;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.DTO;
using EM.DTO.BatchStatus;
using EM.Services.Helpers;
using NewRelic.Api.Agent;

namespace EM.Services.Controllers
{
    /// <summary>
    /// 
    /// </summary>
    [RoutePrefix("batchstatus")]
    public class BatchJobStatusController : BaseController
    {
        private static readonly Serilog.ILogger log = Serilog.Log.ForContext<BatchJobStatusController>();
        private readonly IBatchJobStatusRepository _batchstatusRepository;

        /// <summary>
        /// Default ctor with DI
        /// </summary>
        /// <param name="batchstatusRepo"></param>
        public BatchJobStatusController(IBatchJobStatusRepository batchstatusRepo)
        {
            _batchstatusRepository = batchstatusRepo;
        }

        /// <summary>
        /// Gets all batch status logs
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("batchstatuslog")]
        [ResponseType(typeof(MetaData<List<BatchStatusLogsDTO>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetBatchJobStatusLogs(int pageSize, int page)
        {

            if (pageSize == null || page == null)
            {
                return Request.CreateResponse(403);
            }
            int count;
            var logs = _batchstatusRepository.GetBatchStatusLogs(SessionVars.CompanyID, pageSize, page, out count);
            var dtos = Mapper.Map<List<BatchStatusLogsDTO>>(logs);

            var response = Request.CreateResponseMessage(dtos, count);
            return response;
        }

        /// <summary>
        /// Get RE Batch report data
        /// </summary>
        /// <param name="batchNo"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("batchreport")]
        [Transaction(Web = true)]
        public HttpResponseMessage GetBatchReportData(decimal batchNo)
        {
            try
            {
                string report = _batchstatusRepository.GetBatchReportStringData(batchNo, SessionVars.CompanyID);
                var response = Request.CreateResponseMessage(report);
                return response;
            }                       
            catch (Exception)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "Something went wrong. Please try again after some time.");
            }
        }
    }
}
