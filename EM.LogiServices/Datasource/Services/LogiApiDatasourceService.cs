using EM.DTO.Logi;
using EM.DTO.Logi.Datasource;
using EM.DTO.Logi.Enums;
using EM.LogiServices.Common;
using EM.LogiServices.Datasource.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EM.LogiServices.Datasource.Services
{
    public class LogiApiDatasourceService : ILogiApiDatasourceService
    {
        private const string LOGI_SECURITY_SID = "security/sids";
        private readonly string LOGI_DATASOURCE_FIELD = "/sources/{0}/fields";
        private readonly string LOGI_DATASOURCE_FILTER = "/sources/{0}/security/filters";
        private readonly string LOGI_DATASOURCE_SECURITY_FIELD = "sources/{0}/security/fields";
        private readonly string LOGI_DATASOURCE_INVENTORY = "inventory?includeItems=ALL&type=SOURCE";
        private readonly string LOGI_DATACUBE = "DataCube/{0}";
        private readonly string LOGI_DATASOURCE = "sources/{0}?suppressWarnings=false&warningTags=";
        private readonly string LOGI_DATACUBE_REFRESH = "DataCube/RefreshTransform";
        private readonly string LOGI_ALL_DATACUBE = "DataCube/QueryDataCubeInfos";
        private readonly ILogiAPICallHelper _logiAPICallHelper;
        private readonly ILogiAPIUserSessionManagement _logiAPIUserSessionManagement;

        public LogiApiDatasourceService(ILogiAPICallHelper logiAPICallHelper, ILogiAPIUserSessionManagement logiAPIUserSessionManagement)
        {
            this._logiAPICallHelper = logiAPICallHelper;
            this._logiAPIUserSessionManagement = logiAPIUserSessionManagement;
        }

        /// <summary>
        /// Get Security Ids for both Row and Column
        /// </summary>
        /// <param name="sidType"></param>
        /// <returns></returns>
        public async Task<LogiAPIResponseDTO<LogiSecurityIdsDto>> GetSecurityIds(DatasourceSecurityIdentityType sidType = DatasourceSecurityIdentityType.ALL)
        {
            var token = await _logiAPIUserSessionManagement.GetDataDiscoveryToken();

            var response = await _logiAPICallHelper.GetAsync<LogiSecurityIdsDto>(LOGI_SECURITY_SID + "?sidTypes=" + sidType.ToString(), token, LogiServiceTypeEnum.Composer);
            return response;
        }

        /// <summary>
        /// Get Datasource field for both Row and Column
        /// </summary>
        /// <param name="sourceId"></param>
        /// <returns></returns>
        public async Task<LogiAPIResponseDTO<LogiDatasourceField>> GetDatasourceField(string sourceId)
        {
            var token = await _logiAPIUserSessionManagement.GetDataDiscoveryToken();

            var response = await _logiAPICallHelper.GetAsync<LogiDatasourceField>(string.Format(LOGI_DATASOURCE_FIELD, sourceId), token, LogiServiceTypeEnum.Composer);
            return response;
        }

        /// <summary>
        /// Get Security filter for Row
        /// </summary>
        /// <param name="sourceId"></param>
        /// <returns></returns>
        public async Task<LogiAPIResponseDTO<LogiDatasourceRowFilterDto>> GetDatasourceSecurityRowFilters(string sourceId)
        {
            var token = await _logiAPIUserSessionManagement.GetDataDiscoveryToken();

            var response = await _logiAPICallHelper.GetAsync<LogiDatasourceRowFilterDto>(string.Format(LOGI_DATASOURCE_FILTER, sourceId), token, LogiServiceTypeEnum.Composer);
            return response;
        }

        /// <summary>
        /// Save datasource security filter for Row
        /// </summary>
        /// <param name="sourceId"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<LogiAPIResponseDTO<LogiRowFilterDto>> SaveDatasourceSecurityRowFilters(string sourceId, LogiRowFilterDto request)
        {
            var token = await _logiAPIUserSessionManagement.GetDataDiscoveryToken();

            var response = await _logiAPICallHelper.PostAsync<LogiRowFilterDto, LogiRowFilterDto>(request, string.Format(LOGI_DATASOURCE_FILTER, sourceId), token, LogiServiceTypeEnum.Composer);
            return response;
        }

        /// <summary>
        /// Get fields for column restriction
        /// </summary>
        /// <param name="sourceId"></param>
        /// <returns></returns>
        public async Task<LogiAPIResponseDTO<LogiDatasourceColumnFilterDto>> GetDatasourceSecurityColumnFilters(string sourceId)
        {
            var token = await _logiAPIUserSessionManagement.GetDataDiscoveryToken();

            var response = await _logiAPICallHelper.GetAsync<LogiDatasourceColumnFilterDto>(string.Format(LOGI_DATASOURCE_SECURITY_FIELD, sourceId), token, LogiServiceTypeEnum.Composer);
            return response;
        }
        /// <summary>
        /// Save datasource security field for Column
        /// </summary>
        /// <param name="sourceId"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<LogiAPIResponseDTO<LogiColumnFilterDto>> SaveDatasourceSecurityColumnFilters(string sourceId, LogiColumnFilterDto request)
        {
            var token = await _logiAPIUserSessionManagement.GetDataDiscoveryToken();
            var response = await _logiAPICallHelper.PostAsync<LogiColumnFilterDto, LogiColumnFilterDto>(request, string.Format(LOGI_DATASOURCE_SECURITY_FIELD, sourceId), token, LogiServiceTypeEnum.Composer);
            return response;
        }

       /// <summary>
       /// Refresh Transform
       /// </summary>
       /// <param name="dataSourceId"></param>
       /// <param name="transformId"></param>
       /// <returns></returns>
        public async Task<LogiAPIResponseDTO<LogiCheckOutResultDataDTO>> RefreshTransform(Guid dataSourceId, Guid transformId)
        {
            var adminToken = await _logiAPICallHelper.GetAdminLoginToken();
            var adminHeaders = _logiAPICallHelper.GetAuthHeader(adminToken);
            var response = await _logiAPICallHelper.PutAsync<Guid, LogiCheckOutResultDataDTO>( transformId, LOGI_DATACUBE_REFRESH + "/" + dataSourceId, adminHeaders);
            return response;
        }

        /// <summary>
        /// Get All Datacubes of Project
        /// </summary>
        /// <param name="projectId"></param>
        /// <returns></returns>
        public async Task<LogiAPIResponseDTO<List<LogiDataCubeInfoDataDTO>>> GetAllDataCubes(Guid projectId)
        {
            var adminToken = await _logiAPICallHelper.GetAdminLoginToken();
            var adminHeaders = _logiAPICallHelper.GetAuthHeader(adminToken);
            LogiQueryDataCubeInfosOptionsDTO logiQueryDataCubeInfosOptionsDTO = new LogiQueryDataCubeInfosOptionsDTO
            {
                ProjectId = projectId
            };
            var response = await _logiAPICallHelper.PostAsync<LogiQueryDataCubeInfosOptionsDTO, List<LogiDataCubeInfoDataDTO>>(logiQueryDataCubeInfosOptionsDTO, LOGI_ALL_DATACUBE, adminHeaders);
            return response;
        }

        /// <summary>
        /// Get Data Cube by Id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<LogiAPIResponseDTO<LogiDataCubeDataDTO>> GetDataCube(Guid id)
        {
            var adminToken = await _logiAPICallHelper.GetAdminLoginToken();
            var adminHeaders = _logiAPICallHelper.GetAuthHeader(adminToken);
            var response = await _logiAPICallHelper.GetAsync<LogiDataCubeDataDTO>(string.Format(LOGI_DATACUBE, id), adminHeaders);
            return response;
        }

        /// <summary>
        /// Get All Data Sources
        /// </summary>
        /// <returns></returns>
        public async Task<LogiAPIResponseDTO<LogiInventoryResponseDTO>> GetAllDataSources()
        {
            var adminToken = await _logiAPIUserSessionManagement.GetDataDiscoveryToken();
            var response = await _logiAPICallHelper.GetAsync<LogiInventoryResponseDTO>(LOGI_DATASOURCE_INVENTORY, adminToken, LogiServiceTypeEnum.Composer);
            return response;
        }

        /// <summary>
        /// Get Data Source
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<LogiAPIResponseDTO<LogiDatasourceResponseDTO>> GetDataSource(string id)
        {
            var adminToken = await _logiAPIUserSessionManagement.GetDataDiscoveryToken();
            var response = await _logiAPICallHelper.GetAsync<LogiDatasourceResponseDTO>(string.Format(LOGI_DATASOURCE, id), adminToken, LogiServiceTypeEnum.Composer);
            return response;
        }

        /// <summary>
        /// Update Data Source
        /// </summary>
        /// <param name="datasource"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<LogiAPIResponseDTO<LogiDatasourceResponseDTO>> UpdateDataSource(LogiDatasourceResponseDTO datasource, string id)
        {
            var adminToken = await _logiAPIUserSessionManagement.GetDataDiscoveryToken();
            var response = await _logiAPICallHelper.PutAsync<LogiDatasourceResponseDTO, LogiDatasourceResponseDTO>(datasource, string.Format(LOGI_DATASOURCE, id), adminToken, LogiServiceTypeEnum.Composer);
            return response;
        }
    }
}
