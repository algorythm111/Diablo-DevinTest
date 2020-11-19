using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.LongShares;
using EM.BusinessLogic.Users.Enums;
using EM.DTO.Awards;
using EM.DTO.Common;
using EM.DTO.LongShares;
using EM.Entities.Results;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Description;
using NewRelic.Api.Agent;

namespace EM.Services.Controllers
{
    /// <summary>
    /// Operates on all long shares type objects
    /// </summary>
    [RoutePrefix("longshares")]
    public class LongSharesController : BaseController
    {
        private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        private readonly ILongSharesRepository _longSharesRepository;
        private readonly IUserRepository _userRepository;

        /// <summary>
        /// Default ctor with DI 
        /// </summary>
        /// <param name="longSharesRepository"></param>
        /// <param name="userRepository">Workflow repository</param>
        public LongSharesController(ILongSharesRepository longSharesRepository, IUserRepository userRepository)
        {
            _longSharesRepository = longSharesRepository;
            _userRepository = userRepository;
        }

        /// <summary>
        /// Shares Deposit Confirmed
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPut]
        [ResponseType(typeof(SaveResult))]
        [Route("sharesdepositconfirmed")]
        [Transaction(Web = true)]
        public HttpResponseMessage SharesDepositConfirmed(SharesDepositConfirmedDTO dto)
        {
            var bo = Mapper.Map<SharesDepositConfirmed>(dto);
            var result = _longSharesRepository.SharesDepositConfirmed(SessionVars.UserID, bo);
            var response = Request.CreateResponse(result);
            return response;
        }

        /// <summary>
        /// Update Lots
        /// </summary>
        /// <param name="dto"></param>
        /// <returns>lotId</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPost]
        [Route("lot")]
        [ResponseType(typeof(TransferIntoOrOutOfLotResponse))]
        [Transaction(Web = true)]
        public HttpResponseMessage UpdateLot(LotDTO dto)
        {
            var bo = Mapper.Map<Lot>(dto);
            TransferIntoOrOutOfLotResponse transferIntoOrOutOfLotResponse = _longSharesRepository.TransactWithLot(SessionVars.CompanyID, SessionVars.UserID, bo);
            var response = Request.CreateResponse(HttpStatusCode.OK, transferIntoOrOutOfLotResponse);
            return response;
        }

        /// <summary>
        /// Gets Lot Details.
        /// </summary>
        /// <param name="accountNumber"></param>
        /// <returns>array of long shares lots detail</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("lot")]
        [ResponseType(typeof(LotDetailsDTO))]
        [Transaction(Web = true)]
        public HttpResponseMessage LotsDetail(string accountNumber)
        {
            var lotDetail = _longSharesRepository.GetLotDetail(SessionVars.CompanyID, accountNumber, SessionVars.RoleID);
            var dto = Mapper.Map<LotDetailsDTO>(lotDetail);
            return Request.CreateResponse(dto);
        }

        /// <summary>
        /// get longshares associated with EquityHolderId
        /// </summary>
        /// <param name="equityHolderId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("{equityholderId:int}/getequityholderlongshares")]
        [ResponseType(typeof(List<LongShareDTO>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetEquityHolderLongshares(int equityHolderId)
        {
            //This is a endpoint used by the partner API which does not set the company ID in the session so we need to check if the user has access to the company
            var result = _userRepository.GetCompanyAccess(SessionVars.UserID, SessionVars.RoleID, equityHolderId, out _);
            if (result != CompanyAccessResult.Authorized) return Request.CreateResponse(result == CompanyAccessResult.NotFound ? HttpStatusCode.NotFound : HttpStatusCode.Forbidden);

            List<LongShare> equityHolderlongshares = _longSharesRepository.GetEquityHolderLongshares(equityHolderId);
            var dtos = Mapper.Map<List<LongShareDTO>>(equityHolderlongshares);
            HttpResponseMessage response = Request.CreateResponse(dtos);
            return response;
        }

        /// <summary>
        /// RSSaleConfirmed
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPut]
        [ResponseType(typeof(SaveResult))]
        [Route("rssaleconfirmed")]
        [Transaction(Web = true)]
        public HttpResponseMessage RSSaleConfirmed(RSSalesConfirmationRequestsDTO dto)
        {
            var bo = Mapper.Map<RSSalesConfirmationRequests>(dto);
            var result = _longSharesRepository.RSSalesConfirmation(SessionVars.UserID, bo);
            var response = Request.CreateResponse(result);
            return response;
        }

        /// <summary>
        /// Get/Calculate lot cover amount
        /// </summary>
        /// <param name="depositIds"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("cover")]
        [ResponseType(typeof(CoverResponseDTO))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetCoverData([FromUri] string depositIds)
        {
            var result = _longSharesRepository.GetCoverResponse(SessionVars.UserID, depositIds);
            var response = Mapper.Map<CoverResponseDTO>(result);
            return Request.CreateResponse(response);
        }

        /// <summary>
        /// Creates a lot for an exercise
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPost]
        [Route("lot")]
        [ResponseType(typeof(ISaveResult))]
        [Transaction(Web = true)]
        public HttpResponseMessage CreateLot(int equityholderId, int sourceId, string sourceEvent)
        {
            var result = _longSharesRepository.CreateLot(SessionVars.CompanyID, equityholderId, sourceId, sourceEvent);
            var response = Request.CreateResponse(result);
            return response;
        }

        /// <summary>
        /// check if equityholder has enough cash balance for the exercise
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        [HttpGet]
        [Route("hasActiveLots")]
        [ResponseType(typeof(bool))]
        [Transaction(Web = true)]
        public HttpResponseMessage HasActiveLots(int equityholderId, int sourceId)
        {
            int companyId = SessionVars.ProxyCompanyID > 0 ? SessionVars.ProxyCompanyID : SessionVars.CompanyID;
            bool hasActiveLots = _longSharesRepository.HasActiveLots(companyId, equityholderId, sourceId);
            var dto = new PrimitiveDTO() { Value = hasActiveLots };
            var response = Request.CreateResponse(HttpStatusCode.OK, dto);
            return response;
        }
    }
}