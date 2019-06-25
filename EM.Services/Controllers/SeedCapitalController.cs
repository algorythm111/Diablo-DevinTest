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
using EM.BusinessLogic.Interfaces.Validation;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Transactions;
using EM.BusinessLogic.Transactions.Enums;
using EM.DTO;
using EM.DTO.Common;
using EM.DTO.Securities;
using EM.DTO.Transactions;
using EM.Entities.Repositories.Infrastructure;
using EM.Entities.Results;
using EM.Services.Helpers;
using Newtonsoft.Json;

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
        private readonly ISeedCapitalRepository           _seedCapitalRepository;
        private readonly ITransactionRepository           _transactionRepository;
        private readonly ITransactionValidationRepository _transactionValidationRepository;

        /// <summary>
        /// Intializes a new instance of the <see cref="SeedCapitalController"/> class.
        /// </summary>
        /// <param name="seedCapitalRepository">An implementation of the <see cref="ISeedCapitalRepository"/>
        /// interface used to query and create seed capital records.</param>
        /// <param name="transactionRepository">An implementation of the <see cref="ITransactionRepository"/>
        /// interface used to query and create security transactions.</param>
        /// <param name="transactionValidationRepository">An implementation of the
        /// <see cref="ITransactionValidationRepository"/> interface used to validate security transactions.</param>
        /// <inheritdoc/>
        public SeedCapitalController(ISeedCapitalRepository seedCapitalRepository,
            ITransactionRepository transactionRepository,
            ITransactionValidationRepository transactionValidationRepository)
        {
            _seedCapitalRepository = seedCapitalRepository;
            _transactionRepository = transactionRepository;
            _transactionValidationRepository = transactionValidationRepository;
        }

        /// <summary>
        /// Activates a pending seed capital issuance
        /// </summary>
        /// <param name="id"></param>
        /// <returns>ISaveResult</returns>
        [HttpPut]
        [Route("transactions/{id:int}/activate")]
        [ResponseType(typeof(ISaveResult))]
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
        public async Task<IHttpActionResult> CalculateAccruedInterest(int id, DateTime asOfDate,
            CancellationToken token)
        {
            var issuance = _transactionRepository.GetSeedCapitalSecurityTransaction(SessionVars.CompanyID,
                id);

            if (issuance == null) {
                return NotFound();
            }

            var security = await _seedCapitalRepository.GetSeedCapitalAsync(Convert.ToInt32(issuance.SeedCapitalId),
                SessionVars.CompanyID, token);

            if (!issuance.InterestStartDate.HasValue) {
                return BadRequest("Unable to calculate interest accrued for Seed Capital issuance " +
                                  $"ID '{id}'; the Seed Capital issuance interest start date is not set");
            }

            try {
                var interest = ConversionCalculator.CalculateInterestAccruedToDate(issuance, security, asOfDate);

                return Ok(new {Id = id, Interest = interest});
            } catch (ArgumentException exception) {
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
        public async Task<IHttpActionResult> CreateSeedCapital(SeedCapitalDto model, CancellationToken token)
        {
            var security = Mapper.Map<SeedCapital>(model);
            security.CompanyId = SessionVars.CompanyID;
            var result = await security.SaveAsync(_seedCapitalRepository, SessionVars.UserID, SessionVars.RoleID,
                SessionVars.EquityHolderID, token);

            if (result.Successful) {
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
        public async Task<IHttpActionResult> CreateSeedCapitalConversions(SeedCapitalConversionDto[] models,
            CancellationToken token)
        {
            if (!models.Any()) {
                return BadRequest("The request contained no transaction data to convert");
            }

            ISaveResult metaResult = new SaveResult();

            foreach (var model in models) {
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

            if (metaResult.Successful) {
                return Ok(metaResult);
            }

            return ResponseMessage(Request.CreateResponse(HttpStatusCode.BadRequest, metaResult));
        }

        /// <summary>
        /// Create one or more seed capital issuance transactions.
        /// </summary>
        /// <param name="models">An array of one or more <see cref="SeedCapitalSecurityTransactionDTO"/> instances
        /// containing the data used to create the new issance transaction resource.</param>
        /// <param name="token">A <see cref="CancellationToken"/> to observe for cancellation notifications
        /// from the client.</param>
        /// <returns>A <see cref="Task"/> representing the asynchronous create operation.</returns>
        /// <response code="200">OK; Transaction created successfully.</response>
        /// <response code="400">Bad Request; The body contained invalid data.</response>
        [HttpPost]
        [Route("transactions")]
        [ResponseType(typeof(ISaveResult))]
        public async Task<IHttpActionResult> CreateSeedCapitalTransactions(SeedCapitalSecurityTransactionDTO[] models,
            CancellationToken token)
        {
            if (models == null || !models.Any()) {
                return BadRequest("Request body contained no issuance transaction data");
            }

            ISaveResult metaResult = new SaveResult();

            await Task.Run(() => {
                               foreach (var model in models) {
                                   var transaction = Mapper.Map<SeedCapitalSecurityTransaction>(model);

                                   var result = transaction.Save(_transactionRepository, SessionVars.CompanyID,
                                       SessionVars.UserID, SessionVars.RoleID, _transactionValidationRepository);

                                   metaResult.CreatedIds.AddRange(result.CreatedIds);
                                   metaResult.RecordsChanged += result.RecordsChanged;

                                   metaResult.Errors = metaResult.Errors.Union(result.Errors).ToList();
                                   metaResult.Messages = metaResult.Messages.Union(result.Messages).ToList();
                                   metaResult.Warnings = metaResult.Warnings.Union(result.Warnings).ToList();
                               }
                           }, token);

            if (metaResult.Successful) {
                return Ok(metaResult);
            }

            return ResponseMessage(Request.CreateResponse(HttpStatusCode.BadRequest, metaResult));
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
        public async Task<IHttpActionResult> DeleteSeedCapitalConversions([FromUri] int[] ids, CancellationToken token)
        {
            if (ids == null || !ids.Any()) {
                return BadRequest("Request body contains no converted transactions to reverse");
            }

            ISaveResult metaResult = new SaveResult();

            foreach (var id in ids) {
                var result = await _seedCapitalRepository.ReverseSeedCapitalConversionAsync(id,
                    SessionVars.CompanyID, token);

                metaResult.CreatedIds.AddRange(result.CreatedIds);
                metaResult.RecordsChanged += result.RecordsChanged;

                metaResult.Errors = metaResult.Errors.Union(result.Errors).ToList();
                metaResult.Messages = metaResult.Messages.Union(result.Messages).ToList();
                metaResult.Warnings = metaResult.Warnings.Union(result.Warnings).ToList();
            }

            if (metaResult.Successful) {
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
        public async Task<HttpResponseMessage> DeleteSeedCapitalSecurityTransaction(int id, CancellationToken token)
        {
            ISaveResult result;
            var         transaction = _transactionRepository.GetSeedCapitalSecurityTransaction(SessionVars.CompanyID, id);

            if (transaction.Status == SeedCapitalSecurityIssueStatus.Converted) {
                var conversionResult = await _seedCapitalRepository.ReverseSeedCapitalConversionAsync(id,
                    SessionVars.CompanyID, token);
                if (conversionResult.Successful) {
                    result = _transactionRepository.DeleteSeedCapitalSecurityTransaction(SessionVars.CompanyID, id,
                        SessionVars.UserID);
                } else {
                    return Request.CreateResponseMessage(conversionResult);
                }
            } else {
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
        public async Task<IHttpActionResult> GetSeedCapital(int id, CancellationToken token)
        {
            var security = await _seedCapitalRepository.GetSeedCapitalAsync(id,
                SessionVars.CompanyID, token);

            if (security == null) {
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
        public async Task<IHttpActionResult> GetSeedCapitalConversion(int id, CancellationToken token)
        {
            SeedCapitalConversion conversion = await _seedCapitalRepository.GetSeedCapitalConversionAsync(id,
                SessionVars.CompanyID, token);

            if (conversion == null) {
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
        public async Task<IHttpActionResult> GetSeedCapitalList(CancellationToken token)
        {
            var list   = await _seedCapitalRepository.GetSeedCapitalAsync(SessionVars.CompanyID, token);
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
        public async Task<IHttpActionResult> GetSeedCapitalOptions(CancellationToken token)
        {
            var options = await _seedCapitalRepository.GetSeedCapitalOptionsAsync(SessionVars.CompanyID, token);
            var model   = Mapper.Map<SeedCapitalOptionsDto>(options);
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
        public HttpResponseMessage GetSeedCapitalSecurityTransaction(int id)
        {
            var bo  = _transactionRepository.GetSeedCapitalSecurityTransaction(SessionVars.CompanyID, id);
            var dto = Mapper.Map<SeedCapitalSecurityTransactionDTO>(bo);
            return Request.CreateResponseMessage(dto);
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
        /// <returns></returns>
        [HttpGet]
        [Route("transactions")]
        [ResponseType(typeof(MetaData<List<SeedCapitalSecurityTransactionDTO>>))]
        public async Task<IHttpActionResult> GetSeedCapitalTransactions(int pageSize, int page, DateTime asOfDate,
            string filters = null, string sort = null, CancellationToken token = default(CancellationToken))
        {
            var sortDto = string.IsNullOrWhiteSpace(sort)
                ? new SortDTO()
                : JsonConvert.DeserializeObject<SortDTO>(sort);

            var deserializedFilters = string.IsNullOrWhiteSpace(filters)
                ? new Dictionary<string, List<string>>()
                : JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(filters);

            var list = await Task
                .Run(() =>
                         _transactionRepository.GetSeedCapitalSecurityTransactions(SessionVars.CompanyID,
                             pageSize, page, deserializedFilters, sortDto.SortColumn, sortDto.SortDescending),
                    token);

            var models = Mapper.Map<List<SeedCapitalSecurityTransactionDTO>>(list);
            return Ok(models);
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
        /// Updates an existing security issue
        /// </summary>
        /// <returns>ISaveResult</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [Route("transactions/{id:int}")]
        [ResponseType(typeof(ISaveResult))]
        public HttpResponseMessage UpdateSeedCapitalSecurityTransactions(int id,
            SeedCapitalSecurityTransactionDTO seedCapitalSecurityTransaction)
        {
            seedCapitalSecurityTransaction.Id = id;
            var bo = Mapper.Map<SeedCapitalSecurityTransaction>(seedCapitalSecurityTransaction);
            var result = bo.Save(_transactionRepository, SessionVars.CompanyID, SessionVars.RoleID,
                SessionVars.UserID, _transactionValidationRepository);
            return !result.Successful
                ? Request.CreateResponse(HttpStatusCode.BadRequest, result)
                : Request.CreateResponse(result);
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
        public HttpResponseMessage ResetSeedCapitalIssuanceStatus(int id)
        {
            ISaveResult result = _seedCapitalRepository.ResetSeedCapitalStatus(SessionVars.CompanyID, SessionVars.UserID, id);
            HttpResponseMessage response = Request.CreateResponse(result);
            return response;
        }
    }
}