using System.Collections.Generic;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Description;
using AutoMapper;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Workflow;
using EM.DTO;
using EM.DTO.Workflow;
using EM.Entities.Results;
using EM.Services.Helpers;
using NewRelic.Api.Agent;

namespace EM.Services.Controllers
{
    /// <summary>
    /// 
    /// </summary>
    [RoutePrefix("workflow")]
    public class WorkflowController : BaseController
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        private readonly IWorkflowRepository _workflowRepository;

        /// <summary>
        /// Default ctor with DI
        /// </summary>
        /// <param name="workflowRepo"></param>
        public WorkflowController(IWorkflowRepository workflowRepo)
        {
            _workflowRepository = workflowRepo;
        }

        /// <summary>
        /// Gets all import logs
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("importlog")]
        [ResponseType(typeof(MetaData<List<ImportRunLogDTO>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetImportLogs(int pageSize, int page)
        {
            int count;
            var logs = _workflowRepository.GetUploadLogs(SessionVars.RoleID, SessionVars.CompanyID, pageSize, page, out count);
            var dtos = Mapper.Map<List<ImportRunLogDTO>>(logs);

            var response = Request.CreateResponseMessage(dtos, count);
            return response;
        }

        /// <summary>
        /// Gets import log data
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("importlogdata/{id}")]
        [ResponseType(typeof(MetaData<ImportDataDTO>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetImportLogData(int id)
        {
            ImportData data = _workflowRepository.GetUploadLogData(SessionVars.CompanyID, id);
            ImportDataDTO dto = Mapper.Map<ImportDataDTO>(data);
            int totalRecords = data.DataRows?.Count ?? 0;

            HttpResponseMessage response = Request.CreateResponseMessage(
                data: dto,
                totalRecords: totalRecords,
                page: 1,
                pageSize: totalRecords);

            return response;
        }

        /// <summary>
        /// Gets the error entries for the specified import log
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("importlog/{id}")]
        [ResponseType(typeof(MetaData<List<ImportErrorDTO>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetImportLogErrors(int id)
        {
            List<ImportError> errs = _workflowRepository.GetUploadErrorLogs(SessionVars.CompanyID, id);
            List<ImportErrorDTO> dtos = Mapper.Map<List<ImportErrorDTO>>(errs);

            HttpResponseMessage response = Request.CreateResponseMessage(dtos);
            return response;
        }

        /// <summary>
        /// Gets the error types for the specified import log
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("importlog/{id}/types")]
        [ResponseType(typeof(Dictionary<int,string>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetImportLogErrorTypes(int id)
        {
            var errs = _workflowRepository.GetUploadErrorTypes(SessionVars.CompanyID, id);
            var response = Request.CreateResponseMessage(errs);
            return response;
        }

        /// <summary>
        /// Delete specified import log.
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpDelete]
        [Route("importlog/{id}")]
        [ResponseType(typeof(SaveResult))]
        [Transaction(Web = true)]
        public HttpResponseMessage DeleteImportLogs(int id)
        {
            var result = _workflowRepository.DeleteUploadLogs(SessionVars.CompanyID, id);

            var response = Request.CreateResponse(result);
            return response;
        }

    }
}
