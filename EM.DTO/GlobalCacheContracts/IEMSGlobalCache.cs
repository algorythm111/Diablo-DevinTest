
using EM.DTO.Users;
using Microsoft.Extensions.Caching.Memory;
using System;

namespace EM.DTO.GlobalCacheContracts
{
    public interface IEMSGlobalCache
    {
        /// <summary>
        /// Save the new/updated Cache details to the Db and Cache
        /// </summary>
        /// <returns>ISaveResult</returns>
        bool SetItemToDBAndCache<TItem>(string key, TItem value, MemoryCacheEntryOptions cacheEntryOptions);
        /// <summary>
        /// Save the new/updated Cache details only to the Cache
        /// </summary>
        /// <returns>ISaveResult</returns>
        bool SetItemToCacheOnly<TItem>(string key, TItem Value, MemoryCacheEntryOptions cacheEntryOptions);
        /// <summary>
        /// Gets the Cache details from the memoryCache
        /// </summary>
        /// <returns>ISaveResult</returns>
        TItem GetCacheValue<TItem>(string key);
        /// <summary>
        /// Fetch the Cache details not specific to any company
        /// </summary>
        /// <returns>ISaveResult</returns>
        EMSGlobalCacheDTO IsCacheExistsInDB(string key);
        /// <summary>
        ///  Deletes the Cache details after token expiry
        /// </summary>
        /// <returns>ISaveResult</returns>
        bool RemoveCacheItem(string key);

    }
}
