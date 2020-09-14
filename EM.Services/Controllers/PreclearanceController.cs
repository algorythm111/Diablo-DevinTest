using AutoMapper;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Preclearance;
using EM.BusinessLogic.Users.Enums;
using EM.DTO;
using EM.DTO.Preclearance;
using EM.Services.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using System.Web.Http.Description;

namespace EM.Services.Controllers
{
    /// <summary>
    /// Operates on all Preclearance type objects
    /// </summary>
    [RoutePrefix("preclearance")]
    public class PreclearanceController : BaseController
    {
        private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        private readonly IPreclearanceRepository _preclearanceRepository;
        private readonly IUserRepository _userRepository;

        /// <summary>
        /// Default ctor with DI 
        /// </summary>
        /// <param name="preclearanceRepository"></param>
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
        public async Task<HttpResponseMessage> ProcessPreclearanceRequest(int preclearanceId, ProcessPreclearanceRequestModel model)
        {
            var companyId = SessionVars.ProxyCompanyID > 0 ? SessionVars.ProxyCompanyID : SessionVars.CompanyID;

            ISaveResult result = await _preclearanceRepository.ProcessPreclearanceRequestAsync(preclearanceId, model, companyId);

            return Request.CreateResponse(result);
        }

    }
}