using System;
using System.Web;
using System.Web.Caching;
using EM.DTO.Users;
using Datadog.Trace.Annotations;

namespace EM.UI.MVC.Helpers
{
    public static class UserCache
    {
        /// <summary>
        /// Returns the cached user session for a given bearer token. If not present, null is returned.
        /// </summary>
        /// <param name="bearerToken"></param>
        /// <returns></returns>
        [Trace]
        public static UserSessionDTO GetUserSession(string bearerToken)
        {
            var session = HttpRuntime.Cache.Get(bearerToken) as UserSessionDTO;
            return session;
        }

        /// <summary>
        /// Torches a cached user session for a given bearer token
        /// </summary>
        /// <param name="bearerToken"></param>
        [Trace]
        public static void InvalidateUserSessionCache(string bearerToken)
        {
            HttpRuntime.Cache.Remove(bearerToken);
        }

        /// <summary>
        /// Store a user session into the cache for a given bearer token
        /// </summary>
        /// <param name="bearerToken"></param>
        /// <param name="session"></param>
        [Trace]
        public static void CacheUserSession(string bearerToken, UserSessionDTO session)
        {
            HttpRuntime.Cache.Add(bearerToken,session,null,Cache.NoAbsoluteExpiration,TimeSpan.FromMinutes(30),CacheItemPriority.Default,null);
        }

        [Trace]
        public static void CacheItem(string key, string value, TimeSpan slidingExpirationTime)
        {
            HttpRuntime.Cache.Add(key, value, null, Cache.NoAbsoluteExpiration, slidingExpirationTime, CacheItemPriority.Normal, null);
        }

        [Trace]
        public static string GetCachedItem(string key)
        {
            var item = HttpRuntime.Cache.Get(key);
            if (item != null) return item.ToString();
            return "";
        }

        [Trace]
        public static void InvalidateCachedItem(string key)
        {
            HttpRuntime.Cache.Remove(key);
        }

    }
}