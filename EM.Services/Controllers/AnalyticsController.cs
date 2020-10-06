using AutoMapper;
using EM.BusinessLogic.Analytics;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.DTO;
using EM.DTO.Analytics;
using EM.Entities.Results;
using EM.Services.Helpers;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Description;

namespace EM.Services.Controllers
{
    /// <summary>
    /// Operates on objects/setting under analytics.
    /// </summary>
    [RoutePrefix("analytics")]
    public class AnalyticsController : BaseController
    {
        private readonly IAnalyticsRepository analyticsRepository;
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// Default controller with dependency injection
        /// </summary>
        /// <param name="analyticsRepository"></param>
        public AnalyticsController(IAnalyticsRepository analyticsRepository)
        {
            this.analyticsRepository = analyticsRepository;
        }

        /// <summary>
        /// Get management Carve-Out list
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("carveouts")]
        [ResponseType(typeof(MetaData<List<ManagementCarveOutDTO>>))]
        public HttpResponseMessage GetManagementCarveOutList()
        {
            var accountingOptions = analyticsRepository.GetManagementCarveOutList(SessionVars.CompanyID);
            var dtos = Mapper.Map<List<ManagementCarveOutDTO>>(accountingOptions);
            var response = Request.CreateResponseMessage(dtos);
            return response;
        }

        /// <summary>
        /// Get Management Carve-Out details
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("carveout/{carveOutId:int}")]
        [ResponseType(typeof(ManagementCarveOutSecurityDTO))]
        public HttpResponseMessage GetManagementCarveOut(int carveOutId)
        {
            var security = analyticsRepository.GetManagementCarveOut(carveOutId);
            var dto = Mapper.Map<ManagementCarveOutSecurityDTO>(security);
            var response = Request.CreateResponseMessage(dto);
            return response;
        }

        /// <summary>
        /// Saves a new Management Carve-Out
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPost]
        [Route("carveout")]
        [ResponseType(typeof(ISaveResult))]
        public HttpResponseMessage CreateManagementCarveOut(ManagementCarveOutSecurityDTO model)
        {
            var bo = Mapper.Map<ManagementCarveOutSecurity>(model);
            try
            {
                // var result = bo.Save(_securitiesRepository, _featureRepository, SessionVars.CompanyID, securityId, SessionVars.UserID);
                var result = new SaveResult();
                if (!result.Successful)
                {
                    return Request.CreateResponse(HttpStatusCode.BadRequest, result);
                }
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception ex)
            {
                log.Error("Error while saving a Management Carve-Out", ex);
                var errResult = new SaveResult();
                errResult.Errors.Add("Error creating Management Carve-Out.");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }
        }

        /// <summary>
        /// Delete the Management Carve-Out
        /// </summary>
        /// <param name="id">Carve-Out Id</param>
        /// <returns></returns>
        [HttpDelete]
        [Route("carveout/{id}")]
        [ResponseType(typeof(SaveResult))]
        public HttpResponseMessage DeleteManagementCarveOut(int id)
        {
            var result = analyticsRepository.DeleteManagementCarveOut(id, SessionVars.CompanyID);
            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }
            return Request.CreateResponse(HttpStatusCode.OK, result);
        }
    }
}
