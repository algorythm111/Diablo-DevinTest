using EM.DTO.Logi.Datasource;
using EM.DTO.Logi;
using System.Threading.Tasks;
using EM.DTO.Logi.Enums;

namespace EM.BusinessLogic.Interfaces.Logi
{
    public interface ILogiDatasourceService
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
        /// Save filters for Row
        /// </summary>
        /// <param name="sourceId"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<LogiAPIResponseDTO<LogiFilterRequestDto>> SaveDatasourceSecurityFilter(string sourceId, LogiFilterRequestDto request);

        /// <summary>
        /// Get security field for column
        /// </summary>
        /// <param name="sourceId"></param>
        /// <returns></returns>
        Task<LogiAPIResponseDTO<LogiDatasourceSecurityFieldDto>> GetDatasourceSecurityField(string sourceId);

        /// <summary>
        /// Save filters for Column
        /// </summary>
        /// <param name="sourceId"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<LogiAPIResponseDTO<LogiFieldRequestDto>> SaveDatasourceSecurityField(string sourceId, LogiFieldRequestDto request);
    }
}
