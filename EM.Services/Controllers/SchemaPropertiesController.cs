using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Description;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.SchemaProperties;
using EM.DTO.Common;
using EM.Services.Helpers;
using NewRelic.Api.Agent;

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
        [Transaction(Web = true)]
        public HttpResponseMessage GetSchemaProperties(string schemaName)
        {
            var schemaProperties = _schemaPropertiesRepository.GetSchemaProperties(schemaName);
            var response = Request.CreateResponseMessage(schemaProperties);
            return response;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("schemapropertyvalue")]
        [ResponseType(typeof(PrimitiveDTO))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetSchemaPropertyValueByName(string name, string defaultValue = null)
        {
            var value = _schemaPropertiesRepository.GetSchemaPropertyValueByName(name, defaultValue);
            var dto = new PrimitiveDTO { Value = value ?? string.Empty };
            var response = Request.CreateResponse(HttpStatusCode.OK, dto);
            return response;
        }

    }
}