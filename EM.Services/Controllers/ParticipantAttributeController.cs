using AutoMapper;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Services;
using EM.BusinessLogic.ParticipantAttribute;
using EM.DTO.ParticipantAttribute;
using EM.Services.Helpers;
using FluentValidation;
using NewRelic.Api.Agent;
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
    /// Handles Participant Attribute http verb end-point.
    /// </summary>
    [RoutePrefix("ParticipantAttribute")]
    public class ParticipantAttributeController : BaseController
    {
        private const string ErrorWhileSaving = "There was an error while saving participant attribute.";
        private const string ErrorWhileFetching = "There was an error while fetching participant attributes.";
        private const string InvalidCreateParam = "Invalid request.";
        private const string ErrorWhileDeleting = "There was an error while deleting participant attribute.";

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
            try
            {
                if (createDto is null)
                    throw new ValidationException(InvalidCreateParam);

                var newParticipantAttribute = Mapper.Map<ParticipantAttributeToCreate>(createDto);
                var result = await newParticipantAttribute.SaveAsync(_participantAttributeService, SessionVars.CompanyID,
                     SessionVars.UserID);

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
                Log.Error(ex, ErrorWhileSaving);
                var result = errResult.GetErrorResult(new[] { ErrorWhileSaving });
                return CreateResponseFromResult(result);
            }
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
            try
            {
                if (updateDto is null)
                    throw new ValidationException(InvalidCreateParam);

                var newParticipantAttribute = Mapper.Map<ParticipantAttributeToUpdate>(updateDto);
                var result = await newParticipantAttribute.UpdateAsync(_participantAttributeService, SessionVars.CompanyID,
                     SessionVars.UserID);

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
                Log.Error(ex, ErrorWhileSaving);
                var result = errResult.GetErrorResult(new[] { ErrorWhileSaving });
                return CreateResponseFromResult(result);
            }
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
            try
            {
                var result = await _participantAttributeService.DeleteParticipantAttributeAsync(id);
                return CreateResponseFromResult(result);
            }
            catch (Exception ex)
            {
                var errResult = new ResultErrorFactory();
                Log.Error(ex, ErrorWhileDeleting);
                errResult.GetErrorResult(new[] { ErrorWhileDeleting });
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }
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
            try
            {
                var attributes = await _participantAttributeService.GetParticipantAttributesAsync(SessionVars.CompanyID);
                var participantAttributes = Mapper.Map<IList<ParticipantAttributeGetDto>>(attributes);
                return Request.CreateResponseMessage(participantAttributes);
            }
            catch (Exception ex)
            {
                var errResult = new ResultErrorFactory();
                Log.Error(ex, ErrorWhileFetching);
                errResult.GetErrorResult(new[] { ErrorWhileFetching });
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }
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
            try
            {
                var attributes = await _participantAttributeService.GetParticipantAttributeByIdAsync(id);
                var participantAttribute = Mapper.Map<ParticipantAttributeGetDto>(attributes);
                return Request.CreateResponse(participantAttribute);
            }
            catch (Exception ex)
            {
                var errResult = new ResultErrorFactory();
                Log.Error(ex, ErrorWhileFetching);
                errResult.GetErrorResult(new[] { ErrorWhileFetching });
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }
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
            try
            {
                var attributes = await _participantAttributeService.GetParticipantAttributeNamesAsync(SessionVars.CompanyID);
                var participantAttributes = Mapper.Map<IList<ParticipantAttributeNameGetDto>>(attributes);
                return Request.CreateResponseMessage(participantAttributes);
            }
            catch (Exception ex)
            {
                var errResult = new ResultErrorFactory();
                Log.Error(ex, ErrorWhileFetching);
                errResult.GetErrorResult(new[] { ErrorWhileFetching });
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
        [Route("participantValues/{participantAttributeId:int}")]
        [ResponseType(typeof(IList<ParticipantAttributeParticipantMappingGetDto >))]
        [Transaction(Web = true)]
        public async Task<HttpResponseMessage> GetParticipantAttributeValuesByIdAsync(decimal participantAttributeId)
        {
            try
            {
                var attributeValues = await _participantAttributeService.GetParticipantAttributeValuesByIdAsync(participantAttributeId, SessionVars.CompanyID);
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