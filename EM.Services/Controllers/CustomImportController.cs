using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Description;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.DTO.Common;
using EM.BusinessLogic.CustomImport;
using System;
using Microsoft.Extensions.Logging;

namespace EM.Services.Controllers
{
    [RoutePrefix("customimport")]
    public class CustomImportController : BaseController
    {
        private readonly ICustomImportsRepository _customImportsRepository;
        private readonly ILogger<CustomImportController> _logger;

        public CustomImportController(ICustomImportsRepository customImportsRepository, ILogger<CustomImportController> logger)
        {
            _customImportsRepository = customImportsRepository;
            _logger = logger;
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
                var mappingFields = await _customImportsRepository.GetMappingFieldsAsync(fileTypeId);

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
        /// <param name="customImportLayout">Custom Import Layout</param>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPost]
        [Route("layout")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public async Task<HttpResponseMessage> SaveLayout(CustomImportLayout customImportLayout)
        {
            var result = await _customImportsRepository.SaveLayout(customImportLayout, SessionVars.CompanyID, SessionVars.UserID);

            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }
            var response = Request.CreateResponse(result);
            return response;
        }
    }
}
