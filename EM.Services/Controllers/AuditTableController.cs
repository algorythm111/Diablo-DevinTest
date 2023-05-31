using System;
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
using AutoMapper;
using EM.DTO.Audits;
using EM.DTO.Common;
using EM.Utilities.Extensions;
using Newtonsoft.Json;
using NewRelic.Api.Agent;

namespace EM.Services.Controllers
{
    /// <summary>
    /// Audit table service controller
    /// </summary>
    [RoutePrefix("audit")]
    public class AuditTableController : BaseController
    {
        private static readonly Serilog.ILogger Log = Serilog.Log.ForContext<AuditTableController>();
        private readonly IAuditTableRepository _auditTableRepository;

        /// <summary>
        /// default constructor
        /// </summary>
        /// <param name="auditTableRepository"></param>
        public AuditTableController(IAuditTableRepository auditTableRepository)
        {
            _auditTableRepository = auditTableRepository;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("audittablelookups")]
        [ResponseType(typeof(MetaData<List<dynamic>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetDeveloperOperationsAuditTableLookups(int pageSize, int page, [FromUri]string filters = "", [FromUri]string sort = null)
        {

            var sortDto = !string.IsNullOrWhiteSpace(sort) ? JsonConvert.DeserializeObject<SortDTO>(sort) : new SortDTO();

            // validate paging inputs
            var maxPageSize = ConfigurationManager.AppSettings["MaxPageSize"].ToInt();
            if (page < 1) page = 1;
            if (pageSize > maxPageSize) pageSize = maxPageSize;


            var deserializedFilters = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(filters) ??
                                      new Dictionary<string, List<string>>();

            var auditTables = _auditTableRepository.GetDeveloperOperationsAuditTableLookups(pageSize, page, deserializedFilters, sortDto.SortColumn, sortDto.SortDescending);
            var count = _auditTableRepository.GetDeveloperOperationsAuditTableLookupsCount(deserializedFilters);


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
        [Transaction(Web = true)]
        public HttpResponseMessage GetDeveloperOperationsAuditTableRecords(string tableName, int pageSize, int page, [FromUri]string filters = "", [FromUri]string sort = null)
        {

            var sortDto = !string.IsNullOrWhiteSpace(sort) ? JsonConvert.DeserializeObject<SortDTO>(sort) : new SortDTO();

            // validate paging inputs
            var maxPageSize = ConfigurationManager.AppSettings["MaxPageSize"].ToInt();
            if (page < 1) page = 1;
            if (pageSize > maxPageSize) pageSize = maxPageSize;


            var deserializedFilters = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(filters) ??
                                      new Dictionary<string, List<string>>();

            var auditTables = _auditTableRepository.GetDeveloperOperationsAuditTableRecords(tableName, pageSize, page, deserializedFilters, sortDto.SortColumn, sortDto.SortDescending);
            var count = _auditTableRepository.GetDeveloperOperationsAuditTableRecordsCount(tableName, deserializedFilters);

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
        [Transaction(Web = true)]
        public HttpResponseMessage GetDeveloperOperationsAuditTableDetail(int id)
        {
            var item = _auditTableRepository.GetDeveloperOperationsAuditTableDetail(id);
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
        [Transaction(Web = true)]
        public HttpResponseMessage GetDeveloperOperationsWebsiteLogRecords(int companyId, int pageSize, int page, [FromUri]string filters = "", [FromUri]string sort = null)
        {

            var sortDto = !string.IsNullOrWhiteSpace(sort) ? JsonConvert.DeserializeObject<SortDTO>(sort) : new SortDTO();

            // validate paging inputs
            var maxPageSize = ConfigurationManager.AppSettings["MaxPageSize"].ToInt();
            if (page < 1) page = 1;
            if (pageSize > maxPageSize) pageSize = maxPageSize;


            var deserializedFilters = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(filters) ??
                                      new Dictionary<string, List<string>>();

            var auditTables = _auditTableRepository.GetDeveloperOperationsWebsiteLogRecords(companyId, pageSize, page, deserializedFilters, sortDto.SortColumn, sortDto.SortDescending);
            var count = _auditTableRepository.GetDeveloperOperationsWebsiteLogRecordsCount(companyId, deserializedFilters);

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
        [Transaction(Web = true)]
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
        [Transaction(Web = true)]
        public HttpResponseMessage GetHierarchy()
        {
            //@todo Need to add function to get the audit hierarchy structure or just have hard coded json in ui
            var response = Request.CreateResponseMessage("Test");
            return response;
        }


        /// <summary>
        /// this api will return the columns for table name passed to display in column chooser
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("columns")]
        [ResponseType(typeof(MetaData<List<dynamic>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetColumns(string auditTableName)
        {
            try
            {
                var columns = _auditTableRepository.GetColumns(auditTableName);
                var response = Request.CreateResponseMessage(columns);
                return response;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error retrieving audit columns for the audit table - {AuditTableName}", auditTableName);
                return Request.CreateResponse(HttpStatusCode.BadRequest, $"Error retrieving audit columns for the audit table - {auditTableName}");
            }
        }

        /// <summary>
        /// this function returns data for audit table. the columns should be specified.
        /// filters and datattypes are optional, but if filter is specified, then the datatype should be specified
        /// sort is option. if sort does not exists, it will sort on transaction date column
        /// every select of the data from audit table will also include the data like who modified, their role and company
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("records")]
        [ResponseType(typeof(MetaData<List<dynamic>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetAuditRecords(int pageSize, int page, int rootNodeId, int nodeId, [FromUri]string filters = "", [FromUri]string sort = null)
        {
            try
            {
                var sortDto = !string.IsNullOrWhiteSpace(sort) ? JsonConvert.DeserializeObject<SortDTO>(sort) : new SortDTO();

                // validate paging inputs
                var maxPageSize = ConfigurationManager.AppSettings["MaxPageSize"].ToInt();
                if (page < 1) page = 1;
                if (pageSize > maxPageSize) pageSize = maxPageSize;

                var deserializedFilters = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(filters) ??
                                          new Dictionary<string, List<string>>();

                var auditTables = _auditTableRepository.GetAuditTableRecords(pageSize, page, rootNodeId, nodeId, SessionVars.CompanyID, deserializedFilters, sortDto.SortColumn, sortDto.SortDescending);
                var totalRecords = _auditTableRepository.GetAuditTableRecordsCount(rootNodeId, nodeId, SessionVars.CompanyID, deserializedFilters);

                var response = Request.CreateResponseMessage(auditTables, totalRecords);
                return response;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error retrieving data for audit table - Node Id- {NodeId}, company - {CompanyId}, filters -{AuditFilters}, sort - {AuditSort}", nodeId, SessionVars.CompanyID, filters, sort);
                return Request.CreateResponse(HttpStatusCode.BadRequest, $"Error retrieving data for audit table");
            }
        }

        /// <summary>
        /// Returns list of audit section
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("types")]
        [ResponseType(typeof(MetaData<List<AuditSectionDTO>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetAuditSectionTypes()
        {
            try
            {
                var auditTypes = _auditTableRepository.GetAuditTypes();
                var sectionsDTO = Mapper.Map<List<AuditSectionDTO>>(auditTypes);
                return Request.CreateResponseMessage(sectionsDTO);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error retrieving audit types");
                return Request.CreateResponse(HttpStatusCode.BadRequest, "Error retrieving audit types");
            }
        }

        /// <summary>
        /// Returns list of audit section
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("tabcount")]
        [ResponseType(typeof(List<AuditTabCountDTO>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetAuditOpenTabCount(int nodeId, [FromUri]string filters = "")
        {
            try
            {

                var deserializedFilters = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(filters) ??
                                          new Dictionary<string, List<string>>();

                var bo = _auditTableRepository.GetOpenTabCount(nodeId, SessionVars.CompanyID, deserializedFilters);
                var dto = Mapper.Map<List<AuditTabCountDTO>>(bo);
                return Request.CreateResponseMessage(dto);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error retrieving data for open tab count - nodeid - {NodeId} & filter - {AuditFilters}", nodeId, filters);
                return Request.CreateResponse(HttpStatusCode.BadRequest, "Error retrieving data for open tab count.");
            }
        }

        /// <summary>
        /// Returns the current record for a given table
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("current")]
        [ResponseType(typeof(MetaData<List<dynamic>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetCurrentRecord(int nodeId, [FromUri]string filters = "")
        {
            try
            {
                var deserializedFilters = JsonConvert.DeserializeObject<Dictionary<string, string>>(filters) ??
                                          new Dictionary<string, string>();
                var currentRecord = _auditTableRepository.GetCurrentRecord(nodeId, SessionVars.CompanyID, deserializedFilters);
                return Request.CreateResponseMessage(currentRecord, currentRecord.Count);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error getting current table record for audit history.");
                return Request.CreateResponse(HttpStatusCode.BadRequest, "Error getting current record for audit history");
            }
        }
    }
}