using EM.BusinessLogic.Interfaces.Logi;
using EM.DTO.Logi;
using System.Web.Http;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http.Description;
using NewRelic.Api.Agent;

namespace EM.Services.Controllers.LogiApiControllers
{
    [RoutePrefix("Logi/Group")]
    public class LogiGroupController : BaseController
    {
        private readonly ILogiGroupService _logiGroupService;


        public LogiGroupController(ILogiGroupService logiGroupService)
        {
            _logiGroupService = logiGroupService;
        }


        [HttpPost]
        [Route("")]
        [ResponseType(typeof(string))]
        [Transaction(Web = true)]
        // POST: api/LogiGroup
        public async Task<HttpResponseMessage> Post([FromBody] LogiGroupDataPostDTO value)
        {
            var result = await _logiGroupService.CreatGroup(value);
            return Request.CreateResponse(result.StatusCode, result);
        }

    }
}
