using System.Collections.Generic;
using EM.DTO.BatchStatus;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface IBatchJobStatusRepository
    {
        List<BatchStatusLogsDTO> GetBatchStatusLogs(int companyId, int pageSize, int pageNum, out int totalCount);
        string GetBatchReportStringData(decimal batchNo, int companyID);
        string ConvertToCsv(decimal batchNo, string companyName, List<RetirementEligibilityBatchReportData> reportDataList);
    }
}
