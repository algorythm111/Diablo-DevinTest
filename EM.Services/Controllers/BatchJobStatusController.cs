using System.Collections.Generic;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Description;
using AutoMapper;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.DTO;
using EM.DTO.BatchStatus;
using EM.Entities.Results;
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
            int count;
            var logs = _batchstatusRepository.GetBatchStatusLogs(SessionVars.RoleID, SessionVars.CompanyID, pageSize, page, out count);
            var dtos = Mapper.Map<List<BatchStatusLogsDTO>>(logs);

            var response = Request.CreateResponseMessage(dtos, count);
            return response;
        }

        /// <summary>
        /// Delete specified import log.
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpDelete]
        [Route("batchstatuslog/{id}")]
        [ResponseType(typeof(SaveResult))]
        [Transaction(Web = true)]
        public HttpResponseMessage DeleteBatchStatusLogs(int id)
        {
            var result = _batchstatusRepository.DeleteBatchStatusLogs(SessionVars.CompanyID, id);

            var response = Request.CreateResponse(result);
            return response;
        }

    }
}
