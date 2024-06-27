using AutoMapper;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Services;
using EM.BusinessLogic.ParticipantAttribute;
using EM.DTO.ParticipantAttribute;
using EM.Services.Helpers;
using NewRelic.Api.Agent;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Description;

namespace EM.Services.Controllers
{
    /// <summary>
    /// Handles Participant Attribute Mapping http verb end-point.
    /// </summary>
    [RoutePrefix("PAMapping")]
    public class ParticipantAttributeMappingController : BaseController
    {
        private const string InvalidRequest = "Invalid Request.";
        private readonly IParticipantAttributeMappingService _participantAttributeMappingService;

        /// <summary>
        /// Injecting end-point dependency.
        /// </summary>
        public ParticipantAttributeMappingController(IParticipantAttributeMappingService participantAttributeMappingService)
        {
            _participantAttributeMappingService = participantAttributeMappingService;
        }

        /// <summary>
        /// Get PA Mapping value including historical values.
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        /// <response code="500">Unhandled exception occurred.</response>
        [HttpGet]
        [Route("{equityHolderId:decimal}/Histories/{attributeId:decimal}")]
        [ResponseType(typeof(IList<ParticipantAttributeHistoryDto>))]
        [Transaction(Web = true)]
        public async Task<HttpResponseMessage> GetAllPaMappingForHistoryAsync(decimal equityHolderId, decimal attributeId)
        {
            var mappingHistories = await _participantAttributeMappingService.GetAllPaMappingForHistoryAsync(SessionVars.CompanyID, equityHolderId, attributeId);
            var participantAttribute = Mapper.Map<IList<ParticipantAttributeHistoryDto>>(mappingHistories);
            return Request.CreateResponseMessage(participantAttribute);
        }

        /// <summary>
        ///  Update historic data of PA Mapping.
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        /// <response code="500">Unhandled exception occurred.</response>
        [HttpPut]
        [Route("")]
        [ResponseType(typeof(ISaveResult))]
        [Transaction(Web = true)]
        public async Task<HttpResponseMessage> UpdatePaMappingHistoricalDataAsync(ParticipantAttributeHistoryUpdateDto historyUpdateDto)
        {
            if (historyUpdateDto is null)
                return CreateResponseFromResult(ResultErrorFactory.GetErrorResult(InvalidRequest));

            var historyToUpdate = Mapper.Map<ParticipantAttributeHistoryToUpdate>(historyUpdateDto);
            var result = await historyToUpdate.SaveAsync(SessionVars.CompanyID, SessionVars.UserID, _participantAttributeMappingService);

            return CreateResponseFromResult(result);
        }

        /// <summary>
        /// Delete participant attribute mapping history.
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        /// <response code="500">Unhandled exception occurred.</response>
        [HttpDelete]
        [Route("{mappingId:decimal}")]
        [ResponseType(typeof(ISaveResult))]
        [Transaction(Web = true)]
        public async Task<HttpResponseMessage> DeletePaMappingHistoryAsync(decimal mappingId)
        {
            var historyIds = new List<ParticipantAttributeValueType>();
            for (var i = 0; i < Request.RequestUri.ParseQueryString().Count; i++)
            {
                var reqValue = Request.RequestUri.ParseQueryString().Get(i);
                historyIds.Add(JsonConvert.DeserializeObject<ParticipantAttributeValueType>(reqValue));
            }

            var result = await _participantAttributeMappingService.DeletePaMappingHistoryAsync(mappingId, historyIds, SessionVars.UserID);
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
        [ResponseType(typeof(IList<ParticipantAttributeAutocompleteDto>))]
        [Transaction(Web = true)]
        public async Task<HttpResponseMessage> GetParticipantAttributeForAutocomplete()
        {
            var pa = await _participantAttributeMappingService.GetParticipantAttributeForAutocomplete(SessionVars.CompanyID);
            var result = Mapper.Map<IList<ParticipantAttributeAutocompleteDto>>(pa);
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
        [Route("{participantAttributeId:int}/participantValues")]
        [ResponseType(typeof(IList<ParticipantAttributeParticipantMappingGetDto>))]
        [Transaction(Web = true)]
        public async Task<HttpResponseMessage> GetParticipantAttributeValuesByIdAsync(decimal participantAttributeId)
        {
            var attributeValues = await _participantAttributeMappingService.GetParticipantAttributeValuesByIdAsync(participantAttributeId, SessionVars.CompanyID);
            var participantAttributeValues = Mapper.Map<IList<ParticipantAttributeParticipantMappingGetDto>>(attributeValues);
            return Request.CreateResponse(participantAttributeValues);
        }
    }
}