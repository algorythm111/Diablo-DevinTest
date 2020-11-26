using Serilog;
using System;
using System.Security.Cryptography.X509Certificates;

namespace EM.BusinessLogic.NetSuite
{
    public static class CertificateLoader
    {
        private static ILogger _logger = Log.Logger.ForContext(typeof(CertificateLoader));

        public static X509Certificate2 LoadCertificate(string thumbprint)
        {
            var store = new X509Store(StoreLocation.LocalMachine);
            X509Certificate2 cert = null;
            thumbprint = ModifyThumbprint(thumbprint);
            try
            {
                store.Open(OpenFlags.OpenExistingOnly | OpenFlags.ReadOnly);
                foreach (var certFromStore in store.Certificates)
                {
                    if (string.Equals(thumbprint, ModifyThumbprint(certFromStore.Thumbprint), System.StringComparison.OrdinalIgnoreCase))
                    {
                        cert = certFromStore;
                        _logger.Information("Cert was found. № - " + thumbprint);
                        break;
                    }
                }
                if (cert == null)
                {
                    _logger.Error("Can not find cert. № - " + thumbprint);
                }
            }
            catch (Exception e)
            {
                _logger.Error("Can not load certificate",e);
            }
            finally
            {
                store.Close();
            }
            return cert;
        }

        private static string ModifyThumbprint(string thumbprint)
        {
            //Somerimes thumbprints have invisible characters, remove them
            return thumbprint.Replace("\u200e", string.Empty).Replace("\u200f", string.Empty).Replace(" ", string.Empty);
        }
    }
}
