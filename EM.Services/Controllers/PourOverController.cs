using AutoMapper;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.Interfaces.PourOver;
using EM.DTO.GrantAttribute;
using EM.DTO.PourOver;
using EM.Services.Helpers;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http.Description;
using System.Web.Mvc;

namespace EM.Services.Controllers
{
    /// <summary>
    /// Handles Pour Over http verb end-point.
    /// </summary>
    [RoutePrefix("PourOver")]
    public class PourOverController : BaseController
    {
        private readonly IPourOverService _pourOverService;
        public PourOverController(IPourOverService pourOverService)
        {
            _pourOverService = pourOverService;
        }

        /// <summary>
        /// Get list of pour over activity types
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("GetPourOverActivityTypes")]
        [ResponseType(typeof(IList<PourOverActivityTypeDto>))]
        [Trace]
        public async Task<HttpResponseMessage> GetPourOverActivityTypes()
        {
            var activityTypes = await _pourOverService.GetPourOverActivityTypes();
            var result = Mapper.Map<IList<PourOverActivityTypeDto>>(activityTypes);
            return Request.CreateResponseMessage(result);
        }
    }
}