using AutoMapper;
using EM.BusinessLogic.Documents.DocPackages;
using EM.BusinessLogic.Documents.Envelopes;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Services;
using EM.DTO;
using EM.DTO.Common;
using EM.DTO.Documents;
using EM.DTO.Documents.Enums;
using EM.DTO.Documents.Envelopes;
using EM.DTO.Documents.PackageLinkDetail;
using EM.DTO.Lookup;
using EM.DTO.Securities;
using EM.DTO.Transactions;
using EM.Entities.Results;
using EM.Services.Helpers;
using Microsoft.Extensions.Logging;
using NewRelic.Api.Agent;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Encodings.Web;
using System.Threading.Tasks;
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
        private readonly IFileService _fileService;
        private readonly ILogger<DocumentManagementController> _logger;
        private readonly HttpConfiguration _httpConfiguration;

        /// <summary>
        /// ctor for DI
        /// </summary>
        public DocumentManagementController(IDocumentManagementService documentManagementService,
            IFileService fileService,
            ILogger<DocumentManagementController> logger,
            HttpConfiguration httpConfiguration)
        {
            _documentManagementService = documentManagementService;
            _fileService = fileService;
            _logger = logger;
            _httpConfiguration = httpConfiguration;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="model">Document package detailed data</param>
        /// <returns></returns>
        [HttpPost]
        [Route("packages")]
        [ResponseType(typeof(ISaveResult))]
        [Transaction(Web = true)]
        public HttpResponseMessage CreatePackage()
        {
            System.Net.Http.Formatting.JsonMediaTypeFormatter formatter = _httpConfiguration.Formatters.JsonFormatter;

            var packageModel = JsonConvert.DeserializeObject<PackageDetailDTO>(HttpContext.Current.Request.Form["model"], formatter.SerializerSettings);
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
        [Transaction(Web = true)]
        public HttpResponseMessage UpdatePackage()
        {
            System.Net.Http.Formatting.JsonMediaTypeFormatter formatter = _httpConfiguration.Formatters.JsonFormatter;

            var packageModel = JsonConvert.DeserializeObject<PackageDetailDTO>(HttpContext.Current.Request.Form["model"], formatter.SerializerSettings);
            var package = Mapper.Map<IPackage>(packageModel);
            var result = package.Update(_documentManagementService, SessionVars.UserID, SessionVars.CompanyID, HttpContext.Current?.Request?.Files);
            return Request.CreateResponse(result);
        }

        /// <summary>
        /// Get list of packages for the current company
        /// </summary>
        /// <param name="pageSize"></param>
        /// <param name="page"></param>
        /// <param name="filters"></param>
        /// <param name="sort"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("packages")]
        [ResponseType(typeof(MetaData<List<PackageDTO>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetPackages(int pageSize, int page, [FromUri] string filters = "", [FromUri] string sort = "")
        {
            Dictionary<string, List<string>> filterDict = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(filters);
            SortDTO sortDto = JsonConvert.DeserializeObject<SortDTO>(sort) ?? new SortDTO();
            (List<PackageDTO> pageData, int filterCount) = _documentManagementService.GetPackages(this.SessionVars.CompanyID, pageSize, page, filterDict, sortDto);

            return Request.CreateResponseMessage(pageData, totalRecords: filterCount);
        }

        /// <summary>
        /// Get summary information for a package
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("packages/{id:int}/summary")]
        [ResponseType(typeof(MetaData<List<PackageDTO>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetPackageSummary(int id)
        {
            PackageDTO package = _documentManagementService.GetPackageSummary(this.SessionVars.CompanyID, id);
            return Request.CreateResponseMessage(package);
        }

        /// <summary>
        /// Get the template for a package
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("packages/{id:int}/template")]
        [ResponseType(typeof(MetaData<PackageDetailDTO>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetPackageTemplate(int id)
        {
            PackageDetailDTO package = _documentManagementService.GetPackageTemplate(this.SessionVars.CompanyID, id);
            return Request.CreateResponseMessage(package);
        }

        // Linked Equity Holder Envelopes
        /// <summary>
        /// Get list of envelopes linked to package by equity holder id
        /// </summary>
        /// <param name="id"></param>
        /// <param name="pageSize"></param>
        /// <param name="page"></param>
        /// <param name="filters"></param>
        /// <param name="sort"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("packages/{id:int}/linkedEquityHolders")]
        [ResponseType(typeof(MetaData<List<LinkedEquityHolderEnvelopeDTO>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetLinkedEquityHolderEnvelopes(int id, int pageSize, int page, [FromUri] string filters = "", [FromUri] string sort = "")
        {
            (List<LinkedEquityHolderEnvelopeDTO> data, int totalCount) = _documentManagementService.GetLinkedEquityHoldersEnvelopes(this.SessionVars.CompanyID,
                id,
                pageSize,
                page,
                JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(filters),
                JsonConvert.DeserializeObject<SortDTO>(sort));

            return Request.CreateResponseMessage(data, totalRecords: totalCount);
        }

        /// <summary>
        /// Release batch of envelopes linked to package by equity holder id
        /// </summary>
        /// <param name="id"></param>
        /// <param name="linkedEquityHolderEnvelopeDTOs"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("packages/{id:int}/releaseequityholders")]
        [ResponseType(typeof(MetaData<List<LinkedEquityHolderEnvelopeDTO>>))]
        [Transaction(Web = true)]
        public async Task<HttpResponseMessage> ReleaseEquityholderEnvelopes(int id, List<LinkedEquityHolderEnvelopeDTO> linkedEquityHolderEnvelopeDTOs)
        {
            ISaveResult saveResult = await _documentManagementService.ReleaseEquityHolderEnvelopes(SessionVars.CompanyID, SessionVars.UserID, SessionVars.RoleID, id, linkedEquityHolderEnvelopeDTOs);
            return Request.CreateResponse(saveResult);
        }

        [HttpGet]
        [Route("packages/{packageId:int}/linkedEquityHolders/{equityHolderId}/validation")]
        [ResponseType(typeof(MetaData<List<LinkedEnvelopeValidationDTO>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetLinkedEquityHolderEnvelopeValidations(int packageId, int equityHolderId)
        {
            List<LinkedEnvelopeValidationDTO> validationDTOs = _documentManagementService.GetLinkedEquityHolderEnvelopeValidations(SessionVars.CompanyID, packageId, equityHolderId);
            return Request.CreateResponseMessage(validationDTOs);
        }

        // Linked grants envelopes
        /// <summary>
        /// Get list of envelopes linked to package by grant ids (stock options and restricted stocks)
        /// </summary>
        /// <param name="id"></param>
        /// <param name="pageSize"></param>
        /// <param name="page"></param>
        /// <param name="filters"></param>
        /// <param name="sort"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("packages/{id:int}/linkedAwards")]
        [ResponseType(typeof(MetaData<List<LinkedGrantEnvelopeDTO>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetLinkedAwardEnvelopes(int id, int pageSize, int page, [FromUri] string filters = "", [FromUri] string sort = "")
        {
            (List<LinkedGrantEnvelopeDTO> pageData, int totalCount) = _documentManagementService.GetLinkedAwardEnvelopes(SessionVars.CompanyID,
                id,
                pageSize,
                page,
                JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(filters),
                JsonConvert.DeserializeObject<SortDTO>(sort));

            return Request.CreateResponseMessage(pageData, totalRecords: totalCount);
        }

        /// <summary>
        /// Release batch of envelopes linked to package by grant id (stock options and restricted stocks)
        /// </summary>
        /// <param name="id"></param>
        /// <param name="linkedAwards"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("packages/{id:int}/releasegrants")]
        [ResponseType(typeof(MetaData<ISaveResult>))]
        [Transaction(Web = true)]
        public async Task<HttpResponseMessage> ReleaseGrantEnvelopes(int id, List<LinkedGrantEnvelopeDTO> linkedAwards)
        {
            ISaveResult saveResult = await _documentManagementService.ReleaseAwardEnvelopes(SessionVars.CompanyID, SessionVars.UserID, SessionVars.RoleID, id, linkedAwards);
            return Request.CreateResponse(saveResult);
        }

        [HttpGet]
        [Route("packages/{packageId:int}/linkedAwards/{grantId:int}/validation")]
        [ResponseType(typeof(MetaData<List<LinkedEnvelopeValidationDTO>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetLinkedAwardEnvelopeValidations(int packageId, int grantId, RecipientLinkType linkType)
        {
            List<LinkedEnvelopeValidationDTO> validationDTOs = _documentManagementService.GetLinkedAwardEnvelopeValidations(SessionVars.CompanyID, packageId, grantId, linkType);
            return Request.CreateResponseMessage(validationDTOs);
        }

        // Linked grants envelopes
        /// <summary>
        /// Get list of envelopes for grants linked to package by plan ids (stock options and restricted stocks) or for
        /// exercise acceptance packages, list of envelopes to package by exercises
        /// </summary>
        /// <param name="id"></param>
        /// <param name="pageSize"></param>
        /// <param name="page"></param>
        /// <param name="filters"></param>
        /// <param name="sort"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("packages/{id:int}/linkedPlans")]
        [ResponseType(typeof(MetaData<List<LinkedPlanEnvelopeDTO>>))]
        [ResponseType(typeof(MetaData<List<LinkedTransactionEnvelopeDTO>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetLinkedPlanEnvelopes(int id, int pageSize, int page, [FromUri] string filters = "", [FromUri] string sort = "")
        {
            (List<LinkedGrantEnvelopeDTO> pageData, int totalCount) = _documentManagementService.GetLinkedPlanEnvelopes(SessionVars.CompanyID,
                id,
                pageSize,
                page,
                JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(filters),
                JsonConvert.DeserializeObject<SortDTO>(sort));

            return Request.CreateResponseMessage(pageData, totalRecords: totalCount);
        }

        /// <summary>
        /// Release batch of envelopes for grants linked to package by plan id (stock options and restricted stocks)
        /// </summary>
        /// <param name="id"></param>
        /// <param name="linkedPlans"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("packages/{id:int}/releaseplans")]
        [ResponseType(typeof(MetaData<ISaveResult>))]
        [Transaction(Web = true)]
        public async Task<HttpResponseMessage> ReleasePlanEnvelopes(int id, List<LinkedPlanEnvelopeDTO> linkedPlans)
        {
            ISaveResult saveResult = await _documentManagementService.ReleasePlanEnvelopes(SessionVars.CompanyID, SessionVars.UserID, SessionVars.RoleID, id, linkedPlans);
            return Request.CreateResponse(saveResult);
        }

        [HttpGet]
        [Route("packages/{packageId:int}/linkedPlans/{grantId:int}/validation")]
        [ResponseType(typeof(MetaData<List<LinkedEnvelopeValidationDTO>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetLinkedPlanEnvelopeValidations(int packageId, int grantId, RecipientLinkType linkType)
        {
            List<LinkedEnvelopeValidationDTO> validationDTOs = _documentManagementService.GetLinkedPlanEnvelopeValidations(SessionVars.CompanyID, packageId, grantId, linkType);
            return Request.CreateResponseMessage(validationDTOs);
        }

        // Linked grants envelopes
        /// <summary>
        /// Get list of envelopes linked to package by grant ids (stock options and restricted stocks) or
        /// list of envelopes linked to exercise agreement package by exercise id
        /// </summary>
        /// <param name="id"></param>
        /// <param name="pageSize"></param>
        /// <param name="page"></param>
        /// <param name="filters"></param>
        /// <param name="sort"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("packages/{id:int}/linkedGrantPackageCodes")]
        [ResponseType(typeof(MetaData<List<LinkedGrantPackageCodeEnvelopeDTO>>))]
        [ResponseType(typeof(MetaData<List<LinkedGrantEnvelopeDTO>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetLinkedGrantPackageCodeEnvelopes(int id, int pageSize, int page, [FromUri] string filters = "", [FromUri] string sort = "")
        {
            (List<LinkedGrantEnvelopeDTO> pageData, int totalCount) = _documentManagementService.GetLinkedGrantPackageCodeEnvelopes(SessionVars.CompanyID,
                id,
                pageSize,
                page,
                JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(filters),
                JsonConvert.DeserializeObject<SortDTO>(sort));

            return Request.CreateResponseMessage(pageData, totalRecords: totalCount);
        }

        /// <summary>
        /// Release batch of envelopes linked to package by grant id (stock options and restricted stocks)
        /// </summary>
        /// <param name="id"></param>
        /// <param name="linkedGrantPackageCodeDTOs"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("packages/{id:int}/releasegrantPackageCodes")]
        [ResponseType(typeof(MetaData<ISaveResult>))]
        [Transaction(Web = true)]
        public async Task<HttpResponseMessage> ReleaseGrantPackageCodeEnvelopes(int id, List<LinkedGrantPackageCodeEnvelopeDTO> linkedGrantPackageCodeDTOs)
        {
            ISaveResult saveResult = await _documentManagementService.ReleaseGrantPackageCodeEnvelopes(SessionVars.CompanyID, SessionVars.UserID, SessionVars.RoleID, id, linkedGrantPackageCodeDTOs);
            return Request.CreateResponse(saveResult);
        }

        [HttpGet]
        [Route("packages/{packageId:int}/linkedGrantPackageCodes/{grantId:int}/validation")]
        [ResponseType(typeof(MetaData<List<LinkedEnvelopeValidationDTO>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetLinkedGrantPackageCodeEnvelopeValidations(int packageId, int grantId, RecipientLinkType linkType)
        {
            List<LinkedEnvelopeValidationDTO> validationDTOs = _documentManagementService.GetLinkedGrantPackageCodeEnvelopeValidations(SessionVars.CompanyID, packageId, grantId, linkType);
            return Request.CreateResponseMessage(validationDTOs);
        }

        // Distribution Group envelopes
        /// <summary>
        /// Get list of envelopes linked to package by distribution group
        /// </summary>
        /// <param name="id"></param>
        /// <param name="pageSize"></param>
        /// <param name="page"></param>
        /// <param name="filters"></param>
        /// <param name="sort"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("packages/{id:int}/linkedDistributionGroups")]
        [ResponseType(typeof(MetaData<List<LinkedDistributionGroupEnvelopeDTO>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetLinkedDistributionGroupEnvelopes(int id, int pageSize, int page, [FromUri] string filters = "", [FromUri] string sort = "")
        {
            (List<LinkedDistributionGroupEnvelopeDTO> pageData, int totalCount) = _documentManagementService.GetLinkedDistributionGroupEnvelopes(SessionVars.CompanyID,
                id,
                pageSize,
                page,
                JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(filters),
                JsonConvert.DeserializeObject<SortDTO>(sort));

            return Request.CreateResponseMessage(pageData, totalRecords: totalCount);
        }

        /// <summary>
        /// Release batch of envelopes linked to package by distribution group
        /// </summary>
        /// <param name="id"></param>
        /// <param name="linkedDistributionGroupEnvelopes"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("packages/{id:int}/releaseDistributionGroups")]
        [ResponseType(typeof(MetaData<ISaveResult>))]
        [Transaction(Web = true)]
        public async Task<HttpResponseMessage> ReleaseDistributionGroupEnvelopes(int id, List<LinkedDistributionGroupEnvelopeDTO> linkedDistributionGroupEnvelopes)
        {
            ISaveResult saveResult = await _documentManagementService.ReleaseDistributionGroupEnvelopes(SessionVars.CompanyID, SessionVars.UserID, SessionVars.RoleID, id, linkedDistributionGroupEnvelopes);
            return Request.CreateResponse(saveResult);
        }

        /// <summary>
        /// Get validations for yet to be released envelope.
        /// </summary>
        /// <param name="packageId"></param>
        /// <param name="companyContactId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("packages/{packageId:int}/linkedDistributionGroups/{companyContactId:int}/validation")]
        [ResponseType(typeof(MetaData<List<LinkedEnvelopeValidationDTO>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetLinkedDistributionGroupEnvelopeValidations(int packageId, int companyContactId)
        {
            List<LinkedEnvelopeValidationDTO> validationDTOs = _documentManagementService.GetLinkedDistributionGroupEnvelopeValidations(SessionVars.CompanyID, packageId, companyContactId);
            return Request.CreateResponseMessage(validationDTOs);
        }

        /// <summary>
        /// Get list of envelopes linked to package by exercise, rs taxable event, or piu repurchase
        /// </summary>
        /// <param name="id"></param>
        /// <param name="pageSize"></param>
        /// <param name="page"></param>
        /// <param name="filters"></param>
        /// <param name="sort"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("packages/{id:int}/linkedTransactions")]
        [ResponseType(typeof(MetaData<List<LinkedTransactionEnvelopeDTO>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetLinkedTransactionEnvelopes(int id, int pageSize, int page, [FromUri] string filters = "", [FromUri] string sort = "")
        {
            (List<LinkedTransactionEnvelopeDTO> pageData, int totalCount) = _documentManagementService.GetLinkedTransactionEnvelopes(SessionVars.CompanyID,
                id,
                pageSize,
                page,
                JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(filters),
                JsonConvert.DeserializeObject<SortDTO>(sort));

            return Request.CreateResponseMessage(pageData, totalRecords: totalCount);
        }

        /// <summary>
        /// Release batch of envelopes linked to package by exercise, rs event, or piu repurchase
        /// </summary>
        /// <param name="id"></param>
        /// <param name="linkedTransactionEnvelopes"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("packages/{id:int}/releaseTransactions")]
        [ResponseType(typeof(MetaData<ISaveResult>))]
        [Transaction(Web = true)]
        public async Task<HttpResponseMessage> ReleaseTransactionEnvelopes(int id, List<LinkedTransactionEnvelopeDTO> linkedTransactionEnvelopes)
        {
            ISaveResult saveResult = await _documentManagementService.ReleaseTransactionEnvelopes(SessionVars.CompanyID, SessionVars.UserID, SessionVars.RoleID, id, linkedTransactionEnvelopes);
            return Request.CreateResponse(saveResult);
        }

        /// <summary>
        /// Get validations for yet to be released envelopes
        /// </summary>
        /// <param name="packageId"></param>
        /// <param name="transactionId"></param>
        /// <param name="linkType"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("packages/{packageId:int}/linkedTransactions/{transactionId:int}/validation")]
        [ResponseType(typeof(MetaData<List<LinkedEnvelopeValidationDTO>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetLinkedTransactionEnvelopeValidations(int packageId, int transactionId, RecipientLinkType linkType)
        {
            List<LinkedEnvelopeValidationDTO> validationDTOs = _documentManagementService.GetLinkedTransactionEnvelopeValidations(SessionVars.CompanyID, packageId, transactionId, linkType);
            return Request.CreateResponseMessage(validationDTOs);
        }

        /// <summary>
        /// Get list of seed capital issuance envelopes linked to package by grant package code
        /// </summary>
        /// <param name="id"></param>
        /// <param name="pageSize"></param>
        /// <param name="page"></param>
        /// <param name="filters"></param>
        /// <param name="sort"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("packages/{id:int}/linkedSeedCapitalAcceptanceGrantPackageCode")]
        [ResponseType(typeof(MetaData<List<LinkedSeedCapitalIssuanceEnvelopeDTO>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopes(int id, int pageSize, int page, [FromUri] string filters = "", [FromUri] string sort = "")
        {
            (List<LinkedSeedCapitalIssuanceEnvelopeDTO> pageData, int totalCount) = _documentManagementService.GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopes(SessionVars.CompanyID,
                id,
                pageSize,
                page,
                JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(filters),
                JsonConvert.DeserializeObject<SortDTO>(sort));

            return Request.CreateResponseMessage(pageData, totalRecords: totalCount);
        }

        /// <summary>
        /// Release batch of seed capital issuance envelopes linked to package by grant package code
        /// </summary>
        /// <param name="id"></param>
        /// <param name="linkedEnvelopes"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("packages/{id:int}/releaseSeedCapitalAcceptanceGrantPackageCode")]
        [ResponseType(typeof(MetaData<ISaveResult>))]
        [Transaction(Web = true)]
        public async Task<HttpResponseMessage> ReleaseSeedCapitalAcceptanceGrantPackageCodeEnvelopes(int id, List<LinkedSeedCapitalIssuanceEnvelopeDTO> linkedEnvelopes)
        {
            ISaveResult saveResult = await _documentManagementService.ReleaseSeedCapitalAcceptanceGrantPackageCodeEnvelopes(SessionVars.CompanyID, SessionVars.UserID, SessionVars.RoleID, id, linkedEnvelopes);
            return Request.CreateResponse(saveResult);
        }

        /// <summary>
        /// Get validations for yet to be released envelopes
        /// </summary>
        /// <param name="packageId"></param>
        /// <param name="securityIssuanceId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("packages/{packageId:int}/linkedSeedCapitalAcceptanceGrantPackageCode/{securityIssuanceId:int}/validation")]
        [ResponseType(typeof(MetaData<List<LinkedEnvelopeValidationDTO>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopeValidations(int packageId, int securityIssuanceId)
        {
            List<LinkedEnvelopeValidationDTO> validationDTOs = _documentManagementService.GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopeValidations(SessionVars.CompanyID, packageId, securityIssuanceId);
            return Request.CreateResponseMessage(validationDTOs);
        }

        /// <summary>
        /// Get the envelope for static set of recipients
        /// </summary>
        /// <param name="packageId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("packages/{packageId:int}/linkedNone")]
        [ResponseType(typeof(MetaData<List<LinkedRecipientEnvelopeDTO>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetPackageLinkedNoneEnvelope(int packageId)
        {
            (List<LinkedRecipientEnvelopeDTO> PagedDataSource, int totalCount) = _documentManagementService.GetLinkedNoneEnvelopes(SessionVars.CompanyID, packageId);
            return Request.CreateResponseMessage(PagedDataSource, totalRecords: totalCount);
        }

        /// <summary>
        /// Release single envelope for static set of recipients
        /// </summary>
        /// <param name="packageId"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("packages/{packageId:int}/releaseLinkedNone")]
        [ResponseType(typeof(MetaData<ISaveResult>))]
        [Transaction(Web = true)]
        public async Task<HttpResponseMessage> ReleaseLinkedNoneEnvelopes(int packageId)
        {
            ISaveResult saveResult = await _documentManagementService.ReleaseLinkedNoneEnvelopes(SessionVars.CompanyID, SessionVars.UserID, SessionVars.RoleID, packageId);
            return Request.CreateResponse(saveResult);
        }

        /// <summary>
        /// Get validations for static set of recipients
        /// </summary>
        /// <param name="packageId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("packages/{packageId:int}/linkedNone/validation")]
        [ResponseType(typeof(MetaData<List<LinkedEnvelopeValidationDTO>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetLinkedNoneEnvelopeEnvelopeValidations(int packageId)
        {
            List<LinkedEnvelopeValidationDTO> validationDTOs = _documentManagementService.GetLinkedNoneEnvelopeValidations(SessionVars.CompanyID, packageId);
            return Request.CreateResponseMessage(validationDTOs);
        }

        /// <summary>
        /// Validates the list of grant package codes to verify they are not attached to another package
        /// </summary>
        /// <param name="id"></param>
        /// <param name="type"></param>
        /// <param name="grantCodes"></param>
        [HttpPost]
        [Route("packages/{id:int}/linkedGrantPackageCodes/Validate")]
        [ResponseType(typeof(MetaData<ISaveResult>))]
        [Transaction(Web = true)]
        public HttpResponseMessage ValidateGrantPackageCodes(int id, [FromUri] string type, List<LookupValueDTO> grantCodes)
        {
            List<string> dtos = _documentManagementService.ValidateGrantPackageCodeLinks(SessionVars.CompanyID, id, type, grantCodes);
            return Request.CreateResponseMessage(dtos);
        }

        /// <summary>
        /// Validates the list of plans to verify they are not attached to another package
        /// </summary>
        /// <param name="id"></param>
        /// <param name="type"></param>
        /// <param name="plans"></param>
        [HttpPost]
        [Route("packages/{id:int}/linkedPlans/Validate")]
        [ResponseType(typeof(MetaData<ISaveResult>))]
        [Transaction(Web = true)]
        public HttpResponseMessage ValidatePlans(int id, [FromUri] string type, List<LinkedPlanDetailDTO> plans)
        {
            List<string> dtos = _documentManagementService.ValidatePlanLinks(SessionVars.CompanyID, id, type, plans);
            return Request.CreateResponseMessage(dtos);
        }

        /// <summary>
        /// Validates the list of securities to verify they are not attached to another package
        /// </summary>
        /// <param name="id"></param>
        /// <param name="type"></param>
        /// <param name="securities"></param>
        [HttpPost]
        [Route("packages/{id:int}/linkedSecurities/Validate")]
        [ResponseType(typeof(MetaData<ISaveResult>))]
        [Transaction(Web = true)]
        public HttpResponseMessage ValidateSecurities(int id, [FromUri] string type, List<SecurityDTO> securities)
        {
            List<string> dtos = _documentManagementService.ValidateSecurityLinks(SessionVars.CompanyID, id, type, securities);
            return Request.CreateResponseMessage(dtos);
        }

        /// <summary>
        /// Validates the list of security Issues to verify they are not attached to another package
        /// </summary>
        /// <param name="id"></param>
        /// <param name="type"></param>
        /// <param name="securityIssues"></param>
        [HttpPost]
        [Route("packages/{id:int}/linkedSecurityIssues/Validate")]
        [ResponseType(typeof(MetaData<ISaveResult>))]
        [Transaction(Web = true)]
        public HttpResponseMessage ValidateSecurityIssues(int id, [FromUri] string type, List<SecurityTransactionDTO> securityIssues)
        {
            List<string> dtos = _documentManagementService.ValidateSecurityIssueLinks(SessionVars.CompanyID, id, type, securityIssues);
            return Request.CreateResponseMessage(dtos);
        }

        // Package Links
        /// <summary>
        /// Get list of equityholders linked to package
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("packages/{id:int}/packageLinkedEquityHolders")]
        [ResponseType(typeof(MetaData<List<EquityHolderDetailLinkDTO>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetPackageLinkedEquityHolders(int id)
        {
            List<EquityHolderDetailLinkDTO> dtos = _documentManagementService.GetPackageLinkedEquityHolders(this.SessionVars.CompanyID, id);
            return Request.CreateResponseMessage(dtos);
        }

        /// <summary>
        /// Get list of plans linked to package
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("packages/{id:int}/packageLinkedPlans")]
        [ResponseType(typeof(MetaData<List<PlanDetailLinkDTO>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetPackageLinkedPlans(int id)
        {
            List<PlanDetailLinkDTO> dtos = _documentManagementService.GetPackageLinkedPlans(this.SessionVars.CompanyID, id);
            return Request.CreateResponseMessage(dtos);
        }

        /// <summary>
        /// Get list of grant package codes linked to package
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("packages/{id:int}/packageLinkedGrantPackageCodes")]
        [ResponseType(typeof(MetaData<List<GrantPackageCodeLinkDTO>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetPackageLinkedGrantPackageCodes(int id)
        {
            List<GrantPackageCodeLinkDTO> dtos = _documentManagementService.GetPackageLinkedGrantPackageCodes(this.SessionVars.CompanyID, id);
            return Request.CreateResponseMessage(dtos);
        }

        /// <summary>
        /// Get list of distribution groups linked to package
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("packages/{id:int}/packageLinkedDistributionGroup")]
        [ResponseType(typeof(MetaData<DTO.Lookup.LookupValueDTO>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetPackageLinkedDistributionGroup(int id)
        {
            DTO.Lookup.LookupValueDTO dto = _documentManagementService.GetPackageLinkedDistributionGroup(this.SessionVars.CompanyID, id);
            return Request.CreateResponseMessage(dto);
        }

        /// <summary>
        /// Get list of grants linked to package
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("packages/{id:int}/packageLinkedGrants")]
        [ResponseType(typeof(MetaData<List<GrantDetailLinkDTO>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetPackageLinkedGrants(int id)
        {
            List<GrantDetailLinkDTO> dtos = _documentManagementService.GetPackageLinkedGrants(this.SessionVars.CompanyID, id);
            return Request.CreateResponseMessage(dtos);
        }

        /// <summary>
        /// Get list of securities linked to package
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("packages/{id:int}/packageLinkedSecurities")]
        [ResponseType(typeof(MetaData<List<SecurityDetailLinkDTO>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetPackageLinkedSecurities(int id)
        {
            List<SecurityDetailLinkDTO> dtos = _documentManagementService.GetPackageLinkedSecurities(this.SessionVars.CompanyID, id);
            return Request.CreateResponseMessage(dtos);
        }

        /// <summary>
        /// Get list of security Issues linked to package
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("packages/{id:int}/packageLinkedSecurityIssues")]
        [ResponseType(typeof(MetaData<List<SecurityIssueDetailLinkDTO>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetPackageLinkedSecurityIssues(int id)
        {
            List<SecurityIssueDetailLinkDTO> dtos = _documentManagementService.GetPackageLinkedSecurityIssues(this.SessionVars.CompanyID, id);
            return Request.CreateResponseMessage(dtos);
        }

        /// <summary>
        /// Get list of grants linked to package
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("packages/{id:int}/packageLinkedTransactions")]
        [ResponseType(typeof(MetaData<List<TransactionDetailLinkDTO>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetPackageLinkedTransactions(int id)
        {
            List<LinkedTransactionDetailDTO> dtos = _documentManagementService.GetPackageLinkedTransactions(this.SessionVars.CompanyID, id);
            return Request.CreateResponseMessage(dtos);
        }

        /// <summary>
        /// Clones a package
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("packages/{id:int}/clone")]
        [ResponseType(typeof(ISaveResult))]
        [Transaction(Web = true)]
        public HttpResponseMessage ClonePackage(int id)
        {
            var package = Mapper.Map<IPackage>(_documentManagementService.ClonePackage(id, this.SessionVars.CompanyID));
            var result = package.Create(_documentManagementService, SessionVars.UserID, SessionVars.CompanyID, null);
            return Request.CreateResponse(result);
        }

        /// <summary>
        /// Delete a package
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete]
        [Route("packages/{id:int}")]
        [ResponseType(typeof(ISaveResult))]
        [Transaction(Web = true)]
        public HttpResponseMessage DeletePackage(int id)
        {
            ISaveResult saveResult = _documentManagementService.DeletePackage(id, this.SessionVars.CompanyID);
            return Request.CreateResponse(new SaveResult()
            {
                CreatedIds = saveResult.CreatedIds,
                Errors = saveResult.Errors,
                Messages = saveResult.Messages,
                RecordsChanged = saveResult.RecordsChanged,
                Warnings = saveResult.Warnings
            });
        }


        /// <summary>
        /// Delete a Document
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete]
        [Route("packages/document/{id:int}")]
        [ResponseType(typeof(ISaveResult))]
        [Transaction(Web = true)]
        public HttpResponseMessage DeleteDocument(int id)
        {
            ISaveResult saveResult = _documentManagementService.DeleteDocument(id, this.SessionVars.CompanyID);
            return Request.CreateResponse(new SaveResult()
            {
                CreatedIds = saveResult.CreatedIds,
                Errors = saveResult.Errors,
                Messages = saveResult.Messages,
                RecordsChanged = saveResult.RecordsChanged,
                Warnings = saveResult.Warnings
            });
        }


        /// <summary>
        /// Delete a Recipient
        /// </summary>
        /// <param name="id"></param>
        /// <param name="removeAll"></param>
        /// <returns></returns>
        [HttpDelete]
        [Route("packages/recipient/{id:int}")]
        [ResponseType(typeof(ISaveResult))]
        [Transaction(Web = true)]
        public HttpResponseMessage DeleteRecipient(int id, bool removeAll)
        {
            ISaveResult saveResult = _documentManagementService.DeleteRecipient(id, removeAll, this.SessionVars.CompanyID);
            return Request.CreateResponse(new SaveResult()
            {
                CreatedIds = saveResult.CreatedIds,
                Errors = saveResult.Errors,
                Messages = saveResult.Messages,
                RecordsChanged = saveResult.RecordsChanged,
                Warnings = saveResult.Warnings
            });
        }


        /// <summary>
        /// Delete a Link
        /// </summary>
        /// <param name="ids"></param>
        /// <param name="removeAll"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("packages/link")]
        [ResponseType(typeof(ISaveResult))]
        [Transaction(Web = true)]
        public HttpResponseMessage DeleteLink(bool removeAll, List<int> ids)
        {
            ISaveResult saveResult = _documentManagementService.DeleteLinks(ids, removeAll, this.SessionVars.CompanyID);
            return Request.CreateResponse(new SaveResult()
            {
                CreatedIds = saveResult.CreatedIds,
                Errors = saveResult.Errors,
                Messages = saveResult.Messages,
                RecordsChanged = saveResult.RecordsChanged,
                Warnings = saveResult.Warnings
            });
        }

        /// <summary>
        /// Create an envelope event for an envelope
        /// </summary>
        /// <param name="id"></param>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("envelopes/{id:int}/event")]
        [ResponseType(typeof(ISaveResult))]
        [Transaction(Web = true)]
        public HttpResponseMessage CreateEnvelopeEvent(int id, EnvelopeEventDTO dto)
        {
            var bo = Mapper.Map<EnvelopeEvent>(dto);
            ISaveResult saveResult = _documentManagementService.CreateEnvelopeEvent(id, bo, SessionVars.CompanyID, SessionVars.UserID, SessionVars.RoleID);
            return Request.CreateResponse(saveResult);
        }

        /// <summary>
        /// WebHook for Document signature vendor(s)
        /// </summary>
        /// <param name="signature"></param>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        [Route("webhook")]
        [Transaction(Web = true)]
        public HttpResponseMessage EnvelopeStatusWebhook(string signature)
        {
            var body = Request.Content.ReadAsStringAsync().Result;
            if (_logger.IsEnabled(LogLevel.Debug)) _logger.LogDebug("Webhook received (Request URI: {AbsoluteUri}, Signature: {Signature}): {Body}",
                Request?.RequestUri?.AbsoluteUri ?? "null", UrlEncoder.Default.Encode(signature ?? "null"), body ?? "null");
            var auhtorized = _documentManagementService.AuthorizeRequest(new (string, string)[] { (signature, null) }, body);
            if (auhtorized)
            {
                _documentManagementService.ProcessEnvelopeWebhook(body);
                return Request.CreateResponse(HttpStatusCode.OK);
            }
            _logger.LogWarning("Unauthorized (Request URI: {AbsoluteUri})", Request?.RequestUri?.AbsoluteUri ?? "null");
            return Request.CreateResponse(HttpStatusCode.Unauthorized);
        }

        /// <summary>
        /// Get details for a given envelope
        /// </summary>
        /// <param name="envelopeId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("envelopes/{envelopeId:int}/details")]
        [ResponseType(typeof(MetaData<EnvelopeDetailDTO>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetEnvelopeDetail(int envelopeId)
        {
            EnvelopeDetailDTO envelopeDetailDTO = _documentManagementService.GetEnvelopeDetail(SessionVars.CompanyID, envelopeId);
            return Request.CreateResponseMessage(envelopeDetailDTO);
        }

        /// <summary>
        /// Get document information for a given envelope
        /// </summary>
        /// <param name="envelopeId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("envelopes/{envelopeId:int}/documents")]
        [ResponseType(typeof(MetaData<List<EnvelopeDocumentDTO>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetEnvelopeDocuments(int envelopeId)
        {
            List<EnvelopeDocumentDTO> data = _documentManagementService.GetEnvelopeDocuments(SessionVars.CompanyID, envelopeId);
            return Request.CreateResponseMessage(data);
        }

        /// <summary>
        /// Get content of given envelope document. Specifically gets the signing document (post merge tags)
        /// </summary>
        /// <param name="documentIds"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("documents/file")]
        [Transaction(Web = true)]
        public HttpResponseMessage GetDocumentContents(List<int> documentIds)
        {
            List<(byte[] data, string fileName, string contentType)> files = _documentManagementService.GetDocumentContents(this.SessionVars.CompanyID, documentIds);

            if (!files.Any())
                return new HttpResponseMessage(HttpStatusCode.NoContent);

            (byte[] data, string fileName, string contentType) = _fileService.GetOrCompressContent(SessionVars.CompanyID, files);

            var response = new HttpResponseMessage(HttpStatusCode.OK);
            response.Content = new ByteArrayContent(data);
            response.Content.Headers.ContentType = new MediaTypeHeaderValue(contentType);
            response.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment");
            response.Content.Headers.ContentDisposition.FileName = fileName;

            return response;
        }

        /// <summary>
        /// Get recipients for the provided envelope.
        /// </summary>
        /// <param name="envelopeId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("envelopes/{envelopeId:int}/recipients")]
        [ResponseType(typeof(MetaData<List<EnvelopeRecipientDTO>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetEnvelopeRecipients(int envelopeId)
        {
            List<EnvelopeRecipientDTO> data = _documentManagementService.GetEnvelopeRecipients(SessionVars.CompanyID, envelopeId);
            return Request.CreateResponseMessage(data);
        }

        /// <summary>
        /// Get events for the provided envelope
        /// </summary>
        /// <param name="envelopeId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("envelopes/{envelopeId:int}/events")]
        [ResponseType(typeof(MetaData<List<EnvelopeEventDTO>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetEnvelopeEvents(int envelopeId)
        {
            List<EnvelopeEventDTO> data = _documentManagementService.GetEnvelopeEvents(SessionVars.CompanyID, envelopeId);
            return Request.CreateResponseMessage(data);
        }

        /// <summary>
        /// Void list of envelopes for a package.
        /// </summary>
        /// <param name="packageId"></param>
        /// <param name="voidDto"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("packages/{packageId:int}/envelopes/void")]
        [ResponseType(typeof(MetaData<ISaveResult>))]
        [Transaction(Web = true)]
        public HttpResponseMessage VoidEnvelopes(int packageId, [FromBody] VoidEnvelopesDTO voidDto)
        {
            ISaveResult saveResult = _documentManagementService.VoidEnvelopes(packageId, voidDto.EnvelopeIds, voidDto.UserMessage, SessionVars.CompanyID, SessionVars.UserID);
            return Request.CreateResponseMessage(saveResult);
        }

        /// <summary>
        /// Get list of documents for current company
        /// </summary>
        /// <param name="pageSize"></param>
        /// <param name="page"></param>
        /// <param name="filters"></param>
        /// <param name="sort"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("documentList")]
        [ResponseType(typeof(MetaData<List<EnvelopeDocumentLibraryDTO>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetDocumentLibraryList(int pageSize, int page, [FromUri] string filters = "", [FromUri] string sort = "")
        {
            (int count, List<EnvelopeDocumentLibraryDTO> data) = _documentManagementService.GetDocumentLibraryList(SessionVars.CompanyID,
                JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(filters),
                JsonConvert.DeserializeObject<SortDTO>(sort),
                page, pageSize);

            return Request.CreateResponseMessage(data, count);
        }

        // DEV NOTE: Remove these end points

        // Package Links



        // Linked Equity Holder Envelopes
        /// <summary>
        /// Get list of envelopes linked to package by equity holder id
        /// </summary>
        /// <param name="id"></param>
        /// <param name="pageSize"></param>
        /// <param name="page"></param>
        /// <param name="filters"></param>
        /// <param name="sort"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("packages/{id:int}/linkedEquityHoldersOld")]
        [ResponseType(typeof(MetaData<List<LinkedEquityHolderEnvelopeDTO>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetLinkedEquityHolderEnvelopesOld(int id, int pageSize, int page, [FromUri] string filters = "", [FromUri] string sort = "")
        {
            (List<LinkedEquityHolderEnvelopeDTO> data, int totalCount) = _documentManagementService.GetLinkedEquityHoldersEnvelopesOld(this.SessionVars.CompanyID,
                id,
                pageSize,
                page,
                JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(filters),
                JsonConvert.DeserializeObject<SortDTO>(sort));

            return Request.CreateResponseMessage(data, totalRecords: totalCount);
        }

        // Linked grants envelopes
        /// <summary>
        /// Get list of envelopes linked to package by grant ids (stock options and restricted stocks)
        /// </summary>
        /// <param name="id"></param>
        /// <param name="pageSize"></param>
        /// <param name="page"></param>
        /// <param name="filters"></param>
        /// <param name="sort"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("packages/{id:int}/linkedAwardsOld")]
        [ResponseType(typeof(MetaData<List<LinkedGrantEnvelopeDTO>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetLinkedAwardEnvelopesOld(int id, int pageSize, int page, [FromUri] string filters = "", [FromUri] string sort = "")
        {
            (List<LinkedGrantEnvelopeDTO> pageData, int totalCount) = _documentManagementService.GetLinkedAwardEnvelopesOld(SessionVars.CompanyID,
                id,
                pageSize,
                page,
                JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(filters),
                JsonConvert.DeserializeObject<SortDTO>(sort));

            return Request.CreateResponseMessage(pageData, totalRecords: totalCount);
        }

        // Linked grants envelopes
        /// <summary>
        /// Get list of envelopes for grants linked to package by plan ids (stock options and restricted stocks) or for
        /// exercise acceptance packages, list of envelopes to package by exercises
        /// </summary>
        /// <param name="id"></param>
        /// <param name="pageSize"></param>
        /// <param name="page"></param>
        /// <param name="filters"></param>
        /// <param name="sort"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("packages/{id:int}/linkedPlansOld")]
        [ResponseType(typeof(MetaData<List<LinkedPlanEnvelopeDTO>>))]
        [ResponseType(typeof(MetaData<List<LinkedTransactionEnvelopeDTO>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetLinkedPlanEnvelopesOld(int id, int pageSize, int page, [FromUri] string filters = "", [FromUri] string sort = "")
        {
            (List<LinkedGrantEnvelopeDTO> pageData, int totalCount) = _documentManagementService.GetLinkedPlanEnvelopesOld(SessionVars.CompanyID,
                id,
                pageSize,
                page,
                JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(filters),
                JsonConvert.DeserializeObject<SortDTO>(sort));

            return Request.CreateResponseMessage(pageData, totalRecords: totalCount);
        }

        // Linked grants envelopes
        /// <summary>
        /// Get list of envelopes linked to package by grant ids (stock options and restricted stocks) or
        /// list of envelopes linked to exercise agreement package by exercise id
        /// </summary>
        /// <param name="id"></param>
        /// <param name="pageSize"></param>
        /// <param name="page"></param>
        /// <param name="filters"></param>
        /// <param name="sort"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("packages/{id:int}/linkedGrantPackageCodesOld")]
        [ResponseType(typeof(MetaData<List<LinkedGrantPackageCodeEnvelopeDTO>>))]
        [ResponseType(typeof(MetaData<List<LinkedGrantEnvelopeDTO>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetLinkedGrantPackageCodeEnvelopesOld(int id, int pageSize, int page, [FromUri] string filters = "", [FromUri] string sort = "")
        {
            (List<LinkedGrantEnvelopeDTO> pageData, int totalCount) = _documentManagementService.GetLinkedGrantPackageCodeEnvelopesOld(SessionVars.CompanyID,
                id,
                pageSize,
                page,
                JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(filters),
                JsonConvert.DeserializeObject<SortDTO>(sort));

            return Request.CreateResponseMessage(pageData, totalRecords: totalCount);
        }

        // Distribution Group envelopes
        /// <summary>
        /// Get list of envelopes linked to package by distribution group
        /// </summary>
        /// <param name="id"></param>
        /// <param name="pageSize"></param>
        /// <param name="page"></param>
        /// <param name="filters"></param>
        /// <param name="sort"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("packages/{id:int}/linkedDistributionGroupsOld")]
        [ResponseType(typeof(MetaData<List<LinkedDistributionGroupEnvelopeDTO>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetLinkedDistributionGroupEnvelopesOld(int id, int pageSize, int page, [FromUri] string filters = "", [FromUri] string sort = "")
        {
            (List<LinkedDistributionGroupEnvelopeDTO> pageData, int totalCount) = _documentManagementService.GetLinkedDistributionGroupEnvelopesOld(SessionVars.CompanyID,
                id,
                pageSize,
                page,
                JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(filters),
                JsonConvert.DeserializeObject<SortDTO>(sort));

            return Request.CreateResponseMessage(pageData, totalRecords: totalCount);
        }

        /// <summary>
        /// Get list of envelopes linked to package by exercise, rs taxable event, or piu repurchase
        /// </summary>
        /// <param name="id"></param>
        /// <param name="pageSize"></param>
        /// <param name="page"></param>
        /// <param name="filters"></param>
        /// <param name="sort"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("packages/{id:int}/linkedTransactionsOld")]
        [ResponseType(typeof(MetaData<List<LinkedTransactionEnvelopeDTO>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetLinkedTransactionEnvelopesOld(int id, int pageSize, int page, [FromUri] string filters = "", [FromUri] string sort = "")
        {
            (List<LinkedTransactionEnvelopeDTO> pageData, int totalCount) = _documentManagementService.GetLinkedTransactionEnvelopesOld(SessionVars.CompanyID,
                id,
                pageSize,
                page,
                JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(filters),
                JsonConvert.DeserializeObject<SortDTO>(sort));

            return Request.CreateResponseMessage(pageData, totalRecords: totalCount);
        }

        /// <summary>
        /// Get list of seed capital issuance envelopes linked to package by grant package code
        /// </summary>
        /// <param name="id"></param>
        /// <param name="pageSize"></param>
        /// <param name="page"></param>
        /// <param name="filters"></param>
        /// <param name="sort"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("packages/{id:int}/linkedSeedCapitalAcceptanceGrantPackageCodeOld")]
        [ResponseType(typeof(MetaData<List<LinkedSeedCapitalIssuanceEnvelopeDTO>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopesOld(int id, int pageSize, int page, [FromUri] string filters = "", [FromUri] string sort = "")
        {
            (List<LinkedSeedCapitalIssuanceEnvelopeDTO> pageData, int totalCount) = _documentManagementService.GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopesOld(SessionVars.CompanyID,
                id,
                pageSize,
                page,
                JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(filters),
                JsonConvert.DeserializeObject<SortDTO>(sort));

            return Request.CreateResponseMessage(pageData, totalRecords: totalCount);
        }

        /// <summary>
        /// Get the envelope for static set of recipients
        /// </summary>
        /// <param name="packageId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("packages/{packageId:int}/linkedNoneOld")]
        [ResponseType(typeof(MetaData<List<LinkedRecipientEnvelopeDTO>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetPackageLinkedNoneEnvelopeOld(int packageId)
        {
            (List<LinkedRecipientEnvelopeDTO> PagedDataSource, int totalCount) = _documentManagementService.GetLinkedNoneEnvelopesOld(SessionVars.CompanyID, packageId);
            return Request.CreateResponseMessage(PagedDataSource, totalRecords: totalCount);
        }



    }
}