using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using EM.DTO;
using EM.DTO.Users;
using NewRelic.Api.Agent;

namespace EM.UI.MVC.Helpers
{
    public class CustomCSSHelper
    {
        private readonly API _api;

        public CustomCSSHelper(API api)
        {
            _api = api;
        }

        [Transaction]
        public List<string> GetCustomCSS()
        {
            HttpStatusCode code;
            var result = _api.GetData<MetaData<SiteSessionConfigDTO>>("home/config", null, out code);
            if (result.Data.CSS.Count == 0) return new List<string>();
            var css = result.Data.CSS.ToList();
            return css;
        }

        [Transaction]
        public async Task<List<string>> GetCustomCSSAsync(CancellationToken cancelToken = new CancellationToken())
        {
            var result = await _api.GetDataAsync<SiteSessionConfigDTO>("home/config", cancelToken: cancelToken);
            if (result.StatusCode != HttpStatusCode.OK) return new List<string>();
            if (result.Data.CSS.Count == 0) return new List<string>();
            var css = result.Data.CSS.ToList();
            return css;
        }

    }
}