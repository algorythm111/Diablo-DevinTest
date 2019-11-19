using System.Collections.Generic;
using EM.BusinessLogic.Audits;
using EM.DTO.Audits;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface IAuditTableRepository
    {
        List<dynamic> GetAuditTableLookups(int pageSize, int page, Dictionary<string, List<string>> filters = null, string sortColumn = null, bool sortDescending = false);
        int GetAuditTableLookupsCount(Dictionary<string, List<string>> filters = null);


        List<dynamic> GetAuditTableRecords(string tableName, int pageSize, int page, Dictionary<string, List<string>> filters = null, string sortColumn = null, bool sortDescending = false);
        List<dynamic> GetAuditTableRecords(string tableName, string[] columns, int pageSize, int page, int companyId, bool includeUserInfo = false, Dictionary<string, List<string>> filters = null, Dictionary<string, string> dataTypes = null, string sortColumn = null, bool sortDescending = false);
        List<dynamic> GetAuditTableRecords(int pageSize, int page, AuditParam auditParam, int companyId, string sortColumn = null, bool sortDescending = false);
        int GetDeveloperOptionsAuditTableRecordsCount(string tableName, Dictionary<string, List<string>> filters = null);

        int GetAuditRecordsCount(string tableName, string[] columns, int companyId, bool includeUserInfo = false,
            Dictionary<string, List<string>> filters = null, Dictionary<string, string> dataTypes = null);

        dynamic GetAuditTableDetail(int auditId);

        List<dynamic> GetWebsiteLogRecords(int companyId, int pageSize, int page, Dictionary<string, List<string>> filters = null, string sortColumn = null, bool sortDescending = false);
        int GetWebsiteLogRecordsCount(int companyId, Dictionary<string, List<string>> filters = null);

        IDictionary<int, string> GetCompanies();
        List<AuditSection> GetAuditTypes();
        AuditSection GetAuditType(int? auditTypeId);
        List<dynamic> GetColumns(string tableName);
    }
}