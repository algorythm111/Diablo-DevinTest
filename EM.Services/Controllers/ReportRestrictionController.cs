using AutoMapper;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.FxRates;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Services;
using EM.BusinessLogic.ReportRestriction;
using EM.BusinessLogic.Services;
using EM.DTO.FxRates;
using EM.DTO.ReportRestriction;
using EM.Services.Helpers;
using FluentValidation;
using NewRelic.Api.Agent;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using System.Web.Http.Description;

namespace EM.Services.Controllers
{
    /// <summary>
    /// Handles Report Restriction http verb end-point.
    /// </summary>
    [RoutePrefix("ReportRestriction")]
    public class ReportRestrictionController : BaseController
    {
        private const string ErrorWhileSaving = "There was an error while saving the report restriction.";
        private const string ErrorWhileUpdate = "There was an error while updating the report restriction.";
        private const string ErrorWhileFetching = "There was an error while fetching the report restriction.";
        private const string ErrorWhileFetchingCategories = "There was an error while fetching the categories of the selected report restriction.";
        private const string ErrorWhileDeleting = "There was an error while deleting the report restriction.";
        private const string InvalidCreateParam = "Invalid request.";

        private readonly IReportRestrictionService _reportRestrictionService;

        /// <summary>
        /// Injecting end-point dependency.
        /// </summary>
        public ReportRestrictionController(IReportRestrictionService reportRestrictionService)
        {
            _reportRestrictionService = reportRestrictionService;
        }

        /// <summary>
        /// Create a new report restriction.
        /// </summary>
        /// <param name="createDto"></param>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="400">Error(s) while creating the report restriction. See validation results.</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        /// <response code="500">Unhandled exception occurred.</response>
        [HttpPost]
        [Route("")]
        [ResponseType(typeof(ISaveResult))]
        [Transaction(Web = true)]
        public async Task<HttpResponseMessage> CreateReportRestrictionAsync(ReportRestrictonEntitiesDTO createDto)
        {
            try
            {
                if (createDto is null)
                    throw new ValidationException(InvalidCreateParam);

                var newReportRestriction = Mapper.Map<ReportRestrictionToCreate>(createDto);
                var result = await newReportRestriction.CreateAsync(_reportRestrictionService, SessionVars.CompanyID, SessionVars.UserID);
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
        /// Update report restriction.
        /// </summary>
        /// <param name="updateDto"></param>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="400">Error(s) while updating the report restriction. See validation results.</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        /// <response code="500">Unhandled exception occurred.</response>
        [HttpPut]
        [Route("")]
        [ResponseType(typeof(ISaveResult))]
        [Transaction(Web = true)]
        public async Task<HttpResponseMessage> UpdateReportRestrictionAsync(ReportRestrictionUpdateDto updateDto)
        {
            try
            {
                var reportRestrictionToUpdate = Mapper.Map<ReportRestrictionToUpdate>(updateDto);
                var result = await reportRestrictionToUpdate.UpdateAsync(_reportRestrictionService, SessionVars.CompanyID, SessionVars.UserID);
                return CreateResponseFromResult(result);
            }
            catch (Exception ex)
            {
                var errResult = new ResultErrorFactory();
                Log.Error(ex, ErrorWhileUpdate);
                var result = errResult.GetErrorResult(new[] { ErrorWhileUpdate });
                return CreateResponseFromResult(result);
            }
        }

        /// <summary>
        /// Gets the list of report restrictions.
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        /// <response code="500">Unhandled exception occurred.</response>
        [HttpGet]
        [Route("")]
        [ResponseType(typeof(IList<ReportRestrictonEntitiesDTO>))]
        [Transaction(Web = true)]
        public async Task<HttpResponseMessage> GetReportRestrictionsAsync()
        {
            try
            {
                var restrictions = await _reportRestrictionService.GetReportRestrictionsAsync(SessionVars.CompanyID);
                var reportRestrictions = Mapper.Map<IList<ReportRestrictonEntitiesDTO>>(restrictions);
                return Request.CreateResponseMessage(reportRestrictions);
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
        /// Gets the categories for a report restriction.
        /// </summary>
        /// <param name="restrictionId"></param>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        /// <response code="500">Unhandled exception occurred.</response>
        [HttpGet]
        [Route("")]
        [ResponseType(typeof(IList<ReportRestrictonEntitiesDTO>))]
        [Transaction(Web = true)]
        public async Task<HttpResponseMessage> GetReportRestrictionsCategoriesAsync(decimal restrictionId)
        {
            try
            {
                var restrictions = await _reportRestrictionService.GetReportRestrictionCategoriesAsync(restrictionId);
                var reportRestrictions = Mapper.Map<IList<ReportRestrictionCategoryDto>>(restrictions);
                return Request.CreateResponseMessage(reportRestrictions);
            }
            catch (Exception ex)
            {
                var errResult = new ResultErrorFactory();
                Log.Error(ex, ErrorWhileFetchingCategories);
                errResult.GetErrorResult(new[] { ErrorWhileFetchingCategories });
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }
        }

        /// <summary>
        /// Delete report restriction
        /// </summary>
        /// <param name="restrictionIds"></param>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="400">Errors getting the currency exchange rates. See validation results.</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        /// <response code="500">Unhandled exception occurred.</response>
        [HttpDelete]
        [Route("")]
        [ResponseType(typeof(ISaveResult))]
        [Transaction(Web = true)]
        public async Task<HttpResponseMessage> DeleteReportRestriction([FromUri] decimal[] restrictionIds)
        {

            ISaveResult result;
            try
            {
                result = await _reportRestrictionService.DeleteReportRestrictionAsync(restrictionIds);
            }
            catch (Exception ex)
            {
                var errResult = new ResultErrorFactory();
                Log.Error(ex, ErrorWhileFetching);
                errResult.GetErrorResult(new[] { ErrorWhileDeleting });
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }

            return CreateResponseFromResult(result);
        }
    }
}