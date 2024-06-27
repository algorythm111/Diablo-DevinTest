using System;
using System.Collections.Generic;
using EM.BusinessLogic.Interfaces.Results;
using EM.DTO.BatchStatus;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public enum BatchJobStatusEnum
    {
        Failed=1,
        Success=2
    }
    public interface IBatchJobStatusRepository
    {
        List<BatchStatusLogsDTO> GetBatchStatusLogs(int roleId, int companyId, int pageSize, int pageNum, out int totalCount);
        ISaveResult DeleteBatchStatusLogs(int companyId, int id);
    }
}
