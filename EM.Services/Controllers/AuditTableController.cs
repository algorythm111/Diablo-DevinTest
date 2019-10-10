using System.Collections.Generic;
using System.Configuration;
using System.Dynamic;
using System.Net;
using System.Web.Http;
using System.Web.Http.Description;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.DTO;
using EM.Services.Helpers;
using System.Net.Http;
using EM.DTO.AuditTable;
using EM.DTO.Common;
using EM.Utilities.Extensions;
using Newtonsoft.Json;

namespace EM.Services.Controllers
{
    /// <summary>
    /// Audit table service controller
    /// </summary>
    [RoutePrefix("audit")]
    public class AuditTableController : BaseController
    {
        private readonly IAuditTableRepository _auditTableRepository;

        /// <summary>
        /// default constructor
        /// </summary>
        /// <param name="auditTablerRepository"></param>
        public AuditTableController(IAuditTableRepository auditTablerRepository)
        {
            _auditTableRepository = auditTablerRepository;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("audittablelookups")]
        [ResponseType(typeof(MetaData<List<dynamic>>))]
        public HttpResponseMessage GetAuditTableLookups(int pageSize, int page, [FromUri]string filters = "", [FromUri]string sort = null)
        {

            var sortDto = !string.IsNullOrWhiteSpace(sort) ? JsonConvert.DeserializeObject<SortDTO>(sort) : new SortDTO();

            // validate paging inputs
            var maxPageSize = ConfigurationManager.AppSettings["MaxPageSize"].ToInt();
            if (page < 1) page = 1;
            if (pageSize > maxPageSize) pageSize = maxPageSize;


            var deserializedFilters = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(filters) ??
                                      new Dictionary<string, List<string>>();

            var auditTables = _auditTableRepository.GetAuditTableLookups(pageSize, page, deserializedFilters, sortDto.SortColumn, sortDto.SortDescending);
            var count = _auditTableRepository.GetAuditTableLookupsCount(deserializedFilters);


            var response = Request.CreateResponseMessage(auditTables, count);
            return response;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("audittablerecords")]
        [ResponseType(typeof(MetaData<List<dynamic>>))]
        public HttpResponseMessage GetAuditTableRecords(string tableName, int pageSize, int page, [FromUri]string filters = "", [FromUri]string sort = null)
        {

            var sortDto = !string.IsNullOrWhiteSpace(sort) ? JsonConvert.DeserializeObject<SortDTO>(sort) : new SortDTO();

            // validate paging inputs
            var maxPageSize = ConfigurationManager.AppSettings["MaxPageSize"].ToInt();
            if (page < 1) page = 1;
            if (pageSize > maxPageSize) pageSize = maxPageSize;


            var deserializedFilters = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(filters) ??
                                      new Dictionary<string, List<string>>();

            var auditTables = _auditTableRepository.GetAuditTableRecords(tableName, pageSize, page, deserializedFilters, sortDto.SortColumn, sortDto.SortDescending);
            var count = _auditTableRepository.GetAuditTableRecordsCount(tableName, deserializedFilters);

            var response = Request.CreateResponseMessage(auditTables, count);
            return response;
        }

        /// <summary>
        /// Get detail of a tax item 
        /// </summary>
        /// <param name="id">Primary Key for audit detail.</param>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("audittablerecords/{id}/detail")]
        [ResponseType(typeof(GenericResponse))]
        public HttpResponseMessage GetTaxItemDetail(int id)
        {
            var item = _auditTableRepository.GetAuditTableDetail(id);
            var result = new GenericResponse();

            dynamic expando = new ExpandoObject();
            expando.AUDID = item.AUDID;
            expando.TRANSTYPE = item.TRANSTYPE;
            expando.TRANSDATE = item.TRANSDATE;
            expando.TBLPARENT = item.TBLPARENT;
            expando.TBLHIST = item.TBLHIST;
            expando.SESSIONID = item.SESSIONID;
            expando.USERID = item.USERID;
            expando.ROLEID = item.ROLEID;
            expando.COMPANYID = item.COMPANYID;
            expando.HOST = item.HOST;
            expando.TERMINAL = item.TERMINAL;
            expando.IP_ADDRESS = item.IP_ADDRESS;
            expando.RN = item.RN;

            result.Data = expando;
            var response = Request.CreateResponseMessage(result);
            return response;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("websitelogrecords")]
        [ResponseType(typeof(MetaData<List<dynamic>>))]
        public HttpResponseMessage GetWebsiteLogRecords(int companyId, int pageSize, int page, [FromUri]string filters = "", [FromUri]string sort = null)
        {

            var sortDto = !string.IsNullOrWhiteSpace(sort) ? JsonConvert.DeserializeObject<SortDTO>(sort) : new SortDTO();

            // validate paging inputs
            var maxPageSize = ConfigurationManager.AppSettings["MaxPageSize"].ToInt();
            if (page < 1) page = 1;
            if (pageSize > maxPageSize) pageSize = maxPageSize;


            var deserializedFilters = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(filters) ??
                                      new Dictionary<string, List<string>>();

            var auditTables = _auditTableRepository.GetWebsiteLogRecords(companyId, pageSize, page, deserializedFilters, sortDto.SortColumn, sortDto.SortDescending);
            var count = _auditTableRepository.GetWebsiteLogRecordsCount(companyId, deserializedFilters);

            var response = Request.CreateResponseMessage(auditTables, count);
            return response;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("companies")]
        [ResponseType(typeof(Dictionary<int, string>))]
        public HttpResponseMessage GetCompanies()
        {
            var companies = _auditTableRepository.GetCompanies();
            var response = Request.CreateResponseMessage(companies);
            return response;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("hierarchy")]
        [ResponseType(typeof(Dictionary<int, string>))]
        public HttpResponseMessage GetHierarchy()
        {
            //@todo Need to add function to get the audit hierarchy structure or just have hard coded json in ui
            var response = Request.CreateResponseMessage("Test");
            return response;
        }
    }
}