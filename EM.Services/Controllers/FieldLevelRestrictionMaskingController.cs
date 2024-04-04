using AutoMapper;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces.Services;
using EM.BusinessLogic.Services;
using EM.DTO.ParticipantAttribute;
using EM.Services.Helpers;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using System.Web.Http.Description;
using System.EnterpriseServices;
using EM.DTO.FieldLevelRestriction;

namespace EM.Services.Controllers
{
    /// <summary>
    /// Handles Field Level Restriction http verb end-point.
    /// </summary>
    [RoutePrefix("FieldLevelRestriction")]
    public class FieldLevelRestrictionMaskingController : BaseController
    {
        private const string ErrorWhileFetching = "There was an error while fetching masking entities.";
        private readonly IFieldLevelRestrictionService _fieldLevelRestrictionService;

        /// <summary>
        /// Injecting end-point dependency.
        /// </summary>
        public FieldLevelRestrictionMaskingController(IFieldLevelRestrictionService FieldLevelRestrictionService)
        {
            _fieldLevelRestrictionService = FieldLevelRestrictionService;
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
       // [Transaction(Web = true)]
        public async Task<HttpResponseMessage> GetMaskEntitiesAsync()
        {
            try
            {
                var entities = await _fieldLevelRestrictionService.GetMaskEntitiesAsync(SessionVars.CompanyID);
                var maskAttributes = Mapper.Map<IList<MaskEntitiesDTO>>(entities);
                return Request.CreateResponseMessage(maskAttributes);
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