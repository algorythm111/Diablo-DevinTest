using AutoMapper;
using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Services;
using EM.BusinessLogic.LongShares;
using EM.BusinessLogic.Preclearance;
using EM.BusinessLogic.Preclearance.Enums;
using EM.DTO;
using EM.DTO.Documents.Enums;
using EM.DTO.Documents.Envelopes;
using EM.DTO.LongShares;
using EM.Entities.Results;
using EM.Services.Helpers;
using NewRelic.Api.Agent;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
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
        private static readonly Serilog.ILogger log = Serilog.Log.ForContext<ParticipantPortalController>();
        private readonly ILongSharesRepository _longSharesRepository;
        private readonly IPreclearanceRepository _preclearanceRepository;
        private readonly IFeatureRepository _featureRepository;
        private readonly IDocumentManagementService _documentManagementService;

        private const string PreclearanceFeatureNotAvailable = "PreclearanceFeatureNotAvailable";

        /// <summary>
        /// Default ctor with DI
        /// </summary>
        /// <param name="longSharesRepository"></param>
        /// <param name="preclearanceRepository"></param>
        /// <param name="featureRepository"></param>
        /// <param name="documentManagementService"></param>
        public ParticipantPortalController(
            ILongSharesRepository longSharesRepository,
            IPreclearanceRepository preclearanceRepository,
            IFeatureRepository featureRepository,
            IDocumentManagementService documentManagementService
        )
        {
            _longSharesRepository = longSharesRepository;
            _preclearanceRepository = preclearanceRepository;
            _featureRepository = featureRepository;
            _documentManagementService = documentManagementService;
        }

        #region Long Shares
        /// <summary>
        /// Get all long shares associated with an equity holder
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("longshares")]
        [ResponseType(typeof(LongSharesPptResponse))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetLongShares()
        {
            int companyId = SessionVars.ProxyCompanyID > 0 ? SessionVars.ProxyCompanyID : SessionVars.CompanyID;
            var equityHolderlongshares = _longSharesRepository.GetLongSharesForEquityHolder(
                companyId, SessionVars.RoleID, SessionVars.ProxyEquityHolderID);

            var dtos = Mapper.Map<List<LongSharesLotPptDto>>(equityHolderlongshares.LongShareLots);
            HttpResponseMessage response = Request.CreateResponse(new LongSharesPptResponse
            {
                LongShares = dtos,
                CompanyTicker = equityHolderlongshares.TickerSymbol,
                CurrentMarketPrice = equityHolderlongshares.ClosePrice.HasValue ?
                    decimal.ToDouble(equityHolderlongshares.ClosePrice.Value) :
                    (double?)null
            });
            return response;
        }

        /// <summary>
        /// Create long share lot from participant's elected exercise
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("createlotfromexercise")]
        [ResponseType(typeof(ISaveResult))]
        public HttpResponseMessage CreateLotFromExercise(CreateLongShareLotDto dto)
        {
            int companyId = SessionVars.ProxyCompanyID > 0 ? SessionVars.ProxyCompanyID : SessionVars.CompanyID;
            int equityHolderId = SessionVars.ProxyEquityHolderID;
            ISaveResult result = _longSharesRepository.CreateLotFromPptExercise(dto, companyId, equityHolderId);
            return Request.CreateResponse(result);
        }

        /// <summary>
        /// Get Long Shares for sale associated with an equity holder
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("longsharesforsale")]
        [ResponseType(typeof(LongSharesForSalePptResponse))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetLongSharesForSale()
        {
            int companyId = SessionVars.ProxyCompanyID > 0 ? SessionVars.ProxyCompanyID : SessionVars.CompanyID;
            IGetLongSharesForSaleResult result = _longSharesRepository.GetLongSharesForSale(
                companyId, SessionVars.RoleID, SessionVars.ProxyEquityHolderID);

            var longSharesDtos = Mapper.Map<List<LongSharesLotPptDto>>(result.LongShares);
            var orderSettingsDto = Mapper.Map<LongSharesOrderSettingsDto>(result.OrderSettings);

            HttpResponseMessage response = Request.CreateResponse(new LongSharesForSalePptResponse
            {
                LongShares = longSharesDtos,
                OrderSettings = orderSettingsDto,
                CompanyTicker = result.CompanyTicker,
                CurrentMarketPrice = result.CurrentMarketPrice
            });
            return response;
        }

        /// <summary>
        /// Returns the details of a Long Share given the Lot's Id
        /// </summary>
        /// <param name="lotId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("longshares/{lotId}")]
        [ResponseType(typeof(LongSharesDetailPptDto))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetLongSharesDetail(int lotId)
        {
            int companyId = SessionVars.ProxyCompanyID > 0 ? SessionVars.ProxyCompanyID : SessionVars.CompanyID;
            LongSharesLotDetail equityHolderlongshares = _longSharesRepository.GetLongSharesDetailForEquityHolder(
                companyId, SessionVars.RoleID, SessionVars.ProxyEquityHolderID, lotId);
            LongSharesDetailPptDto dto = Mapper.Map<LongSharesDetailPptDto>(equityHolderlongshares);
            HttpResponseMessage response = Request.CreateResponse(dto);
            return response;
        }

        /// <summary>
        /// Returns transaction details for a given lot id
        /// </summary>
        /// <param name="lotId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("lottransactions/{lotId}")]
        [ResponseType(typeof(IEnumerable<LotTransactionDetailsPptDto>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetLotTransactions(int lotId)
        {
            int companyId = SessionVars.ProxyCompanyID > 0 ? SessionVars.ProxyCompanyID : SessionVars.CompanyID;
            IEnumerable<LotTransactionDetails> lotTransactions = _longSharesRepository.GetLotTransactions(lotId, SessionVars.ProxyEquityHolderID, companyId);
            List<LotTransactionDetailsPptDto> dtos = Mapper.Map<List<LotTransactionDetailsPptDto>>(lotTransactions);
            HttpResponseMessage response = Request.CreateResponse(dtos);
            return response;
        }

        /// <summary>
        /// Calculate lot sale commissions and fees total
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("calculatelotsalefees")]
        [ResponseType(typeof(ILotSaleReviewResult))]
        [Transaction(Web = true)]
        public HttpResponseMessage CalculateLotSaleFees(LotSaleRequestDto dto)
        {
            int companyId = SessionVars.ProxyCompanyID > 0 ? SessionVars.ProxyCompanyID : SessionVars.CompanyID;
            ILotSaleReviewResult result = _longSharesRepository.GetLotSaleReviewData(dto, companyId, SessionVars.ProxyEquityHolderID);
            return Request.CreateResponse(result);
        }

        /// <summary>
        /// Calculate lot sale commissions and fees total
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("submitlotsale")]
        [ResponseType(typeof(ILotSaleSubmittedResult))]
        [Transaction(Web = true)]
        public HttpResponseMessage SubmitLotSale(LotSaleRequestDto dto)
        {
            int companyId = SessionVars.ProxyCompanyID > 0 ? SessionVars.ProxyCompanyID : SessionVars.CompanyID;
            int userID = SessionVars.UserID;
            var host = Request.GetOwinContext().Request.Uri.GetLeftPart(UriPartial.Authority);
            ILotSaleSubmittedResult result = _longSharesRepository.SubmitLotSale(
                dto,
                SessionVars.SUID,
                companyId,
                SessionVars.ProxyEquityHolderID,
                userID,
                host,
                false);
            return Request.CreateResponse(result);
        }

        /// <summary>
        /// check if equityholder has enough cash balance for the exercise
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        [HttpGet]
        [Route("hasCashBalance")]
        [ResponseType(typeof(bool))]
        [Transaction(Web = true)]
        public HttpResponseMessage HasCashBalance([FromUri] decimal[] exerciseIds)
        {
            int companyId = SessionVars.ProxyCompanyID > 0 ? SessionVars.ProxyCompanyID : SessionVars.CompanyID;
            bool hasCashBalance = _longSharesRepository.HasCashBalance(companyId, SessionVars.ProxyEquityHolderID, exerciseIds);
            return Request.CreateResponse(hasCashBalance);
        }

        /// <summary>
        /// Cancel long share sale order
        /// </summary>
        /// <param name="orderId">EMS ORDER ID associated with the long share sale transaction</param>
        /// <returns></returns>
        /// <response code="200">OK</response>
        [HttpPost]
        [Route("cancellongsharesaleorder/{orderId}")]
        [ResponseType(typeof(ISaveResult))]
        [Transaction(Web = true)]
        public HttpResponseMessage CancelLongShareSaleOrder(int orderId)
        {
            int equityHolderId = SessionVars.ProxyEquityHolderID;
            int companyId = SessionVars.ProxyCompanyID > 0 ? SessionVars.ProxyCompanyID : SessionVars.CompanyID;
            var role = (BusinessLogic.Enums.RoleEnum)SessionVars.RoleID;

            var result = _longSharesRepository.CancelLongShareSaleOrderByParticipant(orderId, equityHolderId, companyId, role);
            return Request.CreateResponse(result);
        }

        /// <summary>
        /// Update long share sale order
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("updatelongsharesaleorder")]
        [ResponseType(typeof(ISaveResult))]
        [Transaction(Web = true)]
        public HttpResponseMessage UpdateLongSharesOrder(UpdateLongSharesOrderDto dto)
        {
            int equityHolderId = SessionVars.ProxyEquityHolderID;
            int companyId = SessionVars.ProxyCompanyID > 0 ? SessionVars.ProxyCompanyID : SessionVars.CompanyID;
            var role = (BusinessLogic.Enums.RoleEnum)SessionVars.RoleID;
            var host = Request.GetOwinContext().Request.Uri.GetLeftPart(UriPartial.Authority);
            var suid = SessionVars.SUID;

            ISaveResult result = _longSharesRepository.UpdateLongSharesOrder(dto, equityHolderId, companyId, role, host, suid);
            return Request.CreateResponse(result);
        }

        /// <summary>
        /// Gets a list of long share orders for the current user.
        /// </summary>
        /// <returns>An <see cref="IHttpActionResult"/> representing the response.</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("orders")]
        [ResponseType(typeof(LongShareOrdersApiResponse))]
        [Transaction(Web = true)]
        public IHttpActionResult GetOrders()
        {
            var companyId = SessionVars.ProxyCompanyID > 0 ? SessionVars.ProxyCompanyID : SessionVars.CompanyID;
            var equityHolderId = SessionVars.EquityHolderID > 0 ? SessionVars.EquityHolderID : SessionVars.ProxyEquityHolderID;
            var role = (BusinessLogic.Enums.RoleEnum)SessionVars.RoleID;
            var result = _longSharesRepository.GetLongShareOrdersAndBrokerSettings(companyId, equityHolderId, role);
            var orderDtos = Mapper.Map<List<LongShareOrderDto>>(result.LongShareOrders);
            var orderSettingsDto = Mapper.Map<LongSharesOrderSettingsDto>(result.BrokerOrderSettings);
            return Ok(new LongShareOrdersApiResponse { Orders = orderDtos, OrderSettings = orderSettingsDto });
        }

        /// <summary>
        /// Return TDA real time quote for a company
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("realtimetdaquote")]
        [ResponseType(typeof(double))]
        [Transaction(Web = true)]
        public IHttpActionResult GetRealTimeTdaQuote()
        {
            var companyId = SessionVars.ProxyCompanyID > 0 ? SessionVars.ProxyCompanyID : SessionVars.CompanyID;
            var equityHolderId = SessionVars.EquityHolderID > 0 ? SessionVars.EquityHolderID : SessionVars.ProxyEquityHolderID;
            var lastPrice = _longSharesRepository.GetCurrentMarketPriceTdaQuote(companyId, equityHolderId).lastPrice;
            return Ok(lastPrice);
        }
        #endregion

        #region URX Transactions
        /// <summary>
        /// Return a collection of Long Share Transactions for an equity holder
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("utxlongsharetransactions")]
        [Transaction(Web = true)]
        [ResponseType(typeof(IEnumerable<UtxLongSharesTransactionPptDto>))]
        public HttpResponseMessage GetUtxLongShareTransactions()
        {
            var companyId = SessionVars.ProxyCompanyID > 0 ? SessionVars.ProxyCompanyID : SessionVars.CompanyID;
            var equityHolderId = SessionVars.EquityHolderID > 0 ? SessionVars.EquityHolderID : SessionVars.ProxyEquityHolderID;
            var role = (BusinessLogic.Enums.RoleEnum)SessionVars.RoleID;
            IEnumerable<UtxLongSharesTransaction> result = _longSharesRepository.GetUtxLongShareTransactionsForEquityHolder(companyId, role, equityHolderId);
            IEnumerable<UtxLongSharesTransactionPptDto> transactionDtos = Mapper.Map<IEnumerable<UtxLongSharesTransactionPptDto>>(result);
            HttpResponseMessage response = Request.CreateResponse(transactionDtos);
            return response;
        }

        /// <summary>
        /// Return a collection of UTX Long Share Sale Transactions for an equity holder
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("getutxlotsaletransactions/{orderOrTransactionId}")]
        [ResponseType(typeof(IEnumerable<UtxLotTransactionDto>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetUtxLotSaleTransactions(int orderOrTransactionId, bool isHistoric)
        {
            var companyId = SessionVars.ProxyCompanyID > 0 ? SessionVars.ProxyCompanyID : SessionVars.CompanyID;
            var equityHolderId = SessionVars.EquityHolderID > 0 ? SessionVars.EquityHolderID : SessionVars.ProxyEquityHolderID;
            UtxLotTransaction[] result = _longSharesRepository.GetUtxLotSaleTransactions(equityHolderId, companyId, orderOrTransactionId, isHistoric);
            IEnumerable<UtxLotTransactionDto> transactionDtos = Mapper.Map<IEnumerable<UtxLotTransactionDto>>(result);
            HttpResponseMessage response = Request.CreateResponse(transactionDtos);
            return response;
        }

        /// <summary>
        /// Return a collection of UTX Long Share Tranfser In/Out Transactions for an equity holder
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("getutxlottransferinouttransactions/{transactionId}")]
        [ResponseType(typeof(IEnumerable<UtxLotTransactionDto>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetUtxLotTransferInOutTransactions(int transactionId)
        {
            var companyId = SessionVars.ProxyCompanyID > 0 ? SessionVars.ProxyCompanyID : SessionVars.CompanyID;
            var equityHolderId = SessionVars.EquityHolderID > 0 ? SessionVars.EquityHolderID : SessionVars.ProxyEquityHolderID;
            UtxLotTransaction[] result = _longSharesRepository.GetUtxLotTransferInOutTransactions(equityHolderId, companyId, transactionId);
            IEnumerable<UtxLotTransactionDto> transactionDtos = Mapper.Map<IEnumerable<UtxLotTransactionDto>>(result);
            HttpResponseMessage response = Request.CreateResponse(transactionDtos);
            return response;
        }

        /// <summary>
        /// Return a collection of UTX Long Share Transfer Into New Lot Transactions for an equity holder
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("getutxlottransferinnewlottransactions/{transactionId}")]
        [ResponseType(typeof(IEnumerable<UtxLotTransactionDto>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetUtxLotTransferInNewLotTransactions(int transactionId)
        {
            var companyId = SessionVars.ProxyCompanyID > 0 ? SessionVars.ProxyCompanyID : SessionVars.CompanyID;
            var equityHolderId = SessionVars.EquityHolderID > 0 ? SessionVars.EquityHolderID : SessionVars.ProxyEquityHolderID;
            UtxLotTransaction[] result = _longSharesRepository.GetUtxLotTransferInNewLotTransactions(equityHolderId, companyId, transactionId);
            IEnumerable<UtxLotTransactionDto> transactionDtos = Mapper.Map<IEnumerable<UtxLotTransactionDto>>(result);
            HttpResponseMessage response = Request.CreateResponse(transactionDtos);
            return response;
        }
        #endregion

        #region Preclearance
        /// <summary>
        /// Get Preclearance Shares for sale associated with an equity holder
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("preclearancesharesforsale")]
        [ResponseType(typeof(GetPreclearanceSharesForSalePptResponse))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetPreclearanceSharesForSale()
        {
            int companyId = SessionVars.ProxyCompanyID > 0 ? SessionVars.ProxyCompanyID : SessionVars.CompanyID;

            var featureEnabled = _featureRepository.IsFeatureEnabled(FeatureCode.EnablePreClearance, companyId).Enabled;


            var result = featureEnabled
                ? _preclearanceRepository.GetPreclearanceSharesForSale(companyId, SessionVars.RoleID, SessionVars.ProxyEquityHolderID)
                : new GetPreclearanceSharesForSaleResult() { ErrorMessage = PreclearanceFeatureNotAvailable };

            HttpResponseMessage response = Request.CreateResponse(new GetPreclearanceSharesForSalePptResponse
            {
                Shares = result.Shares,
                ErrorMessage = result.ErrorMessage
            });
            return response;
        }

        /// <summary>
        /// Get Preclearance StockOptions for sale associated with an equity holder
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("preclearancestockoptionsforsale")]
        [ResponseType(typeof(GetPreclearanceStockOptionsForSalePptResponse))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetPreclearanceStockOptionsForSale()
        {
            int companyId = SessionVars.ProxyCompanyID > 0 ? SessionVars.ProxyCompanyID : SessionVars.CompanyID;

            var featureEnabled = _featureRepository.IsFeatureEnabled(FeatureCode.EnablePreClearance, companyId).Enabled;


            var result = featureEnabled
                ? _preclearanceRepository.GetPreclearanceStockOptionsForSale(companyId, SessionVars.ProxyEquityHolderID)
                : new GetPreclearanceStockOptionsForSaleResult() { ErrorMessage = PreclearanceFeatureNotAvailable };

            HttpResponseMessage response = Request.CreateResponse(new GetPreclearanceStockOptionsForSalePptResponse
            {
                StockOptions = result.StockOptions,
                ErrorMessage = result.ErrorMessage
            });
            return response;
        }

        /// <summary>
        /// Update Preclearance Request status
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route(nameof(UpdatePreclearanceRequestStatus))]
        [ResponseType(typeof(ISaveResult))]
        [Transaction(Web = true)]
        public async Task<HttpResponseMessage> UpdatePreclearanceRequestStatus(UpdatePreclearanceRequestStatus model)
        {
            int equityHolderId = SessionVars.ProxyEquityHolderID;
            int companyId = SessionVars.ProxyCompanyID > 0 ? SessionVars.ProxyCompanyID : SessionVars.CompanyID;

            if (model != null && (model.Status == PreclearanceRequestStatus.Approved ||
                                  model.Status == PreclearanceRequestStatus.Denied))
            {
                return Request.CreateResponse(new SaveResult
                {
                    Errors = new List<string> { "PreclearanceInvalidStatus" }
                });
            }

            ISaveResult result = await _preclearanceRepository.UpdatePreclearanceRequestStatusAsync(model, equityHolderId, companyId);

            return Request.CreateResponse(result);
        }

        /// <summary>
        /// Create Preclearance Requests
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route(nameof(CreatePreclearanceRequests))]
        [ResponseType(typeof(ISaveResult))]
        [Transaction(Web = true)]
        public async Task<HttpResponseMessage> CreatePreclearanceRequests(CreatePreclearanceRequests model)
        {
            int equityHolderId = SessionVars.ProxyEquityHolderID;
            int companyId = SessionVars.ProxyCompanyID > 0 ? SessionVars.ProxyCompanyID : SessionVars.CompanyID;

            ISaveResult result = await _preclearanceRepository.CreatePreclearanceRequestsAsync(model, equityHolderId, companyId);

            return Request.CreateResponse(result);
        }

        /// <summary>
        /// Get Equity Holder Preclearance Requests for StockOptions
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("preclearanceRequestsForStockOptions")]
        [ResponseType(typeof(GetPreclearanceRequestsForStockOptionsPptResponse))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetPreclearanceRequestsForStockOptions()
        {
            int companyId = SessionVars.ProxyCompanyID > 0 ? SessionVars.ProxyCompanyID : SessionVars.CompanyID;
            int equityHolderId = SessionVars.ProxyEquityHolderID > 0 ? SessionVars.ProxyEquityHolderID : SessionVars.EquityHolderID;

            var featureEnabled = _featureRepository.IsFeatureEnabled(FeatureCode.EnablePreClearance, companyId).Enabled;

            var result = new GetPreclearanceRequestsForStockOptionsPptResponse();

            if (featureEnabled)
            {
                var data = _preclearanceRepository.GetEquityHolderPreclearanceRequestsForStockOptions(companyId, equityHolderId);
                result.Requests = data;
            }
            else
            {
                result.ErrorMessage = PreclearanceFeatureNotAvailable;
            }

            HttpResponseMessage response = Request.CreateResponse(result);
            return response;
        }

        /// <summary>
        /// Get Equity Holder Preclearance Requests for Shares
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("preclearanceRequestsForShares")]
        [ResponseType(typeof(GetPreclearanceRequestsForSharesPptResponse))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetPreclearanceRequestsForShares()
        {
            int companyId = SessionVars.ProxyCompanyID > 0 ? SessionVars.ProxyCompanyID : SessionVars.CompanyID;
            int equityHolderId = SessionVars.ProxyEquityHolderID > 0 ? SessionVars.ProxyEquityHolderID : SessionVars.EquityHolderID;

            var featureEnabled = _featureRepository.IsFeatureEnabled(FeatureCode.EnablePreClearance, companyId).Enabled;

            var result = new GetPreclearanceRequestsForSharesPptResponse();

            if (featureEnabled)
            {
                var data = _preclearanceRepository.GetEquityHolderPreclearanceRequestsForShares(companyId, equityHolderId);
                result.Requests = data;
            }
            else
            {
                result.ErrorMessage = PreclearanceFeatureNotAvailable;
            }

            HttpResponseMessage response = Request.CreateResponse(result);
            return response;
        }

        /// <summary>
        /// Get Equity Holder Preclearance Request Attestation Message
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("preclearanceRequestAttestationMessage")]
        [ResponseType(typeof(GetPreclearanceRequestsForSharesPptResponse))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetPreclearanceRequestAttestationMessage()
        {
            int companyId = SessionVars.ProxyCompanyID > 0 ? SessionVars.ProxyCompanyID : SessionVars.CompanyID;
            var featureEnabled = _featureRepository.IsFeatureEnabled(FeatureCode.EnablePreClearance, companyId).Enabled;

            var result = new GetPreclearanceRequestAttestationMessagePptResponse();

            if (featureEnabled)
            {
                var msg = _preclearanceRepository.GetPreclearanceRequestAttestationMessage(companyId);
                result.AttestationMessage = msg;
            }
            else
            {
                result.ErrorMessage = PreclearanceFeatureNotAvailable;
            }

            HttpResponseMessage response = Request.CreateResponse(result);
            return response;
        }

        /// <summary>
        /// Get Preclearance Requests by Grant Id
        /// </summary>
        /// <param name="grantId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("preclearanceRequestsByGrantId/{grantId}")]
        public async Task<HttpResponseMessage> GetPreclearanceRequestsByGrantId(int grantId)
        {
            int companyId = SessionVars.ProxyCompanyID > 0 ? SessionVars.ProxyCompanyID : SessionVars.CompanyID;
            int equityHolderId = SessionVars.ProxyEquityHolderID > 0 ? SessionVars.ProxyEquityHolderID : SessionVars.EquityHolderID;

            var featureEnabled = _preclearanceRepository.PreclearanceFeatureEnabledForParticipant(companyId, equityHolderId);

            var result = new GetPreclearanceRequestsByGrantIdResponse();

            if (featureEnabled)
            {
                result.PreclearanceRequests = await _preclearanceRepository.GetPreclearanceRequestsByGrantIdAsync(grantId, equityHolderId, companyId);
            }
            else
            {
                result.ErrorMessage = PreclearanceFeatureNotAvailable;
            }

            HttpResponseMessage response = Request.CreateResponse(result);
            return response;
        }

        /// <summary>
        /// Calculate remaining shares for UTX exercise
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("preclearanceRequestsCalculateRemaining")]
        [Transaction(Web = true)]
        public async Task<HttpResponseMessage> PreclearanceRequestsCalculateRemaining(PreclearanceRequestsCalculateRemaining model)
        {
            int companyId = SessionVars.ProxyCompanyID > 0 ? SessionVars.ProxyCompanyID : SessionVars.CompanyID;
            int equityHolderId = SessionVars.ProxyEquityHolderID > 0 ? SessionVars.ProxyEquityHolderID : SessionVars.EquityHolderID;

            var featureEnabled = _preclearanceRepository.PreclearanceFeatureEnabledForParticipant(companyId, equityHolderId);

            ISaveResult result;

            if (featureEnabled)
            {
                result = await _preclearanceRepository.PreclearanceRequestsCalculateRemaining(model, equityHolderId, companyId);
            }
            else
            {
                result = new SaveResult
                {
                    Errors = new List<string> { PreclearanceFeatureNotAvailable }
                };
            }

            return Request.CreateResponse(result);
        }

        #endregion

        #region Document Management
        /// <summary>
        /// Release envelope from excercise agreement package for the provided exercise id
        /// </summary>
        /// <param name="exerciseId"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("releaseEnvelopeForExercise/{exerciseId}")]
        [Transaction(Web = true)]
        public async Task<HttpResponseMessage> ReleaseEnvelopeForExercise(int exerciseId)
        {
            ISaveResult saveResult = await _documentManagementService.ReleaseEnvelopeForExercise(SessionVars.CompanyID, SessionVars.UserID, SessionVars.RoleID, exerciseId);
            return Request.CreateResponse(saveResult);
        }

        /// <summary>
        ///  update envelope recipient status 
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("updateenveloperecipientstatus")]
        [Transaction(Web = true)]
        public HttpResponseMessage UpdateEnvelopeRecipientStatus(EnvelopeRecipientStatusDTO dto)
        {
            var status = 
                dto.SigningResult == SigningResult.decline ? DTO.Documents.Enums.RecipientStatus.Declined :
                (dto.SigningResult == SigningResult.error ? DTO.Documents.Enums.RecipientStatus.Error :
                (dto.SigningResult == SigningResult.success ? DTO.Documents.Enums.RecipientStatus.Completed :
                (dto.SigningResult == SigningResult.viewed ? DTO.Documents.Enums.RecipientStatus.Viewed :
                (DTO.Documents.Enums.RecipientStatus?)null)));
            ISaveResult saveResult = status.HasValue
                ? _documentManagementService.ProcessEnvelopeRecipientStatus(SessionVars.CompanyID, dto.EnvelopeRecipientId, dto.EquityHolderId, status.Value, SessionVars.UserID, SessionVars.RoleID)
                : new SaveResult();
            return Request.CreateResponse(saveResult);
        }

        /// <summary>
        /// Get content of given package document, merged document without signing tags 
        /// </summary>
        /// <param name="documentPackageDocumentId"></param>
        /// <param name="recipientLinkType"></param>
        /// <param name="entityId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("packages/document/{documentPackageDocumentId:int}")]
        [Transaction(Web = true)]
        public HttpResponseMessage GetMergedPackageDocument(int documentPackageDocumentId, RecipientLinkType recipientLinkType, int entityId)
        {
            var document = _documentManagementService.GetDocumentPackageDocumentContent(documentPackageDocumentId, SessionVars.CompanyID, recipientLinkType, entityId);

            if (document == null)
            {
                return new HttpResponseMessage(HttpStatusCode.NotFound);
            }

            var response = new HttpResponseMessage(HttpStatusCode.OK);
            response.Content = new ByteArrayContent(document.Data);
            response.Content.Headers.ContentType = new MediaTypeHeaderValue(document.ContentType);
            response.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment")
            {
                FileNameStar = document.FileName,
            };
            return response;
        }

        /// <summary>
        /// Void list of envelopes for a package.
        /// </summary>
        /// <param name="voidDto"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("voidEnvelopes")]
        [ResponseType(typeof(MetaData<ISaveResult>))]
        [Transaction(Web = true)]
        public HttpResponseMessage VoidEnvelopes(VoidPackageEnvelopesDTO voidDto)
        {
            ISaveResult saveResult = _documentManagementService.VoidEnvelopes(voidDto.packageId, voidDto.EnvelopeIds, voidDto.UserMessage, SessionVars.CompanyID, SessionVars.UserID);
            return Request.CreateResponseMessage(saveResult);
        }
        #endregion
    }
}

