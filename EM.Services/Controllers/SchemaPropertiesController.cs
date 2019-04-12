using System.Collections.Generic;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Description;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.SchemaProperties;
using EM.Services.Helpers;

namespace EM.Services.Controllers
{
    /// <summary>
    /// schema property service controller
    /// </summary>
    [RoutePrefix("schema")]
    public class SchemaPropertiesController : BaseController
    {
        private readonly ISchemaPropertiesRepository _schemaPropertiesRepository;

        /// <summary>
        /// default constructor
        /// </summary>
        /// <param name="schemaPropertiesRepository"></param>
        public SchemaPropertiesController(ISchemaPropertiesRepository schemaPropertiesRepository)
        {
            _schemaPropertiesRepository = schemaPropertiesRepository;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("schemaproperties")]
        [ResponseType(typeof(List<SchemaProperty>))]
        public HttpResponseMessage GetSchemaProperties(string schemaName)
        {
            var schemaProperties = _schemaPropertiesRepository.GetSchemaProperties(schemaName);
            var response = Request.CreateResponseMessage(schemaProperties);
            return response;
        }

    }
}