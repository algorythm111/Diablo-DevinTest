using NewRelic.Api.Agent;
using System.Net;
using System.Threading;
using System.Threading.Tasks;

namespace EM.UI.MVC.Helpers
{
    public class VersionHelper
    {
        private readonly API _api;
        private readonly Serilog.ILogger _logger;

        public VersionHelper(API api, Serilog.ILogger logger)
        {
            _api = api;
            this._logger = logger;
        }

        [Transaction]
        public string GetVersionInfo()
        {
            string versionInfo = "";
            HttpStatusCode code;
            _logger.Debug("Invoking home/getversioninfo from VersionHelper");
            var data = _api.GetData<string>("home/getversioninfo",null, out code);
            if (data == null)
            {
                _logger.Debug("Returned data is null! Returning empty string");
                return "";
            }

            versionInfo = string.Format(" -- BE: {0}", data);
            _logger.Debug("Returned version info: {versionInfo}", versionInfo);
            
            return versionInfo;
        }

        [Transaction]
        public async Task<string> GetVersionInfoAsync(CancellationToken cancelToken = new CancellationToken())
        {
            _logger.Verbose("Invoking home/getversioninfo from VersionHelper (InfoAsync)");
            var data = await _api.GetDataAsync<string>("home/getversioninfo", cancelToken: cancelToken);
            _logger.Debug("Response of home/getversioninfo: {data}", data);
            if (data.Data == null) 
            {
                _logger.Debug("Returned data is null! Returning empty string");
                return "";
            }

            string versionInfo = string.Format(" -- BE: {0}", data.Data);
            _logger.Debug("Returned version info: {versionInfo}", versionInfo);
            return versionInfo;
        }
    }
}