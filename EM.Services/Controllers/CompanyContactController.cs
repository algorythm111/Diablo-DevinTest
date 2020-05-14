using AutoMapper;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.DTO;
using EM.DTO.Common;
using EM.DTO.Companies;
using EM.DTO.Equityholders;
using EM.Entities.Results;
using EM.Services.Helpers;
using EM.Services.Services.Interfaces;
using EM.Utilities.Extensions;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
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
        private readonly ILookupRepository _lookupRepository;
        private readonly IEquityHolderRepository _equityHolderRepository;
        private readonly ICompanyContactService _companyContactService;

        /// <summary>
        /// Default ctor that requires dependencies
        /// </summary>
        public CompanyContactController(ILookupRepository lookupRepository,
            IEquityHolderRepository equityHolderRepository,
            ICompanyContactService companyContactService)
        {
            _lookupRepository = lookupRepository;
            _equityHolderRepository = equityHolderRepository;
            _companyContactService = companyContactService;
        }

        /// <summary>
        /// Get list of company contacts
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("contacts")]
        [ResponseType(typeof(MetaData<List<CompanyContactDTO>>))]
        public HttpResponseMessage GetCompanyContacts(int pageSize, int page, [FromUri]string filters = "", [FromUri]string sort = "")
        {
            Dictionary<string, List<string>> filterDict = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(filters);
            SortDTO sortDto = JsonConvert.DeserializeObject<SortDTO>(sort) ?? new SortDTO();
            (List<CompanyContactDTO> pageData, int filterCount) = _companyContactService.GetContacts(SessionVars.CompanyID, pageSize, page, filterDict, sortDto);

            return Request.CreateResponseMessage(pageData, totalRecords: filterCount);
        }

        [HttpPost]
        [Route("contacts")]
        [ResponseType(typeof(MetaData<CompanyContactDTO>))]
        public HttpResponseMessage CreateCompanyContact(CompanyContactDTO contactDTO)
        {
            List<string> errors = _companyContactService.ValidateContact(SessionVars.CompanyID, contactDTO);
            if (errors.Any())
            {
                var errorResult = new SaveResult();
                errorResult.Errors.AddRange(errors);
                return Request.CreateResponse(errorResult);
            }
            CompanyContactDTO newContact = _companyContactService.CreateContact(SessionVars.CompanyID, contactDTO);
            return Request.CreateResponseMessage(newContact);
        }

        [HttpGet]
        [Route("contacts/{id:int}")]
        [ResponseType(typeof(MetaData<CompanyContactDTO>))]
        public HttpResponseMessage GetCompanyContact(int id)
        {
            CompanyContactDTO contactDTO = _companyContactService.GetContact(SessionVars.CompanyID, id);
            return Request.CreateResponseMessage(contactDTO);
        }

        [HttpPut]
        [Route("contacts")]
        [ResponseType(typeof(MetaData<CompanyContactDTO>))]
        public HttpResponseMessage UpdateCompanyContact(CompanyContactDTO contactDTO)
        {
            List<string> errors = _companyContactService.ValidateContact(SessionVars.CompanyID, contactDTO);
            if (errors.Any())
            {
                var errorResult = new SaveResult();
                errorResult.Errors.AddRange(errors);
                return Request.CreateResponse(errorResult);
            }
            CompanyContactDTO updated = _companyContactService.UpdateContact(SessionVars.CompanyID, contactDTO);
            return Request.CreateResponseMessage(updated);
        }

        [HttpDelete]
        [Route("contacts/{id:int}")]
        public HttpResponseMessage DeleteCompanyContact(int id)
        {
            _companyContactService.DeleteContact(SessionVars.CompanyID, id);
            return Request.CreateResponse(new SaveResult());
        }

        /// <summary>
        /// List of participants filtered by username or participant id
        /// </summary>
        /// <param name="filters"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("participants")]
        [ResponseType(typeof(MetaData<List<EquityHolderDTO>>))]
        public HttpResponseMessage GetParticipants(int pageSize, string filters)
        {
            Dictionary<string, List<string>> filterDictionary = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(filters);
            Tuple<int, List<BusinessLogic.Equityholders.EquityHolder>> parts = _equityHolderRepository.GetEquityholdersWithSprocNew(SessionVars.CompanyID, pageSize, 1, DateTime.Now, filters: filterDictionary);
            List<EquityHolderDTO> dtos = Mapper.Map<List<EquityHolderDTO>>(parts.Item2);

            return Request.CreateResponseMessage(dtos, parts.Item1);
        }
    }
}