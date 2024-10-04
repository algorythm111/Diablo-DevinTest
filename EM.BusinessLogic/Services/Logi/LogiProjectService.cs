using EM.BusinessLogic.Interfaces.Logi;
using EM.BusinessLogic.Reports;
using EM.DTO.Logi;
using EM.LogiServices.Project.Interfaces;
using EM.LogiServices.Project.Services;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Services.Logi

{
    public class LogiProjectService : ILogiProjectService
    {
        private readonly ILogiApiProjectService _logiApiProjectService;

        public LogiProjectService(ILogiApiProjectService projectService, ILogiApiFileService fileService)
        {
            this._logiApiProjectService = projectService;
        }
        /// <summary>
        /// Getting project details based on Logi project id.
        /// </summary>
        /// <param name="data"></param>
        /// <param name="sessionId"></param>
        /// <returns></returns>
        public async Task<LogiAPIResponseDTO<LogiProjectDataDto>> GetProjectDetails(LogiProjectDTO data, string sessionId)
        {
            var reports = await _logiApiProjectService.GetProjectDetails(data, sessionId);

            return reports;
        }
    }
}
