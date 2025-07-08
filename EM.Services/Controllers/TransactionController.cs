using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using System.Web.Http.Description;
using AutoMapper;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Communications;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Validation;
using EM.BusinessLogic.Transactions;
using EM.BusinessLogic.Transactions.Enums;
using EM.BusinessLogic.Transactions.Validation;
using EM.DTO;
using EM.DTO.Common;
using EM.DTO.LongShares;
using EM.DTO.Securities;
using EM.DTO.Transactions;
using EM.Entities.Results;
using EM.Services.Attributes;
using EM.Services.Helpers;
using EM.Services.Security;
using FluentValidation;
using Datadog.Trace.Annotations;
using Newtonsoft.Json;
using NHibernate.Util;
using EM.DTO.Equityholders;
using EM.BusinessLogic.FieldLevelRestriction.Processors;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;
using EM.Entities.Repositories;

namespace EM.Services.Controllers
{
    /// <summary>
    ///
    /// </summary>
    [RoutePrefix("transaction")]
    public class TransactionController : BaseController
    {
        private static readonly Serilog.ILogger Log = Serilog.Log.ForContext<TransactionController>();
        private readonly ITransactionRepository _transactionRepository;
        private readonly ITransactionValidationRepository _transValRepository;
        private readonly IEventRepository _eventRepository;
        private readonly ILongSharesRepository _longsharesRepository;
        private readonly IEquityHolderRepository _eqHolderRepo;
        private readonly IAwardRepository _awardRepository;
        private readonly HttpConfiguration _httpConfiguration;
        private readonly MaskingHelper _maskingHelper;

        /// <summary>
        /// Default ctor that requires dependencies
        /// </summary>
        public TransactionController(
            ITransactionRepository transactionRepository,
            ITransactionValidationRepository transValRepository,
            HttpConfiguration httpConfiguration,
            IEventRepository eventRepository,
            ILongSharesRepository longSharesRepository,
            IEquityHolderRepository equityHolderRepo,
            IAwardRepository awardRepository,
            MaskingHelper maskingHelper)
        {
            _transactionRepository = transactionRepository;
            _transValRepository = transValRepository;
            _eventRepository = eventRepository;
            _longsharesRepository = longSharesRepository;
            _eqHolderRepo = equityHolderRepo;
            _awardRepository = awardRepository;
            _httpConfiguration = httpConfiguration;
            _maskingHelper = maskingHelper;
        }

        #region Exercise

        /// <summary>
        /// This api returns a combined list of exercises and events for the list page.
        /// </summary>
        /// <param name="pageSize">records to return each time</param>
        /// <param name="page">page number</param>
        /// <param name="filters">filters</param>
        /// <param name="sort">sorting column</param>
        /// <returns></returns>
        [HttpGet]
        [Route("exercisesAndEvents")]
        [ResponseType(typeof(MetaData<List<ExerciseAndEventDTO>>))]
        [Trace]
        public HttpResponseMessage GetExercisesAndEvents(int pageSize, int page, [FromUri] string filters = "",
            [FromUri] string sort = "{\"sortColumn\":\"eventDate\",\"sortDescending\":true}")
        {
            var sortDto = !string.IsNullOrWhiteSpace(sort) ? JsonConvert.DeserializeObject<SortDTO>(sort) : new SortDTO();

            var deserializedFilters = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(filters) ??
              new Dictionary<string, List<string>>();

            _transactionRepository.SetRestrictionPredicate(SessionVars.UserID, SessionVars.CompanyID);
            var count = _transactionRepository.GetExerciseCount(SessionVars.CompanyID, deserializedFilters);
            count += _transactionRepository.GetRestrictedStockEventCount(SessionVars.CompanyID, deserializedFilters);
            count += _transactionRepository.GetPiuRepurchaseEventCount(SessionVars.CompanyID, deserializedFilters);

            var transactions = _transactionRepository.GetExerciseAndEvents(SessionVars.CompanyID, pageSize, page,
                deserializedFilters, sortDto?.SortColumn, sortDto?.SortDescending ?? true);
            var dtos = Mapper.Map<List<ExerciseAndEventDTO>>(transactions);

            // Performing Masking

            _maskingHelper.FetchConfiguration(SessionVars.CompanyID, SessionVars.UserID);

            foreach (var equityholder in dtos.Select(x => x.EquityHolder))
            {
                _maskingHelper.Mask<EquityHolderDTO>(equityholder);
                _maskingHelper.Mask<EquityHolderInfoDTO>(equityholder.EquityHolderInfo);
                _maskingHelper.Mask<EquityHolderCompanyInfoDTO>(equityholder.EquityHolderCompanyInfo);
            }
            return Request.CreateResponseMessage(dtos, count);
        }

        /// <summary>
        /// Gets all the exercises for the currently logged in company
        /// </summary>
        /// <param name="pageSize">records per page</param>
        /// <param name="page">page number</param>
        /// <param name="filters"></param>
        /// <param name="sort"></param>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("exercise")]
        [ResponseType(typeof(MetaData<List<OptionExerciseDTO>>))]
        [Trace]
        public HttpResponseMessage GetExercises(int pageSize, int page, [FromUri] string filters = "", [FromUri] string sort = null)
        {
            var sortDto = !string.IsNullOrWhiteSpace(sort) ? JsonConvert.DeserializeObject<SortDTO>(sort) : new SortDTO();

            var deserializedFilters = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(filters) ??
              new Dictionary<string, List<string>>();
            var exercises = _transactionRepository.GetExercises(SessionVars.CompanyID, pageSize, page, deserializedFilters, sortDto?.SortColumn, sortDto?.SortDescending ?? true);
            var count = _transactionRepository.GetExerciseCount(SessionVars.CompanyID, deserializedFilters);
            var dtos = Mapper.Map<List<OptionExerciseDTO>>(exercises);
            return Request.CreateResponseMessage(dtos, count);
        }

        /// <summary>
        /// Submits a new exercise
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPost]
        [Route("exercise")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public HttpResponseMessage SubmitNewExercise(ExerciseSubmissionDTO exerciseSubmission)
        {
            var bo = Mapper.Map<ExerciseSubmission>(exerciseSubmission);
            var result = bo.CreateExercise(_transactionRepository, _transValRepository, _eqHolderRepo, _awardRepository,
                _longsharesRepository, SessionVars.CompanyID, SessionVars.UserID, SessionVars.RoleID);

            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }
            var response = Request.CreateResponse(result);
            return response;
        }


