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

        /// <summary>
        /// Get security ids
        /// </summary>
        /// <param name="sidType"></param>
        /// <returns></returns>
        public async Task<LogiAPIResponseDTO<LogiSecurityIdsDto>> GetSecurityIds(DatasourceSecurityIdentityType sidType = DatasourceSecurityIdentityType.ALL)
        {
            return await _logiAPIDatasourceService.GetSecurityIds(sidType);
        }

        /// <summary>
        /// Get datasource field
        /// </summary>
        /// <param name="sourceId"></param>
        /// <returns></returns>
        public async Task<LogiAPIResponseDTO<LogiDatasourceField>> GetDatasourceField(string sourceId)
        {
            return await _logiAPIDatasourceService.GetDatasourceField(sourceId);
        }

        /// <summary>
        /// Get Datasource filters
        /// </summary>
        /// <param name="sourceId"></param>
        /// <returns></returns>
        public async Task<LogiAPIResponseDTO<LogiDatasourceRowFilterDto>> GetDatasourceSecurityRowFilters(string sourceId)
        {
            return await _logiAPIDatasourceService.GetDatasourceSecurityRowFilters(sourceId);
        }

        /// <summary>
        /// Save filters for Row
        /// </summary>
        /// <param name="sourceId"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<LogiAPIResponseDTO<LogiRowFilterDto>> SaveDatasourceSecurityRowFilters(string sourceId, LogiRowFilterDto request)
        {
            return await _logiAPIDatasourceService.SaveDatasourceSecurityRowFilters(sourceId, request);
        }

        /// <summary>
        /// Get security field for column
        /// </summary>
        /// <param name="sourceId"></param>
        /// <returns></returns>
        public async Task<LogiAPIResponseDTO<LogiDatasourceSecurityFieldDto>> GetDatasourceSecurityColumnFilters(string sourceId)
        {
            return await _logiAPIDatasourceService.GetDatasourceSecurityColumnFilters(sourceId);
        }

        /// <summary>
        /// Save filters for Column
        /// </summary>
        /// <param name="sourceId"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<LogiAPIResponseDTO<LogiColumnFilterDto>> SaveDatasourceSecurityColumnFilters(string sourceId, LogiColumnFilterDto request)
        {
            return await _logiAPIDatasourceService.SaveDatasourceSecurityColumnFilters(sourceId, request);
        }
    }
}
