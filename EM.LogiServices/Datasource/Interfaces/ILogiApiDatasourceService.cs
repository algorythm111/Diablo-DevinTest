using EM.DTO.Logi.Datasource;
using EM.DTO.Logi.Enums;
using EM.DTO.Logi;
using System.Threading.Tasks;

namespace EM.LogiServices.Datasource.Interfaces
{
    public interface ILogiApiDatasourceService
    {

        /// <summary>
        /// Get security ids
        /// </summary>
        /// <param name="sidType"></param>
        /// <returns></returns>
        Task<LogiAPIResponseDTO<LogiSecurityIdsDto>> GetSecurityIds(DatasourceSecurityIdentityType sidType = DatasourceSecurityIdentityType.ALL);

        /// <summary>
        /// Get datasource field
        /// </summary>
        /// <param name="sourceId"></param>
        /// <returns></returns>
        Task<LogiAPIResponseDTO<LogiDatasourceField>> GetDatasourceField(string sourceId);

        /// <summary>
        /// Get Datasource filters
        /// </summary>
        /// <param name="sourceId"></param>
        /// <returns></returns>
        Task<LogiAPIResponseDTO<LogiDatasourceFilterDto>> GetDatasourceSecurityFilter(string sourceId);

        /// <summary>
        /// Save filter for Row
        /// </summary>
        /// <param name="sourceId"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<LogiAPIResponseDTO<LogiFilterRequestDto>> SaveDatasourceSecurityFilter(string sourceId, LogiFilterRequestDto request);

        /// <summary>
        /// Get Field for column restriction
        /// </summary>
        /// <param name="sourceId"></param>
        /// <returns></returns>
        Task<LogiAPIResponseDTO<LogiDatasourceSecurityFieldDto>> GetDatasourceSecurityField(string sourceId);

        /// <summary>
        /// Save filter for Column
        /// </summary>
        /// <param name="sourceId"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<LogiAPIResponseDTO<LogiFieldRequestDto>> SaveDatasourceSecurityField(string sourceId, LogiFieldRequestDto request);
    }
}
