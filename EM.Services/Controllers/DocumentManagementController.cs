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

namespace EM.Services.Controllers
{
    /// <summary>
    /// 
    /// </summary>
    [RoutePrefix("documentmanagement")]
    public class DocumentManagementController : BaseController
    {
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
        public HttpResponseMessage GetPackages(int id)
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
        [Route("packages/releaseequityholders")]
        [ResponseType(typeof(MetaData<List<LinkedEquityHolderEnvelopeDTO>>))]
        public HttpResponseMessage ReleaseEquityholders(List<LinkedEquityHolderEnvelopeDTO> linkedEquityHolderEnvelopeDTOs)
        {
            return null;
        }

        [HttpPost]
        [Route("packages/{id:int}/releasegrants")]
        [ResponseType(typeof(MetaData<ISaveResult>))]
        public HttpResponseMessage ReleaseGrants(int id, List<LinkedAwardDTO> linkedAwards)
        {
            ISaveResult saveResult = _documentManagementService.ReleaseAwardEnvelopes(SessionVars.CompanyID, SessionVars.UserID, id, linkedAwards);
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
    }
}