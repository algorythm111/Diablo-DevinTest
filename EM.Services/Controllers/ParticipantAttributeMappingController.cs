using AutoMapper;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Services;
using EM.BusinessLogic.ParticipantAttribute;
using EM.DTO.ParticipantAttribute;
using EM.Services.Helpers;
using FluentValidation;
using NewRelic.Api.Agent;
using Newtonsoft.Json;
using Serilog;
using System;
using System.Collections.Generic;
using System.Net;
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
        private const string ErrorWhileProcessing = "There was an error while processing your request.";
        private const string ErrorWhileFetching = "There was an error while fetching participant attributes.";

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
            try
            {
                var mappingHistories = await _participantAttributeMappingService.GetAllPaMappingForHistoryAsync(SessionVars.CompanyID, equityHolderId, attributeId);
                var participantAttribute = Mapper.Map<IList<ParticipantAttributeHistoryDto>>(mappingHistories);
                return Request.CreateResponseMessage(participantAttribute);
            }
            catch (Exception ex)
            {
                var errResult = new ResultErrorFactory();
                Log.Error(ex, ErrorWhileProcessing);
                errResult.GetErrorResult(new[] { ErrorWhileProcessing });
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }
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
            try
            {
                if (historyUpdateDto is null)
                    throw new ValidationException(InvalidRequest);

                var historyToUpdate = Mapper.Map<ParticipantAttributeHistoryToUpdate>(historyUpdateDto);
                var result = await historyToUpdate.SaveAsync(SessionVars.CompanyID, SessionVars.UserID, _participantAttributeMappingService);

                return CreateResponseFromResult(result);
            }
            catch (ValidationException ex)
            {
                var errResult = new ResultErrorFactory();
                var result = errResult.GetErrorResult(new[] { ex.Message });
                return CreateResponseFromResult(result);
            }

            catch (Exception ex)
            {
                var errResult = new ResultErrorFactory();
                Log.Error(ex, ErrorWhileProcessing);
                var result = errResult.GetErrorResult(new[] { ErrorWhileProcessing });
                return CreateResponseFromResult(result);
            }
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
            try
            {
                var historyIds = new List<ParticipantAttributeValueType>();
                for (int i = 0; i < Request.RequestUri.ParseQueryString().Count; i++)
                {
                    var reqValue = Request.RequestUri.ParseQueryString().Get(i);
                    historyIds.Add(JsonConvert.DeserializeObject<ParticipantAttributeValueType>(reqValue));

                }
                var result = await _participantAttributeMappingService.DeletePaMappingHistoryAsync(mappingId, historyIds, SessionVars.UserID);
                return CreateResponseFromResult(result);
            }
            catch (Exception ex)
            {
                var errResult = new ResultErrorFactory();
                Log.Error(ex, ErrorWhileProcessing);
                errResult.GetErrorResult(new[] { ErrorWhileProcessing });
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }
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
            try
            {
                var pa = await _participantAttributeMappingService.GetParticipantAttributeForAutocomplete(SessionVars.CompanyID);
                var result = Mapper.Map<IList<ParticipantAttributeAutocompleteDto>>(pa);
                var res = Request.CreateResponseMessage(result);
                return res;
            }
            catch (Exception ex)
            {
                var errResult = new ResultErrorFactory();
                Log.Error(ex, ErrorWhileProcessing);
                errResult.GetErrorResult(new[] { ErrorWhileProcessing });
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }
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
            try
            {
                var attributeValues = await _participantAttributeMappingService.GetParticipantAttributeValuesByIdAsync(participantAttributeId, SessionVars.CompanyID);
                var participantAttributeValues = Mapper.Map<IList<ParticipantAttributeParticipantMappingGetDto>>(attributeValues);
                return Request.CreateResponse(participantAttributeValues);
            }
            catch (Exception ex)
            {
                var errResult = new ResultErrorFactory();
                Log.Error(ex, ErrorWhileFetching);
                errResult.GetErrorResult(new[] { ErrorWhileFetching });
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }
        }
    }
}