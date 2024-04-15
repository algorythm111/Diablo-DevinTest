using AutoMapper;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces.Services;
using EM.Services.Helpers;
using Serilog;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Description;
using EM.DTO.FieldLevelRestriction;
using NewRelic.Api.Agent;
using EM.BusinessLogic.Interfaces.Results;
using EM.DTO;

namespace EM.Services.Controllers
{
    /// <summary>
    /// Handles Field Level Restriction http verb end-point.
    /// </summary>
    [RoutePrefix("FieldLevelRestrictionMasking")]
    public class FieldLevelRestrictionMaskingController : BaseController
    {
        private const string ErrorWhileFetching = "There was an error while fetching masking entities.";
        private const string ErrorWhileSaving = "There was an error while saving masking entities.";
        private const string InvalidCreateParam = "Invalid request.";

        private readonly IFieldLevelRestrictionMaskingService _fieldLevelRestrictionMaskingService;

        /// <summary>
        /// Injecting end-point dependency.
        /// </summary>
        public FieldLevelRestrictionMaskingController(IFieldLevelRestrictionMaskingService FieldLevelRestrictionMaskingService)
        {
            _fieldLevelRestrictionMaskingService = FieldLevelRestrictionMaskingService;
        }

        /// <summary>
        /// Create Mask Entity
        /// </summary>
        /// <returns>Rule</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPost]
        [ResponseType(typeof(MetaData<List<MaskEntitiesDTO>>))]
        [Route("")]
        [Transaction(Web = true)]
        public HttpResponseMessage CreateMaskEntity(MaskEntitiesDTO MaskEntitiesDTO)
        {
            try
            {
                MaskEntitiesDTO.CompanyId = SessionVars.CompanyID;
                var result = _fieldLevelRestrictionMaskingService.CreateEntity(MaskEntitiesDTO, SessionVars.UserID);
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception ex)
            {
                var errResult = new ResultErrorFactory();
                Log.Error(ex, ErrorWhileSaving);
                errResult.GetErrorResult(new[] { ErrorWhileSaving });
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }
        }



        /// <summary>
        /// Get the list: of Mask entities
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        /// <response code="500">Unhandled exception occurred.</response>
        [HttpGet]
        [Route("")]
        [ResponseType(typeof(IList<MaskEntitiesDTO>))]
        [Transaction(Web = true)]
        public async Task<HttpResponseMessage> GetMaskEntitiesAsync()
        {
            try
            {
                var entities = await _fieldLevelRestrictionMaskingService.GetMaskEntitiesAsync(SessionVars.CompanyID);
                return Request.CreateResponseMessage(entities);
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
        /// Get the members of masking with maskId
        /// </summary>
        /// <param name="maskId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("members")]
        [ResponseType(typeof(IList<MaskMemberDTO>))]
        [Transaction(Web = true)]
        public async Task<HttpResponseMessage> GetMaskMembers([FromUri]decimal maskId)
        {
            try
            {
                var members = await _fieldLevelRestrictionMaskingService.GetMaskMembers(maskId);
                return Request.CreateResponseMessage(members);
            }
            catch(Exception ex)
            {
                var errResult = new ResultErrorFactory();
                Log.Error(ex, ErrorWhileFetching);
                errResult.GetErrorResult(new[] { ErrorWhileFetching });
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }
        }

        /// <summary>
        /// Save maskings
        /// </summary>
        /// <param name="masking"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("members")]
        [ResponseType(typeof(ISaveResult))]
        [Transaction(Web = true)]
        public async Task<HttpResponseMessage> SaveMasking(SaveMaskingDTO masking)
        {
            try
            {
                var members = await _fieldLevelRestrictionMaskingService.SaveMasking(masking, SessionVars.UserID);
                return Request.CreateResponseMessage(members);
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