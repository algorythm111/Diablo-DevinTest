
using EM.DTO.Logi;
using EM.LogiServices.Common;
using EM.LogiServices.Project.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EM.LogiServices.Project.Services
{
    public class LogiApiProjectService : ILogiApiProjectService
    {
        private const string LOGI_GET_PROJECT_ROUTE = "PROJECT/";
        private readonly ILogiAPICallHelper _logiAPICallHelper;
        private const string LOGI_PROJECT_ALLITEMS_ROUTE = "Project/getallprojectitems/";
        private readonly ILogiAPIUserSessionManagement _logiAPIUserSessionManagement;

        public LogiApiProjectService(ILogiAPICallHelper logiAPICallHelper, ILogiAPIUserSessionManagement logiAPIUserSessionManagement)
        {
            this._logiAPICallHelper = logiAPICallHelper;
            _logiAPIUserSessionManagement = logiAPIUserSessionManagement;
        }
        /// <summary>
        /// Getting project details based on Logi project id.
        /// </summary>
        /// <param name="data"></param>
        /// <param name="sessionId"></param>
        /// <returns></returns>
        public async Task<LogiAPIResponseDTO<LogiProjectDataDto>> GetProjectDetails(LogiProjectDTO data, string sessionId)
        {
            var headers = _logiAPICallHelper.GetAuthHeader(sessionId);

            return await _logiAPICallHelper.GetAsync<LogiProjectDataDto>(LOGI_GET_PROJECT_ROUTE + $"{data.ProjectId}/", headers);
        }

        /// <summary>
        /// Get All project dashboards/reports
        /// </summary>
        /// <returns>LogiAPIResponseDTO<LogiPrivilegeDataDto></returns>
        public async Task<LogiAPIResponseDTO<List<LogiFileDataDto>>> GetAllProjectDashboardsandReports(LogiGetProjectItemsOptions getProjectItemsOptions)
        {
            var adminHeaders = await GetAdminHeader();
            //getProjectItemsOptions.ProjectId = Guid.Parse("7d5bedbb-130b-4f03-855f-ea26b1a2b757");//TODO: Remove hardcoded value
            var response = await _logiAPICallHelper.PostAsync<LogiGetProjectItemsOptions, List<LogiFileDataDto>>(getProjectItemsOptions, LOGI_PROJECT_ALLITEMS_ROUTE, adminHeaders);
            return response;
        }
        private async Task<Dictionary<string, IEnumerable<string>>> GetAdminHeader()
        {
            var token = await _logiAPIUserSessionManagement.GetAdminSessionIdAsync();
            var headers = _logiAPICallHelper.GetAuthHeader(token);
            return headers;
        }
    }
}
