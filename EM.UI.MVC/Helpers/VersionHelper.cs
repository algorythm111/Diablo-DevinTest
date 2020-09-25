using System;
using System.Net;
using System.Threading;
using System.Threading.Tasks;

namespace EM.UI.MVC.Helpers
{
    public class VersionHelper
    {
        private static string cachedVersionInfo = null;

        private readonly API _api;

        public VersionHelper(API api)
        {
            _api = api;
        }

        public string GetVersionInfo()
        {
            if (!string.IsNullOrEmpty(cachedVersionInfo))
            {
                return cachedVersionInfo;
            }

            HttpStatusCode code;
            var data = _api.GetData<string>("home/getversioninfo",null, out code);
            if (data == null) return "";
            cachedVersionInfo = string.Format(" -- BE: {0}", data);
            return cachedVersionInfo;
        }

        public async Task<string> GetVersionInfoAsync(CancellationToken cancelToken = new CancellationToken())
        {
            if (!string.IsNullOrEmpty(cachedVersionInfo))
            {
                return cachedVersionInfo;
            }

            var data = await _api.GetDataAsync<string>("home/getversioninfo", cancelToken: cancelToken);
            if (data.Data == null) return "";
            cachedVersionInfo = string.Format(" -- BE: {0}", data.Data);
            return cachedVersionInfo;
        }
    }
}