using System.IO;
using System.Linq;
using System.Security;
using System.Security.Cryptography.X509Certificates;
using EM.Entities;
using Oracle.ManagedDataAccess.Client;

namespace EM.Tests.Helpers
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
            var password = new SecureString();
            "password".ToCharArray().ToList().ForEach(x => password.AppendChar(x));
            var cert = new X509Certificate2(file, password, X509KeyStorageFlags.MachineKeySet);
            return cert;
        }

        public X509Certificate2 LoadPublicCertificate()
        {
            var path = Path.Combine(Path.GetDirectoryName(Path.GetDirectoryName(Directory.GetCurrentDirectory())), @"Files\public.cer");
            byte[] file = File.ReadAllBytes(path);
            var cert = new X509Certificate2();
            cert.Import(file);
            return cert;
        }

        public string LoadPublicCertificateString()
        {
            var path = Path.Combine(Path.GetDirectoryName(Path.GetDirectoryName(Directory.GetCurrentDirectory())), @"Files\public.cer");
            string certData = File.ReadAllText(path);
            return certData;
        }

        /// <summary>
        /// Utility that uses LoadPrivateCert code to persist the PK
        /// </summary>
        /// <param name="privateCertId"></param>
        public void StagePrivateCert(decimal privateCertId)
        {
            // stage the DB
            decimal certId = privateCertId;

            var path = Path.Combine(Path.GetDirectoryName(Path.GetDirectoryName(Directory.GetCurrentDirectory())), @"Files\private.pfx");
            byte[] file = File.ReadAllBytes(path);
            var password = new SecureString();
            "password".ToCharArray().ToList().ForEach(x => password.AppendChar(x));
            var cert = new X509Certificate2(file, password, X509KeyStorageFlags.MachineKeySet);


            var p1 = new OracleParameter("PRIVATECERTID", certId);
            var p2 = new OracleParameter("KEYDATA", file);
            var p3 = new OracleParameter("CERTEXPDATE", cert.NotAfter);
            var p4 = new OracleParameter("PASSWORD", "password");
            var parameters = new object[] { p1, p2, p3, p4 };

            using (var context = new OracleContext())
            {
                context.Database.ExecuteSqlCommand("INSERT INTO EMS_SSO_PRIVATE_CERTIFICATE (PRIVATECERTID, CERTIFICATETYPE, CERTIFICATEDATA, CERTIFICATEEXPIRATIONDATE, PASSWORD, LASTMODUSERID) VALUES ( :PRIVATECERTID, 'X509', :KEYDATA, :CERTEXPDATE, crypt(:PASSWORD), 0 )", parameters);
            }

        }



    }
}