        /// <summary>
        /// Updates an existing exercise
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [Route("exercise/{id:int}")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public HttpResponseMessage SubmitUpdatedExercise(int id, OptionExerciseDTO exerciseDto)
        {
            var bo = Mapper.Map<OptionExercise>(exerciseDto);

            var result = _transactionRepository.UpdateTaxItems(SessionVars.CompanyID, bo);
            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }

            result = bo.Update(_transactionRepository, _transValRepository, SessionVars.CompanyID, SessionVars.UserID, SessionVars.RoleID, false);
            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }
            var response = Request.CreateResponse(result);
            return response;
        }

        /// <summary>
        /// Recalculate and Save and exercise
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [Route("exercise/{id:int}/recalculateandsave")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public HttpResponseMessage RecalculateAndSave(int id, OptionExerciseDTO exerciseDto)
        {
            var bo = Mapper.Map<OptionExercise>(exerciseDto);
            var result = bo.Update(_transactionRepository, _transValRepository, SessionVars.CompanyID, SessionVars.UserID, SessionVars.RoleID, true);
            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }
            var response = Request.CreateResponse(result);
            return response;
        }


        /// <summary>
        /// Submits a new exercise
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("exercise/approval")]
        [ResponseType(typeof(MetaData<List<PendingExerciseApprovalDTO>>))]
        [Trace]
        public HttpResponseMessage GetPendingExerciseApprovals()
        {
            var exercises = _transactionRepository.GetPendingExerciseApprovals(SessionVars.CompanyID);
            var dtos = Mapper.Map<List<PendingExerciseApprovalDTO>>(exercises);
            return Request.CreateResponseMessage(dtos);
        }

        /// <summary>
        /// Updates an existing exercise's approval status
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [Route("exercise/{id:int}/approval")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public HttpResponseMessage UpdateExerciseApproval(int id, [FromBody] bool isApproved)
        {
            var result = _transactionRepository.UpdateExerciseApproval(SessionVars.CompanyID, id, isApproved, SessionVars.UserID, SessionVars.RoleID);
            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }
            var response = Request.CreateResponse(result);
            return response;
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="id"></param>
        /// <param name="statuses"></param>
        /// <returns></returns>
        [HttpPut]
        [Route("exercise/{id:int}/status")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public HttpResponseMessage UpdateExerciseStatus(int id, List<string> statuses)
        {
            if (!statuses.Any())
                return Request.CreateResponse(HttpStatusCode.BadRequest, "Missing status");

            var status = statuses.First();
            var result = _transactionRepository.UpdateExerciseStatus(SessionVars.CompanyID, SessionVars.UserID, id, status);

            return !result.Successful ? Request.CreateResponse(HttpStatusCode.BadRequest, result) : Request.CreateResponse(result);
        }

        /// <summary>
        /// Gets the specified exercise
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("exercise/{id:int}")]
        [ResponseType(typeof(OptionExerciseDTO))]
        [FieldLevelRestrictionFilter(typeof(ITransactionRepository), EquityHolderFilterLevel.Exercise)]
        [Trace]
        public HttpResponseMessage GetExercise(int id)
        {
            var exercises = _transactionRepository.GetExercise(SessionVars.CompanyID, id);
            var dtos = Mapper.Map<OptionExerciseDTO>(exercises);

            _maskingHelper.FetchConfiguration(SessionVars.CompanyID, SessionVars.UserID);
            _maskingHelper.Mask<EquityHolderDTO>(dtos.EquityHolder);
            _maskingHelper.Mask<EquityHolderInfoDTO>(dtos.EquityHolder.EquityHolderInfo);
            _maskingHelper.Mask<EquityHolderCompanyInfoDTO>(dtos.EquityHolder.EquityHolderCompanyInfo);

            return Request.CreateResponseMessage(dtos);
        }

        /// <summary>
        /// Deletes the specified exercise
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpDelete]
        [Route("exercise/{id:int}")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage DeleteExercise(int id)
        {
            var result = _transactionRepository.DeleteExercise(SessionVars.CompanyID, id);
            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }
            var response = Request.CreateResponse(result);
            return response;
        }

        /// <summary>
        /// Creates a new tax item for an exercise
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPost]
        [Route("exercise/{id:int}/tax")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public HttpResponseMessage AddTaxItemToExercise(int id, SimpleNewTaxForEventDTO newTaxDto)
        {
            var result = _transactionRepository.AddTaxItemToExercise(SessionVars.CompanyID, id, SessionVars.UserID,
                newTaxDto.IsRate, newTaxDto.RateOrAmount, newTaxDto.TaxItemPaidAmount, newTaxDto.TaxItemDueAmount, newTaxDto.TaxItemResidualAmount, newTaxDto.TaxItemName, newTaxDto.TaxItemCode);
            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }

            //get exercise
            var dto = _transactionRepository.GetExercise(SessionVars.CompanyID, id);
            var bo = Mapper.Map<OptionExercise>(dto);

            //recalculate
            result = bo.Update(_transactionRepository, _transValRepository, SessionVars.CompanyID, SessionVars.UserID,
                SessionVars.RoleID, true);

            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }
            var response = Request.CreateResponse(result);
            return response;
        }

        /// <summary>
        /// Reloads taxes for an exercise. Returns the refreshed exercise.
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("exercise/{id:int}/tax")]
        [ResponseType(typeof(OptionExerciseDTO))]
        [Trace]
        public HttpResponseMessage ReloadTaxesForExercise(int id)
        {
            var result = _transactionRepository.ReloadTaxesForExercise(SessionVars.CompanyID, id, SessionVars.UserID);
            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }
            var bo = _transactionRepository.GetExercise(SessionVars.CompanyID, id);
            var dto = Mapper.Map<OptionExerciseDTO>(bo);

            //recalculate
            result = bo.Update(_transactionRepository, _transValRepository, SessionVars.CompanyID, SessionVars.UserID,
                SessionVars.RoleID, true);
            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }

            return Request.CreateResponse(dto);
        }

        /// <summary>
        /// Gets the list of security transactions for an exercise
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("exercise/{id:int}/securitytransactions")]
        [ResponseType(typeof(MetaData<List<SecurityTransactionDTO>>))]
        [Trace]
        public HttpResponseMessage GetSecurityTransactionsForExercise(int id)
        {
            var result = _transactionRepository.GetSecurityTransactionsByExercise(SessionVars.CompanyID, id);
            var dtos = Mapper.Map<List<SecurityTransactionDTO>>(result);
            return Request.CreateResponseMessage(dtos);
        }

        /// <summary>
        /// Deletes an added tax item with an exercise
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpDelete]
        [Route("exercise/{id:int}/tax/{seqno:int}")]
        [ResponseType(typeof(OptionExerciseDTO))]
        [Trace]
        public HttpResponseMessage DeleteTaxesForExercise(int id, int seqno)
        {
            var result = _transactionRepository.DeleteTaxItemFromExercise(SessionVars.CompanyID, id, seqno, SessionVars.UserID);
            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }

            //get exercise
            var dto = _transactionRepository.GetExercise(SessionVars.CompanyID, id);
            var bo = Mapper.Map<OptionExercise>(dto);

            //recalculate
            result = bo.Update(_transactionRepository, _transValRepository, SessionVars.CompanyID, SessionVars.UserID,
                SessionVars.RoleID, true);

            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }
            var response = Request.CreateResponse(result);
            return response;
        }

        /// <summary>
        /// Gets the count of excercises in a given status. Refer to Oracle for status codes.
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("exercise/status/count/{status}")]
        [ResponseType(typeof(MetaData<string>))]
        [SkipURLCheck]
        [Trace]
        public HttpResponseMessage GetPendingExcerciseCountByStatus(string status, DateTime? startDate = null, DateTime? endDate = null)
        {
            DateTime searchStart = startDate ?? DateTime.MinValue;
            DateTime searchEnd = endDate ?? DateTime.Now;
            var count = _transactionRepository.GetPendingExerciseByStatusCount(SessionVars.CompanyID, status, searchStart, searchEnd);
            return Request.CreateResponseMessage(count.ToString());
        }

        #endregion Exercise

        #region Orders

        /// <summary>
        /// Gets all the FIX orders for the currently logged in company
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("orders")]
        [ResponseType(typeof(MetaData<List<OrderDTO>>))]
        [Trace]
        public HttpResponseMessage GetOrders()
        {
            var orders = _transactionRepository.GetOrders(SessionVars.CompanyID);
            var dtos = Mapper.Map<List<OrderDTO>>(orders);
            return Request.CreateResponseMessage(dtos);
        }

        /// <summary>
        /// Gets the specified FIX order for the currently logged in company
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("orders/{orderId:int}")]
        [ResponseType(typeof(OrderDTO))]
        [Trace]
        public HttpResponseMessage GetOrder(int orderId)
        {
            var order = _transactionRepository.GetOrder(SessionVars.CompanyID, orderId);
            var dto = Mapper.Map<OrderDTO>(order);
            return Request.CreateResponse(dto);
        }

        #endregion Orders

        #region Security Transactions

        /// <summary>
        /// Gets all the security transactions for the currently logged in company
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("securitytransactions")]
        [ResponseType(typeof(MetaData<List<SecurityTransactionDTO>>))]
        [Trace]
        public HttpResponseMessage GetSecurityTransactions(int pageSize, int page, [FromUri] string filters = "", [FromUri] string sort = "{\"sortColumn\":\"issueDate\",\"sortDescending\":true}")
        {
            var sortDto = !string.IsNullOrWhiteSpace(sort) ? JsonConvert.DeserializeObject<SortDTO>(sort) : new SortDTO();

            var deserializedFilters = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(filters) ??
                          new Dictionary<string, List<string>>();

            _transactionRepository.SetRestrictionPredicate(SessionVars.UserID, SessionVars.CompanyID);
            var bos = _transactionRepository.GetSecurityTransactions(SessionVars.CompanyID, pageSize, page, deserializedFilters, sortDto?.SortColumn, sortDto?.SortDescending ?? false);
            var dtos = Mapper.Map<List<SecurityTransactionDTO>>(bos);
            var count = _transactionRepository.GetSecurityTransactionsCount(SessionVars.CompanyID, deserializedFilters);

            // Perform Masking
            _maskingHelper.FetchConfiguration(SessionVars.CompanyID, SessionVars.UserID);
            foreach (var equityholder in dtos.Select(x => x.RegisteredOwner))
            {
                _maskingHelper.Mask<EquityHolderDTO>(equityholder);
                _maskingHelper.Mask<EquityHolderInfoDTO>(equityholder.EquityHolderInfo);
                _maskingHelper.Mask<EquityHolderCompanyInfoDTO>(equityholder.EquityHolderCompanyInfo);
            }
            return Request.CreateResponseMessage(dtos, count);
        }

        /// <summary>
        /// Gets the specified security transaction
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("securitytransactions/{id:int}")]
        [ResponseType(typeof(SecurityTransactionDTO))]
        [FieldLevelRestrictionFilter(typeof(ITransactionRepository), EquityHolderFilterLevel.SecurityTransaction)]
        [Trace]
        public HttpResponseMessage GetSecurityTransaction(int id)
        {
            var bo = _transactionRepository.GetSecurityTransaction(SessionVars.CompanyID, id);
            var dto = Mapper.Map<SecurityTransactionDTO>(bo);
            _maskingHelper.FetchConfiguration(SessionVars.CompanyID, SessionVars.UserID);
            _maskingHelper.Mask<SecurityTransactionDTO>(dto);
            _maskingHelper.Mask<EquityHolderDTO>(dto.RegisteredOwner);
            _maskingHelper.Mask<EquityHolderInfoDTO>(dto.RegisteredOwner.EquityHolderInfo);
            _maskingHelper.Mask<EquityHolderCompanyInfoDTO>(dto.RegisteredOwner.EquityHolderCompanyInfo);
            _maskingHelper.Mask<AddressDTO>(dto.RegisteredOwner.BusinessAddress);
            return Request.CreateResponseMessage(dto);
        }

        /// <summary>
        /// Creates a new security issue
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPost]
        [Route("securitytransactions")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public HttpResponseMessage CreateSecurityTransactions(SecurityTransactionDTO securityTransaction)
        {
            securityTransaction.Id = 0;
            var equityholder = _eqHolderRepo.FindById(securityTransaction.EquityholderId, SessionVars.CompanyID, DateTime.Now);
            var RegisteredOwner = Mapper.Map<EquityHolderDTO>(equityholder);
            securityTransaction.RegisteredOwner = RegisteredOwner;
            var bo = Mapper.Map<SecurityTransaction>(securityTransaction);
            var result = bo.Save(_transactionRepository, SessionVars.CompanyID, _transValRepository);
            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }
            var response = Request.CreateResponse(result);
            return response;
        }

        /// <summary>
        /// Updates an existing security issue
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [Route("securitytransactions/{id:int}")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public HttpResponseMessage UpdateSecurityTransactions(int id, SecurityTransactionDTO securityTransaction)
        {
            securityTransaction.Id = id;
            var bo = Mapper.Map<SecurityTransaction>(securityTransaction);
            var result = bo.Save(_transactionRepository, SessionVars.CompanyID, _transValRepository);
            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }
            var response = Request.CreateResponse(result);
            return response;
        }


        /// <summary>
        /// Deletes the security transactions for the supplied IDs
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpDelete]
        [Route("securitytransactions")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public HttpResponseMessage DeleteSecurityTransactions([FromUri] List<int> deletionIds)
        {
            var result = _transactionRepository.DeleteSecurityTransactions(SessionVars.CompanyID, deletionIds, SessionVars.UserID);
            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }
            var response = Request.CreateResponse(result);
            return response;
        }

        /// <summary>
        /// Cancels the security transactions for the supplied IDs
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpDelete]
        [Route("securitytransactions/cancel")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public HttpResponseMessage CancelSecurityTransactions([FromUri] List<int> cancelIds, DateTime? cancellationDate)
        {
            var cancelDate = cancellationDate ?? DateTime.Now;
            var result = _transactionRepository.CancelSecurityTransactions(SessionVars.CompanyID, cancelIds, cancelDate);
            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }
            var response = Request.CreateResponse(result);
            return response;
        }

        /// <summary>
        /// Uncancels the security transactions for the supplied IDs
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [Route("securitytransactions/uncancel")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public HttpResponseMessage UncancelSecurityTransactions([FromUri] List<int> uncancelIds)
        {
            var result = _transactionRepository.UncancelSecurityTransactions(SessionVars.CompanyID, uncancelIds);
            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }
            var response = Request.CreateResponse(result);
            return response;
        }

        /// <summary>
        /// Repurchases a security issuance
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPost]
        [Route("securitytransactions/{id}/repurchase")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public HttpResponseMessage RepurchaseSecurityTransaction(int id, [FromBody] RepurchaseDTO repurchase)
        {
            var repurchaseDetails = Mapper.Map<Repurchase>(repurchase);
            repurchaseDetails.OriginalSecurityTransactionId = id;
            var result = repurchaseDetails.ProcessRepurchase(_transactionRepository, SessionVars.CompanyID);
            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }
            var response = Request.CreateResponse(result);
            return response;
        }

        /// <summary>
        /// Transfers a security issuance
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPost]
        [Route("securitytransactions/{id}/transfer")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public HttpResponseMessage TransferSecurityTransaction(int id, [FromBody] List<SecurityTransferDTO> securityTransfers)
        {
            var transferDetails = Mapper.Map<List<SecurityTransfer>>(securityTransfers);
            var masterResult = new SaveResult();

            // validation
            // check if it is an award (disable for now as it was not clear what issue types are not transferrable)
            //if (!_transactionRepository.IsNotAnAward(id))
            //{
            //    masterResult.Errors.Add("Cannot transfer shares for grants.");
            //    return Request.CreateResponse(HttpStatusCode.BadRequest, masterResult);
            //}

            // check if there are enough shares to transfer
            decimal totalShares = 0;
            foreach (var transferDetail in transferDetails)
            {
                var validator = new SecurityTransferValidator(_transactionRepository);
                var validationResult = validator.Validate(transferDetail);
                if (!validationResult.IsValid)
                {
                    var errFac = new ResultErrorFactory();
                    return Request.CreateResponse(HttpStatusCode.BadRequest, errFac.GetErrorResult(validationResult));
                }
                totalShares += transferDetail.SharesTransferred;
            }
            if (!_transactionRepository.HasEnoughSharesIssued(id, totalShares))
            {
                masterResult.Errors.Add("Shares to transfer cannot exceed shares issued.");
                return Request.CreateResponse(HttpStatusCode.BadRequest, masterResult);
            }

            // now do the transfer
            var result = _transactionRepository.TransferSecurityIssue(SessionVars.CompanyID, id, transferDetails, SessionVars.RoleID, SessionVars.UserID);

            masterResult.RecordsChanged = result.RecordsChanged;
            if (masterResult.Errors.Any())
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, masterResult);
            }
            return Request.CreateResponse(masterResult);

        }

        #endregion Security Transactions

        #region RS Events

        /// <summary>
        /// Gets RS events
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("rsevents")]
        [ResponseType(typeof(MetaData<List<RestrictedStockEventDTO>>))]
        [Trace]
        public HttpResponseMessage GetRestrictedAwardEvents(int pageSize, int page, [FromUri] string filters = "", [FromUri] string sort = null)
        {
            var sortDto = !string.IsNullOrWhiteSpace(sort) ? JsonConvert.DeserializeObject<SortDTO>(sort) : new SortDTO();

            var deserializedFilters = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(filters) ??
                                      new Dictionary<string, List<string>>();
            var bos = _transactionRepository.GetRestrictedStockEvents(SessionVars.CompanyID, pageSize, page, deserializedFilters, sortDto?.SortColumn, sortDto?.SortDescending ?? true);
            var count = _transactionRepository.GetRestrictedStockEventCount(SessionVars.CompanyID, deserializedFilters);
            var dto = Mapper.Map<List<RestrictedStockEventDTO>>(bos);
            return Request.CreateResponseMessage(dto, count);
        }

        /// <summary>
        /// Gets the specified RS event
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("rsevents/{id:int}")]
        [ResponseType(typeof(RestrictedStockEventDTO))]
        [FieldLevelRestrictionFilter(typeof(ITransactionRepository), EquityHolderFilterLevel.RsEvents)]
        [Trace]
        public HttpResponseMessage GetRestrictedAwardEvent(int id)
        {
            var bos = _transactionRepository.GetRestrictedStockEvent(SessionVars.CompanyID, id);
            var dto = Mapper.Map<RestrictedStockEventDTO>(bos);

            _maskingHelper.FetchConfiguration(SessionVars.CompanyID, SessionVars.UserID);
            _maskingHelper.Mask<EquityHolderDTO>(dto.EquityHolder);
            _maskingHelper.Mask<EquityHolderInfoDTO>(dto.EquityHolder.EquityHolderInfo);
            _maskingHelper.Mask<EquityHolderCompanyInfoDTO>(dto.EquityHolder.EquityHolderCompanyInfo);

            return Request.CreateResponse(dto);
        }

        /// <summary>
        /// Deletes the specified RS event
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpDelete]
        [Route("rsevents/{id:int}")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public HttpResponseMessage DeleteRestrictedAwardEvent(int id)
        {
            var result = _transactionRepository.DeleteRestrictedStockEvent(SessionVars.CompanyID, id, SessionVars.UserID);
            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }
            var response = Request.CreateResponse(result);
            return response;
        }

        /// <summary>
        /// Updates the specified RS event
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [Route("rsevents/{id:int}")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public HttpResponseMessage UpdateRestrictedAwardEvent(int id, RestrictedStockEventDTO dto)
        {
            var bo = Mapper.Map<RestrictedStockEvent>(dto);
            var result = bo.Update(_transactionRepository, _transValRepository, SessionVars.CompanyID, SessionVars.UserID);
            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }
            var response = Request.CreateResponse(result);
            return response;
        }

        /// <summary>
        /// Creates a new tax item for an exercise
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPost]
        [Route("rsevents/{id:int}/tax")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public HttpResponseMessage AddTaxItemToRsEvent(int id, SimpleNewTaxForEventDTO newTaxDto)
        {
            var result = _transactionRepository.AddTaxItemToRSEvent(SessionVars.CompanyID, id, SessionVars.UserID,
                newTaxDto.IsRate, newTaxDto.RateOrAmount, newTaxDto.TaxItemPaidAmount, newTaxDto.TaxItemDueAmount, newTaxDto.TaxItemResidualAmount, newTaxDto.TaxItemName, newTaxDto.AnnualSalaryLimit, newTaxDto.Id, newTaxDto.TaxItemCode);
            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }
            var response = Request.CreateResponse(result);
            return response;
        }

        /// <summary>
        /// Reloads taxes for an exercise. Returns the refreshed exercise.
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("rsevents/{id:int}/tax")]
        [ResponseType(typeof(RestrictedStockEventDTO))]
        [Trace]
        public HttpResponseMessage ReloadTaxesForRsEvent(int id)
        {
            var result = _transactionRepository.ReloadTaxesForRSEvent(SessionVars.CompanyID, id, SessionVars.UserID);
            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }
            var bo = _transactionRepository.GetRestrictedStockEvent(SessionVars.CompanyID, id);
            var dto = Mapper.Map<RestrictedStockEventDTO>(bo);
            return Request.CreateResponse(dto);
        }

        /// <summary>
        /// Deletes an added tax item with an exercise
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpDelete]
        [Route("rsevents/{id:int}/tax/{seqno:int}")]
        [ResponseType(typeof(OptionExerciseDTO))]
        [Trace]
        public HttpResponseMessage DeleteTaxesForRsEvent(int id, int seqno)
        {
            var result = _transactionRepository.DeleteTaxItemFromRSEvent(SessionVars.CompanyID, id, seqno, SessionVars.UserID);
            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }
            var response = Request.CreateResponse(result);
            return response;
        }


        /// <summary>
        /// Gets Rs Awards for Rs Events processing
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("rsevents/awards")]
        [ResponseType(typeof(ProcessInterimAwardDTO))]
        [Trace]
        public HttpResponseMessage GetRestrictedAwardEvents([FromUri] string eventFilters)
        {

            var processEventsFilters = !string.IsNullOrWhiteSpace(eventFilters) ? JsonConvert.DeserializeObject<ProcessEventsFiltersDTO>(eventFilters) : new ProcessEventsFiltersDTO();

            var bo = Mapper.Map<ProcessEventsFilters>(processEventsFilters);
            _maskingHelper.FetchConfiguration(SessionVars.CompanyID, SessionVars.UserID);
            var processAward = _eventRepository.GetRestrictedAwards(SessionVars.UserID, SessionVars.CompanyID, 1, 100, bo);
            var dto = Mapper.Map<ProcessInterimAwardDTO>(processAward);
            _maskingHelper.Mask<IList<InterimAwardDTO>>(dto.Awards);
            return Request.CreateResponse(dto);
        }

        /// <summary>
        /// Gets the options for rs events
        /// </summary>
        /// <returns>List of historical items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("rsevents/options")]
        [ResponseType(typeof(ProcessAwardOptionsDTO))]
        [Trace]
        public HttpResponseMessage GetRestrictedAwardOptions()
        {
            var options = _eventRepository.GetRestictedAwardOptions(SessionVars.CompanyID);
            var dto = Mapper.Map<ProcessAwardOptionsDTO>(options);
            var response = Request.CreateResponse(dto);
            return response;
        }

        /// <summary>
        /// Process RS Award
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPost]
        [Route("rsevents/awards/process")]
        [ResponseType(typeof(SaveAwardsProcessingResult))]
        [Trace]
        public HttpResponseMessage ProcessRestrictedAwardEvents(ProcessInterimSelectedAwardDTO dto)
        {
            ProcessInterimSelectedAward processAward;
            try
            {
                processAward = Mapper.Map<ProcessInterimSelectedAward>(dto);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error while mapping DTO to RS Awards Domain");
                var errResult = new SaveAwardsProcessingResult();
                errResult.Errors.Add("Error while mapping DTO to RS award Domain.");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }

            var result = processAward.ProcessRestrictedAwards(_eventRepository, SessionVars.CompanyID, SessionVars.UserID);

            var response = Request.CreateResponse(result);
            return response;
        }

        /// <summary>
        /// Delete RS Events
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpDelete]
        [Route("rsevents/delete/{id:int}")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage DeleteTaxableEvents(int id)
        {
            var result = _eventRepository.DeleteTaxableEvents(SessionVars.CompanyID, SessionVars.UserID, id);
            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }
            var response = Request.CreateResponse(result);
            return response;
        }

        #endregion RS Events

        #region Performance Events

        /// <summary>
        /// Gets performance Awards and options for performance Events and banking processing
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("perfevents/awards")]
        [ResponseType(typeof(ProcessInterimPerformanceAwardDTO))]
        [Trace]
        public HttpResponseMessage GetPerformanceAwardEvents([FromUri] string processPerfAwardFilters)
        {
            var perfAwardFilters = !string.IsNullOrWhiteSpace(processPerfAwardFilters) ? JsonConvert.DeserializeObject<ProcessPerfAwardFiltersDTO>(processPerfAwardFilters) : new ProcessPerfAwardFiltersDTO();
            var bo = Mapper.Map<ProcessPerfAwardFilters>(perfAwardFilters);
            _maskingHelper.FetchConfiguration(SessionVars.CompanyID, SessionVars.UserID);
            _eventRepository.SetRestrictionPredicate(SessionVars.UserID, SessionVars.CompanyID);
            var processPerformanceAward = _eventRepository.GetPerformanceAwards(SessionVars.CompanyID, SessionVars.UserID, bo);
            var dto = Mapper.Map<ProcessInterimPerformanceAwardDTO>(processPerformanceAward);
            _maskingHelper.Mask<IList<InterimPerformanceAwardDTO>>(dto.Awards);
            return Request.CreateResponse(dto);
        }


        /// <summary>
        /// Gets the options for performance events
        /// </summary>
        /// <returns>List of historical items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("perfevents/options")]
        [ResponseType(typeof(ProcessPerformanceAwardOptionsDTO))]
        [Trace]
        public HttpResponseMessage GetPerformanceAwardOptions()
        {
            var options = _eventRepository.GetPerformanceAwardOptions(SessionVars.CompanyID);
            var dto = Mapper.Map<ProcessPerformanceAwardOptionsDTO>(options);
            var response = Request.CreateResponse(dto);
            return response;
        }

        /// <summary>
        /// Process Performance Event
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPost]
        [Route("perfevents/awards/process")]
        [ResponseType(typeof(SavePerformanceEventsProcessingResult))]
        [Trace]
        public HttpResponseMessage ProcessPerformanceEvents(ProcessInterimPerformanceAwardDTO dto, int performanceEventType,
            int? performanceAwardType = null, decimal? performanceFactor = null, DateTime? cancellationDate = null)
        {
            ProcessInterimPerformanceAward processAward;
            try
            {
                processAward = Mapper.Map<ProcessInterimPerformanceAward>(dto);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error while mapping DTO to Performance Awards Domain");
                var errResult = new SaveAwardsProcessingResult();
                errResult.Errors.Add("Error while mapping DTO to Performance Awards Domain.");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }


            var result = processAward.ProcessPerformanceEvents(_eventRepository, SessionVars.CompanyID,
                SessionVars.UserID, (PerformanceEventType)performanceEventType,
                (PerformanceAwardType?)performanceAwardType, performanceFactor, cancellationDate);

            var response = Request.CreateResponse(result);
            return response;
        }

        #endregion Performance Events

        #region piu events


        #region piu options

        /// <summary>
        /// Gets the options for piu evnets
        /// </summary>
        /// <returns>List of historical items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("pievents/options")]
        [ResponseType(typeof(ProcessPerformanceAwardOptionsDTO))]
        [Trace]
        public HttpResponseMessage GetPiuAwardOptions()
        {
            var options = _eventRepository.GetPiuAwardOptions(SessionVars.CompanyID);
            var dto = Mapper.Map<ProcessPerformanceAwardOptionsDTO>(options);
            var response = Request.CreateResponse(dto);
            return response;
        }

        #endregion piu options

        #region piu time based distribution

        /// <summary>
        /// Gets awards for PIU Distribution event types
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("pievents/awards")]
        [ResponseType(typeof(ProcessInterimAwardDTO))]
        [Trace]
        public HttpResponseMessage GetTimeBasedPiuEvents([FromUri] string eventFilters)
        {
            var processEventsFilters = !string.IsNullOrWhiteSpace(eventFilters) ? JsonConvert.DeserializeObject<ProcessEventsFiltersDTO>(eventFilters) : new ProcessEventsFiltersDTO();
            var bo = Mapper.Map<ProcessEventsFilters>(processEventsFilters);
            _maskingHelper.FetchConfiguration(SessionVars.CompanyID, SessionVars.UserID);
            var processAward = _eventRepository.GetPiuAwards(SessionVars.UserID, SessionVars.CompanyID, 1, 100, bo);
            var dto = Mapper.Map<ProcessInterimAwardDTO>(processAward);
            _maskingHelper.Mask<IList<InterimAwardDTO>>(dto.Awards);
            return Request.CreateResponse(dto);

        }

        /// <summary>
        /// Process awards for PIU distribution
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPost]
        [Route("pievents/awards/process")]
        [ResponseType(typeof(SaveAwardsProcessingResult))]
        [Trace]
        public HttpResponseMessage ProcessTimeBasedPiuEvents(ProcessInterimSelectedAwardDTO dto)
        {

            ProcessInterimSelectedAward processAward;
            try
            {
                processAward = Mapper.Map<ProcessInterimSelectedAward>(dto);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error while mapping DTO to RS Awards Domain");
                var errResult = new SaveAwardsProcessingResult();
                errResult.Errors.Add("Error while mapping DTO to RS award Domain.");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }

            var result = processAward.ProcessPIUAwards(_eventRepository, SessionVars.CompanyID, SessionVars.UserID);

            var response = Request.CreateResponse(result);
            return response;
        }

        #endregion

        #region piu performance based distribution

        /// <summary>
        /// Gets piu performance Awards for Events and banking processing
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("piperfevents/awards")]
        [ResponseType(typeof(ProcessInterimPerformanceAwardDTO))]
        [Trace]
        public HttpResponseMessage GetPerformanceBasedPiuEvents([FromUri] string processPerfAwardFilters)
        {
            var perfAwardFilters = !string.IsNullOrWhiteSpace(processPerfAwardFilters) ? JsonConvert.DeserializeObject<ProcessPiuAwardFiltersDTO>(processPerfAwardFilters) : new ProcessPiuAwardFiltersDTO();
            var bo = Mapper.Map<ProcessPiuAwardFilters>(perfAwardFilters);
            _maskingHelper.FetchConfiguration(SessionVars.CompanyID, SessionVars.UserID);
            var processPerformanceAward = _eventRepository.GetPerformanceBasedPiuAwards(SessionVars.CompanyID, SessionVars.UserID, bo);
            var dto = Mapper.Map<ProcessInterimPerformanceAwardDTO>(processPerformanceAward);
            _maskingHelper.Mask<IList<InterimPerformanceAwardDTO>>(dto.Awards);
            return Request.CreateResponse(dto);
        }


        /// <summary>
        /// Process piu Performance Events
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPost]
        [Route("piperfevents/awards/process")]
        [ResponseType(typeof(SavePerformanceEventsProcessingResult))]
        [Trace]
        public HttpResponseMessage ProcessPerformanceBasedPiuEvents(ProcessInterimPerformanceAwardDTO dto, int performanceEventType, int? performanceAwardType = null, decimal? performanceFactor = null)
        {
            ProcessInterimPerformanceAward processAward;
            try
            {
                processAward = Mapper.Map<ProcessInterimPerformanceAward>(dto);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error while mapping DTO to Performance Awards Domain");
                var errResult = new SaveAwardsProcessingResult();
                errResult.Errors.Add("Error while mapping DTO to Performance Awards Domain.");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }

            var result = processAward.ProcessPerformancePiuEvents(_eventRepository, SessionVars.CompanyID,
                SessionVars.UserID, (PiuEventType)performanceEventType, (PerformanceAwardType?)performanceAwardType,
                performanceFactor);

            var response = Request.CreateResponse(result);
            return response;
        }

        #endregion piu performance distribution

        #region piu repurchase

        /// <summary>
        /// Gets awards for repurchase
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("piurepurchases/awards")]
        [ResponseType(typeof(ProcessInterimAwardDTO))]
        [Trace]
        public HttpResponseMessage GetPiuAwardsForRepurchase([FromUri] string eventFilters)
        {

            var processEventsFilters = !string.IsNullOrWhiteSpace(eventFilters) ? JsonConvert.DeserializeObject<ProcessEventsFiltersDTO>(eventFilters) : new ProcessEventsFiltersDTO();

            var bo = Mapper.Map<ProcessEventsFilters>(processEventsFilters);
            var processAward = _eventRepository.GetPiuAwardsForRepurchase(SessionVars.CompanyID, bo);
            var dto = Mapper.Map<ProcessInterimAwardDTO>(processAward);
            return Request.CreateResponse(dto);

        }


        /// <summary>
        /// Process awards for PIU distribution
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPost]
        [Route("piurepurchases/awards/process")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage ProcessPiuRepurchaseEvent(ProcessInterimAwardDTO dto)
        {
            ProcessInterimAward processAward;
            try
            {
                processAward = Mapper.Map<ProcessInterimAward>(dto);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error while mapping DTO to RS Awards Domain");
                var errResult = new SaveAwardsProcessingResult();
                errResult.Errors.Add("Error while mapping DTO to RS award Domain.");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }

            var result = processAward.ProcessPiuRepurchase(_eventRepository, SessionVars.CompanyID, SessionVars.UserID);


            var response = result.Successful
                ? Request.CreateResponse(result)
                : Request.CreateResponse(HttpStatusCode.BadRequest, result);

            return response;
        }


        /// <summary>
        /// Gets PIU Repurchase events
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("piurepurchases")]
        [ResponseType(typeof(MetaData<List<PiuRepurchaseEventDTO>>))]
        [Trace]
        public HttpResponseMessage GetPiuRepurchaseEvents(int pageSize, int page, [FromUri] string filters = "", [FromUri] string sort = null)
        {
            var sortDto = !string.IsNullOrWhiteSpace(sort) ? JsonConvert.DeserializeObject<SortDTO>(sort) : new SortDTO();

            var deserializedFilters = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(filters) ??
                                      new Dictionary<string, List<string>>();
            var bos = _transactionRepository.GetPiuRepurchaseEvents(SessionVars.CompanyID, pageSize, page, deserializedFilters, sortDto?.SortColumn, sortDto?.SortDescending ?? true);
            var count = _transactionRepository.GetPiuRepurchaseEventsCount(SessionVars.CompanyID, deserializedFilters);
            var dto = Mapper.Map<List<PiuRepurchaseEventDTO>>(bos);
            return Request.CreateResponseMessage(dto, count);
        }

        /// <summary>
        /// Gets the specified PIU Repurchase event
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("piurepurchases/{id:int}")]
        [ResponseType(typeof(PiuRepurchaseEventDTO))]
        [Trace]
        public HttpResponseMessage GetPiuRepurchaseEvent(int id)
        {
            var bos = _transactionRepository.GetPiuRepurchaseEvent(SessionVars.CompanyID, id);
            var dto = Mapper.Map<PiuRepurchaseEventDTO>(bos);

            _maskingHelper.FetchConfiguration(SessionVars.CompanyID, SessionVars.UserID);
            _maskingHelper.Mask<EquityHolderDTO>(dto.EquityHolder);
            _maskingHelper.Mask<EquityHolderInfoDTO>(dto.EquityHolder.EquityHolderInfo);
            _maskingHelper.Mask<EquityHolderCompanyInfoDTO>(dto.EquityHolder.EquityHolderCompanyInfo);

            return Request.CreateResponse(dto);
        }


        /// <summary>
        /// Delete RS Events
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpDelete]
        [Route("piurepurchases/delete/{id:int}")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage DeletePiuRepurchaseEvent(int id)
        {
            var result = _eventRepository.DeletePiuRepurchaseEvent(id);
            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }
            var response = Request.CreateResponse(result);
            return response;
        }


        /// <summary>
        /// Updates the specified piu repurchase event
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [Route("piurepurchases/{id:int}")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public HttpResponseMessage UpdatePiuRepurchaseEvent(int id, PiuRepurchaseEventDTO dto)
        {
            var bo = Mapper.Map<PiuRepurchaseEvent>(dto);
            var result = bo.Update(_transactionRepository, SessionVars.CompanyID, SessionVars.UserID);
            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }
            var response = Request.CreateResponse(result);
            return response;
        }

        #endregion  piu repurchase

        #endregion piu events

        #region Warrants
        /// <summary>
        /// Get list of warrants
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("warrants")]
        [ResponseType(typeof(MetaData<List<WarrantDTO>>))]
        [Trace]
        public HttpResponseMessage GetWarrants()
        {
            _transactionRepository.SetRestrictionPredicate(SessionVars.UserID, SessionVars.CompanyID);
            var warrants = _transactionRepository.GetWarrants(SessionVars.CompanyID);
            var dtos = Mapper.Map<List<WarrantDTO>>(warrants);

            // Perform Masking
            _maskingHelper.FetchConfiguration(SessionVars.CompanyID, SessionVars.UserID);
            foreach (var warrant in dtos)
            {
                _maskingHelper.Mask<WarrantDTO>(warrant);
            }
            var response = Request.CreateResponseMessage(dtos);
            return response;
        }

        /// <summary>
        /// Get Details of single warrant
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("warrants/{id}")]
        [ResponseType(typeof(WarrantDTO))]
        [FieldLevelRestrictionFilter(typeof(ITransactionRepository), EquityHolderFilterLevel.Warrants)]
        [Trace]
        public HttpResponseMessage GetWarrant(int id)
        {
            _transactionRepository.SetRestrictionPredicate(SessionVars.UserID, SessionVars.CompanyID);
            var warrant = _transactionRepository.GetWarrant(SessionVars.CompanyID, id);
            var dto = Mapper.Map<WarrantDTO>(warrant);

            // Perform Masking
            _maskingHelper.FetchConfiguration(SessionVars.CompanyID, SessionVars.UserID);
            _maskingHelper.Mask<WarrantDTO>(dto);
            _maskingHelper.Mask<EquityHolderDTO>(dto.equityHolder);
            _maskingHelper.Mask<AddressDTO>(dto.equityHolder.BusinessAddress);
            _maskingHelper.Mask<EquityHolderInfoDTO>(dto.equityHolder.EquityHolderInfo);
            _maskingHelper.Mask<EquityHolderCompanyInfoDTO>(dto.equityHolder.EquityHolderCompanyInfo);
            var response = Request.CreateResponse(dto);
            return response;
        }

        /// <summary>
        /// Create a new warrant
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("warrants")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage CreateWarrant(WarrantDTO dto)
        {
            /*
                for FLR when masking applied on equity holder relationship then mapper.map throws exception.
                To fix this issue we need unmasked equityholder from repository, but here we only need equityholder id to create or update
                warrant, therefore I made equityholder null and re-assign equityholder id to warrant.equityholder 
             */
            var equityHolderId = dto.equityHolder.Id;
            dto.equityHolder = null;
            var warrant = Mapper.Map<Warrant>(dto);
            warrant.EquityHolder = new EquityHolder
            {
                Id = equityHolderId
            };
            var result = warrant.Save(_transactionRepository, SessionVars.CompanyID, SessionVars.RoleID, SessionVars.UserID);
            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }
            var response = Request.CreateResponse(result);
            return response;
        }

        /// <summary>
        /// Save changes to a warrant
        /// </summary>
        /// <param name="id"></param>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPut]
        [Route("warrants/{id}")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage SaveWarrant(int id, WarrantDTO dto)
        {
            var warrant = Mapper.Map<Warrant>(dto);
            var result = warrant.Save(_transactionRepository, SessionVars.CompanyID, SessionVars.RoleID, SessionVars.UserID);
            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }
            var response = Request.CreateResponse(result);
            return response;
        }

        /// <summary>
        /// Delete a warrant
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete]
        [Route("warrants/{id}")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage DeleteWarrant(int id)
        {
            var result = _transactionRepository.DeleteWarrant(SessionVars.CompanyID, id);
            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }
            var response = Request.CreateResponse(result);
            return response;
        }

        /// <summary>
        /// Exercise a warrant
        /// </summary>
        /// <param name="id"></param>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("warrants/{id}/exercise")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage ExerciseWarrant(int id, WarrantDTO dto)
        {
            var warrant = Mapper.Map<Warrant>(dto);
            var result = warrant.Exercise(_transactionRepository, SessionVars.CompanyID, SessionVars.RoleID, SessionVars.UserID);
            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }
            var response = Request.CreateResponse(result);
            return response;

        }

        #endregion Warrants

        #region Long Shares
        /// <summary>
        /// Gets all the Long Shares in company
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("longshares")]
        [ResponseType(typeof(MetaData<List<LongSharesLotDTO>>))]
        [Trace]
        public HttpResponseMessage GetLongShares()
        {
            var longshares = _longsharesRepository.GetLongShares(SessionVars.CompanyID, SessionVars.RoleID);
            var dtos = Mapper.Map<List<LongSharesLotDTO>>(longshares);
            return Request.CreateResponseMessage(dtos);
        }

        /// <summary>
        /// Gets all long share lots for a specific equity holder.
        /// </summary>
        /// <param name="equityHolderId">An <see cref="int"/> value representing the unique ID of the
        /// equity holder to get long share lots for.</param>
        /// <param name="statusFilters"></param>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("equityholder/{equityHolderId:int}/longshares")]
        [ResponseType(typeof(MetaData<List<LongSharesLotDTO>>))]
        [Trace]
        public IHttpActionResult GetLongSharesForEquityHolder(int equityHolderId, [FromUri] string statusFilters = "")
        {
            var statusFilter = JsonConvert.DeserializeObject<string[]>(statusFilters);
            var result = _longsharesRepository.GetLongSharesForEquityHolder(SessionVars.CompanyID,
                SessionVars.RoleID, equityHolderId, statusFilter);
            var dtos = Mapper.Map<List<LongSharesLotDTO>>(result.LongShareLots);
            return Ok(dtos);
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        /// <response code="201">Created</response>
        /// <response code="401">Unauthorized</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPost]
        [Route("longshares/createsale")]
        [ResponseType(typeof(ILotSaleSubmittedResult))]
        [Trace]
        public IHttpActionResult CreateManualLongSharesTransaction([FromBody] LotSaleRequestDto request)
        {
            var result = _longsharesRepository.SubmitLotSale(request, null, SessionVars.CompanyID,
                request.equityHolderId.Value, SessionVars.UserID, null, true);
            return Ok(result);
        }

        /// <summary>
        /// Gets the specified Long Shares Lot Details
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("longshares/{id:int}")]
        [ResponseType(typeof(LongSharesLotDetailDTO))]
        [Trace]
        public HttpResponseMessage GetLongSharesLotDetail(int id)
        {
            var bos = _longsharesRepository.GetLongSharesLotDetail(SessionVars.CompanyID, SessionVars.RoleID, id);
            var dto = Mapper.Map<LongSharesLotDetailDTO>(bos);
            return Request.CreateResponse(dto);
        }

        /// <summary>
        /// Gets the list of long shares transactions
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("longsharestransactions")]
        [ResponseType(typeof(MetaData<List<LongSharesTransactionDTO>>))]
        [Trace]
        public HttpResponseMessage GetLongSharesTransactions(int id)
        {
            int companyId = SessionVars.ProxyCompanyID > 0 ? SessionVars.ProxyCompanyID : SessionVars.CompanyID;
            var bos = _transactionRepository.GetLongSharesTransactions(id, companyId);
            var dto = Mapper.Map<List<LongSharesTransactionDTO>>(bos);
            return Request.CreateResponseMessage(dto);

        }

        /// <summary>
        /// Deletes the specified LongShares (lot)
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpDelete]
        [Route("longshares/{id:int}")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public HttpResponseMessage DeleteLot(int id)
        {
            var result = _longsharesRepository.DeleteLot(SessionVars.CompanyID, id);
            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }
            var response = Request.CreateResponse(result);
            return response;
        }

        /// <summary>
        /// Request Shares Deposit
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPost]
        [Route("longshares/sharesdeposit")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public HttpResponseMessage CreateSharesDepositRequest([FromBody] List<decimal> lotIds)
        {
            var result = _longsharesRepository.CreateSharesDepositRequest(SessionVars.CompanyID, lotIds, false);
            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }
            return Request.CreateResponse(result);
        }

        /// <summary>
        /// Get market close with offset for long shares
        /// The market close can be stock exchange market close or early close
        /// Early close if exists regardless if it is lesser or greater than market close
        /// if eaerly close does not exists then return market close
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("longshares/marketclosewithoffset")]
        [ResponseType(typeof(PrimitiveDTO))]
        [Trace]
        public HttpResponseMessage GetLongSharesMartketCloseTimeWithOffset()
        {
            var marketClose = _longsharesRepository.GetLongSharesMartketCloseTimeWithOffset();
            var dto = new PrimitiveDTO() { Value = marketClose };
            return Request.CreateResponseMessage(dto);
        }

        #endregion Long Shares

        #region TA Letter

        [HttpGet]
        [Route("taletter/history")]
        [Trace]
        public async Task<HttpResponseMessage> GetTaLetterHistory(int pageSize, int page, string filters = "", string sort = "", CancellationToken ct = default)
        {
            var s = !string.IsNullOrWhiteSpace(sort) ? JsonConvert.DeserializeObject<SortDTO>(sort) : new SortDTO();
            var f = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(filters) ?? new Dictionary<string, List<string>>();
            var (count, list) = await _transactionRepository.GetTaLetterLog(SessionVars.CompanyID, pageSize, page, f, s, ct);
            List<TaLetterLogDTO> dtos = Mapper.Map<List<TaLetterLogDTO>>(list);
            return Request.CreateResponseMessage(dtos, count);
        }

        [HttpGet]
        [Route("taletter/history/{id:long}/file")]
        [Trace]
        public async Task<HttpResponseMessage> GetTaLetterHistoryFile(long id, CancellationToken ct)
        {
            TaLetter document = await _transactionRepository.GetTaLetterLogFile(SessionVars.CompanyID, id, ct);
            if (document == null || document.Bytes == null || document.Bytes.Length == 0)
            {
                return Request.CreateResponse(HttpStatusCode.NotFound);
            }
            var response = new HttpResponseMessage();
            response.Content = new ByteArrayContent(document.Bytes);
            response.Content.Headers.ContentType = new MediaTypeHeaderValue(document.ContentType);
            response.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment")
            {
                Size = document.ContentLength,
            };
            return response;
        }

        [HttpGet]
        [Route("taletter")]
        [Trace]
        public async Task<HttpResponseMessage> GetTaLetters(CancellationToken ct)
        {
            List<TaLetter> list = await _transactionRepository.GetTaLetters(SessionVars.CompanyID, ct);
            List<TaLetterDTO> dtos = Mapper.Map<List<TaLetterDTO>>(list);
            return Request.CreateResponseMessage(dtos);
        }

        [HttpGet]
        [Route("taletter/{id:long}/file")]
        [Trace]
        [SaveResultErrorHandlerFilter]
        public async Task<HttpResponseMessage> GetTaLetterFile(long id, CancellationToken ct)
        {
            var document = await _transactionRepository.GetTaLetter(SessionVars.CompanyID, id, ct);
            if (document == null || document.Bytes == null || document.Bytes.Length == 0)
            {
                return Request.CreateResponse(ResultErrorFactory.GetErrorResult("File not found or invalid."));
            }

            if (Request.Headers.Accept.Contains(new MediaTypeWithQualityHeaderValue("application/json")))
            {
                document = document.ToSyncfusionDocument();
            }

            var response = new HttpResponseMessage();
            response.Content = new ByteArrayContent(document.Bytes);
            response.Content.Headers.ContentType = new MediaTypeHeaderValue(document.ContentType);
            response.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment")
            {
                FileName = document.FileName,
                Size = document.ContentLength,
            };
            return response;
        }

        [HttpPost]
        [Route("taletter")]
        [Trace]
        [SaveResultErrorHandlerFilter]
        public async Task<HttpResponseMessage> CreateTaLetter(CancellationToken ct)
        {
            var formatter = _httpConfiguration.Formatters.JsonFormatter;
            var json = HttpContext.Current.Request.Form["model"];
            var dto = JsonConvert.DeserializeObject<TaLetterDTO>(json, formatter.SerializerSettings);
            var model = Mapper.Map<TaLetter>(dto);
            model.Id = default;

            var files = HttpContext.Current.Request.Files;
            if (files.Count > 0)
            {
                var file = files[0];
                using (var reader = new BinaryReader(file.InputStream))
                {
                    model.Bytes = reader.ReadBytes(file.ContentLength);
                }
                model.FileName = file.FileName;
                model.ContentType = file.ContentType;
                model.ContentLength = file.ContentLength;
            }

            new TaLetterCreateValidator().ValidateAndThrow(model);

            ISaveResult saveResult = await _transactionRepository.CreateTaLetter(SessionVars.CompanyID, model, SessionVars.UserID, ct);
            return Request.CreateResponse(saveResult);
        }

        [HttpPut]
        [Route("taletter/{id:long}")]
        [Trace]
        [SaveResultErrorHandlerFilter]
        public async Task<HttpResponseMessage> UpdateTaLetter([FromUri] long id, TaLetterDTO dto, CancellationToken ct)
        {
            var model = Mapper.Map<TaLetter>(dto);
            model.Id = (int)id;

            new TaLetterUpdateValidator().ValidateAndThrow(model);

            ISaveResult saveResult = await _transactionRepository.UpdateTaLetter(SessionVars.CompanyID, model, SessionVars.UserID, ct);
            return Request.CreateResponse(saveResult);
        }

        [HttpPut]
        [Route("taletter/{id:long}/file")]
        [Trace]
        [SaveResultErrorHandlerFilter]
        public async Task<HttpResponseMessage> UpdateTaLetterFile([FromUri] long id, CancellationToken ct)
        {
            var formatter = _httpConfiguration.Formatters.JsonFormatter;
            var json = HttpContext.Current.Request.Form["model"];
            var dto = JsonConvert.DeserializeObject<TaLetterDTO>(json, formatter.SerializerSettings);
            var model = Mapper.Map<TaLetter>(dto);
            model.Id = (int)id;

            var files = HttpContext.Current.Request.Files;
            if (files == null || files.Count != 1)
            {
                Request.CreateResponse(HttpStatusCode.BadRequest);
            }

            var file = files[0];
            using (var reader = new BinaryReader(file.InputStream))
            {
                model.Bytes = reader.ReadBytes(file.ContentLength);
            }
            model.ContentType = file.ContentType;
            model.ContentLength = file.ContentLength;

            new TaLetterUpdateValidator().ValidateAndThrow(model);

            ISaveResult saveResult = await _transactionRepository.UpdateTaLetter(SessionVars.CompanyID, model, SessionVars.UserID, ct);
            return Request.CreateResponse(saveResult);
        }

        [HttpPut]
        [Route("taletter/{id:long}/controlnumber")]
        [Trace]
        [SaveResultErrorHandlerFilter]
        public async Task<HttpResponseMessage> UpdateTaLetterControlNumber([FromUri] long id, TaLetterDTO dto, CancellationToken ct = default)
        {
            var model = Mapper.Map<TaLetter>(dto);
            model.Id = (int)id;

            new TaLetterUpdateControlNumberValidator().ValidateAndThrow(model);

            ISaveResult saveResult = await _transactionRepository
                .UpdateTaLetterControlNumber(SessionVars.CompanyID, model, SessionVars.UserID, ct);

            return Request.CreateResponse(saveResult);
        }

        [HttpDelete]
        [Route("taletter/{id:long}")]
        [Trace]
        [SaveResultErrorHandlerFilter]
        public async Task<HttpResponseMessage> DeleteTaLetter(long id, CancellationToken ct)
        {
            ISaveResult result = await _transactionRepository.DeleteTaLetter(SessionVars.CompanyID, id, ct);
            return Request.CreateResponse(result);
        }

        [HttpPost]
        [Route("taletter/{id:long}/run")]
        [Trace]
        [SaveResultErrorHandlerFilter]
        public async Task<HttpResponseMessage> RunTaLetter(long id, PrimitiveDTO date, CancellationToken ct)
        {
            if (!DateTime.TryParse(date?.Value.ToString(), out DateTime asOfDate)) asOfDate = DateTime.Now.Date;
            ISaveResult result = await _transactionRepository.RunTaLetter(SessionVars.CompanyID, id, asOfDate, true, ct);
            return Request.CreateResponse(result);
        }

        [HttpGet]
        [Route("taletter/hastransactionimport")]
        [Trace]
        public async Task<HttpResponseMessage> HasTransactionImport(CancellationToken ct)
        {
            var result = await _transactionRepository.HasTransactionImport(SessionVars.CompanyID, ct);
            return Request.CreateResponse(new PrimitiveDTO() { Value = result });
        }

        #endregion

        #region Transfers

        /// <summary>
        /// Gets the specified transfer grant details
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="401">Unauthorized</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("TransferDetails/{id:int}")]
        [ResponseType(typeof(TransferDetailsDTO))]
        [FieldLevelRestrictionFilter(typeof(ITransactionRepository), EquityHolderFilterLevel.Transfers)]
        [Trace]
        public HttpResponseMessage GetTransferDetails(int id)
        {
            _transactionRepository.SetRestrictionPredicate(SessionVars.UserID, SessionVars.CompanyID);
            var transferDetails = _transactionRepository.GetTransferDetails(SessionVars.CompanyID, id);
            var dto = Mapper.Map<TransferDetailsDTO>(transferDetails);

            var awardDtos = new List<BaseAwardDTO>();
            if (transferDetails.ParentGrant.AwardType == AwardType.ISO)
            {
                var optionDto = Mapper.Map<ISODTO>(transferDetails.ParentGrant);
                dto.ParentGrant = optionDto;
            }
            else if (transferDetails.ParentGrant.AwardType == AwardType.NQSO ||
                transferDetails.ParentGrant.AwardType == AwardType.SSAR || transferDetails.ParentGrant.AwardType == AwardType.CSAR)
            {
                var optionDto = Mapper.Map<StockOptionDTO>(transferDetails.ParentGrant);
                dto.ParentGrant = optionDto;
            }
            else if (transferDetails.ParentGrant.AwardType == AwardType.PSSB || transferDetails.ParentGrant.AwardType == AwardType.PSSM ||
                transferDetails.ParentGrant.AwardType == AwardType.CPSUM || transferDetails.ParentGrant.AwardType == AwardType.CPSUB ||
                transferDetails.ParentGrant.AwardType == AwardType.PSUM || transferDetails.ParentGrant.AwardType == AwardType.PSUB)
            {
                var perfAwardDto = Mapper.Map<PerformanceRestrictedAwardDTO>(transferDetails.ParentGrant);
                dto.ParentGrant = perfAwardDto;
            }
            else if (transferDetails.ParentGrant.AwardType == AwardType.PNQ)
            {
                var perfOption = Mapper.Map<PerformanceStockOptionDTO>(transferDetails.ParentGrant);
                dto.ParentGrant = perfOption;
            }
            else if (transferDetails.ParentGrant.AwardType == AwardType.PIU && transferDetails.ParentGrant is IPerformanceProfitInterest)
            {
                var ppiuOption = Mapper.Map<PerformanceProfitInterestDTO>(transferDetails.ParentGrant);
                dto.ParentGrant = ppiuOption;
            }
            else if (transferDetails.ParentGrant.AwardType == AwardType.PIU)
            {
                var piuOption = Mapper.Map<ProfitInterestDTO>(transferDetails.ParentGrant);
                dto.ParentGrant = piuOption;
            }
            else
            {
                var award = Mapper.Map<RestrictedAwardDTO>(transferDetails.ParentGrant);
                dto.ParentGrant = award;
            }

            _maskingHelper.FetchConfiguration(SessionVars.CompanyID, SessionVars.UserID);
            _maskingHelper.Mask<TransferDetailsDTO>(dto);
            if (dto.ChildGrants != null && dto.ChildGrants.Any(grant => grant?.EquityHolder != null))
                _maskingHelper.Mask<IList<EquityHolderDTO>>(dto.ChildGrants.Select(grant => grant?.EquityHolder).Where(eh => eh != null).ToList());
            if (dto.ParentGrant?.EquityHolder != null)
                _maskingHelper.Mask<EquityHolderDTO>(dto.ParentGrant.EquityHolder);
            return Request.CreateResponseMessage(dto);
        }

        /// <summary>
        /// Gets all the transfer grants list
        /// </summary>
        /// <param name="pageSize">records to return each time</param>
        /// <param name="page">page number</param>
        /// <param name="filters">filters</param>
        /// <param name="sort">sorting column</param>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("TransfersList")]
        [ResponseType(typeof(MetaData<List<TransferDetailsDTO>>))]
        [Trace]
        public HttpResponseMessage GetTransfersList(int pageSize, int page, [FromUri] string filters = "", [FromUri] string sort = null)
        {
            var sortDto = !string.IsNullOrWhiteSpace(sort) ? JsonConvert.DeserializeObject<SortDTO>(sort) : new SortDTO();

            var deserializedFilters = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(filters) ??
            new Dictionary<string, List<string>>();
            _maskingHelper.FetchConfiguration(SessionVars.CompanyID, SessionVars.UserID);
            _transactionRepository.SetRestrictionPredicate(SessionVars.UserID, SessionVars.CompanyID);
            var transfersList = _transactionRepository.GetTransfersList(SessionVars.CompanyID, pageSize, page, deserializedFilters, sortDto?.SortColumn, sortDto?.SortDescending ?? true);
            var count = _transactionRepository.GetTransfersListCount(SessionVars.CompanyID, deserializedFilters);
            var dtos = Mapper.Map<List<TransferDetailsDTO>>(transfersList);
            _maskingHelper.Mask<IList<TransferDetailsDTO>>(dtos);
            if (dtos.Any(dto => dto?.ChildGrants?.Any(grant => grant?.EquityHolder != null) == true))
                _maskingHelper.Mask<IList<EquityHolderDTO>>(dtos.SelectMany(dto => dto.ChildGrants).Select(grant => grant.EquityHolder).ToList());
            if (dtos.Any(dto => dto?.ParentGrant?.EquityHolder != null))
                _maskingHelper.Mask<IList<EquityHolderDTO>>(dtos.Select(dto => dto?.ParentGrant?.EquityHolder).Where(eh => eh != null).ToList());
            return Request.CreateResponseMessage(dtos, count);
        }

        #endregion
    }
}
