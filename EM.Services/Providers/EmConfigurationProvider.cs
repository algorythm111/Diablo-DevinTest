using EM.Utilities.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EM.Services.Providers
{
    internal class EmConfigurationProvider : IEmConfiguration
    {
        public string Environment { get; set; }
        public string EmailDomain { get; set; }
    }
}