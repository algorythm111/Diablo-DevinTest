using System.Collections.Generic;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface IAuditTableRepository
    {
        List<dynamic> GetAuditTableLookups(int pageSize, int page, Dictionary<string, List<string>> filters = null, string sortColumn = null, bool sortDescending = false);
        int GetAuditTableLookupsCount(Dictionary<string, List<string>> filters = null);


        List<dynamic> GetAuditTableRecords(string tableName, int pageSize, int page, Dictionary<string, List<string>> filters = null, string sortColumn = null, bool sortDescending = false);
        int GetAuditTableRecordsCount(string tableName, Dictionary<string, List<string>> filters = null);

        dynamic GetAuditTableDetail(int auditId);

        List<dynamic> GetWebsiteLogRecords(int companyId, int pageSize, int page, Dictionary<string, List<string>> filters = null, string sortColumn = null, bool sortDescending = false);
        int GetWebsiteLogRecordsCount(int companyId, Dictionary<string, List<string>> filters = null);

        IDictionary<int, string> GetCompanies();
    }
}