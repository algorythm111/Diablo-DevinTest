using AutoMapper;
using EM.BusinessLogic.CompanyContacts;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Services;
using EM.DTO;
using EM.DTO.Common;
using EM.DTO.Companies;
using EM.DTO.Equityholders;
using EM.Services.Helpers;
using NewRelic.Api.Agent;
using Newtonsoft.Json;
using System;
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
        private readonly IEquityHolderRepository _equityHolderRepository;
        private readonly ICompanyContactService _companyContactService;

        /// <summary>
        /// Default ctor that requires dependencies
        /// </summary>
        public CompanyContactController(
            IEquityHolderRepository equityHolderRepository,
            ICompanyContactService companyContactService)
        {
            _equityHolderRepository = equityHolderRepository;
            _companyContactService = companyContactService;
        }

        /// <summary>
        /// Get company contacts list.
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("")]
        [ResponseType(typeof(MetaData<IList<CompanyContactListDTO>>))]
        [Transaction(Web = true)]
        public async Task<HttpResponseMessage> GetCompanyContacts(int pageSize, int page, [FromUri] string filters = "", [FromUri] string sort = "", CancellationToken cancellationToken = default)
        {
            var filterDict = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(filters);
            var sortDto = JsonConvert.DeserializeObject<SortDTO>(sort) ?? new SortDTO();
            var (pageData, filterCount) = await _companyContactService.GetContactsAsync(
                SessionVars.CompanyID, pageSize, page, filterDict, sortDto, cancellationToken);
            return Request.CreateResponseMessage(pageData, totalRecords: filterCount);
        }

        /// <summary>
        /// Get company contact.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("{id:int}")]
        [ResponseType(typeof(CompanyContactListDTO))]
        [Transaction(Web = true)]
        public async Task<HttpResponseMessage> GetCompanyContact(int id, CancellationToken cancellationToken)
        {
            var result = await _companyContactService.GetCompanyContactAsync(
                SessionVars.CompanyID, id, cancellationToken);
            return Request.CreateResponse(result);
        }

        /// <summary>
        /// Get list of company contacts
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("contacts")]
        [ResponseType(typeof(MetaData<List<CompanyContactDTO>>))]
        [Transaction(Web = true)]
        [Obsolete]
        public HttpResponseMessage GetCompanyContacts(int pageSize, int page, [FromUri] string filters = "", [FromUri] string sort = "")
        {
            Dictionary<string, List<string>> filterDict = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(filters);
            SortDTO sortDto = JsonConvert.DeserializeObject<SortDTO>(sort) ?? new SortDTO();
            (List<CompanyContactDTO> pageData, int filterCount) = _companyContactService.GetContacts(SessionVars.CompanyID, pageSize, page, filterDict, sortDto);

            return Request.CreateResponseMessage(pageData, totalRecords: filterCount);
        }

        [HttpPost]
        [Route("contacts")]
        [ResponseType(typeof(MetaData<CompanyContactDTO>))]
        [Transaction(Web = true)]
        public HttpResponseMessage CreateCompanyContact(CompanyContactDTO contactDTO)
        {
            contactDTO.CompanyId = SessionVars.CompanyID;
            ISaveResultOfT<CompanyContactDTO> saveResult = Mapper.Map<ICompanyContact>(contactDTO).Create(_companyContactService);
            var statusCode = saveResult.Successful ? HttpStatusCode.OK : HttpStatusCode.BadRequest;
            return Request.CreateResponse(statusCode, saveResult);
        }

        [HttpGet]
        [Route("contacts/{id:int}")]
        [ResponseType(typeof(MetaData<CompanyContactDTO>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetCompanyContact(int id)
        {
            CompanyContactDTO contactDTO = _companyContactService.GetContact(SessionVars.CompanyID, id);
            return Request.CreateResponseMessage(contactDTO);
        }

        [HttpPut]
        [Route("contacts")]
        [ResponseType(typeof(MetaData<CompanyContactDTO>))]
        [Transaction(Web = true)]
        public HttpResponseMessage UpdateCompanyContact(CompanyContactDTO contactDTO)
        {
            contactDTO.CompanyId = SessionVars.CompanyID;
            ISaveResultOfT<CompanyContactDTO> saveResult = Mapper.Map<ICompanyContact>(contactDTO).Update(_companyContactService);
            var statusCode = saveResult.Successful ? HttpStatusCode.OK : HttpStatusCode.BadRequest;
            return Request.CreateResponse(statusCode, saveResult);
        }

        /// <summary>
        /// 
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
            var response = Request.CreateResponse(result);
            return response;
        }

        /// <summary>
        /// List of participants filtered by username or participant id
        /// </summary>
        /// <param name="filters"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("participants")]
        [ResponseType(typeof(MetaData<List<EquityHolderDTO>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetParticipants(int pageSize, string filters)
        {
            Dictionary<string, List<string>> filterDictionary = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(filters);
            Tuple<int, List<BusinessLogic.Equityholders.EquityHolder>> parts = _equityHolderRepository.GetEquityholdersWithSprocNew(SessionVars.CompanyID, pageSize, 1, DateTime.Now, filters: filterDictionary);
            List<EquityHolderDTO> dtos = Mapper.Map<List<EquityHolderDTO>>(parts.Item2);

            return Request.CreateResponseMessage(dtos, parts.Item1);
        }
    }
}