using AutoMapper;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces.PourOver;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.PourOver;
using EM.DTO.PourOver;
using EM.Services.Helpers;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Description;

namespace EM.Services.Controllers
{
    /// <summary>
    /// Handles Pour Over http verb end-point.
    /// </summary>
    [RoutePrefix("PourOver")]
    public class PourOverController : BaseController
    {
        private readonly IPourOverService _pourOverService;

        private const string InvalidCreateParam = "Invalid request.";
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

        /// <summary>
        /// Create Pour Over from one plan to another.
        /// </summary>  
        [HttpPost]
        [Route("")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public async Task<HttpResponseMessage> CreatePlanPourOver(PourOverCreateDto pourOverToCreate)
        {

            if (pourOverToCreate is null)
            {
                return CreateResponseFromResult(ResultErrorFactory.GetErrorResult(InvalidCreateParam));
            }
            var newPourOver = Mapper.Map<PourOverToCreate>(pourOverToCreate);
            var result = await _pourOverService.CreatePlanPourOver(newPourOver, SessionVars.CompanyID,
                 SessionVars.UserID);
            return Request.CreateResponseMessage(result);
        }

        /// <summary>
        /// Get the list of Plan Pour Over 
        /// </summary>
        [HttpGet]
        [Route("{planId}")]
        [ResponseType(typeof(IList<PourOverGetDto>))]
        [Trace]
        public async Task<HttpResponseMessage> GetPlanPourOver(int planId)
        {
            var lstPourOver = await _pourOverService.GetPlanPourOver(SessionVars.CompanyID, planId);
            var result = Mapper.Map<IList<PourOverGetDto>>(lstPourOver);
            return Request.CreateResponseMessage(result);
        }
    }
}