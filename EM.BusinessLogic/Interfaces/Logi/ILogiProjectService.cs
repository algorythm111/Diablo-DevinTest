using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Reports;
using EM.DTO.Logi;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces.Logi
{
    public interface ILogiProjectService
    {
        /// <summary>
        /// Getting project details based on Logi project id.
        /// </summary>
        /// <param name="data"></param>
        /// <param name="sessionId"></param>
        /// <returns></returns>
        Task<LogiAPIResponseDTO<LogiProjectDataDto>> GetProjectDetails(LogiProjectDTO data, string sessionId);
       
        /// <summary>
        /// Get All project dashboards/reports
        /// </summary>
        /// <returns>LogiAPIResponseDTO<LogiPrivilegeDataDto></returns>
        Task<LogiAPIResponseDTO<List<LogiFileDataDto>>> GetAllProjectDashboardsandReports(LogiGetProjectItemsOptions getProjectItemsOptions);
    }
}
