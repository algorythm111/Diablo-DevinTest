using Datadog.Trace.Annotations;
using EM.BusinessLogic.Interfaces.Logi;
using EM.DTO.Logi.Datasource;
using EM.DTO.Logi.Enums;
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
        [HttpGet]
        [Route("GetSecurityIds")]
        [ResponseType(typeof(string))]
        [Trace]
        public async Task<HttpResponseMessage> GetSecurityIds(DatasourceSecurityIdentityType type)
        {
            var result = await _logiDatasourceService.GetSecurityIds(type);
            return Request.CreateResponse(result.StatusCode, result);
        }

        [HttpGet]
        [Route("GetDatasourceField")]
        [Trace]
        public async Task<HttpResponseMessage> GetDatasourceField(string sourceId)
        {
            var result = await _logiDatasourceService.GetDatasourceField(sourceId);
            return Request.CreateResponse(result.StatusCode, result);
        }

        [HttpGet]
        [Route("GetDatasourceSecurityFilter")]
        [ResponseType(typeof(string))]
        [Trace]
        public async Task<HttpResponseMessage> GetDatasourceSecurityFilter(string sourceId)
        {
            var result = await _logiDatasourceService.GetDatasourceSecurityFilter(sourceId);
            return Request.CreateResponse(result.StatusCode, result);
        }
        [HttpPost]
        [Route("SaveDatasourceSecurityFilter")]
        [Trace]
        public async Task<HttpResponseMessage> SaveDatasourceSecurityFilter(string sourceId, LogiFilterRequestDto request)
        {
            var result = await _logiDatasourceService.SaveDatasourceSecurityFilter(sourceId, request);
            return Request.CreateResponse(result.StatusCode, result);
        }
        [HttpGet]
        [Route("GetDatasourceSecurityFieldForColumn")]
        [Trace]
        public async Task<HttpResponseMessage> GetDatasourceSecurityFieldForColumn(string sourceId)
        {
            var result = await _logiDatasourceService.GetDatasourceSecurityField(sourceId);
            return Request.CreateResponse(result.StatusCode, result);
        }

        [HttpPost]
        [Route("SaveDatasourceSecurityField")]
        [Trace]
        public async Task<HttpResponseMessage> SaveDatasourceSecurityField(string sourceId, LogiFieldRequestDto request)
        {
            var result = await _logiDatasourceService.SaveDatasourceSecurityField(sourceId, request);
            return Request.CreateResponse(result.StatusCode, result);
        }
    }
}