using AutoMapper;
using EM.BusinessLogic.Connectors;
using EM.BusinessLogic.Connectors.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Validation;
using EM.DTO;
using EM.DTO.Common;
using EM.DTO.Connectors;
using EM.Entities.Helpers;
using EM.Entities.Results;
using EM.Services.Attributes;
using EM.Services.Helpers;
using NewRelic.Api.Agent;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Description;

namespace EM.Services.Controllers
{
    /// <summary>
    /// 
    /// </summary>
    [RoutePrefix("connector")]
    public class ConnectorController : BaseController
    {
        private static readonly Serilog.ILogger log = Serilog.Log.ForContext<ConnectorController>();
        private readonly IConnectorRepository _connectorRepository;
        private readonly IConnectorValidationRepository _connectorValidationRepository;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="connectorRepository"></param>
        /// <param name="connectorValidationRepository"></param>
        public ConnectorController(IConnectorRepository connectorRepository, IConnectorValidationRepository connectorValidationRepository)
        {
            _connectorRepository = connectorRepository;
            _connectorValidationRepository = connectorValidationRepository;
        }

        /// <summary>
        /// Gets the specified connector
        /// </summary>
        /// <param name="connectorId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("{connectorId:int}")]
        [ResponseType(typeof(ConnectorDTO))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetConnector(int connectorId)
        {
            var connector = _connectorRepository.GetConnectorById(connectorId);
            var dto = Mapper.Map<ConnectorDTO>(connector);
            return Request.CreateResponse(dto);
        }

        /// <summary>
        /// Gets the specified connector's company profile
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("broker")]
        [ResponseType(typeof(ConnectorCompanyBrokerProfileDTO))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetConnectorCompanyBrokerProfile()
        {
            var bo = _connectorRepository.GetConnectorCompanyProfile(SessionVars.CompanyID, ConnectorType.Broker);
            var dto = Mapper.Map<ConnectorCompanyBrokerProfileDTO>(bo);
            return Request.CreateResponse(dto);
        }

        /// <summary>
        /// Updates the specified connector's company profile
        /// </summary>
        /// <param name="connectorCompanyId"></param>
        /// <param name="profile"></param>
        /// <returns></returns>
        [HttpPut]
        [Route("broker/{connectorCompanyId}")]
        [ResponseType(typeof(ISaveResult))]
        [Transaction(Web = true)]
        public HttpResponseMessage UpdateCompanyProfileForConnector(int connectorCompanyId, ConnectorCompanyBrokerProfileDTO profile)
        {
            var bo = Mapper.Map<ConnectorCompanyProfile>(profile);
            var result = bo.Save(_connectorRepository, _connectorValidationRepository, SessionVars.CompanyID, SessionVars.UserID, ConnectorType.Broker);
            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }
            var response = Request.CreateResponse(result);
            return response;
        }

