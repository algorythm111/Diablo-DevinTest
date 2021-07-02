using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Description;
using AutoMapper;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Services;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Transactions.Enums;
using EM.BusinessLogic.Transactions.SeedCapital;
using EM.DTO;
using EM.DTO.Common;
using EM.DTO.Securities;
using EM.DTO.Transactions;
using EM.Entities.Results;
using EM.Entities.Securities;
using EM.Services.Helpers;
using Newtonsoft.Json;
using NewRelic.Api.Agent;
using EM.Services.Attributes;
using EM.BusinessLogic.Enums;
using EM.Utilities.Extensions;

namespace EM.Services.Controllers
{
    /// <summary>
    /// Controller class exposes Seed Capital related resources.
    /// </summary>
    /// <inheritdoc cref="BaseController"/>
    /// <seealso cref="BaseController"/>
    [RoutePrefix("seedcapital")]
    public class SeedCapitalController : BaseController
    {
        private readonly ICompanyRepository companyRepository;
        private readonly ISeedCapitalCalculatorService _calculatorService;
        private readonly ISeedCapitalPaymentsRepository _paymentsRepository;
        private readonly ISeedCapitalRepository _seedCapitalRepository;
        private readonly ISeedCapitalTransactionRepository _seedCapitalTransactionRepository;
        private readonly ITransactionRepository _transactionRepository;
        private readonly IUserRepository userRepository;

        /// <summary>
        /// Intializes a new instance of the <see cref="SeedCapitalController"/> class.
        /// </summary>
        /// <param name="companyRepositry">An implementation of the <see cref="ISeedCapitalRepository"/>
        /// <param name="seedCapitalRepository">An implementation of the <see cref="ISeedCapitalRepository"/>
        /// interface used to query and create seed capital records.</param>
        /// <param name="transactionRepository">An implementation of the <see cref="ITransactionRepository"/>
        /// interface used to query and create security transactions.</param>
        /// <param name="seedCapitalTransactionRepository"></param>
        /// <param name="calculatorService"></param>
        /// <param name="paymentsRepository"></param>
        /// <param name="userRepository"></param>
        /// <inheritdoc/>
        public SeedCapitalController(
            ICompanyRepository companyRepositry,
            ISeedCapitalCalculatorService calculatorService,
            ISeedCapitalPaymentsRepository paymentsRepository,
            ISeedCapitalRepository seedCapitalRepository,
            ISeedCapitalTransactionRepository seedCapitalTransactionRepository,
            ITransactionRepository transactionRepository,
            IUserRepository userRepository)
        {
            this.companyRepository = companyRepositry;
            this.userRepository = userRepository;
            _calculatorService = calculatorService;
            _paymentsRepository = paymentsRepository;
            _seedCapitalRepository = seedCapitalRepository;
            _seedCapitalTransactionRepository = seedCapitalTransactionRepository;
            _transactionRepository = transactionRepository;
        }

        /// <summary>
        /// Activates a pending seed capital issuance
        /// </summary>
        /// <param name="id"></param>
        /// <returns>ISaveResult</returns>
        [HttpPut]
        [Route("transactions/{id:int}/activate")]
        [ResponseType(typeof(ISaveResult))]
        [Transaction(Web = true)]
        public HttpResponseMessage ActivateSeedCapitalIssuance(int id)
        {
            var result = _transactionRepository.ActivatePendingSeedCapitalIssuance(id, SessionVars.CompanyID,
                SessionVars.UserID, SessionVars.RoleID);
            return Request.CreateResponse(result);
        }

        /// <summary>
        /// Calculates the accrused interest rate up to the specified date for a Seed Capital Issuance/Transaction.
        /// </summary>
        /// <param name="id">An <see cref="int"/> value representing the unique ID of the seed capital transaction
        /// to calculate accrued interest for.</param>
        /// <param name="asOfDate">A <see cref="DateTime"/> value representing the date to calculate the accrued
        /// interest to.</param>
        /// <param name="token">A <see cref="CancellationToken"/> to observe for cancellation notifications
        /// from the client.</param>
        /// <returns>A <see cref="Task"/> representing the asynchronous create operation.</returns>
        /// <response code="200">OK</response>
        /// <response code="400">The request body contained invalid data.</response>
        /// <response code="404">The Seed Capital transaction with ID <paramref name="id"/> could not be found.</response>
        [HttpGet]
        [Route("transactions/calculate/interest/{id:int}")]
        [ResponseType(typeof(decimal))]
        [Transaction(Web = true)]
        public async Task<IHttpActionResult> CalculateAccruedInterest(int id, DateTime asOfDate,
            CancellationToken token)
        {
            var issuance = await _seedCapitalTransactionRepository.Get(id, SessionVars.CompanyID, token);

            if (issuance == null)
            {
                return NotFound();
            }

            if (!issuance.InterestStartDate.HasValue)
            {
                return BadRequest("Unable to calculate interest accrued for Seed Capital issuance " +
                                  $"ID '{id}'; the Seed Capital issuance interest start date is not set");
            }

            try
            {
                var interest = _calculatorService.CalculateInterestAccruedToDate(issuance, asOfDate);

                return Ok(new { Id = id, Interest = interest });
            }
            catch (ArgumentException exception)
            {
                return BadRequest(exception.Message);
            }
        }

