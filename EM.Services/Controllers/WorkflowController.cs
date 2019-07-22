using System.Collections.Generic;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Description;
using AutoMapper;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.DTO;
using EM.DTO.Workflow;
using EM.Entities.Results;
using EM.Services.Helpers;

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
        public HttpResponseMessage GetImportLogData(int id, int pageSize, int page)
        {
            int count;
            var data = _workflowRepository.GetUploadLogData(SessionVars.CompanyID, id, pageSize, page, out count);
            var dto = Mapper.Map<ImportDataDTO>(data);

            var response = Request.CreateResponseMessage(dto, count);
            return response;
        }

        /// <summary>
        /// Gets import log data
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("importlogdata/{id}/headings")]
        [ResponseType(typeof(List<string>))]
        public HttpResponseMessage GetImportLogDataHeadings(int id)
        {
            var headings = _workflowRepository.GetUploadLogDataHeadings(SessionVars.CompanyID, id);
            var response = Request.CreateResponseMessage(headings);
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
        public HttpResponseMessage GetImportLogErrors(int id)
        {
            var errs = _workflowRepository.GetUploadErrorLogs(SessionVars.CompanyID, id);
            var dtos = Mapper.Map<List<ImportErrorDTO>>(errs);

            var response = Request.CreateResponseMessage(dtos);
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
        public HttpResponseMessage DeleteImportLogs(int id)
        {
            var result = _workflowRepository.DeleteUploadLogs(SessionVars.CompanyID, id);

            var response = Request.CreateResponse(result);
            return response;
        }

    }
}
