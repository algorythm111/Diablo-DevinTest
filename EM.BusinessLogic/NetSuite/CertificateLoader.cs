using Datadog.Trace.Annotations;
using Serilog;
using System;
using System.Security.Cryptography.X509Certificates;

namespace EM.BusinessLogic.NetSuite
{
    public static class CertificateLoader
    {
        private static ILogger _logger = Log.Logger.ForContext(typeof(CertificateLoader));
        private const string SAML_CERT_PREFIX_FOR_LOGGER = "[SAMLSSO][CERT]";

        [Trace]
        public static X509Certificate2 LoadCertificate(string thumbprint)
        {
            var store = new X509Store(StoreLocation.LocalMachine);
            X509Certificate2 cert = null;
            try
            {
                store.Open(OpenFlags.OpenExistingOnly | OpenFlags.ReadOnly);
                cert = store.Certificates.Find(X509FindType.FindByThumbprint, thumbprint.ToUpper(), false)[0];
                _logger.Information(SAML_CERT_PREFIX_FOR_LOGGER + "Certificate was found by thumbprint - {thumbprint}", thumbprint);
            }
            catch (Exception e)
            {
                _logger.Error(e, SAML_CERT_PREFIX_FOR_LOGGER + "Failed to load certificate by thumbprint - {thumbprint}", thumbprint);
                throw;
            }
            finally
            {
                store.Close();
            }
            return cert;
        }
    }
}
