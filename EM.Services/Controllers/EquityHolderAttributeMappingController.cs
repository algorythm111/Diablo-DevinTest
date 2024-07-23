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
    /// Handles Equity-Holder Attribute Mapping http verb end-point.
    /// </summary>
    [RoutePrefix("EquityHolderAttributeMapping")]
    public class EquityHolderAttributeMappingController : BaseController
    {
        private const string InvalidRequest = "Invalid Request.";
        private readonly IEquityHolderAttributeMappingService _equityHolderAttributeMappingService;

        /// <summary>
        /// Injecting end-point dependency.
        /// </summary>
        public EquityHolderAttributeMappingController(IEquityHolderAttributeMappingService equityHolderAttributeMappingService)
        {
            _equityHolderAttributeMappingService = equityHolderAttributeMappingService;
        }

        /// <summary>
        /// Get Equity-Holder Mapping value including historical values.
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        /// <response code="500">Unhandled exception occurred.</response>
        [HttpGet]
        [Route("{equityHolderId:decimal}/Histories/{attributeId:decimal}")]
        [ResponseType(typeof(IList<EquityHolderAttributeHistoryDto>))]
        [Transaction(Web = true)]
        public async Task<HttpResponseMessage> GetAllEquityHolderAttributeMappingForHistoryAsync(decimal equityHolderId, decimal attributeId)
        {
            var mappingHistories = await _equityHolderAttributeMappingService.GetAllEquityHolderAttributeMappingForHistoryAsync(SessionVars.CompanyID, equityHolderId, attributeId);
            var equityHolderAttribute = Mapper.Map<IList<EquityHolderAttributeHistoryDto>>(mappingHistories);
            return Request.CreateResponseMessage(equityHolderAttribute);
        }

        /// <summary>
        ///  Update historic data of Equity-Holder Mapping.
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        /// <response code="500">Unhandled exception occurred.</response>
        [HttpPut]
        [Route("")]
        [ResponseType(typeof(ISaveResult))]
        [Transaction(Web = true)]
        public async Task<HttpResponseMessage> UpdateEquityHolderAttributeMappingHistoricalDataAsync(EquityHolderAttributeHistoryUpdateDto historyUpdateDto)
        {
            if (historyUpdateDto is null)
                return CreateResponseFromResult(ResultErrorFactory.GetErrorResult(InvalidRequest));

            var historyToUpdate = Mapper.Map<EquityHolderAttributeHistoryToUpdate>(historyUpdateDto);
            await new EquityHolderAttributeHistoryValidator().ValidateAndThrowAsync(historyToUpdate);

            var result = await _equityHolderAttributeMappingService.UpdateEquityHolderAttributeMappingHistoricalDataAsync(SessionVars.CompanyID, SessionVars.UserID, historyToUpdate);

            return CreateResponseFromResult(result);
        }

        /// <summary>
        /// Delete equity-holder attribute mapping history.
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        /// <response code="500">Unhandled exception occurred.</response>
        [HttpPost]
        [Route("{mappingId:decimal}/delete")]
        [ResponseType(typeof(ISaveResult))]
        [Transaction(Web = true)]
        public async Task<HttpResponseMessage> DeleteEquityHolderAttributeMappingHistoryAsync(decimal mappingId, [FromBody] IList<EquityHolderAttributeValueType> historyIds)
        {
            var result = await _equityHolderAttributeMappingService.DeleteEquityHolderAttributeMappingHistoryAsync(mappingId, historyIds, SessionVars.UserID, SessionVars.CompanyID);
            return CreateResponseFromResult(result);
        }

        /// <summary>
        /// Get Values for Autocomplete
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        /// <response code="500">Unhandled exception occurred.</response>
        [HttpGet]
        [Route("")]
        [ResponseType(typeof(IList<EquityHolderAttributeAutocompleteDto>))]
        [Transaction(Web = true)]
        public async Task<HttpResponseMessage> GetEquityHolderAttributeForAutocomplete()
        {
            var pa = await _equityHolderAttributeMappingService.GetEquityHolderAttributeForAutocomplete(SessionVars.CompanyID);
            var result = Mapper.Map<IList<EquityHolderAttributeAutocompleteDto>>(pa);
            var res = Request.CreateResponseMessage(result);
            return res;
        }

        /// <summary>
        /// Gets participant attribute mapping values of a specified participant attribute 
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        /// <response code="500">Unhandled exception occurred.</response>
        [HttpGet]
        [Route("{equityholderAttributeId:int}/participantValues")]
        [ResponseType(typeof(IList<EquityHolderAttributeParticipantMappingGetDto>))]
        [Transaction(Web = true)]
        public async Task<HttpResponseMessage> GetEquityHolderAttributeValuesByIdAsync(decimal equityholderAttributeId)
        {
            var attributeValues = await _equityHolderAttributeMappingService.GetEquityHolderAttributeValuesByIdAsync(equityholderAttributeId, SessionVars.CompanyID);
            var participantAttributeValues = Mapper.Map<IList<EquityHolderAttributeParticipantMappingGetDto>>(attributeValues);
            return Request.CreateResponse(participantAttributeValues);
        }
    }
}