        /// <summary>
        /// Creates a seed capital entity from the specified model.
        /// </summary>
        /// <param name="model">An instance of <see cref="SeedCapitalDto"/> model type used
        /// to create the new seed capital entity.</param>
        /// <param name="token">A <see cref="CancellationToken"/> to observe for cancellation notifications
        /// from the client. This value will be provided by the ASP.NET pipeline automatically.</param>
        /// <returns>A <see cref="Task"/> representing the asynchronous create operation.</returns>
        /// <response code="200">OK</response>
        /// <response code="400">The request body contained invalid data.</response>
        [HttpPost]
        [Route("detail")]
        [ResponseType(typeof(ISaveResult))]
        [SkipURLCheck]
        [Transaction(Web = true)]
        public async Task<IHttpActionResult> CreateSeedCapital(SeedCapitalDto model, CancellationToken token)
        {
            if (SessionVars.SecurityLevel == 1 && (SessionVars.RoleID != (int)RoleEnum.Stock_Option_Admin || !model.IsProposed))
            {
                return ResponseMessage(Request.CreateResponse(HttpStatusCode.Forbidden, "Not authorized"));
            }
            var security = Mapper.Map<SeedCapital>(model);
            security.CompanyId = SessionVars.CompanyID;
            var result = await security.SaveAsync(_seedCapitalRepository, SessionVars.UserID, SessionVars.RoleID,
                SessionVars.EquityHolderID, token);

            if (result.Successful)
            {
                return Ok(result);
            }

            return ResponseMessage(Request.CreateResponse(HttpStatusCode.BadRequest, result));
        }

        /// <summary>
        /// Handles HTTP POST requests to create one or more new seed capital conversion entities.
        /// </summary>
        /// <param name="models">A collection of <see cref="SeedCapitalConversionDto"/> instances containing the
        /// data representing one or more issuances to convert.</param>
        /// <param name="token">A <see cref="CancellationToken"/> to observe for cancellation notifications
        /// from the client. This value will be provided by the ASP.NET pipeline automatically.</param>
        /// <returns>A <see cref="Task"/> representing the asynchronous create operation.</returns>
        /// <response code="200">OK</response>
        /// <response code="400">The request body contained invalid data.</response>
        [HttpPost]
        [Route("conversions")]
        [ResponseType(typeof(ISaveResult))]
        [Transaction(Web = true)]
        public async Task<IHttpActionResult> CreateSeedCapitalConversions(SeedCapitalConversionDto[] models,
            CancellationToken token)
        {
            if (!models.Any())
            {
                return BadRequest("The request contained no transaction data to convert");
            }

            ISaveResult metaResult = new SaveResult();

            foreach (var model in models)
            {
                var conversion = Mapper.Map<SeedCapitalConversion>(model);
                conversion.CompanyId = SessionVars.CompanyID;

                var result = await conversion.SaveAsync(_seedCapitalRepository, SessionVars.UserID,
                    SessionVars.RoleID, SessionVars.CompanyID, token);

                metaResult.CreatedIds.AddRange(result.CreatedIds);
                metaResult.RecordsChanged += result.RecordsChanged;

                metaResult.Errors = metaResult.Errors.Union(result.Errors).ToList();
                metaResult.Messages = metaResult.Messages.Union(result.Messages).ToList();
                metaResult.Warnings = metaResult.Warnings.Union(result.Warnings).ToList();
            }

            if (metaResult.Successful)
            {
                return Ok(metaResult);
            }

            return ResponseMessage(Request.CreateResponse(HttpStatusCode.BadRequest, metaResult));
        }

