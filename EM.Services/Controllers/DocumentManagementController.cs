using AutoMapper;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Documents.DocPackages;
using EM.BusinessLogic.Documents.Envelopes;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Services;
using EM.DTO;
using EM.DTO.Common;
using EM.DTO.Documents;
using EM.Entities.Results;
using EM.Services.Helpers;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using System.Web.Http.Description;

namespace EM.Services.Controllers
{
    /// <summary>
    /// 
    /// </summary>
    [RoutePrefix("documentmanagement")]
    public class DocumentManagementController : BaseController
    {
        private readonly IDocumentManagementService _documentManagementService;
        private readonly ILookupRepository _lookupRepository;

        /// <summary>
        /// ctor for DI
        /// </summary>
        public DocumentManagementController(IDocumentManagementService documentManagementService,
            ILookupRepository lookupRepository)
        {
            _documentManagementService = documentManagementService;
            _lookupRepository = lookupRepository;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="model">Document package detailed data</param>
        /// <returns></returns>
        [HttpPost]
        [Route("packages")]
        [ResponseType(typeof(ISaveResult))]
        public HttpResponseMessage CreatePackage()
        {
            var packageModel = JsonConvert.DeserializeObject<PackageDetailDTO>(HttpContext.Current.Request.Form["model"]);
            var package = Mapper.Map<IPackage>(packageModel);
            var result = package.Create(_documentManagementService, SessionVars.UserID, SessionVars.CompanyID, HttpContext.Current?.Request?.Files);
            return Request.CreateResponse(result);
        }

        [HttpGet]
        [Route("packages")]
        [ResponseType(typeof(MetaData<List<PackageDTO>>))]
        public HttpResponseMessage GetPackages(int pageSize, int page, [FromUri]string filters = "", [FromUri]string sort = "")
        {
            Dictionary<string, List<string>> filterDict = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(filters);
            SortDTO sortDto = JsonConvert.DeserializeObject<SortDTO>(sort) ?? new SortDTO();
            (List<PackageDTO> pageData, int filterCount) = _documentManagementService.GetPackages(this.SessionVars.CompanyID, pageSize, page, filterDict, sortDto);

            return Request.CreateResponseMessage(pageData, totalRecords: filterCount);
        }

        [HttpGet]
        [Route("packages/{id:int}/summary")]
        [ResponseType(typeof(MetaData<List<PackageDTO>>))]
        public HttpResponseMessage GetPackages(int id)
        {
            PackageDTO package = _documentManagementService.GetPackageSummary(this.SessionVars.CompanyID, id);
            return Request.CreateResponseMessage(package);
        }

        [HttpGet]
        [Route("packages/{id:int}/linkedEquityHolders")]
        [ResponseType(typeof(MetaData<List<LinkedEquityHolderEnvelopeDTO>>))]
        public HttpResponseMessage GetLinkedEquityHolders(int id, int pageSize, int page, [FromUri]string filters = "", [FromUri]string sort = "")
        {
            (List<LinkedEquityHolderEnvelopeDTO> data, int totalCount) = _documentManagementService.GetLinkedEquityHoldersEnvelopes(this.SessionVars.CompanyID,
                id,
                pageSize,
                page,
                JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(filters),
                JsonConvert.DeserializeObject<SortDTO>(sort));

            return Request.CreateResponseMessage(data, totalRecords: totalCount);
        }

        [HttpGet]
        [Route("packages/{id:int}/linkedGrants")]
        [ResponseType(typeof(MetaData<List<LinkedEquityHolderEnvelopeDTO>>))]
        public HttpResponseMessage GetLinkedGrants(int id, int pageSize, int page, [FromUri]string filters = "", [FromUri]string sort = "")
        {
            var eqhs = new List<(string, string, string, string)>()
            {
                ("Jacob", "Allen", "Halstead", "eqh1"),
                ("Luke", "SkyWalker", "", "eqh2"),
                ("Leia", "SkyWalker", "", "eqh3"),
                ("Chewie", "Wookie", "", "eqh4"),
                ("Red","Panda","Thingy", "eqh5"),
            };
            var plans = new List<string>() { "Plan 1", "Plan 2", "Plan 3" };
            var dates = new List<DateTime>() { DateTime.Now.AddDays(-5), DateTime.Now, DateTime.Now.AddDays(5) };
            var grantPackageCodes = _lookupRepository.GetLookupCategoriesByLookupId(29, SessionVars.CompanyID).LookupValues.Select(lv => lv.Value).ToList();
            int grantNumber = 1;
            var random = new Random();
            var data = eqhs
                .Join(Enum.GetValues(typeof(AwardType)).OfType<AwardType>(), e => true, a => true, (e, a) => new { EquityHolder = e, Award = a })
                .Join(Enum.GetValues(typeof(GrantStatus)).OfType<GrantStatus>(), e => true, s => true, (e, s) => new { e.EquityHolder, e.Award, GrantStatus = s })
                .Join(Enum.GetValues(typeof(EnvelopeStatus)).OfType<EnvelopeStatus>(), e => true, env => true, (e, env) => new { e.EquityHolder, e.Award, e.GrantStatus, EnvelopeStatus = env })
                .Join(plans, e => true, p => true, (e, p) => new LinkedGrantDTO()
                {
                    DisplayName = $"{e.EquityHolder.Item3}, {e.EquityHolder.Item1} {e.EquityHolder.Item2}",
                    AwardType = e.Award.ToString(),
                    EquityHolderCode = e.EquityHolder.Item4,
                    FirstName = e.EquityHolder.Item1,
                    GrantDate = dates.ElementAt(random.Next() % dates.Count),
                    awardNumber = $"Grant # {grantNumber++}",
                    GrantPackageCode = random.Next() % 2 == 0 ? null : grantPackageCodes.ElementAt(random.Next() % grantPackageCodes.Count),
                    GrantStatus = e.GrantStatus.ToString(),
                    LastName = e.EquityHolder.Item3,
                    MiddleName = e.EquityHolder.Item2,
                    PlanName = p,
                    Status = e.EnvelopeStatus.ToString(),
                    StatusDate = dates.ElementAt(random.Next() % dates.Count)
                })
                .ToList();


            return Request.CreateResponseMessage(data.Skip((page - 1) * pageSize).Take(pageSize), totalRecords: data.Count);
        }


        [HttpDelete]
        [Route("packages/{id:int}")]
        public HttpResponseMessage DeletePackage(int id)
        {
            ISaveResult saveResult = _documentManagementService.DeletePackage(id, SessionVars.CompanyID);
            return Request.CreateResponse(new SaveResult()
            {
                CreatedIds = saveResult.CreatedIds,
                Errors = saveResult.Errors,
                Messages = saveResult.Messages,
                RecordsChanged = saveResult.RecordsChanged,
                Warnings = saveResult.Warnings
            });
        }
    }
}