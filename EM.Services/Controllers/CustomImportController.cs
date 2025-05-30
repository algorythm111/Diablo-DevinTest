using AutoMapper;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.Connectors.Enums;
using EM.BusinessLogic.CustomImport;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.DTO;
using EM.DTO.Common;
using EM.DTO.Connectors;
using EM.DTO.CustomImport;
using EM.Entities.Helpers;
using EM.Entities.Results;
using EM.Services.Helpers;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using System.Web.Http.Description;

namespace EM.Services.Controllers
{
    [RoutePrefix("customimport")]
    public class CustomImportController : BaseController
    {
        private readonly ICustomImportsRepository _customImportsRepository;
        private readonly ILogger<CustomImportController> _logger;
        private readonly IConnectorRepository _connectorRepository;

        public CustomImportController(
            ICustomImportsRepository customImportsRepository,
            ILogger<CustomImportController> logger,
            IConnectorRepository connectorRepository)
        {
            _customImportsRepository = customImportsRepository;
            _logger = logger;
            _connectorRepository = connectorRepository;
        }

        /// <summary>
        /// Gets default import file types
        /// </summary>
        /// <returns>List of Default Import File Types</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("fileTypes")]
        [ResponseType(typeof(PrimitiveDTO))]
        [Trace]
        public async Task<HttpResponseMessage> GetFileTypes()
        {
            try
            {
                var fileTypes = await _customImportsRepository.GetFileTypes();

                return Request.CreateResponse(new PrimitiveDTO { Value = fileTypes });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while getting File Types for {CompanyId}", SessionVars.CompanyID);
                return Request.CreateResponse(HttpStatusCode.BadRequest, "Error while getting File Types");
            }
        }

        /// <summary>
        /// Gets all custom import layouts with metadata for a company
        /// </summary>
        /// <returns>List of Custom Import Files with metadata</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("customImportLayoutsTable")]
        [ResponseType(typeof(MetaData<List<CustomImportLayoutDescriptor>>))]
        [Trace]
        public async Task<HttpResponseMessage> GetCustomImportLayoutsTable()
        {
            try
            {
                var files = await _customImportsRepository.GetCustomImportLayoutsAsync(SessionVars.CompanyID);

                return Request.CreateResponseMessage(files);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while getting Custom Import Layouts table for {CompanyId}", SessionVars.CompanyID);
                return Request.CreateResponse(HttpStatusCode.BadRequest, "Error while getting Custom Import Layouts.");
            }
        }

        /// <summary>
        /// Gets all file files for a company
        /// </summary>
        /// <returns>List of Custom Import Files</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("customImportLayouts")]
        [ResponseType(typeof(PrimitiveDTO))]
        [Trace]
        public async Task<HttpResponseMessage> GetCustomImportLayouts()
        {
            try
            {
                var files = await _customImportsRepository.GetCustomImportLayoutsAsync(SessionVars.CompanyID);

                return Request.CreateResponse(new PrimitiveDTO { Value = files });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while getting Custom Import Layouts for {CompanyId}", SessionVars.CompanyID);
                return Request.CreateResponse(HttpStatusCode.BadRequest, "Error while getting file layouts.");
            }
        }

        /// <summary>
        /// Gets all custom import layout columns details
        /// </summary>
        /// <returns>Details of Custom Import along with the column mappings</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("layout/{cImpLayoutId}")]
        [ResponseType(typeof(PrimitiveDTO))]
        [Trace]

        public async Task<HttpResponseMessage> GetCustomImportLayoutByCImpLayoutId(int cImpLayoutId)
        {
            try
            {
                var cImportLayout = await _customImportsRepository.GetCustomImportLayoutAsync(cImpLayoutId);
                if (cImportLayout == null)
                {
                    return Request.CreateResponse(HttpStatusCode.NotFound, "Custom Import Layout not found.");
                }
                var cImportLayoutDTO = Mapper.Map<CustomImportLayoutDTO>(cImportLayout);
                return Request.CreateResponse(HttpStatusCode.OK, new PrimitiveDTO { Value = cImportLayoutDTO });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while getting Custom Import Layout for {CImpLayoutId}", cImpLayoutId);
                return Request.CreateResponse(HttpStatusCode.BadRequest, "Error while getting file layout.");
            }
        }

