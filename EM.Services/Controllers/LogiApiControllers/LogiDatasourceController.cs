using Datadog.Trace.Annotations;
using EM.BusinessLogic.Interfaces.Logi;
using EM.DTO.Logi.Datasource;
using EM.DTO.Logi.Enums;
using EM.Services.Attributes;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Description;

namespace EM.Services.Controllers.LogiApiControllers
{
    [RoutePrefix("Logi/Datasource")]
    public class LogiDatasourceController : BaseController
    {
        private readonly ILogiDatasourceService _logiDatasourceService;

        public LogiDatasourceController(ILogiDatasourceService logiDatasourceService)
        {
            this._logiDatasourceService = logiDatasourceService;
        }
        /// <summary>
        /// Get security ids
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("GetSecurityIds")]
        [ResponseType(typeof(string))]
        [Trace]
        public async Task<HttpResponseMessage> GetSecurityIds(DatasourceSecurityIdentityType type)
        {
            var result = await _logiDatasourceService.GetSecurityIds(type);
            return Request.CreateResponse(result.StatusCode, result);
        }

        /// <summary>
        /// Get datasource field
        /// </summary>
        /// <param name="sourceId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("GetDatasourceField")]
        [ResponseType(typeof(string))]
        [Trace]
        public async Task<HttpResponseMessage> GetDatasourceField(string sourceId)
        {
            var result = await _logiDatasourceService.GetDatasourceField(sourceId);
            return Request.CreateResponse(result.StatusCode, result);
        }

        /// <summary>
        /// Get Datasource filters
        /// </summary>
        /// <param name="sourceId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("GetDatasourceSecurityRowFilters")]
        [ResponseType(typeof(string))]
        [Trace]
        public async Task<HttpResponseMessage> GetDatasourceSecurityRowFilters(string sourceId)
        {
            var result = await _logiDatasourceService.GetDatasourceSecurityRowFilters(sourceId);
            return Request.CreateResponse(result.StatusCode, result);
        }

        /// <summary>
        /// Save filters for Row
        /// </summary>
        /// <param name="sourceId"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("SaveDatasourceSecurityRowFilters")]
        [ResponseType(typeof(string))]
        [Trace]
        public async Task<HttpResponseMessage> SaveDatasourceSecurityRowFilters(string sourceId, LogiRowFilterDto request)
        {
            var result = await _logiDatasourceService.SaveDatasourceSecurityRowFilters(sourceId, request);
            return Request.CreateResponse(result.StatusCode, result);
        }

        /// <summary>
        /// Get security field for column
        /// </summary>
        /// <param name="sourceId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("GetDatasourceSecurityColumnFilters")]
        [ResponseType(typeof(string))]
        [Trace]
        public async Task<HttpResponseMessage> GetDatasourceSecurityColumnFilters(string sourceId)
        {
            var result = await _logiDatasourceService.GetDatasourceSecurityColumnFilters(sourceId);
            return Request.CreateResponse(result.StatusCode, result);
        }

        /// <summary>
        /// Save filters for Column
        /// </summary>
        /// <param name="sourceId"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("SaveDatasourceSecurityColumnFilters")]
        [ResponseType(typeof(string))]
        [Trace]
        public async Task<HttpResponseMessage> SaveDatasourceSecurityColumnFilters(string sourceId, LogiColumnFilterDto request)
        {
            var result = await _logiDatasourceService.SaveDatasourceSecurityColumnFilters(sourceId, request);
            return Request.CreateResponse(result.StatusCode, result);
        }

        /// <summary>
        /// Refresh Grant/Participant Attribute Data Cube
        /// </summary>
        /// <param name="attributeName"></param>
        /// <param name="isAdded"></param>
        /// <param name="isParticipantAttribute"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("{attributeName}/refreshCube/{isAdded}/{isParticipantAttribute}")]
        [ResponseType(typeof(bool))]
        [Trace]
        [SkipURLCheck]
        public async Task<HttpResponseMessage> RefreshAttributeCubeAndSource(string attributeName,bool isAdded, bool isParticipantAttribute)
        {
            var result = await _logiDatasourceService.RefreshAttributeCubeAndSource(attributeName, isAdded, isParticipantAttribute);
            if (result.IsSuccess) return Request.CreateResponse(result);
            return Request.CreateErrorResponse(HttpStatusCode.BadRequest, string.Join("|", result.Errors));
        }
    }
}