using EM.DTO.Logi.Datasource;
using EM.DTO.Logi.Enums;
using EM.DTO.Logi;
using System.Threading.Tasks;
using System;
using System.Collections.Generic;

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
        Task<LogiAPIResponseDTO<LogiDatasourceRowFilterDto>> GetDatasourceSecurityRowFilters(string sourceId);

        /// <summary>
        /// Save filter for Row
        /// </summary>
        /// <param name="sourceId"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<LogiAPIResponseDTO<LogiRowFilterDto>> SaveDatasourceSecurityRowFilters(string sourceId, LogiRowFilterDto request);

        /// <summary>
        /// Get Field for column restriction
        /// </summary>
        /// <param name="sourceId"></param>
        /// <returns></returns>
        Task<LogiAPIResponseDTO<LogiDatasourceColumnFilterDto>> GetDatasourceSecurityColumnFilters(string sourceId);

        /// <summary>
        /// Save filter for Column
        /// </summary>
        /// <param name="sourceId"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<LogiAPIResponseDTO<LogiColumnFilterDto>> SaveDatasourceSecurityColumnFilters(string sourceId, LogiColumnFilterDto request);
        /// <summary>
        /// Refresh Transform
        /// </summary>
        /// <param name="dataSourceId"></param>
        /// <param name="transformId"></param>
        /// <returns></returns>
        Task<LogiAPIResponseDTO<LogiCheckOutResultDataDTO>> RefreshTransform(Guid dataSourceId, Guid transformId);
        /// <summary>
        /// Get All Datacubes of Project
        /// </summary>
        /// <param name="projectId"></param>
        /// <returns></returns>
        Task<LogiAPIResponseDTO<List<LogiDataCubeInfoDataDTO>>> GetAllDataCubes(Guid projectId);
        /// <summary>
        /// Get Datacube by Id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<LogiAPIResponseDTO<LogiDataCubeDataDTO>> GetDataCube(Guid id);
        /// <summary>
        /// Get All Data Sources
        /// </summary>
        /// <returns></returns>
        Task<LogiAPIResponseDTO<LogiInventoryResponseDTO>> GetAllDataSources();
        /// <summary>
        /// Get Data Source
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<LogiAPIResponseDTO<LogiDatasourceResponseDTO>> GetDataSource(string id);
        /// <summary>
        /// Update Data Source
        /// </summary>
        /// <param name="datasource"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<LogiAPIResponseDTO<LogiDatasourceResponseDTO>> UpdateDataSource(LogiDatasourceResponseDTO datasource, string id);
    }
}
