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
        Task<LogiAPIResponseDTO<LogiDatasourceRowFilterDto>> GetDatasourceSecurityRowFilters(string sourceId);

        /// <summary>
        /// Save filters for Row
        /// </summary>
        /// <param name="sourceId"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<LogiAPIResponseDTO<LogiRowFilterDto>> SaveDatasourceSecurityRowFilters(string sourceId, LogiRowFilterDto request);

        /// <summary>
        /// Get security field for column
        /// </summary>
        /// <param name="sourceId"></param>
        /// <returns></returns>
        Task<LogiAPIResponseDTO<LogiDatasourceColumnFilterDto>> GetDatasourceSecurityColumnFilters(string sourceId);

        /// <summary>
        /// Save filters for Column
        /// </summary>
        /// <param name="sourceId"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<LogiAPIResponseDTO<LogiColumnFilterDto>> SaveDatasourceSecurityColumnFilters(string sourceId, LogiColumnFilterDto request);

        /// <summary>
        /// Refresh Grant/Participant Attribute Data Cube/ Data Source
        /// </summary>
        /// <param name="attributeName"></param>
        /// <param name="isAdded"></param>
        /// <param name="isParticipantAttribute"></param>
        /// <returns></returns>
        Task<LogiAPIResponseDTO<bool>>  RefreshAttributeCubeAndSource(string attributeName, bool isAdded, bool isParticipantAttribute);
    }
}
