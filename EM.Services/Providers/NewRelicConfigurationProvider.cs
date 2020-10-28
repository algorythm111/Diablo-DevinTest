using Certent.EM.AppMonitoring.NewRelic.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EM.Services.Providers
{
    internal class NewRelicConfigurationProvider : INewRelicConfiguration
    {
        public string AccountId { get; set; }
        public string ApiKey { get; set; }
        public Uri ApiBaseUrl { get; set; }
    }
}