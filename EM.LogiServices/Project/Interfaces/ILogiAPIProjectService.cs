using EM.DTO.Logi;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EM.LogiServices.Project.Interfaces
{
    public interface ILogiApiProjectService
    {
        /// <summary>
        /// Getting project details based on Logi project id.
        /// </summary>
        /// <param name="data"></param>
        /// <param name="sessionId"></param>
        /// <returns></returns>
        Task<LogiAPIResponseDTO<LogiProjectDataDto>> GetProjectDetails(LogiProjectDTO data, string sessionId);
       
        /// <summary>
        ///  Get All project dashboards/reports
        /// </summary>
        /// <param name="getProjectItemsOptions"></param>
        /// <returns></returns>
        Task<LogiAPIResponseDTO<List<LogiFileDataDto>>> GetAllProjectDashboardsandReports(LogiGetProjectItemsOptions getProjectItemsOptions);
    }
}
