using NewRelic.Api.Agent;
using Serilog;
using System;
using System.Security.Cryptography.X509Certificates;

namespace EM.BusinessLogic.NetSuite
{
    public static class CertificateLoader
    {
        private static ILogger _logger = Log.Logger.ForContext(typeof(CertificateLoader));

        [Transaction]
        public static X509Certificate2 LoadCertificate(string thumbprint)
        {
            var store = new X509Store(StoreLocation.LocalMachine);
            X509Certificate2 cert = null;
            try
            {
                store.Open(OpenFlags.OpenExistingOnly | OpenFlags.ReadOnly);
                cert = store.Certificates.Find(X509FindType.FindByThumbprint, thumbprint.ToUpper(), false)[0];
                _logger.Information("Certificate was found by thumbprint - {thumbprint}", thumbprint);
                //TODO check the expiry date on the certificate, and if it's less that 1 month - log a warning into NewRelic
            }
            catch (Exception e)
            {
                _logger.Error(e, "Failed to load certificate by thumbprint - {thumbprint}", thumbprint);
            }
            finally
            {
                store.Close();
            }
            return cert;
        }
    }
}
