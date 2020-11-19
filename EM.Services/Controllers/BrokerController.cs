using AutoMapper;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.DTO;
using EM.DTO.Brokers;
using System.Collections.Generic;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Description;
using NewRelic.Api.Agent;

namespace EM.Services.Controllers
{
    /// <summary>
    /// 
    /// </summary>
    [RoutePrefix("broker")]
    public class BrokerController : BaseController
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        private readonly IBrokerRepository _brokerRepository;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="brokerRepository"></param>
        public BrokerController(IBrokerRepository brokerRepository)
        {
            _brokerRepository = brokerRepository;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="400">Errors getting the company. See validation results.</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        [HttpGet]
        [Route("")]
        [ResponseType(typeof(MetaData<List<CompanyBrokerSettingsDTO>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetBrokers()
        {
            var brokers = _brokerRepository.GetBrokers();
            var dtos = Mapper.Map<List<CompanyBrokerSettingsDTO>>(brokers);
            return Request.CreateResponse(dtos);
        }

        /// <summary>
        /// Gets the specified broker
        /// </summary>
        /// <param name="brokerId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("{brokerId:int}")]
        [ResponseType(typeof(BrokerDTO))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetBroker(int brokerId)
        {
            var broker = _brokerRepository.GetBrokerById(brokerId);
            var dto = Mapper.Map<BrokerDTO>(broker);
            return Request.CreateResponse(dto);
        }

        /// <summary>
        /// Gets the specified advisor
        /// </summary>
        /// <param name="advisorId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("advisor/{advisorId:int}")]
        [ResponseType(typeof(AdvisorDTO))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetAdvisor(int advisorId)
        {
            var broker = _brokerRepository.GetAdvisorById(advisorId);
            var dto = Mapper.Map<AdvisorDTO>(broker);
            return Request.CreateResponse(dto);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="brokerId"></param>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="400">Errors getting the company. See validation results.</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        [HttpGet]
        [Route("companybroker/{brokerId:int}")]
        [ResponseType(typeof(CompanyBrokerSettingsDTO))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetCompanyBroker(int brokerId)
        {
            var companyBroker = _brokerRepository.GetCompanyBrokerSettings(brokerId, SessionVars.CompanyID, true);
            var dto = Mapper.Map<CompanyBrokerSettingsDTO>(companyBroker);
            var response = Request.CreateResponse(dto);
            return response;
        }
    }
}
