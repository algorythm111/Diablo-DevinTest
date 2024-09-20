using EM.DTO.Logi;
using EM.DTO.Logi.Enums;
using EM.LogiServices.Common;
using EM.LogiServices.Composer.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EM.LogiServices.Composer.Services
{
    public class LogiApiComposerService : ILogiAPIComposerService
    {
        private const string LOGI_COMPOSER_GET_BY_NAME = "users/autocomplete";
        private const string LOGI_DATA_DISCOVERY_URL = "Session/DataDiscoveryToken/";
        private readonly ILogiAPICallHelper _logiAPICallHelper;
        public LogiApiComposerService(ILogiAPICallHelper logiAPICallHelper)
        {
            this._logiAPICallHelper = logiAPICallHelper;
        }

        public async Task<LogiAPIResponseDTO<ComposerByName>> GetLogiComposerByName(string name, string adminToken)
        {
            LogiAPIResponseDTO<ComposerByName> response = new LogiAPIResponseDTO<ComposerByName>();
            if (!string.IsNullOrWhiteSpace(adminToken))
            {
                var headers = _logiAPICallHelper.GetAuthHeader(adminToken);
                var result = await _logiAPICallHelper.GetAsync<string>(LOGI_DATA_DISCOVERY_URL, headers);

                var token = new Dictionary<string, IEnumerable<string>>() {
                        { LogiConstants.AUTHORIZATION, new string[] { $"{LogiConstants.BEARER} {result.Result}" } }
                    };
                response = await _logiAPICallHelper.GetAsync<ComposerByName>(LOGI_COMPOSER_GET_BY_NAME + "?query=" + name, token, LogiServiceTypeEnum.Composer);
            }
            return response;
        }
    }
}
