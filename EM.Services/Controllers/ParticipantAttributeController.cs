using AutoMapper;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Services;
using EM.BusinessLogic.ParticipantAttribute;
using EM.DTO.ParticipantAttribute;
using EM.Services.Helpers;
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
    [RoutePrefix("ParticipantAttribute")]
    public class ParticipantAttributeController : BaseController
    {
        private const string InvalidCreateParam = "Invalid request.";

        private readonly IParticipantAttributeService _participantAttributeService;

        /// <summary>
        /// Injecting end-point dependency.
        /// </summary>
        public ParticipantAttributeController(IParticipantAttributeService participantAttributeService)
        {
            _participantAttributeService = participantAttributeService;
        }

        /// <summary>
        /// Create a new participant attribute.
        /// </summary>
        /// <param name="createDto"></param>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="400">Error(s) while creating the participant attribute. See validation results.</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        /// <response code="500">Unhandled exception occurred.</response>
        [HttpPost]
        [Route("")]
        [ResponseType(typeof(ISaveResult))]
        [Transaction(Web = true)]
        public async Task<HttpResponseMessage> CreateParticipantAttributeAsync(ParticipantAttributeCreateDto createDto)
        {
            if (createDto is null)
                return CreateResponseFromResult(ResultErrorFactory.GetErrorResult(InvalidCreateParam));

            var newParticipantAttribute = Mapper.Map<ParticipantAttributeToCreate>(createDto);
            var result = await newParticipantAttribute.SaveAsync(_participantAttributeService, SessionVars.CompanyID,
                 SessionVars.UserID);

            return CreateResponseFromResult(result);
        }

        /// <summary>
        /// Update participant attribute.
        /// </summary>
        /// <param name="updateDto"></param>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="400">Error(s) while creating the participant attribute. See validation results.</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        /// <response code="500">Unhandled exception occurred.</response>
        [HttpPut]
        [Route("")]
        [ResponseType(typeof(ISaveResult))]
        [Transaction(Web = true)]
        public async Task<HttpResponseMessage> UpdateParticipantAttributeAsync(ParticipantAttributeUpdateDto updateDto)
        {
            if (updateDto is null)
                return CreateResponseFromResult(ResultErrorFactory.GetErrorResult(InvalidCreateParam));

            var newParticipantAttribute = Mapper.Map<ParticipantAttributeToUpdate>(updateDto);
            var result = await newParticipantAttribute.UpdateAsync(_participantAttributeService, SessionVars.CompanyID,
                 SessionVars.UserID);

            return CreateResponseFromResult(result);
        }

        /// <summary>
        /// Update Participant Attribute Display Order
        /// </summary>
        /// <param name="updateOrderDto"></param>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="400">Error(s) while updating the participant attribute display order. See validation results.</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        /// <response code="500">Unhandled exception occurred.</response>
        [HttpPut]
        [Route("displayorder")]
        [ResponseType(typeof(ISaveResult))]
        [Transaction(Web = true)]
        public async Task<HttpResponseMessage> UpdateParticipantDisplayOrderAsync(IList<ParticipantAttributeDisplayOrderUpdateDTO> updateOrderDto)
        {
            var newParticipantAttributeOrders = Mapper.Map<IList<ParticipantAttributeDisplayOrderToUpdate>>(updateOrderDto);
            var result = await _participantAttributeService.UpdatePADisplayOrderAsync(newParticipantAttributeOrders, SessionVars.CompanyID,
                 SessionVars.UserID);
            return CreateResponseFromResult(result);
        }

        /// <summary>
        /// Gets a list of participant attributes
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        /// <response code="500">Unhandled exception occurred.</response>
        [HttpDelete]
        [Route("{id:int}")]
        [ResponseType(typeof(ISaveResult))]
        [Transaction(Web = true)]
        public async Task<HttpResponseMessage> DeleteParticipantAttributesAsync(decimal id)
        {
            var result = await _participantAttributeService.DeleteParticipantAttributeAsync(id);
            return CreateResponseFromResult(result);
        }

        /// <summary>
        /// Gets a list of participant attributes
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        /// <response code="500">Unhandled exception occurred.</response>
        [HttpGet]
        [Route("")]
        [ResponseType(typeof(IList<ParticipantAttributeGetDto>))]
        [Transaction(Web = true)]
        public async Task<HttpResponseMessage> GetParticipantAttributesAsync()
        {
            var attributes = await _participantAttributeService.GetParticipantAttributesAsync(SessionVars.CompanyID);
            var participantAttributes = Mapper.Map<IList<ParticipantAttributeGetDto>>(attributes);
            return Request.CreateResponseMessage(participantAttributes);
        }

        /// <summary>
        /// Gets a participant attributes from Id
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        /// <response code="500">Unhandled exception occurred.</response>
        [HttpGet]
        [Route("{id:int}")]
        [ResponseType(typeof(ParticipantAttributeGetDto))]
        [Transaction(Web = true)]
        public async Task<HttpResponseMessage> GetParticipantAttributeByIdAsync(decimal id)
        {
            var attributes = await _participantAttributeService.GetParticipantAttributeByIdAsync(id);
            var participantAttribute = Mapper.Map<ParticipantAttributeGetDto>(attributes);
            return Request.CreateResponse(participantAttribute);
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
        [ResponseType(typeof(IList<ParticipantAttributeNameGetDto>))]
        [Transaction(Web = true)]
        public async Task<HttpResponseMessage> GetParticipantAttributeNamesAsync()
        {
            var attributes = await _participantAttributeService.GetParticipantAttributeNamesAsync(SessionVars.CompanyID);
            var participantAttributes = Mapper.Map<IList<ParticipantAttributeNameGetDto>>(attributes);
            return Request.CreateResponseMessage(participantAttributes);
        }

    }
}