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
            string versionInfo = "";
            HttpStatusCode code;
            var data = _api.GetData<string>("home/getversioninfo",null, out code);
            if (data == null) return "";
            versionInfo = string.Format(" -- BE: {0}", data);
            return versionInfo;
        }

        public async Task<string> GetVersionInfoAsync(CancellationToken cancelToken = new CancellationToken())
        {
            string versionInfo = "";
            var data = await _api.GetDataAsync<string>("home/getversioninfo", cancelToken: cancelToken);
            if (data.Data == null) return "";
            versionInfo = string.Format(" -- BE: {0}", data.Data);                     
            return versionInfo;
        }
    }
}