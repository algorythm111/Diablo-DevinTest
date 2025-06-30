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
using Datadog.Trace.Annotations;
using EM.BusinessLogic.Interfaces.Results;
using EM.DTO;
using EM.Entities.Results;
using EM.DTO.Logi;
using EM.BusinessLogic.Interfaces.Logi;
using EM.LogiServices.Common;
using EM.Services.Providers;
using System.Web;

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
        private const string InValidMaskEntity = "Invalid Mask Entity.";
        private const string ErrorEntityNotFound = "Entity not found";
        private const string ErrorWhileUpdating = "Error while updating";

        private readonly IFieldLevelRestrictionMaskingService _fieldLevelRestrictionMaskingService;
        private readonly ILogiAccountService _logiAccountService;
        private readonly ISessionProvider _sessionProvider;

        /// <summary>
        /// Injecting end-point dependency.
        /// </summary>
        public FieldLevelRestrictionMaskingController(IFieldLevelRestrictionMaskingService FieldLevelRestrictionMaskingService,
            ILogiAccountService logiAccountService, ISessionProvider sessionProvider)
        {
            _fieldLevelRestrictionMaskingService = FieldLevelRestrictionMaskingService;
            _logiAccountService = logiAccountService;
            _sessionProvider = sessionProvider;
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
        [Trace]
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
        /// Updating Mask Entity
        /// </summary>
        /// <param name="maskEntitiesDTO"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPut]
        [ResponseType(typeof(MetaData<MaskEntitiesDTO>))]
        [Route("")]
        [Trace]
        public HttpResponseMessage UpdateMaskEntity([FromBody] MaskEntitiesDTO maskEntitiesDTO)
        {
            try
            {
                maskEntitiesDTO.CompanyId = SessionVars.CompanyID;
                var result = _fieldLevelRestrictionMaskingService.UpdateEntity(maskEntitiesDTO, SessionVars.UserID);
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ErrorWhileUpdating);
                var errResult = new ResultErrorFactory();
                errResult.GetErrorResult(new[] { ErrorWhileUpdating });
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
        [Trace]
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
        [Trace]
        public async Task<HttpResponseMessage> GetMaskMembers([FromUri] decimal maskId)
        {
            try
            {
                var logiSessionId = "";
                if (string.IsNullOrWhiteSpace(SessionVars.LogiSessionId))
                {
                    LogiAccountDto account = new LogiAccountDto(SessionVars.LoginID, SessionVars.UserID, SessionVars.CompanyID,
                                                                           SessionVars.RoleID, SessionVars.SecurityLevel, SessionVars.SUID);
                    var result = await _logiAccountService.AccountSession(account);
                    if (result.IsSuccess)
                    {
                        // Saving them to Current httpContext so that later down at Logi service project we can fetch and use them
                        logiSessionId = result.Result;
                        HttpContext.Current.Items[LogiConstants.LOGISESSIONID] = logiSessionId;

                        //Save logi session to oracle session
                        var dbresult = await _sessionProvider.UpdateDbSessionAttributes(new List<KeyValuePair<string, object>> { new KeyValuePair<string, object>(LogiConstants.LOGISESSIONID, result.Result), }, SessionVars.SessionID);

                        RequestContext.Principal.Identity.CreateSessionValues();
                    }
                }
                else
                { 
                    logiSessionId = SessionVars.LogiSessionId; 
                }

                var members = await _fieldLevelRestrictionMaskingService.GetMaskMembers(maskId, SessionVars.CompanyID, logiSessionId);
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

        /// <summary>
        /// Save maskings
        /// </summary>
        /// <param name="masking"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("members")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public async Task<HttpResponseMessage> SaveMasking(SaveMaskingDTO masking)
        {
            try
            {
                var members = await _fieldLevelRestrictionMaskingService.SaveMasking(masking, SessionVars.UserID, SessionVars.CompanyID);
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
        /// <summary>
        /// Delete Mask Entity
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="400">Errors occurred while deleting mask entity. See validation error results.</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        /// <response code="500">Unhandled exception occurred.</response>
        [HttpDelete]
        [Route("")]
        [ResponseType(typeof(ISaveResult))]
        public async Task<HttpResponseMessage> DeleteMaskEntities([FromUri] List<int> maskIds)
        {
            ISaveResult result;
            try
            {
                var errResult = new ResultErrorFactory();
                result = await _fieldLevelRestrictionMaskingService.DeleteMaskEntities(SessionVars.CompanyID, SessionVars.UserID, maskIds);
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Unexpected error while deleting mask entities.");
                var errResult = new SaveResult();
                errResult.Errors.Add("Unexpected error while deleting mask entities.");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }
        }
    }
}