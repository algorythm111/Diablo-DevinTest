using EM.BusinessLogic.Interfaces.Logi;
using EM.DTO.Logi;
using EM.LogiServices.Project.Interfaces;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Services.Logi

{
    public class LogiFileService : ILogiFileService
    {
        private readonly ILogiApiFileService _logiApiFileService;

        public LogiFileService(ILogiApiFileService fileService)
        {
            this._logiApiFileService = fileService;
        }
        /// <summary>
        /// Gets all the dashboard files from Logi Managed Dashboard
        /// </summary>
        /// <param name="data"></param>
        /// <param name="sessionId"></param>
        /// <returns></returns>
        public async Task<LogiAPIResponseDTO<LogiFileDataDto[]>> QueryFilesFromManagedDashboard(LogiFileSystemEntriesOptionsDto data, string sessionId)
        {
            return await this._logiApiFileService.QueryFilesFromManagedDashboard(data, sessionId);
        }
    }
}
