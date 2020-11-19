using System.Collections.Generic;
using System.Configuration;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Description;
using AutoMapper;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.DTO;
using EM.DTO.Common;
using EM.DTO.Integrations;
using EM.Services.Attributes;
using EM.Services.Helpers;
using EM.Utilities.Extensions;
using Newtonsoft.Json;
using NewRelic.Api.Agent;

namespace EM.Services.Controllers
{
    /// <summary>
    /// 
    /// </summary>
    [RoutePrefix("integrations")]
    public class IntegrationController : BaseController
    {
        private readonly IIntegrationRepository _integrationRepository;

        /// <summary>
        /// Default ctor for DI
        /// </summary>
        /// <param name="integrationRepository"></param>
        public IntegrationController(IIntegrationRepository integrationRepository)
        {
            _integrationRepository = integrationRepository;
        }

        /// <summary>
        /// Gets a list of HRPC events for the currently logged in company
        /// </summary>
        /// <returns>tax items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [ResponseType(typeof(MetaData<List<IssuerIntegrationTransferStatusDTO>>))]
        [Route("issuertransfers")]
        [Transaction(Web = true)]
        public HttpResponseMessage GetEvents(int pageSize, int pageNum, [FromUri]string filters = "", [FromUri]string sort = "")
        {

            var deserializedFilters = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(filters) ??
                                      new Dictionary<string, List<string>>();

            var deserializedSort = JsonConvert.DeserializeObject<SortDTO>(sort) ??
                                   new SortDTO { SortColumn = null, SortDescending = false };
            // validate paging inputs
            var maxPageSize = ConfigurationManager.AppSettings["MaxPageSize"].ToInt();
            if (pageNum < 1) pageNum = 1;
            if (pageSize > maxPageSize) pageSize = maxPageSize;

            var items = _integrationRepository.GetIssuerIntegrationTransferStatus(SessionVars.CompanyID, pageSize, pageNum, deserializedFilters, deserializedSort.SortColumn, deserializedSort.SortDescending);
            var count = _integrationRepository.GetIssuerIntegrationTransferJobCount(SessionVars.CompanyID);
            var dtos = Mapper.Map<List<IssuerIntegrationTransferStatusDTO>>(items);
            return Request.CreateResponseMessage(dtos, count);
        }

        /// <summary>
        /// Gets the possible options for HRPC import filters
        /// </summary>
        /// <returns>List of historical items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("importoptions")]
        [ResponseType(typeof(IssuerIntegrationImportFilterOptionsDTO))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetIssuerImportFilterOptions()
        {
            var options = _integrationRepository.GetIssuerIntegrationImportFilterOptions(SessionVars.CompanyID);
            var dto = Mapper.Map<IssuerIntegrationImportFilterOptionsDTO>(options);
            var response = Request.CreateResponse(dto);
            return response;
        }

        /// <summary>
        /// Gets a list of HRPC errors for the currently logged in company and given run id
        /// </summary>
        /// <returns>tax items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [ResponseType(typeof(MetaData<List<IssuerIntegrationTransferStatusErrorDTO>>))]
        [SkipURLCheck]
        [Route("issuertransfers/{runid}/errors")]
        [Transaction(Web = true)]
        public HttpResponseMessage GetErrorEvents(string runid)
        {
            var items = _integrationRepository.GetIssuerIntegrationTransferStatusErrors(SessionVars.CompanyID, runid);
            var dtos = Mapper.Map<List<IssuerIntegrationTransferStatusErrorDTO>>(items);

            var response = Request.CreateResponseMessage(dtos);
            return response;
        }

    }
}