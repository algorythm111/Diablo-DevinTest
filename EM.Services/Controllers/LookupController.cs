using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Description;
using AutoMapper;
using EM.BusinessLogic.Features.Interface;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Validation;
using EM.BusinessLogic.Lookup;
using EM.DTO;
using EM.DTO.Lookup;
using EM.Entities.Results;
using EM.Services.Helpers;
using NewRelic.Api.Agent;

namespace EM.Services.Controllers
{
    /// <summary>
    /// Implementation of Look up service layer
    /// </summary>
    [RoutePrefix("lookup")]
    public class LookupController : BaseController
    {
        private static readonly Serilog.ILogger Log = Serilog.Log.ForContext<LookupController>();

        private readonly ILookupRepository _lookupRepository;
        private readonly ILookupValidationRepository _lookupValidationRepository;
        private readonly IFeatureService _featureService;

        /// <summary>
        /// default ctor for assigning dependencies
        /// </summary>
        /// <param name="lookupRepository"></param>
        /// <param name="lookupValidationRepository"></param>
        /// <param name="featureService"></param>
        public LookupController(ILookupRepository lookupRepository, ILookupValidationRepository lookupValidationRepository, IFeatureService featureService)
        {
            _lookupRepository = lookupRepository;
            _lookupValidationRepository = lookupValidationRepository;
            _featureService = featureService;
        }

        /// <summary>
        /// Get lookups for the compnay id
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("categories")]
        [ResponseType(typeof(List<LookupCategoryDTO>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetCategories()
        {
            IList<LookupCategoryDomain> categories = _lookupRepository.GetLookups(SessionVars.CompanyID, SessionVars.UserID, SessionVars.RoleID);
            if (categories == null)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest);
            }

            categories = _featureService.FilterLookupTableCategories(SessionVars.CompanyID, categories);

            var dtos = Mapper.Map<List<LookupCategoryDTO>>(categories);
            var response = Request.CreateResponseMessage(dtos);
            return response;
        }


        /// <summary>
        /// Get lookups for the compnay id
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("esppcategories")]
        [ResponseType(typeof(List<LookupCategoryDTO>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetEsppCategories()
        {
            var categories = _lookupRepository.GetEsppLookups(SessionVars.CompanyID, SessionVars.UserID);
            if (categories == null)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest);
            }

            var dtos = Mapper.Map<List<LookupCategoryDTO>>(categories);
            var response = Request.CreateResponseMessage(dtos);
            return response;
        }

        /// <summary>
        /// Get lookups for the compnay id and lookup category id
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("esppcategory/{lookupCategoryId:int}")]
        [ResponseType(typeof(LookupCategoryDTO))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetEsppLookupByLookupCategory(int lookupCategoryId)
        {
            var categoryDomain = _lookupRepository.GetEsppLookupCategoriesByLookupId(lookupCategoryId, SessionVars.CompanyID);
            if (categoryDomain == null)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest);
            }

