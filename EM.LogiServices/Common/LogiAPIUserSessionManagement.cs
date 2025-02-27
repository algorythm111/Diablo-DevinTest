
using EM.DTO.GlobalCacheContracts;
using EM.DTO.Logi;
using Microsoft.Extensions.Caching.Memory;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web;

namespace EM.LogiServices.Common
{
    public class LogiAPIUserSessionManagement : ILogiAPIUserSessionManagement
    {
        private const string ADMINTOKEN = "ADMIN_TOKEN";
        private readonly IEMSGlobalCache eMSGlobalCache;
        private readonly ILogiAPICallHelper _logiAPICallHelper;
        private string _key = "EF629118A2DE549FB390680E26D85AFA";
        private const string ISVALIDSESSION_ROUTE = "Session/IsValid/";
        private const string KEEPALIVE_ROUTE = "Session/KeepAlive/";
        private const string GETSESSION_ROUTE = "Session/GetSession/";
        private const string DELETESESSION_ROUTE = "Session/Current/";
        private const string LOGI_DATA_DISCOVERY_URL = "Session/DataDiscoveryToken/";

        public string SetKey
        {
            set { _key = value; }
        }


        public LogiAPIUserSessionManagement(IEMSGlobalCache eMSGlobalCache, ILogiAPICallHelper logiAPICallHelper)
        {
            this.eMSGlobalCache = eMSGlobalCache;
            _logiAPICallHelper = logiAPICallHelper;
        }

        /// <summary>
        /// Delete UserSession 
        /// /// </summary>
        /// <param name="sessionId"></param>
        /// <returns></returns>
        public async Task<LogiAPIResponseDTO<bool>> DeleteUserSessionAsync(string sessionId)
        {
            var headers = _logiAPICallHelper.GetAuthHeader(sessionId);
            return await this._logiAPICallHelper.GetAsync<bool>(DELETESESSION_ROUTE, headers);
        }

        /// <summary>
        /// Get Admin SessionToken
        /// </summary>
        /// <returns></returns>
        public async Task<string> GetAdminSessionIdAsync()
        {
            string token = null;
            string freshToken = null;
            var cacheValue = this.eMSGlobalCache.GetCacheValue<string>(ADMINTOKEN);
            if (!string.IsNullOrWhiteSpace(cacheValue))
            {
                token = SymmetricKeyEncryptDecrypt.DecryptString(_key, cacheValue);
            }
            else // If value not in case than first check in Db
            {
                var dbCacheItem = this.eMSGlobalCache.IsCacheExistsInDB(ADMINTOKEN);
                //DateTime expiry of the cache fetch from DB is in UTC hence, comaring it to UTC without converting to universal time
                //DateTime.Compare(date1,date2) > 0 when date1 is later than date2. 
                if (dbCacheItem != null && !string.IsNullOrWhiteSpace(dbCacheItem.CacheValue) && DateTime.Compare(dbCacheItem.CacheExpiry, DateTime.UtcNow) > 0)
                {
                    var timeSpan = (dbCacheItem.CacheExpiry - DateTime.UtcNow).TotalMinutes;
                    var cacheEntryOptions = new MemoryCacheEntryOptions().SetAbsoluteExpiration(TimeSpan.FromMinutes(timeSpan)).RegisterPostEvictionCallback(this.AdminTokenExpiryCallback);
                    this.eMSGlobalCache.SetItemToCacheOnly<string>(ADMINTOKEN, token, cacheEntryOptions);
                    token = SymmetricKeyEncryptDecrypt.DecryptString(_key, JsonConvert.DeserializeObject(dbCacheItem.CacheValue).ToString());
                }
                else // If the value dont exist both in Db and Cache than create a fresh token
                {
                    freshToken = await GetFreshAdminTokenAndUpdateCache();
                }
            }
            if(string.IsNullOrWhiteSpace(freshToken))
            {
                //cross validating if the old token is valid even though it has not expired.
                //This check is to avoid when same admin user logs in manually to LOGI app and makes the old token invalid.
                var isValid = await IsValidSessionAsync(token);
                if (!isValid.Result)
                {
                    //if invalid token, regenerating a new token
                    freshToken = await GetFreshAdminTokenAndUpdateCache();
                }
                else { return token; }
            }
            return freshToken;
        }


