using AutoMapper;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.GrantAttribute.Validation;
using EM.BusinessLogic.GrantAttribute;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Services;
using EM.BusinessLogic.TransactionAttribute;
using EM.BusinessLogic.TransactionAttribute.Validation;
using EM.DTO.GrantAttribute;
using EM.DTO.TransactionAttribute;
using EM.Services.Helpers;
using FluentValidation;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Description;

namespace EM.Services.Controllers
{
    /// <summary>
    /// Handles Transaction Attribute http verb end-point.
    /// </summary>
    [RoutePrefix("TransactionAttribute")]
    public class TransactionAttributeController : BaseController
    {
        private const string InvalidCreateParam = "Invalid request.";

        private readonly ITransactionAttributeService _transactionAttributeService;

        /// <summary>
        /// Injecting end-point dependency.
        /// </summary>
        public TransactionAttributeController(ITransactionAttributeService transactionAttributeService)
        {
            _transactionAttributeService = transactionAttributeService;
        }

        /// <summary>
        /// Create a new transaction attribute.
        /// </summary>
        /// <param name="createDto"></param>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="400">Error(s) while creating the transaction attribute. See validation results.</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        /// <response code="500">Unhandled exception occurred.</response>
        [HttpPost]
        [Route("")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public async Task<HttpResponseMessage> CreateTransactionAttributeAsync(TransactionAttributeCreateDto createDto)
        {
            if (createDto is null)
            {
                return CreateResponseFromResult(ResultErrorFactory.GetErrorResult(InvalidCreateParam));
            }

            var newTransactionAttribute = Mapper.Map<TransactionAttributeToCreate>(createDto);
            await new TransactionAttributeCreateValidator().ValidateAndThrowAsync(newTransactionAttribute);
            var result = await _transactionAttributeService.CreateTransactionAttributeAsync(newTransactionAttribute, SessionVars.CompanyID, SessionVars.UserID);
            return CreateResponseFromResult(result);
        }

        /// <summary>
        /// Gets a list of transaction attributes
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        /// <response code="500">Unhandled exception occurred.</response>
        [HttpGet]
        [Route("")]
        [ResponseType(typeof(IList<TransactionAttributeGetDto>))]
        [Trace]
        public async Task<HttpResponseMessage> GetTransactionAttributesAsync(CancellationToken ct)
        {
            var attributes = await _transactionAttributeService.GetTransactionAttributesAsync(SessionVars.CompanyID, ct);
            var transactionAttributes = Mapper.Map<IList<TransactionAttributeGetDto>>(attributes);
            return Request.CreateResponseMessage(transactionAttributes);
        }

        /// <summary>
        /// Gets a transaction attribute by Id
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("id")]
        [ResponseType(typeof(TransactionAttributeGetDto))]
        [Trace]
        public async Task<HttpResponseMessage> GetTransactionAttributeByIdAsync(long Id)
        {
            var attribute = await _transactionAttributeService.GetTransactionAttributeByIdAsync(Id, SessionVars.CompanyID);
            var transactionAttribute = Mapper.Map<TransactionAttributeGetDto>(attribute);
            return Request.CreateResponse(transactionAttribute);
        }

        /// <summary>
        /// Update display order of Transaction Attributes
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        /// <response code="500">Unhandled exception occurred.</response>
        [HttpPut]
        [Route("DisplayOrder")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public async Task<HttpResponseMessage> UpdateTransactionAttributeDisplayOrderAsync(IList<TransactionAttributeDisplayOrderUpdateDTO> updateOrderDto, CancellationToken ct)
        {
            var newTransactionAttributeAttributeOrders = Mapper.Map<IList<TransactionAttributeDisplayOrderToUpdate>>(updateOrderDto);
            var result = await _transactionAttributeService.UpdateAttributeDisplayOrderAsync(newTransactionAttributeAttributeOrders, SessionVars.CompanyID, SessionVars.UserID, ct);
            return CreateResponseFromResult(result);
        }

        /// <summary>
        /// Updates a transaction attribute
        /// </summary>
        /// <param name="updateDto"></param>
        /// <returns></returns>
        [HttpPut]
        [Route("")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public async Task<HttpResponseMessage> UpdateTRansactionAttributeAsync(TransactionAttributeUpdateDto updateDto)
        {
            if (updateDto is null)
            {
                return CreateResponseFromResult(ResultErrorFactory.GetErrorResult(InvalidCreateParam));
            }
            var updateGrantAttribute = Mapper.Map<TransactionAttributeToUpdate>(updateDto);
            await new TransactionAttributeCreateValidator().ValidateAndThrowAsync(updateGrantAttribute);
            var result = await _transactionAttributeService.UpdateGrantAttributeAsync(updateGrantAttribute, SessionVars.CompanyID, SessionVars.UserID);
            return CreateResponseFromResult(result);
        }
        [HttpDelete]
        [Route("")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public async Task<HttpResponseMessage> DeleteTransactionAttributesAsync(decimal Id)
        {
            var result = await _transactionAttributeService.DeleteTransactionAttributeAsync(Id, SessionVars.CompanyID);
            return CreateResponseFromResult(result);
        }
    }
}