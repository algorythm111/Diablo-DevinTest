using EM.DTO.Logi;
using EM.DTO.Logi.Datasource;
using EM.DTO.Logi.Enums;
using EM.LogiServices.Common;
using EM.LogiServices.Datasource.Interfaces;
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
        private const string LOGI_DATA_DISCOVERY_URL = "Session/DataDiscoveryToken/";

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
            var headers = await GenerateHeader();
            var result = await _logiAPICallHelper.GetAsync<string>(LOGI_DATA_DISCOVERY_URL, headers);

            var token = new Dictionary<string, IEnumerable<string>>() {
                        { LogiConstants.AUTHORIZATION, new string[] { $"{LogiConstants.BEARER} {result.Result}" } }
                    };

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
            var headers = await GenerateHeader();
            var result = await _logiAPICallHelper.GetAsync<string>(LOGI_DATA_DISCOVERY_URL, headers);

            var token = new Dictionary<string, IEnumerable<string>>() {
                { LogiConstants.AUTHORIZATION, new string[] { $"{LogiConstants.BEARER} {result.Result}" } }
                    };

            var response = await _logiAPICallHelper.GetAsync<LogiDatasourceField>(string.Format(LOGI_DATASOURCE_FIELD, sourceId), token, LogiServiceTypeEnum.Composer);
            return response;
        }

        /// <summary>
        /// Get Security filter for Row
        /// </summary>
        /// <param name="sourceId"></param>
        /// <returns></returns>
        public async Task<LogiAPIResponseDTO<LogiDatasourceFilterDto>> GetDatasourceSecurityFilter(string sourceId)
        {
            var headers = await GenerateHeader();
            var result = await _logiAPICallHelper.GetAsync<string>(LOGI_DATA_DISCOVERY_URL, headers);

            var token = new Dictionary<string, IEnumerable<string>>() {
                        { LogiConstants.AUTHORIZATION, new string[] { $"{LogiConstants.BEARER} {result.Result}" } }
                    };

            var response = await _logiAPICallHelper.GetAsync<LogiDatasourceFilterDto>(string.Format(LOGI_DATASOURCE_FILTER, sourceId), token, LogiServiceTypeEnum.Composer);
            return response;
        }

        /// <summary>
        /// Save datasource security filter for Row
        /// </summary>
        /// <param name="sourceId"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<LogiAPIResponseDTO<LogiFilterRequestDto>> SaveDatasourceSecurityFilter(string sourceId, LogiFilterRequestDto request)
        {
            var headers = await GenerateHeader();
            var result = await _logiAPICallHelper.GetAsync<string>(LOGI_DATA_DISCOVERY_URL, headers);

            var token = new Dictionary<string, IEnumerable<string>>() {
                        { LogiConstants.AUTHORIZATION, new string[] { $"{LogiConstants.BEARER} {result.Result}" } }
                    };

            var response = await _logiAPICallHelper.PostAsync<LogiFilterRequestDto, LogiFilterRequestDto>(request, string.Format(LOGI_DATASOURCE_FILTER, sourceId), token, LogiServiceTypeEnum.Composer);
            return response;
        }

        /// <summary>
        /// Get fields for column restriction
        /// </summary>
        /// <param name="sourceId"></param>
        /// <returns></returns>
        public async Task<LogiAPIResponseDTO<LogiDatasourceSecurityFieldDto>> GetDatasourceSecurityField(string sourceId)
        {
            var headers = await GenerateHeader();
            var result = await _logiAPICallHelper.GetAsync<string>(LOGI_DATA_DISCOVERY_URL, headers);

            var token = new Dictionary<string, IEnumerable<string>>() {
                { LogiConstants.AUTHORIZATION, new string[] { $"{LogiConstants.BEARER} {result.Result}" } }
                    };

            var response = await _logiAPICallHelper.GetAsync<LogiDatasourceSecurityFieldDto>(string.Format(LOGI_DATASOURCE_SECURITY_FIELD, sourceId), token, LogiServiceTypeEnum.Composer);
            return response;
        }
        /// <summary>
        /// Save datasource security field for Column
        /// </summary>
        /// <param name="sourceId"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<LogiAPIResponseDTO<LogiFieldRequestDto>> SaveDatasourceSecurityField(string sourceId, LogiFieldRequestDto request)
        {
            var headers = await GenerateHeader();
            var result = await _logiAPICallHelper.GetAsync<string>(LOGI_DATA_DISCOVERY_URL, headers);

            var token = new Dictionary<string, IEnumerable<string>>() {
                        { LogiConstants.AUTHORIZATION, new string[] { $"{LogiConstants.BEARER} {result.Result}" } }
                    };

            var response = await _logiAPICallHelper.PostAsync<LogiFieldRequestDto, LogiFieldRequestDto>(request, string.Format(LOGI_DATASOURCE_SECURITY_FIELD, sourceId), token, LogiServiceTypeEnum.Composer);
            return response;
        }
        private async Task<Dictionary<string, IEnumerable<string>>> GenerateHeader()
        {
            var token = await _logiAPIUserSessionManagement.GetAdminSessionIdAsync();
            var headers = _logiAPICallHelper.GetAuthHeader(token);
            return headers;
        }


    }
}
