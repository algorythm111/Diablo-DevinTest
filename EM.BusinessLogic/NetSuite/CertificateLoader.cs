using System.IO;
using System.Linq;
using System.Security;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace EM.BusinessLogic.NetSuite
{
    public class CertificateLoader
    {
        /// <summary>
        /// Important - you can't get at the private key this way
        /// </summary>
        /// <returns></returns>
        public X509Certificate2 LoadPrivateCertificate()
        {
            var path = Path.Combine(Path.GetDirectoryName(Path.GetDirectoryName(Directory.GetCurrentDirectory())), @"Files\private.pfx");
            byte[] file = File.ReadAllBytes(path);
            var cert = new X509Certificate2(file, "password", X509KeyStorageFlags.PersistKeySet);
            return cert;
        }
        public X509Certificate2 LoadPublicCertificate()
        {
            string certificate = "-----BEGIN CERTIFICATE-----\n" +
                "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" +
                "\n-----END CERTIFICATE-----";

            //var path = Path.Combine(Path.GetDirectoryName(Path.GetDirectoryName(Directory.GetCurrentDirectory())), @"Files\public.cer");
            byte[] file = Encoding.ASCII.GetBytes(certificate);
            var cert = new X509Certificate2();
            cert.Import(file);
            return cert;
        }
    }
}
