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

namespace EM.Services.Controllers
{
    /// <summary>
    /// Handles Field Level Restriction http verb end-point.
    /// </summary>
    [RoutePrefix("fieldLevelrestrictionfilter")]
    public class FieldLevelRestrictionFilteringController : BaseController
    {
        private readonly IFieldLevelRestrictionFilterRepository _filterRepository;
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        /// 
        public FieldLevelRestrictionFilteringController(IFieldLevelRestrictionFilterRepository filterRepository)
        {
            _filterRepository = filterRepository;
        }
        //[HttpGet]
        //[Route("fieldLevelfilterattrlist}")]
        //[ResponseType(typeof(MetaData<ParentAttributeCategoryDTO>))]
        //[Transaction(Web = true)]
        //public HttpResponseMessage GetFilterAttributesList()
        //{
        //    var attributes = _filterRepository.GetAttributeCategory(SessionVars.CompanyID);
        //    var dtos = Mapper.Map<ParentAttributeCategoryDTO>(attributes);
        //    return Request.CreateResponseMessage(dtos);
        //}
        //[HttpGet]
        //[Route("fieldLevelfilterattrlist/{attributeId:int}")]
        //[ResponseType(typeof(MetaData<List<ParticipantAttributeValuesDTO>>))]
        //[Transaction(Web = true)]
        //public HttpResponseMessage GetFilterAttributeValuesById(int attributeId)
        //{
        //    var attributeValues = _filterRepository.GetParticipantAttributeValues(SessionVars.CompanyID, attributeId);
        //    var dtos = Mapper.Map<List<ParticipantAttributeValuesDTO>>(attributeValues);
        //    return Request.CreateResponseMessage(dtos);
        //}
        //[HttpGet]
        //[Route("fieldLevelfilterattrlist/{staticCategoryId:int}")]
        //[ResponseType(typeof(MetaData<List<StaticAttributeValuesDTO>>))]
        //[Transaction(Web = true)]
        //public HttpResponseMessage GetFilterStaticCategoryValuesById(int staticCategoryId)
        //{
        //    var statciCategoryValues = _filterRepository.GeStaticAttributeValues(SessionVars.CompanyID, staticCategoryId);
        //    var dtos = Mapper.Map<List<StaticAttributeValuesDTO>>(statciCategoryValues);
        //    return Request.CreateResponseMessage(dtos);
        //}
    }
}