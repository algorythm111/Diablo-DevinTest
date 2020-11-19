using System;
using System.IO;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace EM.BusinessLogic.NetSuite
{
    public static class CertificateLoader
    {
        private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        public static X509Certificate2 LoadCertificate(string thumbprint)
        {
            var store = new X509Store(StoreLocation.LocalMachine);
            X509Certificate2 cert = null;
            thumbprint = thumbprint.Replace("\u200e", string.Empty).Replace("\u200f", string.Empty).Replace(" ", string.Empty);
            try
            {
                store.Open(OpenFlags.OpenExistingOnly | OpenFlags.ReadOnly);
                foreach(var certFromStore in store.Certificates)
                {
                    if(string.Equals(thumbprint, certFromStore.Thumbprint.Replace("\u200e", string.Empty).Replace("\u200f", string.Empty).Replace(" ", string.Empty),System.StringComparison.OrdinalIgnoreCase))
                    {
                        cert = certFromStore;
                        Log.Info("Cert was found. № - " + thumbprint);
                        break; 
                    }
                }
                if(cert == null)
                {
                    Log.Error("Can not find cert. № - " + thumbprint);
                }
                   
            }
            catch(Exception e)
            {
                Log.Error(e);
            }
            finally
            {
                store.Close();
            }
            return cert;
        }
    }
}