        /// <summary>
        /// Creates payment entities for one or more Seed Capital issuances.
        /// </summary>
        /// <param name="payments">A <see cref="NewSeedCapitalPaymentsDto"/> instance containing
        /// data required to create payment entities.</param>
        /// <param name="token">A <see cref="CancellationToken"/> to observe for cancellation
        /// notifications from the client.</param>
        /// <returns>A <see cref="Task"/> representing the asynchronous create operation.</returns>
        /// <response code="200">OK; payments created successfully.</response>
        /// <response code="400">Bad Request; The body contained no or otherwise invalid data.</response>
        [HttpPost]
        [Route("payments")]
        [ResponseType(typeof(ISaveResult))]
        [Transaction(Web = true)]
        public async Task<IHttpActionResult> CreateSeedCapitalPayments(NewSeedCapitalPaymentsDto payments,
            CancellationToken token)
        {
            if (payments == null || !payments.IssuanceIds.Any())
            {
                return BadRequest("Request body contained no issuance IDs to create payments for");
            }

            payments.CompanyId = SessionVars.CompanyID;
            var paymentsObject = Mapper.Map<NewSeedCapitalPaymentsDto, NewSeedCapitalPayments>(payments);
            var result = await paymentsObject.SaveAsync(_paymentsRepository, SessionVars.RoleID, SessionVars.UserID, token);

            if (result.Successful)
            {
                return Ok(result);
            }

            return ResponseMessage(Request.CreateResponse(HttpStatusCode.BadRequest, result));
        }

        /// <summary>
        /// Create one or more seed capital issuance transactions.
        /// </summary>
        /// <param name="models">An array of one or more <see cref="SeedCapitalIssuanceDto"/> instances
        /// containing the data used to create the new issance transaction resource.</param>
        /// <param name="token">A <see cref="CancellationToken"/> to observe for cancellation notifications
        /// from the client.</param>
        /// <returns>A <see cref="Task"/> representing the asynchronous create operation.</returns>
        /// <response code="200">OK; Transaction created successfully.</response>
        /// <response code="400">Bad Request; The body contained invalid data.</response>
        [HttpPost]
        [Route("transactions")]
        [ResponseType(typeof(ISaveResult))]
        [Transaction(Web = true)]
        public async Task<IHttpActionResult> CreateSeedCapitalTransactions(SeedCapitalIssuanceDto[] models,
            CancellationToken token)
        {
            if (models == null || !models.Any())
            {
                return BadRequest("Request body contained no issuance transaction data");
            }

            ISaveResult metaResult = new SaveResult();

            foreach (var model in models)
            {
                var issuance = Mapper.Map<SeedCapitalIssuance>(model);
                issuance.CompanyId = SessionVars.CompanyID;

                var result = await issuance.SaveAsync(_seedCapitalTransactionRepository, SessionVars.UserID,
                    SessionVars.RoleID, token);

                metaResult.CreatedIds.AddRange(result.CreatedIds);
                metaResult.RecordsChanged += result.RecordsChanged;

                metaResult.Errors = metaResult.Errors.Union(result.Errors).ToList();
                metaResult.Messages = metaResult.Messages.Union(result.Messages).ToList();
                metaResult.Warnings = metaResult.Warnings.Union(result.Warnings ?? Enumerable.Empty<string>()).ToList();
            }

            if (metaResult.Successful)
            {
                return Ok(metaResult);
            }

            return ResponseMessage(Request.CreateResponse(HttpStatusCode.BadRequest, metaResult));
        }

        /// <summary>
        /// Deletes the proposed seed capital security for the supplied ID.
        /// </summary>
        /// <returns>ISaveResult</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpDelete]
        [Route("proposed/{id:int}")]
        [ResponseType(typeof(ISaveResult))]
        [Transaction(Web = true)]
        public async Task<HttpResponseMessage> DeleteProposedSeedCapital(int id)
        {
            ISaveResult result = await _seedCapitalRepository.DeleteProposedSeedCapitalAsync(SessionVars.CompanyID, id);
            var statusCode = result.Successful ? HttpStatusCode.OK : HttpStatusCode.BadRequest;
            return Request.CreateResponse(statusCode, result);
        }

        /// <summary>
        /// Converts the proposed seed capital to production seed capital.
        /// </summary>
        /// <param name="id">Proposed seed capital ID</param>
        /// <param name="token">A <see cref="CancellationToken"/> to observe for cancellation notifications
        /// from the client.</param>
        /// <returns>ISaveResult</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [Route("convert/{id:int}")]
        [ResponseType(typeof(IConvertSeriesResult))]
        [Transaction(Web = true)]
        public async Task<HttpResponseMessage> ConvertProposedSeedCapital(int id, CancellationToken token)
        {
            var result = await _seedCapitalRepository.ConvertProposedSeedCapitalAsync(
                SessionVars.CompanyID,
                id,
                SessionVars.UserID,
                SessionVars.RoleID,
                SessionVars.EquityHolderID,
                token);
            var statusCode = result.Successful ? HttpStatusCode.OK : HttpStatusCode.BadRequest;
            return Request.CreateResponse(statusCode, result);
        }

