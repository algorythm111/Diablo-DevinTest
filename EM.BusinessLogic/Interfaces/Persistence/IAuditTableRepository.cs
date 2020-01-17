using System.Collections.Generic;
using EM.BusinessLogic.Audits;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface IAuditTableRepository
    {
        List<dynamic> GetDeveloperOperationsAuditTableLookups(int pageSize, int page, Dictionary<string, List<string>> filters = null, string sortColumn = null, bool sortDescending = false);
        int GetDeveloperOperationsAuditTableLookupsCount(Dictionary<string, List<string>> filters = null);


        List<dynamic> GetDeveloperOperationsAuditTableRecords(string tableName, int pageSize, int page, Dictionary<string, List<string>> filters = null, string sortColumn = null, bool sortDescending = false);
        List<dynamic> GetAuditTableRecords(int pageSize, int page, int rootNodeId, int nodeId, int companyId, Dictionary<string, List<string>> filters = null, string sortColumn = null, bool sortDescending = false);
        
        int GetDeveloperOperationsAuditTableRecordsCount(string tableName, Dictionary<string, List<string>> filters = null);
        int GetAuditTableRecordsCount(int rootNodeId, int nodeId, int companyId, Dictionary<string, List<string>> filters = null);
        List<AuditTabCount> GetOpenTabCount(int nodeId, int companyId, Dictionary<string, List<string>> filters = null);

        dynamic GetDeveloperOperationsAuditTableDetail(int auditId);

        List<dynamic> GetDeveloperOperationsWebsiteLogRecords(int companyId, int pageSize, int page, Dictionary<string, List<string>> filters = null, string sortColumn = null, bool sortDescending = false);
        int GetDeveloperOperationsWebsiteLogRecordsCount(int companyId, Dictionary<string, List<string>> filters = null);

        IDictionary<int, string> GetCompanies();
        List<AuditSection> GetAuditTypes();
        AuditSection GetAuditType(int? auditTypeId);
        List<dynamic> GetColumns(string auditTableName);
        List<dynamic> GetCurrentRecord(int nodeId, int companyId, Dictionary<string, string> filters);
    }
}