using System;
using System.Collections.Generic;
using EM.BusinessLogic.Interfaces.Results;
using EM.DTO.BatchStatus;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public enum BatchJobStatusEnum
    {
        Pending = 1,
        Completed = 2,
        Failed = 3
    }
    public interface IBatchJobStatusRepository
    {
        List<BatchStatusLogsDTO> GetBatchStatusLogs(int companyId, int pageSize, int pageNum, out int totalCount);
    }
}
