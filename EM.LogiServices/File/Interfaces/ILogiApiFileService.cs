using EM.DTO.Logi;
using System.Threading.Tasks;

namespace EM.LogiServices.Project.Interfaces
{
    public interface ILogiApiFileService
    {
        /// <summary>
        /// Gets all the dashboard/reports from user project.
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        Task<LogiAPIResponseDTO<LogiFileDataDto[]>> GetAllReportsFromManaged(LogiFileSystemEntriesOptionsDto data, string sessionId);
    }
}
