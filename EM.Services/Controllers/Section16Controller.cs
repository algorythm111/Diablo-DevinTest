using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Description;
using AutoMapper;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.DTO;
using EM.DTO.Section16;
using EM.Services.Helpers;
using NewRelic.Api.Agent;

namespace EM.Services.Controllers
{
    /// <summary>
    /// 
    /// </summary>
    [RoutePrefix("section16")]
    public class Section16Controller : BaseController
    {
        private readonly ISection16Repository _section16Repository;

        /// <summary>
        /// default ctor for DI
        /// </summary>
        /// <param name="section16Repository"></param>
        public Section16Controller(ISection16Repository section16Repository)
        {
            _section16Repository = section16Repository;
        }

        /// <summary>
        /// Gets a list of section 16 events for the currently logged in company
        /// </summary>
        /// <returns>tax items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [ResponseType(typeof(MetaData<List<Section16EventDTO>>))]
        [Route("events")]
        [Transaction(Web = true)]
        public HttpResponseMessage GetEvents(int pageSize, int page)
        {
            var items = _section16Repository.GetSection16Events(SessionVars.CompanyID,pageSize,page);
            var dtos = Mapper.Map<List<Section16EventDTO>>(items);

            var response = Request.CreateResponseMessage(dtos);
            return response;
        }

        /// <summary>
        /// Updates a filing event for a section 16 event
        /// </summary>
        /// <returns>tax items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [ResponseType(typeof(ISaveResult))]
        [Route("events/{id}")]
        [Transaction(Web = true)]
        public HttpResponseMessage UpdateFilingDate(int id, [FromBody] DateTime filingDate)
        {
            var result = _section16Repository.UpdateFilingDate(SessionVars.CompanyID,id, filingDate);
            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }
            var response = Request.CreateResponse(result);
            return response;
        }

        /// <summary>
        /// Deletes a section 16 event
        /// </summary>
        /// <returns>tax items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpDelete]
        [ResponseType(typeof(ISaveResult))]
        [Route("events/{id}")]
        [Transaction(Web = true)]
        public HttpResponseMessage DeleteFilingDate(int id)
        {
            var result = _section16Repository.DeleteSection16Event(SessionVars.CompanyID, id);
            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }
            var response = Request.CreateResponse(result);
            return response;
        }


    }
}
