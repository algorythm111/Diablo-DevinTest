using EM.BusinessLogic.Interfaces.Logi;
using EM.DTO.Logi;
using EM.DTO.Logi.Datasource;
using EM.DTO.Logi.Enums;
using EM.LogiServices.Datasource.Interfaces;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Services.Logi
{
    public class LogiDatasourceService : ILogiDatasourceService
    {
        private readonly ILogiApiDatasourceService _logiAPIDatasourceService;

        public LogiDatasourceService(ILogiApiDatasourceService logiAPIDatasourceService)
        {
            this._logiAPIDatasourceService = logiAPIDatasourceService;  
        }

        public async Task<LogiAPIResponseDTO<LogiSecurityIdsDto>> GetSecurityIds(DatasourceSecurityIdentityType sidType = DatasourceSecurityIdentityType.ALL)
        {
            return await _logiAPIDatasourceService.GetSecurityIds(sidType);
        }

        public async Task<LogiAPIResponseDTO<LogiDatasourceField>> GetDatasourceField(string sourceId)
        {
            return await _logiAPIDatasourceService.GetDatasourceField(sourceId);
        }

        public async Task<LogiAPIResponseDTO<LogiDatasourceFilterDto>> GetDatasourceSecurityFilter(string sourceId)
        {
            return await _logiAPIDatasourceService.GetDatasourceSecurityFilter(sourceId);
        }

        public async Task<LogiAPIResponseDTO<LogiFilterRequestDto>> SaveDatasourceSecurityFilter(string sourceId, LogiFilterRequestDto request)
        {
            return await _logiAPIDatasourceService.SaveDatasourceSecurityFilter(sourceId, request);
        }

        public async Task<LogiAPIResponseDTO<LogiDatasourceSecurityFieldDto>> GetDatasourceSecurityField(string sourceId)
        {
            return await _logiAPIDatasourceService.GetDatasourceSecurityField(sourceId);
        }

        public async Task<LogiAPIResponseDTO<LogiFieldRequestDto>> SaveDatasourceSecurityField(string sourceId, LogiFieldRequestDto request)
        {
            return await _logiAPIDatasourceService.SaveDatasourceSecurityField(sourceId, request);
        }
    }
}
