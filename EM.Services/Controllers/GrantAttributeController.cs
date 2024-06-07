using AutoMapper;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.GrantAttribute;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Results;
using EM.DTO.GrantAttribute;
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
    /// Handles Grant Attribute http verb end-point.
    /// </summary>
    [RoutePrefix("GrantAttribute")]
    public class GrantAttributeController : BaseController
    {
        private const string ErrorWhileSaving = "There was an error while saving grant attribute.";
        private const string ErrorWhileFetching = "There was an error while fetching grant attributes.";
        private const string InvalidCreateParam = "Invalid request.";

        private readonly IGrantAttributeService _grantAttributeService;

        /// <summary>
        /// Injecting end-point dependency.
        /// </summary>
        public GrantAttributeController(IGrantAttributeService grantAttributeService)
        {
            _grantAttributeService = grantAttributeService;
        }

        /// <summary>
        /// Create a new grant attribute.
        /// </summary>
        /// <param name="createDto"></param>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="400">Error(s) while creating the grant attribute. See validation results.</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        /// <response code="500">Unhandled exception occurred.</response>
        [HttpPost]
        [Route("")]
        [ResponseType(typeof(ISaveResult))]
        [Transaction(Web = true)]
        public async Task<HttpResponseMessage> CreateGrantAttributeAsync(GrantAttributeCreateDto createDto)
        {
            try
            {
                if (createDto is null)
                    throw new ValidationException(InvalidCreateParam);

                var newGrantAttribute = Mapper.Map<GrantAttributeToCreate>(createDto);
                var result = await newGrantAttribute.SaveAsync(_grantAttributeService, SessionVars.CompanyID,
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
        /// Gets a list of grant attributes
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        /// <response code="500">Unhandled exception occurred.</response>
        [HttpGet]
        [Route("")]
        [ResponseType(typeof(IList<GrantAttributeGetDto>))]
        [Transaction(Web = true)]
        public async Task<HttpResponseMessage> GetGrantAttributesAsync()
        {
            try
            {
                var attributes = await _grantAttributeService.GetGrantAttributesAsync(SessionVars.CompanyID);
                var grantAttributes = Mapper.Map<IList<GrantAttributeGetDto>>(attributes);
                return Request.CreateResponseMessage(grantAttributes);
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