using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Web.Http.Description;
using System.Web.Http;
using System.Net;
using System.Threading.Tasks;
using NewRelic.Api.Agent;
using EM.BusinessLogic.Interfaces.Services;
using EM.BusinessLogic.Interfaces.Results;
using EM.DTO.FieldLevelRestriction;
using EM.Entities.Results;
using EM.Services.Helpers;
using AutoMapper;
using EM.BusinessLogic.ReportRestriction;
using EM.BusinessLogic.FieldLevelRestriction;
using EM.DTO.ReportRestriction;
using NHibernate.Criterion;
using EM.BusinessLogic.Services;
using EM.BusinessLogic.FieldLevelRestriction.Validation;
using FluentValidation;
using System.Reflection;
using NHibernate.Util;
using System.Linq;
using EM.DTO;

namespace EM.Services.Controllers
{
    /// <summary>
    /// Handles User Restriction http verb end-point.
    /// </summary>
    [RoutePrefix("Restriction")]
    public class RestrictionController : BaseController
    {
        private readonly IRestrictionService _restrictionService;
        
        /// <summary>
        /// Constructor for DI.
        /// </summary>
        public RestrictionController(IRestrictionService restrictionService)
        {
            _restrictionService = restrictionService;
        }

        /// <summary>
        /// Retrieves the user for assignment.
        /// </summary>
        /// <returns>List Of Users</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("Users")]
        [ResponseType(typeof(List<UserRestrictionResponseDTO>))]
        [Transaction(Web = true)]
        public async Task<HttpResponseMessage> GetUsers()
        {
            var users = await _restrictionService.GetUserRestrictionsAsync(SessionVars.CompanyID);
            var responses = Mapper.Map<IList<UserRestrictionsToGet>, IList<UserRestrictionResponseDTO>>(users) as List<UserRestrictionResponseDTO>;


            //MaskingHelper helper = new MaskingHelper();
            //helper.Mask<IList<UserRestrictionResponseDTO>>(responses);

            var v = Request.CreateResponseMessage(responses);
            return v;
        }

        /// <summary>
        /// Saves the Restriction against List of Users.
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPost]
        [Route("")]
        [ResponseType(typeof(ISaveResult))]
        [Transaction(Web = true)]
        public async Task<HttpResponseMessage> Save(UserRestrictionRequestDTO userRestrictionRequestDTO)
        {
            ISaveResult result;
            try
            {
                var userRestrictionsToSave = Mapper.Map<UserRestrictionsToSave>(userRestrictionRequestDTO);
                new UserRestrictionsToSaveValidator().ValidateAndThrow(userRestrictionsToSave);
                result = await userRestrictionsToSave.SaveAsync(_restrictionService, SessionVars.UserID);
            }
            catch (Exception)
            {
                var errResult = new SaveResult();
                errResult.Errors.Add("There was an error applying restrictions.");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }
            return CreateResponseFromResult(result);
        }
    }
}