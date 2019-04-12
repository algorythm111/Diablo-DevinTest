using System;
using System.Net;
using System.Threading;
using System.Threading.Tasks;

namespace EM.UI.MVC.Helpers
{
    public class VersionHelper
    {
        private readonly API _api;

        public VersionHelper(API api)
        {
            _api = api;
        }

        public string GetVersionInfo()
        {
            string versionInfo = UserCache.GetCachedItem("versioninfo");
            if (string.IsNullOrEmpty(versionInfo))
            {
                HttpStatusCode code;
                var data = _api.GetData<string>("home/getversioninfo",null, out code);
                if (data == null) return "";
                versionInfo = string.Format(" -- BE: {0}", data);
                UserCache.CacheItem("versioninfo", versionInfo, new TimeSpan(1, 0, 0, 0));
            }

            return versionInfo;
        }

        public async Task<string> GetVersionInfoAsync(CancellationToken cancelToken = new CancellationToken())
        {
            string versionInfo = UserCache.GetCachedItem("versioninfo");
            if (string.IsNullOrEmpty(versionInfo))
            {
                var data = await _api.GetDataAsync<string>("home/getversioninfo", cancelToken: cancelToken);
                if (data.Data == null) return "";
                versionInfo = string.Format(" -- BE: {0}", data.Data);
                UserCache.CacheItem("versioninfo",versionInfo, new TimeSpan(1,0,0,0));
            }
            
            return versionInfo;
        }
    }
}