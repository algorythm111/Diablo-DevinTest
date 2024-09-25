
using EM.BusinessLogic.Interfaces.Logi;
using EM.DTO.GlobalCacheContracts;
using EM.DTO.Users;
using EM.Utilities.Extensions;
using Microsoft.Extensions.Caching.Memory;
using Newtonsoft.Json;
using System;


namespace EM.Services.Providers
{
    public class EMSGlobalCacheProvider : IEMSGlobalCache
    {
        private readonly IMemoryCache _memoryCache;
        private readonly IEMSAppGlobalCacheRepository _eMSAppGlobalCacheRepository;
        private const string ADMINTOKEN = "ADMIN_TOKEN";
        private string _key = "EF629118A2DE549FB390680E26D85AFA"; // ConfigurationManager.AppSettings[LogiConstants.LOGI_SYM_KEY];

        public EMSGlobalCacheProvider(IMemoryCache memoryCache, IEMSAppGlobalCacheRepository eMSAppGlobalCacheRepository)
        {
            _memoryCache = memoryCache;
            this._eMSAppGlobalCacheRepository = eMSAppGlobalCacheRepository;
        }

        public TItem GetCacheValue<TItem>(string key)
        {
            TItem response;
            this._memoryCache.TryGetValue<TItem>(ADMINTOKEN, out response);
            return response;
        }

        public bool RemoveCacheItem(string key)
        {
            var result = this._eMSAppGlobalCacheRepository.DeleteSelectedGlobalCacheDetails(key);
            if (result != null && result.RecordsChanged > 0)
            {
                this._memoryCache.Remove(key);
                return true;
            }

            return false;
        }

        public EMSGlobalCacheDTO IsCacheExistsInDB(string key)
        {
            return this._eMSAppGlobalCacheRepository.GetGlobalCacheDetails(key);
        }
        public bool SetItemToDBAndCache<TItem>(string key, TItem Value, MemoryCacheEntryOptions cacheEntryOptions)
        {
            var data = new EMSGlobalCacheDTO();
            data.CacheKey = key;
            data.CacheValue = JsonConvert.SerializeObject(Value);
            data.CacheExpiry = DateTime.UtcNow.Add((TimeSpan)cacheEntryOptions.AbsoluteExpirationRelativeToNow);
            data.CompanyID = 0;
            var saveResult = this._eMSAppGlobalCacheRepository.SaveNewGlobalCacheDetails(data);
            if (saveResult.RecordsChanged > 0)
            {
                var response = this._memoryCache.Set(ADMINTOKEN, Value, cacheEntryOptions);
                return (response != null ? true : false);
            }
            return false;
        }

        public bool SetItemToCacheOnly<TItem>(string key, TItem Value, MemoryCacheEntryOptions cacheEntryOptions)
        {
            var response = this._memoryCache.Set(ADMINTOKEN, Value, cacheEntryOptions);
            return (response != null ? true : false);
        }

    }
}