using AutoMapper;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.EquityHolderAttribute;
using EM.BusinessLogic.EquityHolderAttribute.Validation;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Services;
using EM.DTO.EquityHolderAttribute;
using EM.Services.Helpers;
using FluentValidation;
using NewRelic.Api.Agent;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Description;

namespace EM.Services.Controllers
{
    /// <summary>
    /// Handles Participant Attribute http verb end-point.
    /// </summary>
    [RoutePrefix("EquityHolderAttribute")]
    public class EquityHolderAttributeController : BaseController
    {
        private const string InvalidCreateParam = "Invalid request.";

        private readonly IEquityHolderAttributeService _equityHolderAttributeService;

        /// <summary>
        /// Injecting end-point dependency.
        /// </summary>
        public EquityHolderAttributeController(IEquityHolderAttributeService equityHolderAttributeService)
        {
            _equityHolderAttributeService = equityHolderAttributeService;
        }

        /// <summary>
        /// Create a new equity-holder attribute.
        /// </summary>
        /// <param name="createDto"></param>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="400">Error(s) while creating the equity-holder attribute. See validation results.</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        /// <response code="500">Unhandled exception occurred.</response>
        [HttpPost]
        [Route("")]
        [ResponseType(typeof(ISaveResult))]
        [Transaction(Web = true)]
        public async Task<HttpResponseMessage> CreateEquityHolderAttributeAsync(EquityHolderAttributeCreateDTO createDto)
        {
            if (createDto is null)
                return CreateResponseFromResult(ResultErrorFactory.GetErrorResult(InvalidCreateParam));

            var newEquityHolderAttribute = Mapper.Map<EquityHolderAttributeToCreate>(createDto);
            await new EquityHolderAttributeCreateValidator().ValidateAndThrowAsync(newEquityHolderAttribute);

            var result = await _equityHolderAttributeService.CreateEquityHolderAttributeAsync(newEquityHolderAttribute, SessionVars.CompanyID,
                 SessionVars.UserID);

            return CreateResponseFromResult(result);
        }

        /// <summary>
        /// Update equity-holder attribute.
        /// </summary>
        /// <param name="updateDto"></param>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="400">Error(s) while updating the equity-holder attribute. See validation results.</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        /// <response code="500">Unhandled exception occurred.</response>
        [HttpPut]
        [Route("")]
        [ResponseType(typeof(ISaveResult))]
        [Transaction(Web = true)]
        public async Task<HttpResponseMessage> UpdateEquityHolderAttributeAsync(EquityHolderAttributeUpdateDTO updateDto)
        {
            if (updateDto is null)
                return CreateResponseFromResult(ResultErrorFactory.GetErrorResult(InvalidCreateParam));

            var newEquityHolderAttribute = Mapper.Map<EquityHolderAttributeToUpdate>(updateDto);

            await new EquityHolderAttributeUpdateValidator().ValidateAndThrowAsync(newEquityHolderAttribute);
            var result = await _equityHolderAttributeService.UpdateEquityHolderAttributeAsync(newEquityHolderAttribute, SessionVars.CompanyID,
                 SessionVars.UserID);

            return CreateResponseFromResult(result);
        }

        /// <summary>
        /// Update Equity-Holder Attribute Display Order
        /// </summary>
        /// <param name="updateOrderDto"></param>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="400">Error(s) while updating the equity-holder attribute display order. See validation results.</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        /// <response code="500">Unhandled exception occurred.</response>
        [HttpPut]
        [Route("displayorder")]
        [ResponseType(typeof(ISaveResult))]
        [Transaction(Web = true)]
        public async Task<HttpResponseMessage> UpdateEquityHolderDisplayOrderAsync(IList<EquityHolderAttributeDisplayOrderUpdateDTO> updateOrderDto)
        {
            var newEquityHolderAttributeOrders = Mapper.Map<IList<EquityHolderAttributeDisplayOrderToUpdate>>(updateOrderDto);
            var result = await _equityHolderAttributeService.UpdateEquityHolderAttributeDisplayOrderAsync(newEquityHolderAttributeOrders, SessionVars.CompanyID,
                 SessionVars.UserID);
            return CreateResponseFromResult(result);
        }

        /// <summary>
        /// Gets a list of equity-holder attributes
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        /// <response code="500">Unhandled exception occurred.</response>
        [HttpDelete]
        [Route("{id:int}")]
        [ResponseType(typeof(ISaveResult))]
        [Transaction(Web = true)]
        public async Task<HttpResponseMessage> DeleteEquityHolderAttributesAsync(decimal id)
        {
            var result = await _equityHolderAttributeService.DeleteEquityHolderAttributeAsync(id, SessionVars.CompanyID);
            return CreateResponseFromResult(result);
        }

        /// <summary>
        /// Gets a list of equity-holder attributes
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        /// <response code="500">Unhandled exception occurred.</response>
        [HttpGet]
        [Route("")]
        [ResponseType(typeof(IList<EquityHolderAttributeGetDto>))]
        [Transaction(Web = true)]
        public async Task<HttpResponseMessage> GetEquityHolderAttributesAsync()
        {
            var attributes = await _equityHolderAttributeService.GetEquityHolderAttributesAsync(SessionVars.CompanyID);
            var equityHolderAttributes = Mapper.Map<IList<EquityHolderAttributeGetDto>>(attributes);
            return Request.CreateResponseMessage(equityHolderAttributes);
        }

        /// <summary>
        /// Gets a equity-holder attributes from Id
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        /// <response code="500">Unhandled exception occurred.</response>
        [HttpGet]
        [Route("{id:int}")]
        [ResponseType(typeof(EquityHolderAttributeGetDto))]
        [Transaction(Web = true)]
        public async Task<HttpResponseMessage> GetEquityHolderAttributeByIdAsync(decimal id)
        {
            var attributes = await _equityHolderAttributeService.GetEquityHolderAttributeByIdAsync(id, SessionVars.CompanyID);
            var equityHolderAttribute = Mapper.Map<EquityHolderAttributeGetDto>(attributes);
            return Request.CreateResponse(equityHolderAttribute);
        }

        /// <summary>
        /// Gets a list of participant attributes names
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        /// <response code="500">Unhandled exception occurred.</response>
        [HttpGet]
        [Route("names")]
        [ResponseType(typeof(IList<EquityHolderAttributeNameGetDto>))]
        [Transaction(Web = true)]
        public async Task<HttpResponseMessage> GetParticipantAttributeNamesAsync()
        {
            var attributes = await _equityHolderAttributeService.GetParticipantAttributeNamesAsync(SessionVars.CompanyID);
            var participantAttributes = Mapper.Map<IList<EquityHolderAttributeNameGetDto>>(attributes);
            return Request.CreateResponseMessage(participantAttributes);
        }

    }
}