            var dto = Mapper.Map<LookupCategoryDTO>(categoryDomain);
            var response = Request.CreateResponseMessage(dto);
            return response;
        }


        /// <summary>
        /// Get lookups for the compnay id and lookup category id
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("category/{lookupCategoryId:int}")]
        [ResponseType(typeof(LookupCategoryDTO))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetLookupByLookupCategory(int lookupCategoryId)
        {
            var categoryDomain = _lookupRepository.GetLookupCategoriesByLookupId(lookupCategoryId, SessionVars.CompanyID);
            if (categoryDomain == null)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest);
            }

            var dto = Mapper.Map<LookupCategoryDTO>(categoryDomain);
            var response = Request.CreateResponseMessage(dto);
            return response;
        }

        /// <summary>
        /// Get lookups for the compnay id and lookup category id
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("detail/{lookupValueId:int}")]
        [ResponseType(typeof(LookupCategoryValueDTO))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetLookupCategoryValueDomainByLookupValueId(int lookupValueId)
        {
            var lookupDomain = _lookupRepository.GetLookupCategoryValueDomainByLookupValueId(lookupValueId, SessionVars.CompanyID);
            if (lookupDomain == null)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest);
            }

            var dto = Mapper.Map<LookupCategoryValueDTO>(lookupDomain);
            var response = Request.CreateResponseMessage(dto);
            return response;
        }

        /// <summary>
        /// Create a Lookup
        /// </summary>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPost]
        [Route("detail")]
        [ResponseType(typeof(ISaveResult))]
        [Transaction(Web = true)]
        public HttpResponseMessage SaveChanges(LookupCategoryValueDTO dto)
        {

            LookupCategoryValueDomain lookup;

            try
            {
                lookup = Mapper.Map<LookupCategoryValueDomain>(dto);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error while mapping DTO to Lookup Domain");
                var errResult = new SaveResult();
                errResult.Errors.Add("Error creating Lookup Values.");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }

            var result = lookup.Save(_lookupRepository, _lookupValidationRepository, SessionVars.CompanyID, SessionVars.UserID, SessionVars.RoleID);
            return Request.CreateResponse(!result.Successful ? HttpStatusCode.BadRequest : HttpStatusCode.OK, result);
        }

        /// <summary>
        /// Create a Lookup
        /// </summary>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPost]
        [Route("details")]
        [ResponseType(typeof(ISaveResult))]
        [Transaction(Web = true)]
        public HttpResponseMessage SaveAllChanges(LookupCategoryValueDTO dto)
        {
            LookupCategoryValueDomain lookup;

            try
            {
                lookup = Mapper.Map<LookupCategoryValueDomain>(dto);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error while lookup id to int");
                var errResult = new SaveResult();
                errResult.Errors.Add("Error creating Lookup Values.");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }

            var result = _lookupRepository.SaveLookups(lookup.Id, SessionVars.CompanyID, SessionVars.UserID);
            return Request.CreateResponse(!result.Successful ? HttpStatusCode.BadRequest : HttpStatusCode.OK, result);
        }
        /// <summary>
        /// Lookups Vallidation
        /// </summary>
        /// <param name="lookupValueIds"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("lookupsvallidation")]
        [ResponseType(typeof(MetaData<string>))]
        [Transaction(Web = true)]
        public HttpResponseMessage LookupsVallidation(int[] lookupValueIds)
        {
            var validationResult = _lookupRepository.LookupsVallidation(lookupValueIds, SessionVars.CompanyID);
            return Request.CreateResponse(validationResult.Status == Status.Failed ? HttpStatusCode.BadRequest : HttpStatusCode.OK, validationResult.Message);
        }

        /// <summary>
        /// Delete a Lookup
        /// </summary>
        /// <returns></returns>
        [HttpDelete]
        [Route("detail/{lookupValueId:int}")]
        [ResponseType(typeof(ISaveResult))]
        [Transaction(Web = true)]
        public HttpResponseMessage DeleteLookup(int lookupValueId)
        {
            var result = _lookupRepository.DeleteLookup(lookupValueId, SessionVars.CompanyID);
            return Request.CreateResponse(!result.Successful ? HttpStatusCode.BadRequest : HttpStatusCode.OK, result);
        }



        /// <summary>
        /// Delete a Lookup
        /// </summary>
        /// <returns></returns>
        [HttpDelete]
        [Route("details/{lookupId:int}")]
        [ResponseType(typeof(ISaveResult))]
        [Transaction(Web = true)]
        public HttpResponseMessage DeleteAllLookups(int lookupId)
        {
            var result = _lookupRepository.DeleteAllLookup(lookupId, SessionVars.CompanyID);
            return Request.CreateResponse(!result.Successful ? HttpStatusCode.BadRequest : HttpStatusCode.OK, result);
        }

        /// <summary>
        /// Gets options for lookup
        /// </summary>
        /// <returns>List of historical items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("options")]
        [ResponseType(typeof(LookupOptionsDTO))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetLookupOptions()
        {
            var options = _lookupRepository.GetLookupOptions(SessionVars.CompanyID, SessionVars.UserID, SessionVars.RoleID);
            var dto = Mapper.Map<LookupOptionsDTO>(options);
            var response = Request.CreateResponse(dto);
            return response;
        }

        /// <summary>
        /// Get exchange rates for the company
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("rates")]
        [ResponseType(typeof(List<LookupExchangeRateDateDTO>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetExchangeRates()
        {
            var rates = _lookupRepository.GetExchangeRates(SessionVars.CompanyID);
            if (rates == null)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest);
            }

            var dtos = Mapper.Map<List<LookupExchangeRateDateDTO>>(rates);
            var response = Request.CreateResponseMessage(dtos);
            return response;
        }

        ///// <summary>
        ///// Get exchange rates for the company and datee
        ///// </summary>
        ///// <returns></returns>
        //[HttpGet]
        //[Route("rates/detail/{date}")]
        //[ResponseType(typeof(List<LookupExchangeRateDateDTO>))]
        //public HttpResponseMessage GetExchangeRateDetails(string date)
        //{
        //    var dt = DateTime.Parse(date);
        //    var rates = _lookupRepository.GetExchangeRateDetails(dt, SessionVars.CompanyID);
        //    if (rates == null)
        //    {
        //        return Request.CreateResponse(HttpStatusCode.BadRequest);
        //    }

        //    var dtos = Mapper.Map<List<LookupExchangeRateDateDTO>>(rates);
        //    var response = Request.CreateResponseMessage(dtos);
        //    return response;
        //}

        /// <summary>
        /// Get exchange rates for the company and datee
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("rates/detail/{date:long}")]
        [ResponseType(typeof(List<LookupExchangeRateDateDTO>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetExchangeRateDetails(long date)
        {
            var dt = new DateTime(1970, 01, 01).AddMilliseconds(date);

            var rates = _lookupRepository.GetExchangeRateDetails(dt, SessionVars.CompanyID);
            if (rates == null)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest);
            }

            var dtos = Mapper.Map<List<LookupExchangeRateDateDTO>>(rates);
            var response = Request.CreateResponseMessage(dtos);
            return response;
        }

        /// <summary>
        /// Gets exchange rate options
        /// </summary>
        /// <returns>List of historical items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("rates/options")]
        [ResponseType(typeof(ExchangeRateOptionsDTO))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetExchangeRateOptions()
        {
            var options = _lookupRepository.GetExhcangeRateOptions(SessionVars.CompanyID);
            var dto = Mapper.Map<ExchangeRateOptionsDTO>(options);
            var response = Request.CreateResponse(dto);
            return response;
        }

        /// <summary>
        /// Create a Lookup
        /// </summary>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPost]
        [Route("rates/details")]
        [ResponseType(typeof(ISaveResult))]
        [Transaction(Web = true)]
        public HttpResponseMessage SaveExchangeRatesChanges(LookupExchangeRateChangesDTO dto)
        {

            LookupExchangeRateChanges exchangeRateChanges;

            try
            {
                exchangeRateChanges = Mapper.Map<LookupExchangeRateChanges>(dto);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error while mapping DTO to Lookup Domain");
                var errResult = new SaveResult();
                errResult.Errors.Add("Error creating Lookup Values.");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }

            var result = exchangeRateChanges.Save(_lookupRepository, _lookupValidationRepository, SessionVars.CompanyID, SessionVars.UserID);
            return Request.CreateResponse(!result.Successful ? HttpStatusCode.BadRequest : HttpStatusCode.OK, result);
        }
    }
}