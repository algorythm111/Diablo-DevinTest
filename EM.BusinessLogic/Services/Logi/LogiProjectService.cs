using EM.BusinessLogic.Interfaces.Logi;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Logi;
using EM.BusinessLogic.Users.Enums;
using EM.DTO.Logi;
using EM.DTO.Logi.Enums;
using EM.LogiServices.Group.Interfaces;
using EM.LogiServices.Project.Interfaces;
using NewRelic.Api.Agent;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Services.Logi

{
    public class LogiProjectService : ILogiProjectService
    {
        private readonly ILogiApiProjectService _logiApiProjectService;

        public LogiProjectService(ILogiApiProjectService projectService)
        {
            this._logiApiProjectService = projectService;
        }

        public async Task<LogiAPIResponseDTO<LogiFileDataDTO>> GetAllManagedProjectItems(LogiProjectDTO data, string sessionId)
        {
            return await this._logiApiProjectService.GetAllManagedProjectItems(data, sessionId);
        }
    }
}