        /// <summary>
        /// Get Session Detail which we need to read info live like valid until etc.
        /// </summary>
        /// <param name="sessionId"></param>
        /// <returns></returns>
        public async Task<LogiAPIResponseDTO<LogiSessionDataDTO>> GetSessionDetailAsync(string sessionId)
        {
            var getSessionOptionsDto = new LogiGetSessionOptionsDTO() { SessionId = new Guid(sessionId) };
            var headers = _logiAPICallHelper.GetAuthHeader(sessionId);
            return await this._logiAPICallHelper.PostAsync<LogiGetSessionOptionsDTO, LogiSessionDataDTO>(getSessionOptionsDto, GETSESSION_ROUTE, headers);
        }

        /// <summary>
        /// Check if a given session id is valid or not
        /// </summary>
        /// <param name="sessionId"></param>
        /// <returns></returns>
        public async Task<LogiAPIResponseDTO<bool>> IsValidSessionAsync(string sessionId)
        {
            var sessionDto = new LogiIsSessionValidDTO() { OverrideSessionId = new Guid(sessionId) };
            var headers = _logiAPICallHelper.GetAuthHeader(sessionId);
            return await this._logiAPICallHelper.PostAsync<LogiIsSessionValidDTO, bool>(sessionDto, ISVALIDSESSION_ROUTE, headers);
        }

        /// <summary>
        /// Call Keep Alive to increase the session LIfe time
        /// </summary>
        /// <param name="sessionId"></param>
        /// <returns></returns>
        public async Task<LogiAPIResponseDTO<bool>> KeepAlive(string sessionId)
        {
            var keepAliveSessionOptionsDto = new LogiKeepAliveSessionOptionsDTO() { SessionId = new Guid(sessionId) };
            var headers = _logiAPICallHelper.GetAuthHeader(sessionId);
            return await this._logiAPICallHelper.PostAsync<LogiKeepAliveSessionOptionsDTO, bool>(keepAliveSessionOptionsDto, KEEPALIVE_ROUTE, headers);

        }

        public LogiServiceResponseDTO<string> CheckLogiSessionIdFromEMSessionValues()
        {
            var result = new LogiServiceResponseDTO<string>();
            if (HttpContext.Current.Items.Contains("LogiSessionId"))
            {
                var sessionVale = HttpContext.Current.Items["LogiSessionId"].ToString();
                result.Result = !string.IsNullOrWhiteSpace(sessionVale) ? sessionVale : "";
            }

            return result;
        }

        public void AdminTokenExpiryCallback(object cacheKey, object cacheValue, EvictionReason evictionReason, object state)
        {
            var key = cacheKey.ToString();
            if (key == ADMINTOKEN && evictionReason == EvictionReason.Expired)
            {
                this.GetFreshAdminTokenAndUpdateCache().GetAwaiter();
            }
        }

        public async Task<string> GetFreshAdminTokenAndUpdateCache()
        {
            var token = await this._logiAPICallHelper.GetAdminLoginToken();
            var sessionDetails = await this.GetSessionDetailAsync(token);
            if (!string.IsNullOrWhiteSpace(token) && sessionDetails != null && sessionDetails.IsSuccess)
            {
                var cipherText = SymmetricKeyEncryptDecrypt.EncryptString(_key, token);
                var timeSpan = (sessionDetails.Result.ValidUntil.ToUniversalTime() - DateTime.UtcNow).TotalMinutes;
                var cacheEntryOptions = new MemoryCacheEntryOptions().SetAbsoluteExpiration(TimeSpan.FromMinutes(timeSpan)).RegisterPostEvictionCallback(this.AdminTokenExpiryCallback);
                this.eMSGlobalCache.RemoveCacheItem(ADMINTOKEN);
                this.eMSGlobalCache.SetItemToDBAndCache<string>(ADMINTOKEN, cipherText, cacheEntryOptions);
            }

            return token;
        }

        /// <summary>
        /// Generate Header With AdminToken
        /// </summary>
        /// <returns></returns>
        public async Task<Dictionary<string, IEnumerable<string>>> GenerateHeaderWithAdminToken()
        {
            var token = await this.GetAdminSessionIdAsync();
            return _logiAPICallHelper.GetAuthHeader(token);
        }

        /// <summary>
        /// Get DataDiscovery Token
        /// </summary>
        /// <returns></returns>
        public async Task<Dictionary<string, IEnumerable<string>>> GetDataDiscoveryToken()
        {
            var headers = await GenerateHeaderWithAdminToken();
            var result = await _logiAPICallHelper.GetAsync<string>(LOGI_DATA_DISCOVERY_URL, headers);

            return new Dictionary<string, IEnumerable<string>>() {
                        { LogiConstants.AUTHORIZATION, new string[] { $"{LogiConstants.BEARER} {result.Result}" } }
                    };
        }
    }
}
