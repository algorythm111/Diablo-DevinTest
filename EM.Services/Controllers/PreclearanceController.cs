using AutoMapper;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Preclearance;
using EM.DTO;
using EM.DTO.Preclearance;
using EM.Services.Helpers;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Description;
using EM.DTO.Communications;
using EM.BusinessLogic.Enums;
using NewRelic.Api.Agent;

namespace EM.Services.Controllers
{
    /// <summary>
    /// Operates on all Preclearance type objects
    /// </summary>
    [RoutePrefix("preclearance")]
    public class PreclearanceController : BaseController
    {
        private static readonly Serilog.ILogger Log = Serilog.Log.ForContext<PreclearanceController>();
        private readonly IPreclearanceRepository _preclearanceRepository;
        private readonly IUserRepository _userRepository;

        /// <summary>
        /// Default ctor with DI 
        /// </summary>
        /// <param name="preclearanceRepository"></param>
        /// <param name="userRepository"></param>
        public PreclearanceController(IPreclearanceRepository preclearanceRepository, IUserRepository userRepository)
        {
            _preclearanceRepository = preclearanceRepository;
            _userRepository = userRepository;
        }

        /// <summary>
        /// Gets Lot Details.
        /// </summary>
        /// <returns>array of Preclearance Requests</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("preclearancerequests")]
        [ResponseType(typeof(MetaData<List<PreclearanceRequestCompanyDTO>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetPreclearanceRequests()
        {
            var companyId = SessionVars.ProxyCompanyID > 0 ? SessionVars.ProxyCompanyID : SessionVars.CompanyID;
            List<PreclearanceRequestCompany> preclearanceRequests = _preclearanceRepository.GetCompanyPreclearanceRequests(companyId);
            var dtos = Mapper.Map<List<PreclearanceRequestCompanyDTO>>(preclearanceRequests);
            HttpResponseMessage response = Request.CreateResponseMessage(dtos);
            return response;
        }

        /// <summary>
        /// Update Preclearance Request status
        /// </summary>
        /// <returns></returns>
        [HttpPut]
        [Route("preclearancerequest/{preclearanceId:int}/process")]
        [ResponseType(typeof(ISaveResult))]
        [Transaction(Web = true)]
        public async Task<HttpResponseMessage> ProcessPreclearanceRequest(int preclearanceId, ProcessPreclearanceRequestModel model)
        {
            var companyId = SessionVars.ProxyCompanyID > 0 ? SessionVars.ProxyCompanyID : SessionVars.CompanyID;
            
            ISaveResult result = await _preclearanceRepository.ProcessPreclearanceRequestAsync(preclearanceId, model, companyId);

            return Request.CreateResponse(result);
        }

        /// <summary>
        /// Update Preclearance Attestation Information
        /// </summary>
        /// <returns></returns>
        [HttpPut]
        [Route("updatepreclearanceattestation")]
        [ResponseType(typeof(ISaveResult))]
        [Transaction(Web = true)]
        public async Task<HttpResponseMessage> ProcessPreclearanceAttestationRequest(PreclearanceAttestionRequest model)
        {

            int companyId = SessionVars.ProxyCompanyID > 0 ? SessionVars.ProxyCompanyID : SessionVars.CompanyID;
            ISaveResult result = await _preclearanceRepository.ProcessPreclearanceAttestationRequestAsync(model, companyId);

            return Request.CreateResponse(result);
        }

        [HttpGet]
        [Route("preclearanceRequestAttestationMessage")]
        [ResponseType(typeof(GetPreclearanceRequestsForSharesPptResponse))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetPreclearanceRequestAttestationMessage()
        {
            int companyId = SessionVars.ProxyCompanyID > 0 ? SessionVars.ProxyCompanyID : SessionVars.CompanyID;
            var result = new GetPreclearanceRequestAttestationMessagePptResponse();

            var msg = _preclearanceRepository.GetPreclearanceRequestAttestationMessage(companyId);
            result.AttestationMessage = msg;

            HttpResponseMessage response = Request.CreateResponse(result);
            return response;
        }

        [HttpGet]
        [Route("preclearancedocument")]
        [ResponseType(typeof(MetaData<List<DocumentDTO>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetAllDocuments()
        {
            var type = (SessionVars.RoleID == (int)RoleEnum.ESPP_Plan_Admin
                        || SessionVars.RoleID == (int)RoleEnum.ESPP_ACCOUNTING_ADMIN) ? "ESPP" : "LTIP";
            var docs = _preclearanceRepository.GetPreclearanceAttestationDocumentList(SessionVars.CompanyID, type);
            var dto = Mapper.Map<List<DocumentDTO>>(docs);
            var response = Request.CreateResponseMessage(dto);
            return response;
        }
    }
}