        /// <summary>
        /// Deletes one or more Seed Capital payment entities.
        /// </summary>
        /// <param name="ids">An array of <see cref="int"/> values containing the IDs of the payment entities
        /// to delete.</param>
        /// <param name="token">A <see cref="CancellationToken"/> to observe for cancellation notifications
        /// from the client.</param>
        /// <returns>A <see cref="Task"/> representing the asynchronous create operation.</returns>
        /// <response code="200">OK; Delete request processed successfully.</response>
        /// <response code="400">Bad Request; The request contained invalid data, was only partially successful
        /// or was otherwise not completed successfully.</response>
        [HttpDelete]
        [Route("payments")]
        [ResponseType(typeof(ISaveResult))]
        [Transaction(Web = true)]
        public async Task<IHttpActionResult> DeletePayments([FromUri] int[] ids, CancellationToken token)
        {
            if (ids == null || !ids.Any())
            {
                return BadRequest("Request does not contain ids of payments to delete");
            }

            var result = await _paymentsRepository.Delete(ids, SessionVars.CompanyID, token);
            if (result.Successful)
            {
                return Ok(result);
            }

            return ResponseMessage(Request.CreateResponse(HttpStatusCode.BadRequest, result));
        }


        /// <summary>
        /// Deletes one or more Seed Capital conversion entities.
        /// </summary>
        /// <param name="ids">An array of <see cref="int"/> values representing the unique identifiers
        /// of the conversions to reverse.</param>
        /// <param name="token">A <see cref="CancellationToken"/> to observe for cancellation notifications
        /// from the client.</param>
        /// <returns>A <see cref="Task"/> representing the asynchronous create operation.</returns>
        [HttpDelete]
        [Route("conversions")]
        [ResponseType(typeof(ISaveResult))]
        [Transaction(Web = true)]
        public async Task<IHttpActionResult> DeleteSeedCapitalConversions([FromUri] int[] ids, CancellationToken token)
        {
            if (ids == null || !ids.Any())
            {
                return BadRequest("Request body contains no converted transactions to reverse");
            }

            ISaveResult metaResult = new SaveResult();

            foreach (var id in ids)
            {
                var result = await _seedCapitalRepository.ReverseSeedCapitalConversionAsync(id,
                    SessionVars.CompanyID, token);

                metaResult.CreatedIds.AddRange(result.CreatedIds);
                metaResult.RecordsChanged += result.RecordsChanged;

                metaResult.Errors = metaResult.Errors.Union(result.Errors).ToList();
                metaResult.Messages = metaResult.Messages.Union(result.Messages).ToList();
                metaResult.Warnings = metaResult.Warnings.Union(result.Warnings).ToList();
            }

            if (metaResult.Successful)
            {
                return Ok(metaResult);
            }

            return ResponseMessage(Request.CreateResponse(HttpStatusCode.BadRequest, metaResult));
        }

        /// <summary>
        /// Deletes the security transaction for the supplied ID
        /// </summary>
        /// <returns>ISaveResult</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpDelete]
        [Route("transactions/{id:int}/delete")]
        [ResponseType(typeof(ISaveResult))]
        [Transaction(Web = true)]
        public async Task<HttpResponseMessage> DeleteSeedCapitalSecurityTransaction(int id, CancellationToken token)
        {
            ISaveResult result;
            var transaction = _transactionRepository.GetSeedCapitalSecurityTransaction(SessionVars.CompanyID, id);

            if (transaction.Status == SeedCapitalSecurityIssueStatus.Converted)
            {
                var conversionResult = await _seedCapitalRepository.ReverseSeedCapitalConversionAsync(id,
                    SessionVars.CompanyID, token);
                if (conversionResult.Successful)
                {
                    result = _transactionRepository.DeleteSeedCapitalSecurityTransaction(SessionVars.CompanyID, id,
                        SessionVars.UserID);
                }
                else
                {
                    return Request.CreateResponseMessage(conversionResult);
                }
            }
            else
            {
                result = _transactionRepository.DeleteSeedCapitalSecurityTransaction(SessionVars.CompanyID, id,
                    SessionVars.UserID);
            }

            return Request.CreateResponseMessage(result);
        }

