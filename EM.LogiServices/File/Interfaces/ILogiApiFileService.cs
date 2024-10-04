using EM.DTO.Logi;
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
    }
}
