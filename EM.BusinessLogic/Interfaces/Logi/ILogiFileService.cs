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
        /// <summary>
        /// Gets all the dashboard files from Logi Managed Dashboard
        /// </summary>
        /// <param name="data"></param>
        /// <param name="sessionId"></param>
        /// <returns></returns>
        Task<LogiAPIResponseDTO<LogiFileDataDto[]>> QueryFilesFromManagedDashboard(LogiFileSystemEntriesOptionsDto data, string sessionId);
    }
}
