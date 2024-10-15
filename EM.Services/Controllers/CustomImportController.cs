using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Description;
using EM.BusinessLogic.Companies.Enums;
using EM.BusinessLogic.CustomImport;
using Datadog.Trace.Annotations;

namespace EM.Services.Controllers
{
    [RoutePrefix("customimport")]
    public class CustomImportController : BaseController
    {
        private readonly ICustomImportsRepository _customImportsRepository;
        public CustomImportController(ICustomImportsRepository customImportsRepository)
        {
            _customImportsRepository = customImportsRepository;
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
        [Transaction(Web = true)]
        public async Task<HttpResponseMessage> GetFileTypes()
        {
            var fileTypes = await _customImportsRepository.GetFileTypes();

            return Request.CreateResponse(new PrimitiveDTO { Value = fileTypes });
        }

        /// <summary>
        /// Gets the list of mapping fields for demographic import
        /// </summary>
        /// <param name="fileTypeId">File Type Id</param>
        /// <returns>List of Demographic Mapping Fields</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("mappingFields/{fileTypeId}")]
        [ResponseType(typeof(PrimitiveDTO))]
        [Trace]
        public async Task<HttpResponseMessage> GetMappingFields(int fileTypeId)
        {
            var mappingFields = await _customImportsRepository.GetMappingFieldsAsync(fileTypeId);

            return Request.CreateResponse(new PrimitiveDTO { Value = mappingFields });
        }
    }
}
