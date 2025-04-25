using EM.DTO.Logi;
using System;
using System.Threading.Tasks;

namespace EM.LogiServices.Project.Interfaces
{
    public interface ILogiApiFileService
    {
        /// <summary>
        /// Gets all the dashboard files from Logi Managed Dashboard
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        Task<LogiAPIResponseDTO<LogiFileDataDto[]>> QueryFilesFromManagedDashboard(LogiFileSystemEntriesOptionsDto data, string sessionId);
        /// <summary>
        /// Check out File
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<LogiAPIResponseDTO<LogiCheckOutResultDataDTO>> CheckOutFile(Guid id);
        /// <summary>
        /// Check in File
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<LogiAPIResponseDTO<LogiCheckOutResultDataDTO>> CheckInFile(Guid id);
    }
}
