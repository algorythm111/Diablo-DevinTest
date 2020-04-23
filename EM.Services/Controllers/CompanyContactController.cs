using AutoMapper;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Lookup;
using EM.DTO;
using EM.DTO.Common;
using EM.DTO.Companies;
using EM.DTO.Equityholders;
using EM.Entities.Enums;
using EM.Services.Helpers;
using EM.Utilities.Extensions;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Description;

namespace EM.Services.Controllers
{
    /// <summary>
    /// Handles managing company contacts
    /// </summary>
    [RoutePrefix("company")]
    public class CompanyContactController : BaseController
    {
        private readonly ILookupRepository _lookupRepository;
        private readonly IEquityHolderRepository _equityHolderRepository;

        /// <summary>
        /// Default ctor that requires dependencies
        /// </summary>
        public CompanyContactController(ILookupRepository lookupRepository, IEquityHolderRepository equityHolderRepository)
        {
            _lookupRepository = lookupRepository;
            _equityHolderRepository = equityHolderRepository;
        }

        /// <summary>
        /// Get list of company contacts
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("contacts")]
        [ResponseType(typeof(MetaData<List<ContactDTO>>))]
        public HttpResponseMessage GetContacts(int pageSize, int page, [FromUri]string filters = "", [FromUri]string sort = "")
        {
            var data = new List<ContactDTO>();
            return Request.CreateResponseMessage(data, totalRecords: data.Count);
        }

        /// <summary>
        /// Get list of values for distribution group lookup
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("distributionGroups")]
        [ResponseType(typeof(List<LookupValueDomain>))]
        public HttpResponseMessage GetDistributionGroups()
        {
            LookupCategoryDomain categoryDomain = _lookupRepository.GetLookupCategoriesByLookupId((int)LookupCategory.DistributionGroup, SessionVars.CompanyID);
            return Request.CreateResponseMessage(categoryDomain.LookupValues);
        }

        /// <summary>
        /// List of participants filtered by username or participant id
        /// </summary>
        /// <param name="filters"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("participants")]
        [ResponseType(typeof(MetaData<List<EquityHolderDTO>>))]
        public HttpResponseMessage GetParticipants(string filters)
        {
            var filterDictionary = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(filters);
            Tuple<int, List<BusinessLogic.Equityholders.EquityHolder>> parts = _equityHolderRepository.GetEquityholdersWithSprocNew(SessionVars.CompanyID, int.MaxValue, 1, DateTime.Now, filters: new Dictionary<string, List<string>>());
            var dtos = Mapper.Map<List<EquityHolderDTO>>(parts.Item2);

            return Request.CreateResponseMessage(dtos, parts.Item1);
        }
    }
}