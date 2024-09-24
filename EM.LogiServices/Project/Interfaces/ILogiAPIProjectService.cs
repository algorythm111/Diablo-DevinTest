using EM.DTO.Logi;
using System.Threading.Tasks;

namespace EM.LogiServices.Project.Interfaces
{
    public interface ILogiApiProjectService
    {
        /// <summary>
        /// Gets all the details from user project.
        /// </summary>
        /// <param name="data"></param>
        /// <param name="sessionId"></param>
        /// <returns></returns>
        Task<LogiAPIResponseDTO<LogiProjectDataDto>> GetProjectDetails(LogiProjectDTO data, string sessionId);
    }
}
