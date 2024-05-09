using AutoMapper;
using EM.DTO.ESPP;
using EM.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Web;
using System.Web.Http.Description;
using System.Web.Http;
using NewRelic.Api.Agent;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Validation;
using EM.Services.Helpers;
using EM.DTO.FieldLelvelRestriction;
using EM.BusinessLogic.FieldLevelRestriction;
using EM.BusinessLogic.Interfaces.Services;
using EM.DTO.FieldLevelRestriction;
using EM.BusinessLogic.Interfaces.Results;
using EM.Entities.Repositories;
using Serilog;
using System.Net;
using EM.BusinessLogic.ESPP;
using EM.Entities.Results;

namespace EM.Services.Controllers
{
    /// <summary>
    /// Handles Field Level Restriction http verb end-point.
    /// </summary>
    [RoutePrefix("fieldlevelrestrictionfilter")]
    public class FieldLevelRestrictionFilteringController : BaseController
    {
        private readonly IFieldLevelRestrictionFilterService _filterService;
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        /// 
        public FieldLevelRestrictionFilteringController(IFieldLevelRestrictionFilterService filterService)
        {
            _filterService = filterService;
        }
        /// <summary>
        /// Get the list: of Attributes
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
       
        [HttpGet]
        [Route("getfieldlevelfilterattrlist")]
        [ResponseType(typeof(ParentAttributeCategoryDTO))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetFilterAttributesList()
        {
            var attributes = _filterService.GetAttributeCategory(SessionVars.CompanyID);
            var dtos = Mapper.Map<ParentAttributeCategoryDTO>(attributes);
            return Request.CreateResponse(dtos);
        }
        /// <summary>
        /// Get the list:GetFilterAttributeValuesById
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>

        [HttpGet]
        [Route("fieldlevelfilterattrlist")]
        [ResponseType(typeof(List<ParticipantAttributeValuesDTO>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetFilterAttributeValuesById([FromUri] int attributeId, [FromUri]  decimal filterId)
        {
            var attributeValues = _filterService.GetParticipantAttributeValues(SessionVars.CompanyID, attributeId, filterId);
            var dtos = Mapper.Map<List<ParticipantAttributeValuesDTO>>(attributeValues);
            return Request.CreateResponse(dtos);
        }

        /// <summary>
        /// Get the list: GetFilterStaticCategoryValuesById
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        /// <response code="500">Unhandled exception occurred.</response>
        [HttpGet]
        [Route("fieldlevelfilterstaticattrlist")]
        [ResponseType(typeof(List<StaticAttributeValuesDTO>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetFilterStaticCategoryValuesById([FromUri]  int staticCategoryId, [FromUri]  decimal filterId)
        {
            var statciCategoryValues = _filterService.GeStaticAttributeValues(SessionVars.CompanyID, staticCategoryId, filterId);
            var dtos = Mapper.Map<List<StaticAttributeValuesDTO>>(statciCategoryValues);
            return Request.CreateResponse(dtos);
        }

        /// <summary>
        ///Save Filter
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        /// <response code="500">Unhandled exception occurred.</response>
        [HttpPost]
        [Route("savefieldLevelfilter")]
        [ResponseType(typeof(ISaveResult))]
        [Transaction(Web = true)]
        public HttpResponseMessage SaveFilter(FieldLevelRestrictionFilterDTO filterDTO)
        {
            var filterEntity = Mapper.Map<FieldLevelRestrictionFilter>(filterDTO);
            var statciCategoryValues = _filterService.Save(SessionVars.CompanyID,filterEntity, SessionVars.UserID);
           
            return CreateResponseFromResult(statciCategoryValues);
        }


        /// <summary>
        ///Get Filter By FilterId
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        /// <response code="500">Unhandled exception occurred.</response>
        [HttpGet]
        [Route("getfilter/{filterId:int}")]
        [ResponseType(typeof(FieldLevelRestrictionFilterDTO))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetFilter(int FilterId)
        {           
            var filterValues = _filterService.GetFilter(FilterId);
            var filterEntity = Mapper.Map<FieldLevelRestrictionFilterDTO>(filterValues);
            return Request.CreateResponse(filterEntity);
        }

        /// <summary>
        ///Save Filter
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        /// <response code="500">Unhandled exception occurred.</response>
        [HttpDelete]
        [Route("deletefilter/{filterId:int}")]
        [ResponseType(typeof(ISaveResult))]
        [Transaction(Web = true)]
        public HttpResponseMessage DeleteFilter(int FilterId)
        {
            ISaveResult result = null;
            var filterValues = _filterService.DeleteFilter(FilterId, SessionVars.CompanyID);
            return CreateResponseFromResult(result);
        }

        /// <summary>
        ///Save Filter Name
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        /// <response code="500">Unhandled exception occurred.</response>
        [HttpPost]
        [Route("SaveFilter")]
        [ResponseType(typeof(ISaveResult))]
        [Transaction(Web = true)]
        public HttpResponseMessage SaveFieldLevelFilter(FieldLevelFiltersDTO filterDto)
        {
            ISaveResult result;
            try
            {
                 result = _filterService.SaveFieldLevelFilter(filterDto.FilterName, SessionVars.CompanyID, SessionVars.UserID, filterDto.FilterId);
            }
            catch (Exception ex)
            {
               
                var errResult = new SaveResult();
                errResult.Errors.Add("There was an error creating the filter .");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }           
            return CreateResponseFromResult(result);
        }
       
        
    }
}