using AutoMapper;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Documents.DocPackages;
using EM.BusinessLogic.Documents.Envelopes;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.DomainServices;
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
using NHibernate.Mapping;
using EM.Identity;
using System.Threading.Tasks;

namespace EM.Services.Controllers
{
    /// <summary>
    /// 
    /// </summary>
    [RoutePrefix("documentmanagement")]
    public class DocumentManagementController : BaseController
    {
        private static readonly log4net.ILog _log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        private readonly IDocumentManagementService _documentManagementService;

        /// <summary>
        /// ctor for DI
        /// </summary>
        public DocumentManagementController(IDocumentManagementService documentManagementService)
        {
            _documentManagementService = documentManagementService;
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

        /// <summary>
        /// 
        /// </summary>
        /// <param name="model">Document package detailed data</param>
        /// <returns></returns>
        [HttpPut]
        [Route("packages")]
        [ResponseType(typeof(ISaveResult))]
        public HttpResponseMessage UpdatePackage()
        {
            var packageModel = JsonConvert.DeserializeObject<PackageDetailDTO>(HttpContext.Current.Request.Form["model"]);
            var package = Mapper.Map<IPackage>(packageModel);
            //var result = package.Create(_documentManagementService, SessionVars.UserID, SessionVars.CompanyID, HttpContext.Current?.Request?.Files);
            return Request.CreateResponse("");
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
        public HttpResponseMessage GetPackageSummary(int id)
        {
            PackageDTO package = _documentManagementService.GetPackageSummary(this.SessionVars.CompanyID, id);
            return Request.CreateResponseMessage(package);
        }

        [HttpGet]
        [Route("packages/{id:int}/template")]
        [ResponseType(typeof(MetaData<PackageDetailDTO>))]
        public HttpResponseMessage GetPackageTemplate(int id)
        {
            PackageDetailDTO package = _documentManagementService.GetPackageTemplate(this.SessionVars.CompanyID, id);
            return Request.CreateResponseMessage(package);
        }

        [HttpGet]
        [Route("packages/{id:int}/packageLinkedEquityHolders")]
        [ResponseType(typeof(MetaData<List<EquityHolderDetailLinkDTO>>))]
        public HttpResponseMessage GetPackageLinkedEquityHolders(int id)
        {
            List<EquityHolderDetailLinkDTO> dtos = _documentManagementService.GetPackageLinkedEquityHolders( this.SessionVars.CompanyID, id);
            return Request.CreateResponseMessage(dtos);
        }

        [HttpGet]
        [Route("packages/{id:int}/packageLinkedPlans")]
        [ResponseType(typeof(MetaData<List<PlanDetailLinkDTO>>))]
        public HttpResponseMessage GetPackageLinkedPlans(int id)
        {
            List<PlanDetailLinkDTO> dtos = _documentManagementService.GetPackageLinkedPlans(this.SessionVars.CompanyID, id);
            return Request.CreateResponseMessage(dtos);
        }

        [HttpGet]
        [Route("packages/{id:int}/packageLinkedGrantPackageCodes")]
        [ResponseType(typeof(MetaData<List<GrantPackageCodeLinkDTO>>))]
        public HttpResponseMessage GetPackageLinkedGrantPackageCodes(int id)
        {
            List<GrantPackageCodeLinkDTO> dtos = _documentManagementService.GetPackageLinkedGrantPackageCodes(this.SessionVars.CompanyID, id);
            return Request.CreateResponseMessage(dtos);
        }

        [HttpGet]
        [Route("packages/{id:int}/packageLinkedDistributionGroup")]
        [ResponseType(typeof(MetaData<DTO.Lookup.LookupValueDTO>))]
        public HttpResponseMessage GetPackageLinkedDistributionGroup(int id)
        {
            DTO.Lookup.LookupValueDTO dto = _documentManagementService.GetPackageLinkedDistributionGroup(this.SessionVars.CompanyID, id);
            return Request.CreateResponseMessage(dto);
        }

        [HttpGet]
        [Route("packages/{id:int}/packageLinkedGrants")]
        [ResponseType(typeof(MetaData<List<GrantDetailLinkDTO>>))]
        public HttpResponseMessage GetPackageLinkedGrants(int id)
        {
            List<GrantDetailLinkDTO> dtos = _documentManagementService.GetPackageLinkedGrants(this.SessionVars.CompanyID, id);
            return Request.CreateResponseMessage(dtos);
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
        [Route("packages/{id:int}/linkedAwards")]
        [ResponseType(typeof(MetaData<List<LinkedAwardDTO>>))]
        public HttpResponseMessage GetLinkedAwards(int id, int pageSize, int page, [FromUri]string filters = "", [FromUri]string sort = "")
        {
            (List<LinkedAwardDTO> pageData, int totalCount) = _documentManagementService.GetLinkedAwardEnvelopes(SessionVars.CompanyID,
                id,
                pageSize,
                page,
                JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(filters),
                JsonConvert.DeserializeObject<SortDTO>(sort));

            return Request.CreateResponseMessage(pageData, totalRecords: totalCount);
        }

        [HttpPost]
        [Route("packages/{id:int}/releaseequityholders")]
        [ResponseType(typeof(MetaData<List<LinkedEquityHolderEnvelopeDTO>>))]
        public async Task<HttpResponseMessage> ReleaseEquityholders(int id, List<LinkedEquityHolderEnvelopeDTO> linkedEquityHolderEnvelopeDTOs)
        {
            ISaveResult saveResult = await _documentManagementService.ReleaseEquityHolderEnvelopes(SessionVars.CompanyID, SessionVars.UserID, SessionVars.RoleID, id, linkedEquityHolderEnvelopeDTOs);
            return Request.CreateResponse(saveResult);
        }

        [HttpPost]
        [Route("packages/{id:int}/releasegrants")]
        [ResponseType(typeof(MetaData<ISaveResult>))]
        public async Task<HttpResponseMessage> ReleaseGrants(int id, List<LinkedAwardDTO> linkedAwards)
        {
            ISaveResult saveResult = await _documentManagementService.ReleaseAwardEnvelopes(SessionVars.CompanyID, SessionVars.UserID, SessionVars.RoleID, id, linkedAwards);
            return Request.CreateResponse(saveResult);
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

        [HttpGet]
        [Route("envelopes/{id:int}/events")]
        [ResponseType(typeof(MetaData<List<EnvelopeEventDTO>>))]
        public HttpResponseMessage GetEnvelopeEvents(int id, int pageSize, int page, [FromUri] string filters = "", [FromUri] string sort = "")
        {
            (List<EnvelopeEvent> pageData, int totalCount) = _documentManagementService.GetEnvelopeEvents(
                SessionVars.CompanyID,
                id,
                pageSize,
                page,
                JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(filters),
                JsonConvert.DeserializeObject<SortDTO>(sort));

            var dto = Mapper.Map<List<EnvelopeEventDTO>>(pageData);

            return Request.CreateResponseMessage(dto, totalRecords: totalCount);
        }

        [HttpPost]
        [Route("envelopes/{id:int}/event")]
        [ResponseType(typeof(ISaveResult))]
        public HttpResponseMessage CreateEnvelopeEvent(int id, EnvelopeEventDTO dto)
        {
            var bo = Mapper.Map<EnvelopeEvent>(dto);
            ISaveResult saveResult = _documentManagementService.CreateEnvelopeEvent(id, bo, SessionVars.CompanyID, SessionVars.UserID, SessionVars.RoleID);
            return Request.CreateResponse(saveResult);
        }

        [HttpPost]
        //[AllowAnonymous]
        [Route("webhook")]
        public HttpResponseMessage EnvelopeStatusWebhook(string signature)
        {
            //secrete: B65316474157429B847F46F56F2CE851
            try
            {
                signature = string.IsNullOrWhiteSpace(signature) ? "null" : $"\"{signature}\"";
                string requestInfo = $"{{\"signature\": {signature},\"body\": {Request?.Content?.ReadAsStringAsync()?.Result ?? "null"}}}";
                System.IO.Directory.CreateDirectory(@"C:\Logs\Webhook\");
                System.IO.File.WriteAllText($@"C:\Logs\Webhook\{System.DateTime.Now:yyyyMMddHHmmssfffffff}_Request.json", requestInfo);
            }
            catch (Exception ex)
            {
                _log.Error(ex?.GetType()?.Name ?? "null", ex);
            }
            return Request.CreateResponse(System.Net.HttpStatusCode.OK);
        }
    }
}