using EM.Services.Security;
using Microsoft.Owin.Security.DataProtection;
using Datadog.Trace.Annotations;

namespace EM.Services.Providers
{
    /// <summary>
    /// Provider for machine key based protection instaed of DPAPI
    /// </summary>
    public class MachineKeyProtectionProvider : IDataProtectionProvider
    {
        /// <summary>
        /// Factor for the protector
        /// </summary>
        /// <param name="purposes"></param>
        /// <returns></returns>
        [Trace]
        public IDataProtector Create(params string[] purposes)
        {
            return new MachineKeyDataProtector(purposes);
        }
    }
}