using System.IO;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace EM.BusinessLogic.NetSuite
{
    public static class CertificateLoader
    {
        private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        public static X509Certificate2 LoadPrivateCertificate(string thumbprint)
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
                        Log.Info("Private cert was found for SAML signing");
                        break; 
                    }
                }
                if(cert == null)
                {
                    Log.Error("Can not find private cert.");
                }
                   
            }
            finally
            {
                store.Close();
            }
            return cert;
        }
        public static X509Certificate2 LoadPublicCertificate(string certificate)
        {
            byte[] file = Encoding.ASCII.GetBytes(certificate);
            var cert = new X509Certificate2();
            try
            {                
                cert.Import(file);
                Log.Info("Public cert was loaded for SAML encrypt");
            }
            catch 
            {
                Log.Error("Can not find public cert");
                return null;
            }
            
            return cert;
        }
    }
}
