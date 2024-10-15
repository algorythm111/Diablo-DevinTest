using System.Web.Security;
using Microsoft.Owin.Security.DataProtection;
using Datadog.Trace.Annotations;

namespace EM.Services.Security
{
    /// <summary>
    /// Alternative to ASP Identity DPAPI protection
    /// </summary>
    public class MachineKeyDataProtector : IDataProtector
    {
        private readonly string[] _purposes;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="purposes"></param>
        public MachineKeyDataProtector(string[] purposes)
        {
            _purposes = purposes;
        }

        /// <summary>
        /// How data is encrypted
        /// </summary>
        /// <param name="userData">What you are encrypting</param>
        /// <returns></returns>
        [Trace]
        public byte[] Protect(byte[] userData)
        {
            return MachineKey.Protect(userData, _purposes);
        }

        /// <summary>
        /// How data is unencrypted
        /// </summary>
        /// <param name="protectedData">encrypted data</param>
        /// <returns></returns>
        [Trace]
        public byte[] Unprotect(byte[] protectedData)
        {
            return MachineKey.Unprotect(protectedData, _purposes);
        }
    }
}