using AutoMapper;
using EM.BusinessLogic.CompanyContacts;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Services;
using EM.DTO;
using EM.DTO.Common;
using EM.DTO.Companies;
using EM.Services.Helpers;
using NewRelic.Api.Agent;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Description;

namespace EM.Services.Controllers
{
    /// <summary>
    /// Handles managing company contacts
    /// </summary>
    [RoutePrefix("companycontacts")]
    public class CompanyContactController : BaseController
    {
        private readonly ICompanyContactService _companyContactService;

        /// <summary>
        /// Default ctor that requires dependencies
        /// </summary>
        public CompanyContactController(ICompanyContactService companyContactService)
        {
            _companyContactService = companyContactService;
        }

        /// <summary>
        /// Get company contacts list.
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("")]
        [ResponseType(typeof(MetaData<IList<CompanyContactDTO>>))]
        [Transaction(Web = true)]
        public async Task<HttpResponseMessage> GetCompanyContacts(int pageSize, int page, [FromUri] string filters = "", [FromUri] string sort = "", CancellationToken cancellationToken = default)
        {
            var filterDict = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(filters);
            var sortDto = JsonConvert.DeserializeObject<SortDTO>(sort) ?? new SortDTO();
            var (filterCount, pageData) = await _companyContactService.GetCompanyContacts(
                SessionVars.CompanyID, pageSize, page, filterDict, sortDto, cancellationToken);
            var dto = Mapper.Map<IList<CompanyContactDTO>>(pageData);
            return Request.CreateResponseMessage(dto, totalRecords: filterCount);
        }

        /// <summary>
        /// Get company contact.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("{id:int}")]
        [ResponseType(typeof(CompanyContactDTO))]
        [Transaction(Web = true)]
        public async Task<HttpResponseMessage> GetCompanyContact(int id, CancellationToken cancellationToken)
        {
            var result = await _companyContactService.GetCompanyContact(
                SessionVars.CompanyID, id, cancellationToken);
            if (result == null) return Request.CreateResponse(HttpStatusCode.NotFound);
            var dto = Mapper.Map<CompanyContactDTO>(result);
            return Request.CreateResponse(dto);
        }

        /// <summary>
        /// Create a new company contact.
        /// </summary>
        /// <param name="dto"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("")]
        [ResponseType(typeof(ISaveResult))]
        [Transaction(Web = true)]
        public async Task<HttpResponseMessage> CreateCompanyContact(CompanyContactDTO dto, CancellationToken cancellationToken)
        {
            var bo = Mapper.Map<CompanyContact>(dto);
            bo.CompanyId = SessionVars.CompanyID;
            var saveResult = await _companyContactService.CreateCompanyContact(
                bo, SessionVars.CompanyID, SessionVars.UserID, cancellationToken);
            var statusCode = saveResult.Successful ? HttpStatusCode.OK : HttpStatusCode.BadRequest;
            return Request.CreateResponse(statusCode, saveResult);
        }

        /// <summary>
        /// Update an existing company contact.
        /// </summary>
        /// <param name="dto"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpPut]
        [Route("{id:int}")]
        [ResponseType(typeof(ISaveResult))]
        [Transaction(Web = true)]
        public async Task<HttpResponseMessage> UpdateCompanyContact(CompanyContactDTO dto, CancellationToken cancellationToken)
        {
            var bo = Mapper.Map<CompanyContact>(dto);
            bo.CompanyId = SessionVars.CompanyID;
            var saveResult = await _companyContactService.UpdateCompanyContact(
                bo, SessionVars.CompanyID, SessionVars.UserID, cancellationToken);
            var statusCode = saveResult.Successful ? HttpStatusCode.OK : HttpStatusCode.BadRequest;
            return Request.CreateResponse(statusCode, saveResult);
        }

        /// <summary>
        /// Delete company contact.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpDelete]
        [Route("{id:int}")]
        [ResponseType(typeof(ISaveResult))]
        [Transaction(Web = true)]
        public async Task<HttpResponseMessage> DeleteCompanyContact(int id, CancellationToken cancellationToken)
        {
            var result = await _companyContactService.DeleteContact(SessionVars.CompanyID, id, cancellationToken);
            var statusCode = result.Successful ? HttpStatusCode.OK : HttpStatusCode.BadRequest;
            var response = Request.CreateResponse(statusCode, result);
            return response;
        }

        /// <summary>
        /// Get list of participants filtered by name, participant id or email.
        /// </summary>
        /// <param name="term"></param>
        /// <param name="pageSize"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("equityholders")]
        [ResponseType(typeof(IList<EquityHolderSliceDTO>))]
        [Transaction(Web = true)]
        public async Task<HttpResponseMessage> GetEquityHolders(string term = null, int pageSize = 10, CancellationToken cancellationToken = default)
        {
            var equityHolders = await _companyContactService.GetEquityHolders(SessionVars.CompanyID, term, pageSize, cancellationToken);
            var dtos = Mapper.Map<IList<EquityHolderSliceDTO>>(equityHolders);
            return Request.CreateResponse(dtos);
        }
    }
}