        /// <summary>
        /// Deletes custom import layout columns by marking them inactive
        /// </summary>
        /// <returns>Deletes custom import layout columns by marking them inactive</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpDelete]
        [Route("layout/{cImpLayoutId}")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public async Task<HttpResponseMessage> DeleteCustomImportLayoutByCImpLayoutId(int cImpLayoutId)
        {
            try
            {
                var result = await _customImportsRepository.DeleteCustomImportLayoutAsync(cImpLayoutId, SessionVars.CompanyID);
                if (result == null)
                {
                    return Request.CreateResponse(HttpStatusCode.NotFound, "Custom Import Layout not found.");
                }
                return CreateResponseFromResult(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while deleting Custom Import Layouts for {CImpLayoutId}", cImpLayoutId);
                return Request.CreateResponse(HttpStatusCode.BadRequest, "Error while deleting file layout.");
            }
        }

        /// <summary>
        /// Gets the list of mapping fields for custom import
        /// </summary>
        /// <param name="fileTypeId">File Type Id</param>
        /// <returns>List of Mapping Fields</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("mappingFields/{fileTypeId}")]
        [ResponseType(typeof(PrimitiveDTO))]
        [Trace]
        public async Task<HttpResponseMessage> GetMappingFields(int fileTypeId)
        {
            try
            {
                var mappingFields = await _customImportsRepository.GetMappingFieldsAsync(SessionVars.CompanyID, fileTypeId);

                return Request.CreateResponse(new PrimitiveDTO { Value = mappingFields });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while getting Mapping Fields for {FileTypeId}", fileTypeId);
                return Request.CreateResponse(HttpStatusCode.BadRequest, "Error while getting Mapping Fields");
            }
        }

        /// <summary>
        /// Saves custom import layout
        /// </summary>
        /// <param name="customImportLayoutDTO">Custom Import Layout</param>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPost]
        [Route("layout")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public async Task<HttpResponseMessage> SaveLayout(CustomImportLayoutDTO customImportLayoutDTO)
        {
            try
            {
                var customImportLayout = Mapper.Map<CustomImportLayout>(customImportLayoutDTO);
                var validateCustomImportLayoutResult = await _customImportsRepository.ValidateCustomImportLayoutAsync(customImportLayout);

                if (!validateCustomImportLayoutResult.IsValid)
                {
                    var saveResult = FormatLayoutValidationError(validateCustomImportLayoutResult);
                    return Request.CreateResponse(HttpStatusCode.BadRequest, saveResult);
                }

                var result = await _customImportsRepository.SaveLayout(customImportLayout, SessionVars.CompanyID, SessionVars.UserID, overwrite: false);

                if (!result.Successful)
                {
                    return Request.CreateResponse(HttpStatusCode.BadRequest, result);
                }
                var response = Request.CreateResponse(result);
                return response;
            }
            catch (Exception e)
            {
                var errorResult = new SaveResult();
                errorResult.AddError("Error saving custom layout");
                _logger.LogError(e, "Error saving custom layout for CompanyId: {CompanyId}", SessionVars.CompanyID);
                return Request.CreateResponse(HttpStatusCode.BadRequest, errorResult);
            }
        }

        /// <summary>
        /// Overwrites custom import layout
        /// </summary>
        /// <param name="customImportLayoutDTO">Custom Import Layout</param>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPost]
        [Route("layout/overwrite")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public async Task<HttpResponseMessage> OverwriteLayout(CustomImportLayoutDTO customImportLayoutDTO)
        {
            try
            {
                var customImportLayout = Mapper.Map<CustomImportLayout>(customImportLayoutDTO);
                var validateCustomImportLayoutResult = await _customImportsRepository.ValidateCustomImportLayoutAsync(customImportLayout);

                if (!validateCustomImportLayoutResult.IsValid)
                {
                    var saveResult = FormatLayoutValidationError(validateCustomImportLayoutResult);
                    return Request.CreateResponse(HttpStatusCode.BadRequest, saveResult);
                }

                var result = await _customImportsRepository.SaveLayout(customImportLayout, SessionVars.CompanyID, SessionVars.UserID, overwrite: true);

                if (!result.Successful)
                {
                    return Request.CreateResponse(HttpStatusCode.BadRequest, result);
                }
                var response = Request.CreateResponse(result);
                return response;
            }
            catch (Exception e)
            {
                var errorResult = new SaveResult();
                errorResult.AddError("Error overwriting custom layout");
                _logger.LogError(e, "Error overwriting custom layout for CompanyId: {CompanyId}", SessionVars.CompanyID);
                return Request.CreateResponse(HttpStatusCode.BadRequest, errorResult);
            }
        }

        private static SaveResult FormatLayoutValidationError(ValidateCustomImportLayoutResult validateCustomImportLayoutResult)
        {
            var saveResult = new SaveResult();
            var errorMessage = "Layout is not valid.";

            if (!validateCustomImportLayoutResult.IsActionTypeValid)
            {
                errorMessage += " Invalid action type.";
            }

            if (!validateCustomImportLayoutResult.IsOperationTypeValid)
            {
                errorMessage += " Invalid operation type.";
            }

            if (validateCustomImportLayoutResult.IsInvalidIgnoredLinesRegex)
            {
                errorMessage += " Ignored lines field is invalid.";
            }

            if (validateCustomImportLayoutResult.MissingCustomImportLayoutColumns.Any())
            {
                errorMessage += $" Missing required mapping fields: {String.Join(", ", validateCustomImportLayoutResult.MissingCustomImportLayoutColumns.Select(x => x.FieldName))}.";
            }

            if (validateCustomImportLayoutResult.InvalidCustomImportLayoutColumnDateFormats.Any())
            {
                errorMessage += $" Invalid date formats: {String.Join(", ", validateCustomImportLayoutResult.InvalidCustomImportLayoutColumnDateFormats.Select(x => x))}.";
            }

            if (validateCustomImportLayoutResult.NonNullableInvalidColumns.Any())
            {
                errorMessage += $" Invalid mapping fields: {String.Join(", ", validateCustomImportLayoutResult.NonNullableInvalidColumns.Select(x => x.FieldName))}.";
            }

            saveResult.AddError(errorMessage);
            return saveResult;
        }

        /// <summary>
        /// Saves custom import layout and starts the import process
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="400">BadRequest. Importing File process failed</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPost]
        [Route("import")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public async Task<HttpResponseMessage> Import()
        {
            try
            {
                if (!Request.Content.IsMimeMultipartContent())
                {
                    var result = new SaveResult();
                    result.Errors.Add("unsupported media");
                    return Request.CreateResponse(HttpStatusCode.UnsupportedMediaType);
                }

                var customImportFileDTO = JsonConvert.DeserializeObject<CustomImportFileDTO>(HttpContext.Current.Request.Form["model"]);
                var file = HttpContext.Current.Request.Files.Count > 0 ?
                    HttpContext.Current.Request.Files[0] : null;

                var customImportFile = Mapper.Map<CustomImportFile>(customImportFileDTO);

                byte[] fileArr = null;
                if (file != null)
                {
                    using (var binaryReader = new BinaryReader(file.InputStream))
                    {
                        fileArr = binaryReader.ReadBytes(file.ContentLength);
                    }
                    customImportFile.FileContent = fileArr;
                }

                var connectorid = await _customImportsRepository.GetConnectorIdByConnectorCompanyFileId(customImportFile.ConnectorCompanyFileId);

                var connector = _connectorRepository.GetConnectorCompanyProfile(SessionVars.CompanyID, ConnectorType.CommonIssuer, connectorid);

                var importFileResult = await _customImportsRepository.Import(SessionVars.CompanyID, SessionVars.UserID, connector, customImportFile);
                if (!importFileResult.Successful)
                {
                    return Request.CreateResponse(HttpStatusCode.BadRequest, importFileResult);
                }
                var response = Request.CreateResponse(importFileResult);
                return response;
            }
            catch (Exception e)
            {
                var errorResult = new SaveResult();
                errorResult.AddError("Error importing file");
                _logger.LogError(e, "Error while importing custom file for {usedId}", SessionVars.UserID);
                return Request.CreateResponse(HttpStatusCode.BadRequest, errorResult);
            }
        }

        /// <summary>
        /// Updates template file name for a connector company file
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="400">BadRequest. Updating template file name failed</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPost]
        [Route("connectorCompanyFileName/{connectorCompanyFileId}")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public async Task<HttpResponseMessage> UpdateConnectorCompanyFileName(int connectorCompanyFileId, [FromBody] string fileNameTemplate)
        {
            try
            {
                var result = await _customImportsRepository.UpdateConnectorCompanyFileNameAsync(SessionVars.CompanyID, SessionVars.UserID, connectorCompanyFileId, fileNameTemplate);
                if (!result.Successful)
                {
                    return Request.CreateResponse(HttpStatusCode.BadRequest, result);
                }
                var response = Request.CreateResponse(result);
                return response;
            }
            catch (Exception e)
            {
                var errorResult = new SaveResult();
                errorResult.AddError("Error updating template file name");
                _logger.LogError(e, "Error while updating template file name for {connectorCompanyFileId}", connectorCompanyFileId);
                return Request.CreateResponse(HttpStatusCode.BadRequest, errorResult);
            }
        }

        /// <summary>
        /// Get Custom Import Layout History.
        /// </summary>
        /// <param name="connectorCompanyFileId"></param>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="400">BadRequest. Importing File process failed</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        /// <response code="404">Not Found</response>
        [HttpGet]
        [Route("layouthistory/{connectorCompanyFileId}")]
        [ResponseType(typeof(MetaData<List<CustomImportLayoutHistoryDTO>>))]
        [Trace]
        public async Task<HttpResponseMessage> GetCustomImportLayoutHistory(int connectorCompanyFileId)
        {
            try
            {
                var cimpLayoutHistory = await this._customImportsRepository.GetCustomImportLayoutHistory(connectorCompanyFileId, SessionVars.CompanyID);
                if (cimpLayoutHistory == null || !cimpLayoutHistory.Any())
                    return Request.CreateResponse(HttpStatusCode.NotFound, "Custom Import Layout History not found.");
                return Request.CreateResponseMessage(cimpLayoutHistory);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while getting Custom Import Layout History for {ConnectorCompanyFileId}", connectorCompanyFileId);
                return Request.CreateResponse(HttpStatusCode.BadRequest, "Error while getting Custom Import Layout History.");
            }
        }
    }
}