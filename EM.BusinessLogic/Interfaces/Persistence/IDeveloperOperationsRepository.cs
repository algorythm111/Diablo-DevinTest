using System;
using System.Collections.Generic;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface IDeveloperOperationsRepository
    {
        List<dynamic> GetApplicationLogs(int companyId, int pageSize, int page, DateTime asOfDate, string sortColumn = null, bool sortDescending = false);
        int GetApplicationLogsCount(int companyId, DateTime asOfDate);
    }
}