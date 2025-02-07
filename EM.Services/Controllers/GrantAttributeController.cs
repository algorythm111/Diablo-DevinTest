using AutoMapper;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.GrantAttribute;
using EM.BusinessLogic.GrantAttribute.Validation;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Results;
using EM.DTO.GrantAttribute;
using EM.Services.Helpers;
using FluentValidation;
using Datadog.Trace.Annotations;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Description;
using EM.DTO.EquityHolderAttribute;

namespace EM.Services.Controllers
{
    /// <summary>
    /// Handles Grant Attribute http verb end-point.
    /// </summary>
    [RoutePrefix("GrantAttribute")]
    public class GrantAttributeController : BaseController
    {
        private const string InvalidCreateParam = "Invalid request.";

        private readonly IGrantAttributeService _grantAttributeService;

        /// <summary>
        /// Injecting end-point dependency.
        /// </summary>
        public GrantAttributeController(
            IGrantAttributeService grantAttributeService)
        {
            _grantAttributeService = grantAttributeService;
        }

        /// <summary>
        /// Create a new grant attribute.
        /// </summary>
        /// <param name="createDto"></param>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="400">Error(s) while creating the grant attribute. See validation results.</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        /// <response code="500">Unhandled exception occurred.</response>
        [HttpPost]
        [Route("")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public async Task<HttpResponseMessage> CreateGrantAttributeAsync(GrantAttributeCreateDto createDto)
        {
            if (createDto is null)
            {
                return CreateResponseFromResult(ResultErrorFactory.GetErrorResult(InvalidCreateParam));
            }

            var newGrantAttribute = Mapper.Map<GrantAttributeToCreate>(createDto);
            await new GrantAttributeCreateValidator().ValidateAndThrowAsync(newGrantAttribute);
            var result = await _grantAttributeService.CreateGrantAttributeAsync(newGrantAttribute, SessionVars.CompanyID,
                 SessionVars.UserID);
            return CreateResponseFromResult(result);
        }

        /// <summary>
        /// Updates a grant attribute
        /// </summary>
        /// <param name="updateDto"></param>
        /// <returns></returns>
        [HttpPut]
        [Route("")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public async Task<HttpResponseMessage> UpdateGrantAttributeAsync(GrantAttributeUpdateDto updateDto)
        {
            if (updateDto is null)
            {
                return CreateResponseFromResult(ResultErrorFactory.GetErrorResult(InvalidCreateParam));
            }

            var updateGrantAttribute = Mapper.Map<GrantAttributeToUpdate>(updateDto);
            await new GrantAttributeUpdateValidator().ValidateAndThrowAsync(updateGrantAttribute);
            var result = await _grantAttributeService.UpdateGrantAttributeAsync(updateGrantAttribute, SessionVars.CompanyID, SessionVars.UserID);

            return CreateResponseFromResult(result);
        }

        /// <summary>
        /// Deletes the grant attribute with given Id
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        [HttpDelete]
        [Route("")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public async Task<HttpResponseMessage> DeleteGrantAttributesAsync(decimal Id)
        {
            var result = await _grantAttributeService.DeleteGrantAttributeAsync(Id, SessionVars.CompanyID);
            return CreateResponseFromResult(result);
        }

        /// <summary>
        /// Gets a grant attribute by Id
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("id")]
        [ResponseType(typeof(GrantAttributeGetDto))]
        [Trace]
        public async Task<HttpResponseMessage> GetGrantAttributeByIdAsync(decimal Id)
        {
            var attribute = await _grantAttributeService.GetGrantAttributeByIdAsync(Id, SessionVars.CompanyID);
            var grantAttribute = Mapper.Map<GrantAttributeGetDto>(attribute);
            return Request.CreateResponse(grantAttribute);
        }

        /// <summary>
        /// Gets a list of grant attributes names
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("names")]
        [ResponseType(typeof(IList<GrantAttributeNameGetDto>))]
        [Trace]
        public async Task<HttpResponseMessage> GetGrantAttributeNamesAsync()
        {
            var attributeNames = await _grantAttributeService.GetGrantAttributeNamesAsync(SessionVars.CompanyID);
            var grantAttributeNames = Mapper.Map<IList<GrantAttributeNameGetDto>>(attributeNames);
            return Request.CreateResponseMessage(grantAttributeNames);
        }

        /// <summary>
        /// Gets a list of grant attributes
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        /// <response code="500">Unhandled exception occurred.</response>
        [HttpGet]
        [Route("")]
        [ResponseType(typeof(IList<GrantAttributeGetDto>))]
        [Trace]
        public async Task<HttpResponseMessage> GetGrantAttributesAsync(CancellationToken ct)
        {
            var attributes = await _grantAttributeService.GetGrantAttributesAsync(SessionVars.CompanyID, ct);
            var grantAttributes = Mapper.Map<IList<GrantAttributeGetDto>>(attributes);
            return Request.CreateResponseMessage(grantAttributes);
        }

        /// <summary>
        /// Gets a list of grant attributes datatypes
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        /// <response code="500">Unhandled exception occurred.</response>
        [HttpGet]
        [Route("")]
        [ResponseType(typeof(IList<GrantAttributeDataTypeDto>))]
        [Trace]
        public async Task<HttpResponseMessage> GetGrantAttributeListValueAsync(decimal attributeId, CancellationToken ct)
        {
            var lstGrantAttributeValue = await _grantAttributeService.GetGrantAttributeListValueAsync(attributeId, SessionVars.CompanyID, ct);
            var listValue = Mapper.Map<IList<GrantAttributeListValueDto>>(lstGrantAttributeValue);
            return Request.CreateResponseMessage(listValue);
        }

        /// <summary>
        /// Get Values for Autocomplete
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        /// <response code="500">Unhandled exception occurred.</response>
        [HttpGet]
        [Route("Autocomplete")]
        [ResponseType(typeof(IList<GrantAttributeAutocompleteDto>))]
        [Trace]
        public async Task<HttpResponseMessage> GetGrantAttributeForAutocomplete()
        {
            var grantAttribute = await _grantAttributeService.GetGrantAttributeForAutocomplete(SessionVars.CompanyID);
            var result = Mapper.Map<IList<GrantAttributeAutocompleteDto>>(grantAttribute);
            return Request.CreateResponseMessage(result);
        }

        /// <summary>
        /// Update display order of Grant Attributes
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        /// <response code="500">Unhandled exception occurred.</response>
        [HttpPut]
        [Route("DisplayOrder")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public async Task<HttpResponseMessage> UpdateGrantAttributeDisplayOrderAsync(IList<GrantAttributeDisplayOrderUpdateDTO> updateOrderDto, CancellationToken ct)
        {
            var newGrantAttributeAttributeOrders = Mapper.Map<IList<GrantAttributeDisplayOrderToUpdate>>(updateOrderDto);
            var result = await _grantAttributeService.UpdateAttributeDisplayOrderAsync(newGrantAttributeAttributeOrders, SessionVars.CompanyID,
                 SessionVars.UserID, ct);
            return CreateResponseFromResult(result);
        }
        
        /// <summary>
         /// Gets grant attribute mapping values of a specified grant attribute 
         /// </summary>
         /// <returns></returns>
         /// <response code="200">OK</response>
         /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
         /// <response code="500">Unhandled exception occurred.</response>
        [HttpGet]
        [Route("{grantAttributeId:int}/grantAttributeValues")]
        [ResponseType(typeof(IList<GrantAttributeValuesMappingGetDto>))]
        [Trace]
        public async Task<HttpResponseMessage> GetEquityHolderAttributeValuesByIdAsync(decimal grantAttributeId)
        {
            var attributeValues = await _grantAttributeService.GetGrantAttributeValuesByIdAsync(grantAttributeId, SessionVars.CompanyID);
            var participantAttributeValues = Mapper.Map<IList<GrantAttributeValuesMappingGetDto>>(attributeValues);
            return Request.CreateResponse(participantAttributeValues);
        }

    }
}