        /// <summary>
        /// Gets the file transfers for a connector
        /// </summary>
        /// <returns></returns>
        /// <param name="connectorCompanyId">ID of the connector company relationship</param>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        [HttpGet]
        [Route("{connectorCompanyId:int}/transfers")]
        [ResponseType(typeof(MetaData<List<TransferJobDTO>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetTransferJob(int connectorCompanyId, int pageSize, int page)
        {
            var jobs = _connectorRepository.GetTransferJobs(SessionVars.CompanyID, ConnectorType.Broker, ConnectorInterfaceType.BDBI, pageSize, page);
            var count = _connectorRepository.GetTransferJobCount(SessionVars.CompanyID, ConnectorType.Broker, ConnectorInterfaceType.BDBI);
            var dtos = Mapper.Map<List<TransferJobDTO>>(jobs);
            return Request.CreateResponseMessage(dtos, count);
        }

        /// <summary>
        /// Cancels the pending transfer for today
        /// </summary>
        /// <returns></returns>
        /// <param name="connectorCompanyId">ID of the connector company relationship</param>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        [HttpPost]
        [Route("{connectorCompanyId:int}/transfers/cancelpending")]
        [ResponseType(typeof(ISaveResult))]
        [Transaction(Web = true)]
        public HttpResponseMessage CancelPendingTransfers(int connectorCompanyId)
        {
            var result = _connectorRepository.CancelPendingTransfers(SessionVars.CompanyID);
            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }
            var response = Request.CreateResponse(result);
            return response;
        }

        /// <summary>
        /// Gets the errors for a specified transfer
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        [HttpGet]
        [Route("transfers/{transferId:int}/{connectorFileId:int}/errors")]
        [ResponseType(typeof(MetaData<List<TransferJobErrorDTO>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetTransferJobErrors(int transferId, int connectorFileId)
        {
            var errs = _connectorRepository.GetTransferErrors(SessionVars.CompanyID, transferId, connectorFileId, ConnectorType.Broker);
            var dtos = Mapper.Map<List<TransferJobErrorDTO>>(errs);
            return Request.CreateResponseMessage(dtos);
        }

        /// <summary>
        /// Exports data to the connector for the currently logged in company
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        /// <param name="brokerId">Broker the export is for</param>
        /// <param name="exportType">Letter code for export type. See ExportType enum.</param>
        /// <param name="asOfDate">Data as of a certain day</param>
        /// <param name="includePrevious"></param>
        /// <param name="isDelta">Flag that indicates if export should be as full or delta</param>
        /// <param name="includeFilters"></param>
        /// <param name="startDate">Begin date range of exported data. Default to As Of Date if omitted.</param>
        /// <param name="endDate">End date range of exported data. Default to As Of Date if omitted.</param>
        [HttpPost]
        [Route("{connectorId:int}/export")]
        [ResponseType(typeof(ISaveResult))]
        [Transaction(Web = true)]
        public HttpResponseMessage ExportNow(int brokerId, string exportType, DateTime asOfDate, bool includePrevious, DateTime? startDate, DateTime? endDate, bool isDelta, bool includeFilters)
        {
            var trans = new ConnectorEnumTranslator();
            var exportCode = trans.TranslateExportType(exportType);
            var connector = _connectorRepository.GetConnectorCompanyProfile(SessionVars.CompanyID, ConnectorType.Broker);
            var result = _connectorRepository.ExportData(SessionVars.CompanyID, exportCode, connector.ConnectorId, brokerId, SessionVars.UserID, asOfDate, includePrevious, startDate, endDate, isDelta, includeFilters);
            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }
            var response = Request.CreateResponse(result);
            return response;
        }

        /// <summary>
        /// Changes the approval status
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        [HttpPost]
        [Route("{connectorId:int}/approval")]
        [ResponseType(typeof(ISaveResult))]
        [Transaction(Web = true)]
        public HttpResponseMessage SetApproval(int connectorId, [FromBody] bool isApproved)
        {
            var connector = _connectorRepository.GetConnectorCompanyProfile(SessionVars.CompanyID, ConnectorType.Broker);
            var result = _connectorRepository.SetTransferApproval(SessionVars.CompanyID, SessionVars.UserID,
                connector.ConnectorId, isApproved);
            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }
            var response = Request.CreateResponse(result);
            return response;

        }

        /// <summary>
        /// Gets the available import file types for the currently logged in company
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        [HttpGet]
        [Route("{connectorId:int}/import/filetypes")]
        [ResponseType(typeof(MetaData<Dictionary<int, string>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetImportFileTypes(int connectorId)
        {
            var connector = _connectorRepository.GetConnectorCompanyProfile(SessionVars.CompanyID, ConnectorType.Broker);
            var filetypes = _connectorRepository.GetImportFileTypes(SessionVars.CompanyID, connector.ConnectorId);
            return Request.CreateResponseMessage(filetypes);
        }

        /// <summary>
        /// Uploads a file for import
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        [HttpPost]
        [Route("{connectorId:int}/import/{fileTypeId:int}")]
        [ResponseType(typeof(MetaData<List<TransferJobDTO>>))]
        [Transaction(Web = true)]
        public async Task<HttpResponseMessage> ImportFile(int connectorId, int fileTypeId)
        {
            var file = await Request.Content.ReadAsByteArrayAsync();
            var connector = _connectorRepository.GetConnectorCompanyProfile(SessionVars.CompanyID, ConnectorType.Broker);
            var result = _connectorRepository.ImportFile(SessionVars.CompanyID, SessionVars.UserID, connector, fileTypeId, file);
            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }
            var response = Request.CreateResponse(result);
            return response;
        }

        /// <summary>
        /// Gets the errors for a specified transfer
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        [HttpGet]
        [Route("{connectorId:int}/files/{transferTypeCode}")]
        [ResponseType(typeof(MetaData<List<ConnectorFileDTO>>))]
        [SkipURLCheck]
        [Transaction(Web = true)]
        public HttpResponseMessage GetConnectorFiles(int connectorId, string transferTypeCode)
        {
            if (transferTypeCode == "ALL")
            {
                var companyFiles = _connectorRepository.GetConnectorCompanyFiles(connectorId, SessionVars.CompanyID);
                var dtos = Mapper.Map<List<ConnectorCompanyFileDTO>>(companyFiles);
                return Request.CreateResponseMessage(dtos);
            }
            else
            {
                if (transferTypeCode == null || !(new[] { "G", "P", "X" }).Contains(transferTypeCode))
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Incorrect transfer type code");

                var files = _connectorRepository.GetConnectorFiles(connectorId, SessionVars.CompanyID, transferTypeCode);
                var dtos = Mapper.Map<List<ConnectorFileDTO>>(files);
                return Request.CreateResponseMessage(dtos);
            }
        }

        /// <summary>
        /// Gets the errors for a specified transfer
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        [HttpGet]
        [Route("{connectorId:int}/EnabledFiles")]
        [ResponseType(typeof(MetaData<List<ConnectorFileDTO>>))]
        [SkipURLCheck]
        [Transaction(Web = true)]
        public HttpResponseMessage GetEnabledFiles(int connectorId)
        {
            var companyFiles = _connectorRepository.GetCompanySpecificEnabledFiles(connectorId, SessionVars.CompanyID);
            var dtos = Mapper.Map<List<ConnectorFileDTO>>(companyFiles);
            return Request.CreateResponseMessage(dtos);
        }

        /// <summary>
        /// Enables or disables connector company files
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        /// <param name="connectorId">Connector ID the export is for</param>
        /// <param name="enabledFiles">List of specific connector company file ids to enable.</param>
        [HttpPost]
        [Route("{connectorId:int}/enableDisableFiles")]
        [ResponseType(typeof(ISaveResult))]
        [Transaction(Web = true)]
        public HttpResponseMessage EnableDisableFiles(int connectorId, [FromBody] ConnectorCompanyEnabledFilesDTO enabledFiles)
        {

            if (enabledFiles.TransferTypeCode == null || !(new[] { "G", "P", "X", "ALL" }).Contains(enabledFiles.TransferTypeCode))
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Incorrect transfer type code");

            try
            {
                ISaveResult result = _connectorRepository.EnableDisableCompanyFiles(connectorId, SessionVars.CompanyID, enabledFiles.TransferTypeCode, SessionVars.UserID, enabledFiles.FileIds);
                if (!result.Successful)
                {
                    return Request.CreateResponse(HttpStatusCode.BadRequest, result);
                }
            }
            catch (Exception ex)
            {
                log.Error(ex, "There was an error while enabling/disabling connector company files.");
                var errResult = new SaveResult();
                errResult.Errors.Add("There was an error enabling/disabling connector company files.");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }
            return Request.CreateResponse();
        }


        /// <summary>
        /// Enables or disables transfer modes of connector company files
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        /// <param name="connectorId">Connector ID the export is for</param>
        /// <param name="fileIds">List of specific connector company file ids to enable transfer mode.</param>
        [HttpPost]
        [Route("{connectorId:int}/enableDisableFilesTransferMode")]
        [ResponseType(typeof(ISaveResult))]
        [Transaction(Web = true)]
        public HttpResponseMessage UpdateFilesTransferMode(int connectorId, [FromBody] CompanyFileTransferModeDTO fileIds)
        {
            try
            {
                var result = _connectorRepository.UpdateConnectorFilesTransferMode(connectorId, SessionVars.CompanyID, SessionVars.UserID, fileIds);
                if (!result.Successful)
                {
                    return Request.CreateResponse(HttpStatusCode.BadRequest, result);
                }
            }

            catch (Exception ex)
            {
                log.Error(ex, "There was an error while enabling/disabling connector company files.");
                var errResult = new SaveResult();
                errResult.Errors.Add("There was an error enabling/disabling connector company files.");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }
            return Request.CreateResponse();
        }

        /// <summary>
        /// Gets JSON of connector companyId and companyName for a specified combination of connectorType and connectorInterfaceType
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        [HttpGet]
        [Route("connectortype/{connectorTypeId:int}/connectorinterfacetype/{connectorInterfaceTypeId:int}/companies")]
        [ResponseType(typeof(MetaData<string>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetConnectorCompanies(int connectorTypeId, int connectorInterfaceTypeId)
        {
            var json = _connectorRepository.GetConnectorCompanies(
                        (ConnectorType)Enum.ToObject(typeof(ConnectorType), connectorTypeId),
                        (ConnectorInterfaceType)Enum.ToObject(typeof(ConnectorInterfaceType), connectorInterfaceTypeId));

            return Request.CreateResponseMessage(json);
        }

        /// <summary>
        /// Download file
        /// </summary>
        /// <param name="transferQueueId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("downloadfile/{transferQueueId:int}")]
        [ResponseType(typeof(byte[]))]
        [Transaction(Web = true)]
        public HttpResponseMessage DownloadFile(int transferQueueId)
        {
            var document = _connectorRepository.DownloadFile(SessionVars.CompanyID, transferQueueId);

            if (document == null)
            {
                return new HttpResponseMessage(HttpStatusCode.NotFound);
            }

            var response = new HttpResponseMessage(HttpStatusCode.OK);
            var contentType = !string.IsNullOrEmpty(document.ContentType) ? document.ContentType : "application/octet-stream";

            response.Content = new ByteArrayContent(document.DocumentData);
            response.Content.Headers.ContentType = new MediaTypeHeaderValue(contentType);
            response.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment")
            {
                FileName = document.FileName
            };

            return response;
        }

        #region ESPP Integration Route

        /// <summary>
        /// Gets the file transfers for a connector
        /// </summary>
        /// <returns></returns>
        /// <param name="connectorCompanyId">ID of the connector company relationship</param>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        [HttpGet]
        [Route("{connectorCompanyId:int}/espp/transfers")]
        [ResponseType(typeof(MetaData<List<TransferJobDTO>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetEsppTransferJob(int connectorCompanyId, int pageSize, int page)
        {
            var jobs = _connectorRepository.GetTransferJobs(SessionVars.CompanyID, ConnectorType.Broker, ConnectorInterfaceType.Boomi, pageSize, page);
            var count = _connectorRepository.GetTransferJobCount(SessionVars.CompanyID, ConnectorType.Broker, ConnectorInterfaceType.Boomi);
            var dtos = Mapper.Map<List<TransferJobDTO>>(jobs);
            return Request.CreateResponseMessage(dtos, count);
        }

        /// <summary>
        /// Exports data to the connector for the currently logged in company
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        /// <param name="brokerId">Broker the export is for</param>
        /// <param name="exportType">Letter code for export type. See ExportType enum.</param>
        /// <param name="asOfDate">Data as of a certain day</param>
        /// <param name="includePrevious"></param>
        /// <param name="startDate">Begin date range of exported data. Default to As Of Date if omitted.</param>
        /// <param name="endDate">End date range of exported data. Default to As Of Date if omitted.</param>
        [HttpPost]
        [Route("espp/{connectorId:int}/export")]
        [ResponseType(typeof(ISaveResult))]
        [Transaction(Web = true)]
        public HttpResponseMessage EsppExportNow(int brokerId, string exportType, DateTime asOfDate, bool includePrevious, DateTime? startDate, DateTime? endDate)
        {
            var trans = new ConnectorEnumTranslator();
            var exportCode = trans.TranslateExportType(exportType);
            var connector = _connectorRepository.GetConnectorCompanyProfile(SessionVars.CompanyID, ConnectorType.Broker, ConnectorInterfaceType.Boomi);
            var result = _connectorRepository.ExportData(SessionVars.CompanyID, exportCode, connector.ConnectorId, brokerId, SessionVars.UserID, asOfDate, includePrevious, startDate, endDate);
            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }
            var response = Request.CreateResponse(result);
            return response;
        }

        /// <summary>
        /// Exports data to the connector for the currently logged in company by list of connector company file ids.
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        /// <param name="brokerId">Broker the export is for</param>
        /// <param name="exportType">Letter code for export type. See ExportType enum.</param>
        /// <param name="asOfDate">Data as of a certain day</param>
        /// <param name="includePrevious"></param>
        /// <param name="startDate">Begin date range of exported data. Default to As Of Date if omitted.</param>
        /// <param name="endDate">End date range of exported data. Default to As Of Date if omitted.</param>
        /// <param name="fileIds">List of specific connector company file ids to manually export.</param>
        [HttpPost]
        [Route("espp/{connectorId:int}/exportbyfileid")]
        [ResponseType(typeof(ISaveResult))]
        [Transaction(Web = true)]
        public HttpResponseMessage EsppExportNowByFileId(int brokerId, string exportType, DateTime asOfDate, bool includePrevious, DateTime? startDate, DateTime? endDate, [FromBody] List<int> fileIds)
        {
            fileIds = fileIds ?? new List<int>();
            var trans = new ConnectorEnumTranslator();
            var exportCode = trans.TranslateExportType(exportType);
            var connector = _connectorRepository.GetConnectorCompanyProfile(SessionVars.CompanyID, ConnectorType.Broker);
            var result = _connectorRepository.ExportDataByFileIds(fileIds, SessionVars.CompanyID, exportCode, connector.ConnectorId, brokerId, SessionVars.UserID, asOfDate, includePrevious, startDate, endDate);
            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }
            var response = Request.CreateResponse(result);
            return response;
        }

        /// <summary>
        /// Gets the available import file types for the currently logged in company
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        [HttpGet]
        [Route("espp/{connectorId:int}/import/filetypes")]
        [ResponseType(typeof(MetaData<Dictionary<int, string>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetEsppImportFileTypes(int connectorId)
        {
            var connector = _connectorRepository.GetConnectorCompanyProfile(SessionVars.CompanyID, ConnectorType.Broker, ConnectorInterfaceType.Boomi);
            var filetypes = _connectorRepository.GetImportFileTypes(SessionVars.CompanyID, connector.ConnectorId);
            return Request.CreateResponseMessage(filetypes);
        }

        /// <summary>
        /// Uploads a file for import
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        [HttpPost]
        [Route("espp/{connectorId:int}/import/{fileTypeId:int}")]
        [ResponseType(typeof(MetaData<List<TransferJobDTO>>))]
        [Transaction(Web = true)]
        public async Task<HttpResponseMessage> EsppImportFile(int connectorId, int fileTypeId)
        {
            var file = await Request.Content.ReadAsByteArrayAsync();
            var connector = _connectorRepository.GetConnectorCompanyProfile(SessionVars.CompanyID, ConnectorType.Broker, ConnectorInterfaceType.Boomi);
            var result = _connectorRepository.ImportFile(SessionVars.CompanyID, SessionVars.UserID, connector, fileTypeId, file);
            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }
            var response = Request.CreateResponse(result);
            return response;
        }

        /// <summary>
        /// Gets the active export file count for the currently exporting files
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        [HttpGet]
        [Route("espp/{connectorId:int}/export/activecount")]
        [ResponseType(typeof(int))]
        [Transaction(Web = true)]
        public HttpResponseMessage EsppExportFileActiveCount(int connectorId)
        {
            var activeCount = _connectorRepository.GetActiveExportFileCount(SessionVars.CompanyID, connectorId);
            var dto = new PrimitiveDTO() { Value = activeCount };
            return Request.CreateResponse(HttpStatusCode.OK, dto);
        }

        /// <summary>
        /// Gets the available export company file types for the currently logged in company, including any filter information
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        [HttpGet]
        [Route("espp/export/companyfilefilters")]
        [ResponseType(typeof(MetaData<List<FilterConfigurationDTO>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage EsppExportNowFileFilters()
        {
            var connector = _connectorRepository.GetConnectorCompanyProfile(SessionVars.CompanyID, ConnectorType.Broker, ConnectorInterfaceType.Boomi);
            var fileFilters = _connectorRepository.GetCompanyFileFiltersForExport(SessionVars.CompanyID, connector.ConnectorId)
                .OrderBy(x => x.FileID == null ? 0 : 1)
                .ThenBy(x => x.FileID ?? x.FileTypeName);
            var dtos = Mapper.Map<List<FilterConfigurationDTO>>(fileFilters);
            return Request.CreateResponseMessage(dtos);
        }

        /// <summary>
        /// Gets the list of file filters from the company connector
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        [HttpGet]
        [Route("espp/{connectorId:int}/exportfilter/list")]
        [ResponseType(typeof(MetaData<List<FilterConfigurationDTO>>))]
        [Transaction(Web = true)]
        public async Task<HttpResponseMessage> EsppGetExportFilter(int connectorId)
        {
            var connector = _connectorRepository.GetConnectorCompanyProfile(SessionVars.CompanyID, ConnectorType.Broker, ConnectorInterfaceType.Boomi);
            var result = _connectorRepository.GetFilterConfigurations(SessionVars.CompanyID, connector);
            var dto = Mapper.Map<List<FilterConfigurationDTO>>(result);
            // Remove the default filter from result list and add it to its own variable in the DTO. When adding new file filter in UI it uses this as the default.
            var defaultFilter = dto.FirstOrDefault(x => x.DefaultFilter != null);
            if (defaultFilter != null)
            {
                dto.Remove(defaultFilter);
                defaultFilter = defaultFilter.DefaultFilter;
            }
            // Remove the default configurations from result list and add it to its own variable in the DTO. When editing a file filter in UI it uses these to restrict user selection. 
            var defaultConfiguration = dto.FirstOrDefault(x => x.DefaultConfiguration != null);
            if (defaultConfiguration != null)
            {
                dto.Remove(defaultConfiguration);
                defaultConfiguration = defaultConfiguration.DefaultConfiguration;
            }
            return Request.CreateResponse(HttpStatusCode.OK, new MetaData<FilterConfigurationDTO>
            {
                Data = new FilterConfigurationDTO() { Filters = dto, DefaultFilter = defaultFilter, DefaultConfiguration = defaultConfiguration },
                Page = 1,
                PageSize = result.Count,
                Timestamp = DateTime.Now,
                TotalResults = result.Count,
                ReturnedResults = result.Count
            });
        }

        /// <summary>
        /// Updates the file filters from the company connector 
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        [HttpPut]
        [Route("espp/{connectorId:int}/exportfilter/update")]
        [ResponseType(typeof(ISaveResult))]
        [Transaction(Web = true)]
        public async Task<HttpResponseMessage> EsppUpdateExportFilter(int connectorId, FilterConfigurationDTO body)
        {
            ISaveResult result;
            try
            {
                var bo = Mapper.Map<FilterConfigurationDefinition>(body);
                var connector = _connectorRepository.GetConnectorCompanyProfile(SessionVars.CompanyID, ConnectorType.Broker, ConnectorInterfaceType.Boomi);
                result = bo.Save(SessionVars.CompanyID, SessionVars.UserID, connector, _connectorRepository, bo);
                if (!result.Successful)
                {
                    return Request.CreateResponse(HttpStatusCode.BadRequest, result);
                }
            }
            catch (Exception ex)
            {
                log.Error(ex, "There was an error while mapping to FilterConfiguration");
                var errResult = new SaveResult();
                errResult.Errors.Add("There was an error saving the ESPP File Filter");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }
            return Request.CreateResponse();
        }

        /// <summary>
        /// Deletes the file filters from the company connector 
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        [HttpDelete]
        [Route("espp/{connectorId:int}/exportfilter/delete")]
        [ResponseType(typeof(ISaveResult))]
        [Transaction(Web = true)]
        public async Task<HttpResponseMessage> EsppDeleteExportFilter(int connectorId)
        {
            var filterRemovalCollection = Request.RequestUri.ParseQueryString();
            var connector = _connectorRepository.GetConnectorCompanyProfile(SessionVars.CompanyID, ConnectorType.Broker, ConnectorInterfaceType.Boomi);
            var result = _connectorRepository.DeleteFilterConfiguration(SessionVars.CompanyID, connector.ConnectorId, filterRemovalCollection);
            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }
            var response = Request.CreateResponse();
            return response;
        }

        /// <summary>
        /// Gets JSON of connector companyId and companyName for connectorType Broker and connectorInterfaceType Boomi
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        [HttpGet]
        [Route("espp/companies")]
        [ResponseType(typeof(MetaData<string>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetEsppConnectorCompanies()
        {
            return GetConnectorCompanies((int)ConnectorType.Broker, (int)ConnectorInterfaceType.Boomi);
        }

        #endregion

        #region Issuer Route

        /// <summary>
        /// Gets the specified connector's company profile for issuer
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("issuer")]
        [ResponseType(typeof(ConnectorCompanyIssuerProfileDTO))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetConnectorCompanyIssuerProfile()
        {
            var bo = _connectorRepository.GetConnectorCompanyProfile(SessionVars.CompanyID, ConnectorType.Issuer);
            var dto = Mapper.Map<ConnectorCompanyIssuerProfileDTO>(bo);
            return Request.CreateResponse(dto);
        }

        /// <summary>
        /// Gets the file transfers for a connector
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        [HttpGet]
        [Route("issuer/transfers")]
        [ResponseType(typeof(MetaData<List<TransferJobDTO>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetIssuerTransferJob(int pageSize, int page)
        {
            var jobs = _connectorRepository.GetTransferJobsByRole(SessionVars.CompanyID, ConnectorType.Issuer, ConnectorInterfaceType.Boomi, pageSize, page, SessionVars.RoleID);
            var count = _connectorRepository.GetTransferJobCount(SessionVars.CompanyID, ConnectorType.Issuer, ConnectorInterfaceType.Boomi);
            var dtos = Mapper.Map<List<TransferJobDTO>>(jobs);
            return Request.CreateResponseMessage(dtos, count);
        }

        /// <summary>
        /// Updates the specified connector's company profile
        /// </summary>
        /// <param name="connectorCompanyId"></param>
        /// <param name="profile"></param>
        /// <returns></returns>
        [HttpPut]
        [Route("issuer/{connectorCompanyId}")]
        [ResponseType(typeof(ISaveResult))]
        [Transaction(Web = true)]
        public HttpResponseMessage UpdateCompanyProfileForIssuer(int connectorCompanyId, ConnectorCompanyIssuerProfileDTO profile)
        {
            var bo = Mapper.Map<ConnectorCompanyProfile>(profile);
            var result = bo.Save(_connectorRepository, _connectorValidationRepository, SessionVars.CompanyID, SessionVars.UserID, ConnectorType.Issuer);
            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }
            var response = Request.CreateResponse(result);
            return response;
        }

        /// <summary>
        /// Exports data to the connector for the currently logged in company
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        /// <param name="connectorId">Connector the export is for</param>
        /// <param name="exportType">Letter code for export type. See ExportType enum.</param>
        /// <param name="asOfDate">Data as of a certain day</param>
        /// <param name="startDate">Begin date range of exported data. Default to As Of Date if omitted.</param>
        /// <param name="endDate">End date range of exported data. Default to As Of Date if omitted.</param>
        [HttpPost]
        [Route("issuer/{connectorId:int}/export")]
        [ResponseType(typeof(ISaveResult))]
        [SkipReadOnlyCheck]
        [Transaction(Web = true)]
        public HttpResponseMessage IssuerExportNow(int connectorId, string exportType, DateTime asOfDate, DateTime? startDate, DateTime? endDate)
        {
            var trans = new ConnectorEnumTranslator();
            var exportCode = trans.TranslateExportType(exportType);
            var connector = _connectorRepository.GetConnectorCompanyProfile(SessionVars.CompanyID, ConnectorType.Issuer);
            var result = _connectorRepository.ExportData(SessionVars.CompanyID, exportCode, connector.ConnectorId, 0, SessionVars.UserID, asOfDate, false, startDate, endDate);
            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }
            var response = Request.CreateResponse(result);
            return response;
        }

        /// <summary>
        /// Gets the available import file types for the currently logged in company
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        [HttpGet]
        [Route("issuer/{connectorId:int}/import/filetypes")]
        [ResponseType(typeof(MetaData<Dictionary<int, string>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetIssuerImportFileTypes(int connectorId)
        {
            var connector = _connectorRepository.GetConnectorCompanyProfile(SessionVars.CompanyID, ConnectorType.Issuer);
            var filetypes = _connectorRepository.GetImportFileTypes(SessionVars.CompanyID, connector.ConnectorId);
            return Request.CreateResponseMessage(filetypes);
        }

        /// <summary>
        /// Uploads a file for import
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        [HttpPost]
        [Route("issuer/{connectorId:int}/import/{fileTypeId:int}")]
        [ResponseType(typeof(MetaData<List<TransferJobDTO>>))]
        [Transaction(Web = true)]
        public async Task<HttpResponseMessage> IssuerImportFile(int connectorId, int fileTypeId)
        {
            var file = await Request.Content.ReadAsByteArrayAsync();
            var connector = _connectorRepository.GetConnectorCompanyProfile(SessionVars.CompanyID, ConnectorType.Issuer);
            var result = _connectorRepository.ImportFile(SessionVars.CompanyID, SessionVars.UserID, connector, fileTypeId, file);
            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }
            var response = Request.CreateResponse(result);
            return response;
        }

        /// <summary>
        /// Gets the errors for a specified transfer
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        [HttpGet]
        [Route("issuer/transfers/{transferId:int}/{connectorFileId:int}/errors")]
        [ResponseType(typeof(MetaData<List<TransferJobErrorDTO>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetIssuerTransferJobErrors(int transferId, int connectorFileId)
        {
            var errs = _connectorRepository.GetTransferErrors(SessionVars.CompanyID, transferId, connectorFileId, ConnectorType.Issuer);
            var dtos = Mapper.Map<List<TransferJobErrorDTO>>(errs);
            return Request.CreateResponseMessage(dtos);
        }
        #endregion
    }
}
