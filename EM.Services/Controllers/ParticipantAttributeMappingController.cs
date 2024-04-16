using AutoMapper;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces.Services;
using EM.DTO.ParticipantAttribute;
using NewRelic.Api.Agent;
using Serilog;
using System;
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
        private const string ErrorWhileFetching = "There was an error while fetching participant attributes mapping history.";
        private readonly IParticipantAttributeMappingService _participantAttributeMappingService;

        /// <summary>
        /// Injecting end-point dependency.
        /// </summary>
        public ParticipantAttributeMappingController(IParticipantAttributeMappingService participantAttributeMappingService)
        {
            _participantAttributeMappingService = participantAttributeMappingService;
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
        public async Task<HttpResponseMessage> GetAllPaMappingForHistoryAsync(decimal id)
        {
            try
            {
                var attributes = await _participantAttributeMappingService.GetAllPaMappingForHistoryAsync(0, 0, 0);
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
        public async Task<HttpResponseMessage> UpdatePaMappingHistoricalDataAsync(decimal id)
        {
            try
            {
                var attributes = await _participantAttributeMappingService.UpdatePaMappingHistoricalDataAsync(null);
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
        public async Task<HttpResponseMessage> DeletePaMappingHistoryAsync(decimal id)
        {
            try
            {
                var attributes = await _participantAttributeMappingService.DeletePaMappingHistoryAsync(id);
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
    }
}