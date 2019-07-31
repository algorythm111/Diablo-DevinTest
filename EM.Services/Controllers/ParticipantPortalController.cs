using AutoMapper;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.LongShares;
using EM.DTO.Transactions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Description;

namespace EM.Services.Controllers
{
    /// <summary>
    /// Operates on all objects related to participant portal such as long shares.
    /// This controller is expected to be called from the Participant Portal API.
    /// Results are expected to be consumed in the Participant Portal Frontend
    /// It will handle Employee and CSR roles
    /// </summary>
    [RoutePrefix("participantportal")]
    public class ParticipantPortalController : BaseController
    {
        private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        private readonly ILongSharesRepository _longSharesRepository;

        /// <summary>
        /// Default ctor with DI 
        /// </summary>
        /// <param name="longSharesRepository"></param>
        public ParticipantPortalController(ILongSharesRepository longSharesRepository)
        {
            _longSharesRepository = longSharesRepository;
        }

        /// <summary>
        /// Get all long shares associated with an equity holder
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("longshares")]
        [ResponseType(typeof(List<LongSharesLotPptDto>))]
        public HttpResponseMessage GetLongShares()
        {
            int companyId = SessionVars.ProxyCompanyID > 0 ? SessionVars.ProxyCompanyID : SessionVars.CompanyID;
            List<LongSharesLot> equityHolderlongshares = _longSharesRepository.GetLongSharesForEquityHolder(
                companyId, SessionVars.RoleID, SessionVars.ProxyEquityHolderID);

            var dtos = Mapper.Map<List<LongSharesLotPptDto>>(equityHolderlongshares);
            HttpResponseMessage response = Request.CreateResponse(dtos);
            return response;
        }
        
        [HttpGet]
        [Route("longshares/{lotId}")]
        [ResponseType(typeof(LongSharesLotDetailDTO))]
        public HttpResponseMessage GetLongSharesDetail(int lotId)
        {
            LongSharesLotDetail equityHolderlongshares = _longSharesRepository.GetLongSharesDetailForEquityHolder(
                SessionVars.CompanyID, SessionVars.RoleID, SessionVars.ProxyEquityHolderID, lotId);
            LongSharesLotDetailDTO dto = Mapper.Map<LongSharesLotDetailDTO>(equityHolderlongshares);
            HttpResponseMessage response = Request.CreateResponse(dto);
            return response;
        }
    }
}
