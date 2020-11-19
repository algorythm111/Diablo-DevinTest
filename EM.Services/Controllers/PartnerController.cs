using AutoMapper;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.DTO.PartnerIntegration;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Description;
using NewRelic.Api.Agent;

namespace EM.Services.Controllers
{
    /// <summary>
    /// 
    /// </summary>
    [RoutePrefix("partner")]
    public class PartnerController : BaseController
    {
        private readonly IPartnerIntegrationRepository _partnerIntegrationRepository;
        /// <summary>
        /// Default constructor
        /// </summary>
        /// <param name="partnerIntegrationRepository"></param>
        public PartnerController(IPartnerIntegrationRepository partnerIntegrationRepository)
        {
            _partnerIntegrationRepository = partnerIntegrationRepository;
        }
        /// <summary>
        /// Gets the associated partner DTO.
        /// </summary>
        /// <returns>PartnerDTO</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        /// <response code="404">Partner not found</response>
        [HttpGet]
        [Route("")]
        [ResponseType(typeof(PartnerDTO))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetPartner()
        {
            var partner = _partnerIntegrationRepository.GetPartnerByUserId(SessionVars.UserID);
            if (partner == null)
            {
                return Request.CreateResponse(HttpStatusCode.NotFound);
            }
            return Request.CreateResponse(Mapper.Map<PartnerDTO>(partner));
        }
    }
}