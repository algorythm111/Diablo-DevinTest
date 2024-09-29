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
        Task<LogiAPIResponseDTO<LogiProjectDataDto>> GetProjectDetails(LogiProjectDTO data, string sessionId);
    }
}
