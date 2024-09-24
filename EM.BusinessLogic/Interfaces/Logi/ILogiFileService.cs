using EM.BusinessLogic.Interfaces.Results;
using EM.DTO.Logi;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces.Logi
{
    public interface ILogiFileService
    {
        Task<LogiAPIResponseDTO<LogiFileDataDto[]>> GetAllDashboards(LogiFileSystemEntriesOptionsDto data, string sessionId);
    }
}