        /// <summary>
        /// Gets a seed capital resource with the specified ID.
        /// </summary>
        /// <param name="id">An <see cref="int"/> value of the seed capital resource to retrieve.</param>
        /// <param name="token">A <see cref="CancellationToken"/> to observe for cancellation notifications
        /// from the client. This value will be provided by the ASP.NET pipeline automatically.</param>
        /// <returns>A <see cref="Task"/> representing the asynchronous get operation.</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        /// <response code="404">A seed capital resource with the specified unique ID could not be found.</response>
        [HttpGet]
        [Route("detail/{id:int}")]
        [ResponseType(typeof(SeedCapitalDto))]
        [Transaction(Web = true)]
        public async Task<IHttpActionResult> GetSeedCapital(int id, CancellationToken token)
        {
            var security = await _seedCapitalRepository.GetSeedCapitalAsync(id,
                SessionVars.CompanyID, token);

            if (security == null)
            {
                return NotFound();
            }

            var model = Mapper.Map<SeedCapitalDto>(security);
            return Ok(model);
        }

        /// <summary>
        /// Gets a seed capital resource with the specified ID.
        /// </summary>
        /// <param name="id">An <see cref="int"/> value of the seed capital resource to retrieve.</param>
        /// <param name="token">A <see cref="CancellationToken"/> to observe for cancellation notifications
        /// from the client. This value will be provided by the ASP.NET pipeline automatically.</param>
        /// <returns>A <see cref="Task"/> representing the asynchronous get operation.</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        /// <response code="404">A seed capital resource with the specified unique ID could not be found.</response>
        [HttpGet]
        [Route("detail/proposed/{id:int}")]
        [ResponseType(typeof(SeedCapitalDto))]
        [Transaction(Web = true)]
        public async Task<IHttpActionResult> GetProposedSeedCapital(int id, CancellationToken token)
        {
            var companyId = SessionVars.CompanyID;
            var userId = SessionVars.UserID;

            if (!companyRepository.IsCapTableAnalyticsEnabled(companyId) || !userRepository.IsCapTableAnalyticsEnabled(userId))
            {
                return Unauthorized();
            }

            var security = await _seedCapitalRepository.GetProposedSeedCapitalAsync(id, companyId, token);

            if (security == null)
            {
                return NotFound();
            }

            var model = Mapper.Map<SeedCapitalDto>(security);
            return Ok(model);
        }

        /// <summary>
        /// Gets a seed capital conversion resource with the specified ID.
        /// </summary>
        /// <param name="id">An <see cref="int"/> value of the seed capital conversion resource to retrieve.</param>
        /// <param name="token">A <see cref="CancellationToken"/> to observe for cancellation notifications
        /// from the client. This value will be provided by the ASP.NET pipeline automatically.</param>
        /// <returns>A <see cref="Task"/> representing the asynchronous get operation.</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        /// <response code="404">A seed capital resource with the specified unique ID could not be found.</response>
        [HttpGet]
        [Route("conversion/{id:int}")]
        [ResponseType(typeof(SeedCapitalConversionDto))]
        [Transaction(Web = true)]
        public async Task<IHttpActionResult> GetSeedCapitalConversion(int id, CancellationToken token)
        {
            SeedCapitalConversion conversion = await _seedCapitalRepository.GetSeedCapitalConversionAsync(id,
                SessionVars.CompanyID, token);

            if (conversion == null)
            {
                conversion = new SeedCapitalConversion();
            }

            SeedCapitalConversionDto model = Mapper.Map<SeedCapitalConversionDto>(conversion);
            return Ok(model);
        }

        /// <summary>
        /// Gets a list of seed capital for the current company.
        /// </summary>
        /// <param name="token">A <see cref="CancellationToken"/> to observe for cancellation notifications
        /// from the client.</param>
        /// <returns>A <see cref="Task"/> representing the asynchronous get operation.</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        [HttpGet]
        [Route("")]
        [ResponseType(typeof(MetaData<List<SeedCapitalDto>>))]
        [Transaction(Web = true)]
        public async Task<IHttpActionResult> GetSeedCapitalList(CancellationToken token)
        {
            var list = await _seedCapitalRepository.GetSeedCapitalAsync(SessionVars.CompanyID, token);
            var models = Mapper.Map<List<SeedCapitalDto>>(list);
            return Ok(models);
        }

        /// <summary>
        /// Gets a list of seed capital for the current company.
        /// </summary>
        /// <param name="token">A <see cref="CancellationToken"/> to observe for cancellation notifications
        /// from the client.</param>
        /// <returns>A <see cref="Task"/> representing the asynchronous get operation.</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        [HttpGet]
        [Route("proposed")]
        [ResponseType(typeof(MetaData<List<SeedCapitalDto>>))]
        [Transaction(Web = true)]
        public async Task<IHttpActionResult> GetProposedSeedCapitalList(CancellationToken token)
        {
            var companyId = SessionVars.CompanyID;
            var userId = SessionVars.UserID;

            if (!companyRepository.IsCapTableAnalyticsEnabled(companyId) || !userRepository.IsCapTableAnalyticsEnabled(userId))
            {
                return Unauthorized();
            }

            var list = await _seedCapitalRepository.GetProposedSeedCapitalAsync(companyId, token);
            var models = Mapper.Map<List<SeedCapitalDto>>(list);
            return Ok(models);
        }

