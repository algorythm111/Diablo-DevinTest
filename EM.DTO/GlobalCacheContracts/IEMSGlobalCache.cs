
using EM.DTO.Users;
using Microsoft.Extensions.Caching.Memory;
using System;

namespace EM.DTO.GlobalCacheContracts
{
    public interface IEMSGlobalCache
    {

        bool SetItemToDBAndCache<TItem>(string key, TItem value, MemoryCacheEntryOptions cacheEntryOptions);

        bool SetItemToCacheOnly<TItem>(string key, TItem Value, MemoryCacheEntryOptions cacheEntryOptions);

        TItem GetCacheValue<TItem>(string key);

        EMSGlobalCacheDTO IsCacheExistsInDB(string key);

        bool RemoveCacheItem(string key);

    }
}