        /// <summary>
        /// Gets a collection of options and static data for use in general Seed Capital related user interface views.
        /// </summary>
        /// <param name="token">A <see cref="CancellationToken"/> to observe for cancellation notifications
        /// from the client.</param>
        /// <returns>A <see cref="Task"/> representing the asynchronous get operation.</returns>
        /// <response code="200">OK</response>
        [HttpGet]
        [Route("options")]
        [ResponseType(typeof(SeedCapitalOptionsDto))]
        [Transaction(Web = true)]
        public async Task<IHttpActionResult> GetSeedCapitalOptions(CancellationToken token)
        {
            var options = await _seedCapitalRepository.GetSeedCapitalOptionsAsync(SessionVars.CompanyID, token);
            var model = Mapper.Map<SeedCapitalOptionsDto>(options);
            return Ok(model);
        }

        /// <summary>
        /// Gets the specified security transaction
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("transactions/{id:int}")]
        [ResponseType(typeof(SeedCapitalSecurityTransactionDTO))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetSeedCapitalSecurityTransaction(int id)
        {
            var bo = _transactionRepository.GetSeedCapitalSecurityTransaction(SessionVars.CompanyID, id);
            var dto = Mapper.Map<SeedCapitalSecurityTransactionDTO>(bo);
            return Request.CreateResponseMessage(dto);
        }

        /// <summary>
        /// Gets a collection of seed capital payment objects for the current company.
        /// </summary>
        /// <param name="sort"></param>
        /// <param name="token">A <see cref="CancellationToken"/> to observe for cancellation notifications
        /// from the client.</param>
        /// <param name="pageSize"></param>
        /// <param name="page"></param>
        /// <param name="filters"></param>
        /// <returns>A <see cref="Task"/> representing the asynchronous get operation.</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("payments")]
        [ResponseType(typeof(List<SeedCapitalPaymentDto>))]
        [Transaction(Web = true)]
        public async Task<IHttpActionResult> GetPayments(int pageSize, int page, string filters = null,
            string sort = null, CancellationToken token = default(CancellationToken))
        {
            var deserializedFilters = string.IsNullOrWhiteSpace(filters)
                ? new Dictionary<string, List<object>>()
                : JsonConvert.DeserializeObject<Dictionary<string, List<object>>>(filters);

            var sortDto = string.IsNullOrWhiteSpace(sort)
                ? new SortDTO { SortColumn = nameof(EMS_SEEDCAPITAL_PAYMENT.PaymentDate), SortDescending = true }
                : JsonConvert.DeserializeObject<SortDTO>(sort);

            var totalPaymentRecords = await _paymentsRepository.Count(SessionVars.CompanyID, token);
            var payments = await _paymentsRepository.Get(SessionVars.CompanyID, pageSize, page, deserializedFilters,
                sortDto.SortColumn, sortDto.SortDescending, token);
            var dtos = Mapper.Map<List<SeedCapitalPaymentDto>>(payments);

            return Ok(dtos, totalPaymentRecords, page, pageSize);
        }

        /// <summary>
        /// Gets the number of payment records associated with issuances for the current company.
        /// </summary>
        /// <param name="token">A <see cref="CancellationToken"/> to observe for cancellation notifications
        /// from the client.</param>
        /// <returns>A <see cref="Task"/> representing the asynchronous get operation.</returns>
        /// <response code="200">OK</response>
        [HttpGet]
        [Route("payments/count")]
        [ResponseType(typeof(int))]
        [Transaction(Web = true)]
        public async Task<IHttpActionResult> GetPaymentsCount(CancellationToken token)
        {
            var count = await _paymentsRepository.Count(SessionVars.CompanyID, token);
            return Ok(count);
        }

        /// <summary>
        /// Gets a Seed Capital Issuance entity with the specified ID.
        /// </summary>
        /// <param name="id">An <see cref="int"/> value representing the unique ID of the issuance entity
        /// to retrieve.</param>
        /// <param name="token">A <see cref="CancellationToken"/> to observe for cancellation notifications
        /// from the client.</param>
        /// <returns>A <see cref="Task"/> representing the asynchronous get operation.</returns>
        /// <response code="200">OK</response>
        /// <response code="404">The Seed Capital transaction with ID <paramref name="id"/> could not be found.</response>
        [HttpGet]
        [Route("transactions/details/{id:int}")]
        [ResponseType(typeof(SeedCapitalIssuanceDto))]
        [Transaction(Web = true)]
        public async Task<IHttpActionResult> GetIssuance([FromUri] int id, CancellationToken token)
        {
            var issuance = await _seedCapitalTransactionRepository.Get(id, SessionVars.CompanyID, token);

            if (issuance == null)
            {
                return NotFound();
            }

            var dto = Mapper.Map<SeedCapitalIssuanceDto>(issuance);
            return Ok(dto);
        }

        // TODO replace GetSeedCapitalTransactionsAndOptions with GetSeedCapitalTransactions
        // TODO action methods used by list pages should return a MetaData<T> result, not a list of results; adjust client JavaScript as required
        // TODO Update route in angularjs gateways
        // TODO Remove unused paramters (asOfDate)
        // TODO fix or enable server-side filtering, paginiation and sorting

        /// <summary>
        /// Gets a list of Seed Capital transactions for the current company.
        /// </summary>
        /// <param name="pageSize">The maximum number of results to return.</param>
        /// <param name="page">The page number requested by the client when pagination is used.</param>
        /// <param name="filters">A serialized JSON <see cref="string"/> containing property name and one or more
        /// values that the assoicated properties can equate to reprenting filters to apply to the query.</param>
        /// <param name="sort">A serialied JSON <see cref="string"/> containing information on how the client
        /// wants the result set sorted.</param>
        /// <param name="token">A <see cref="CancellationToken"/> to observe for cancellation notifications
        /// from the client.</param>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("transactions")]
        [ResponseType(typeof(MetaData<List<SeedCapitalIssuanceDto>>))]
        [Transaction(Web = true)]
        public async Task<IHttpActionResult> GetSeedCapitalTransactions(int pageSize, int page,
            string filters = null, string sort = null, CancellationToken token = default(CancellationToken))
        {
            var sortDto = string.IsNullOrWhiteSpace(sort)
                ? new SortDTO()
                : JsonConvert.DeserializeObject<SortDTO>(sort);

            var deserializedFilters = string.IsNullOrWhiteSpace(filters)
                ? new Dictionary<string, List<object>>()
                : JsonConvert.DeserializeObject<Dictionary<string, List<object>>>(filters);

            var issuances = await _seedCapitalTransactionRepository.Get(SessionVars.CompanyID, pageSize,
                page, deserializedFilters, sortDto.SortColumn, sortDto.SortDescending, token);
            var totalRecords = await _seedCapitalTransactionRepository.CountAsync(SessionVars.CompanyID, token);

            if (deserializedFilters.ContainsKey("interestAccruedToDate") && deserializedFilters["interestAccruedToDate"].Count > 0)
            {
                var searchItems = deserializedFilters["interestAccruedToDate"].ToList();
                issuances = issuances.Where(x => searchItems.Contains(string.Format("{0:F2}", x.InterestAccruedToDate))).ToList();
            }

            if (deserializedFilters.ContainsKey("conversion.conversionInterestOverridden") && deserializedFilters["conversion.conversionInterestOverridden"].Count > 0)
            {
                var searchItems = deserializedFilters["conversion.conversionInterestOverridden"];
                var items = searchItems.Select(x => x.ToString().ToUpper().Equals("YES") ? "Y" : "N").ToList();
                issuances = issuances.Where(x => items.Contains((x.Conversion?.ConversionInterestOverridden ?? false) ? "Y" : "N")).ToList();
            }

            if (deserializedFilters.ContainsKey("warrantCoverage") && deserializedFilters["warrantCoverage"].Count > 0)
            {
                var searchItems = deserializedFilters["warrantCoverage"];
                var items = searchItems.Select(x => x.ToString().ToUpper().Equals("NO") ? "N" : "Y").ToList();
                issuances = issuances.Where(x => items.Contains(x.WarrantCoverage ? "Y" : "N")).ToList();
            }

            if (deserializedFilters.ContainsKey("estimatedConversionSharesToDate") && deserializedFilters["estimatedConversionSharesToDate"].Count > 0)
            {
                var searchItems = deserializedFilters["estimatedConversionSharesToDate"].ToList();
                issuances = issuances.Where(x => searchItems.Contains(Math.Floor(x.EstimatedConversionSharesToDate ?? 0).ToString())).ToList();
            }
            if (!deserializedFilters.ContainsKey("dataForAllPages"))
            {
                issuances = issuances.Skip(pageSize * (page - 1))
                    .Take(pageSize).ToList();
            }

            var models = Mapper.Map<List<SeedCapitalIssuanceDto>>(issuances);

            return Ok(models, totalRecords, page, pageSize);
        }


        /// <summary>
        /// Gets a list of Seed Capital transactions for the current company.
        /// </summary>
        /// <param name="pageSize"></param>
        /// <param name="page"></param>
        /// <param name="asOfDate"></param>
        /// <param name="filters"></param>
        /// <param name="sort"></param>
        /// <param name="token"></param>
        /// <param name="options"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("transactionsAndOptions")]
        [ResponseType(typeof(MetaData<List<SeedCapitalSecurityTransactionWithOptionsDTO>>))]
        [Transaction(Web = true)]
        public async Task<IHttpActionResult> GetSeedCapitalTransactionsAndOptions(int pageSize, int page, DateTime asOfDate,
            string filters = null, string sort = null, bool options = true, CancellationToken token = default(CancellationToken))
        {
            var sortDto = string.IsNullOrWhiteSpace(sort)
                ? new SortDTO()
                : JsonConvert.DeserializeObject<SortDTO>(sort);

            var deserializedFilters = string.IsNullOrWhiteSpace(filters)
                ? new Dictionary<string, List<string>>()
                : JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(filters);

            var transactions = await Task
                .Run(() =>
                         _transactionRepository.GetSeedCapitalSecurityTransactionsWithOptions(SessionVars.CompanyID,
                             pageSize, page, deserializedFilters, sortDto.SortColumn, sortDto.SortDescending),
                    token);
            var transactionsModel = Mapper.Map<List<SeedCapitalSecurityTransactionWithOptionsDTO>>(transactions);

            return Ok(transactionsModel);
        }

        /// <summary>
        /// Gets a list of Seed Capital transactions for the current company.
        /// </summary>
        /// <param name="pageSize"></param>
        /// <param name="page"></param>
        /// <param name="grantPackageCode"></param>
        /// <param name="asOfDate"></param>
        /// <param name="filters"></param>
        /// <param name="sort"></param>
        /// <param name="token"></param>
        /// <param name="options"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("transactionsAndOptionsByGrantPackageCode/{grantPackageCode}")]
        [ResponseType(typeof(MetaData<List<SeedCapitalSecurityTransactionWithOptionsDTO>>))]
        [Transaction(Web = true)]
        public async Task<IHttpActionResult> GetSeedCapitalTransactionsAndOptionsByGrantPackageCode(int pageSize, int page, int grantPackageCode, DateTime asOfDate,
            string filters = null, string sort = null, bool options = true, CancellationToken token = default(CancellationToken))
        {
            SortDTO sortDto = string.IsNullOrWhiteSpace(sort)
                ? new SortDTO()
                : JsonConvert.DeserializeObject<SortDTO>(sort);

            Dictionary<string, List<string>> deserializedFilters = string.IsNullOrWhiteSpace(filters)
                ? new Dictionary<string, List<string>>()
                : JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(filters);

            var transactions = await Task
                .Run(() =>
                         _transactionRepository.GetSeedCapitalSecurityTransactionsWithOptionsByGrantPackageCode(SessionVars.CompanyID,
                             pageSize, page, grantPackageCode, deserializedFilters, sortDto.SortColumn, sortDto.SortDescending),
                    token);

            List<SeedCapitalSecurityTransactionWithOptionsDTO> transactionsModel = Mapper.Map<List<SeedCapitalSecurityTransactionWithOptionsDTO>>(transactions);

            return Ok(transactionsModel);
        }

        /// <summary>
        /// Updates an existing Seed Capital security issuance.
        /// </summary>
        /// <param name="model"></param>
        /// <param name="token">A <see cref="CancellationToken"/> to observe for cancellation notifications
        /// from the client.</param>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [Route("transactions")]
        [ResponseType(typeof(ISaveResult))]
        [Transaction(Web = true)]
        public async Task<IHttpActionResult> UpdateSeedCapitalIssuance([FromBody] SeedCapitalIssuanceDto model,
            CancellationToken token)
        {
            var issuance = Mapper.Map<SeedCapitalIssuance>(model);
            var result = await issuance.SaveAsync(_seedCapitalTransactionRepository, SessionVars.UserID,
                SessionVars.RoleID, token);

            if (result.Successful)
            {
                return Ok(result);
            }

            return ResponseMessage(Request.CreateResponse(HttpStatusCode.BadRequest, result));
        }

        /// <summary>
        /// Resets a Seed Capital Issuance's Grant Action Status to Pending
        /// </summary>
        /// <returns>ISaveResult</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [Route("reset/{id:int}")]
        [ResponseType(typeof(ISaveResult))]
        [Transaction(Web = true)]
        public HttpResponseMessage ResetSeedCapitalIssuanceStatus(int id)
        {
            ISaveResult result = _seedCapitalRepository.ResetSeedCapitalStatus(SessionVars.CompanyID, SessionVars.UserID, id);
            HttpResponseMessage response = Request.CreateResponse(result);
            return response;
        }
    }
}