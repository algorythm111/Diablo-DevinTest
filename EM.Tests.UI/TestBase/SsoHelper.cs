using ComponentSpace.SAML2;
using ComponentSpace.SAML2.Assertions;
using ComponentSpace.SAML2.Protocols;
using EM.BusinessLogic.Helpers;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Login;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Security.Cryptography.Xml;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using EM.Tests.Core;
using EM.Tests.Core.Configuration;
using EM.Tests.Core.Db;

namespace EM.Tests.UI.TestBase
{
    public static class SsoHelper
    {
        public static void LogInUsingSamlResponse(IWebDriver driver, string fileName)
        {
            const string ssoPath = "/sys/SSO/SAML/ACS.aspx";
            string ssoFullPath = new Uri(new Uri(EnvironmentManager.Instance.BaseUrl), ssoPath).ToString();

            var samlResponse = File.ReadAllText(fileName);
            var samlResponseBase64 = Convert.ToBase64String(Encoding.UTF8.GetBytes(samlResponse));

            var postData = new Dictionary<string, string> {
                { "RelayState", ssoFullPath },
                { "SAMLResponse", samlResponseBase64 },
            };

            new LoginPage(driver).Load();
            driver.Post(ssoPath, postData);
        }

        public static void LogInThroughSso(IWebDriver driver, string issuer, string federationId, bool signAssertion, bool signResponse)
        {
            const string ssoPath = "/sys/SSO/SAML/ACS.aspx";
            string ssoFullPath = new Uri(new Uri(EnvironmentManager.Instance.BaseUrl), ssoPath).ToString();

            new LoginPage(driver).Load();

            var samlResponse = CreateSamlResponse(ssoFullPath,
                issuer: issuer,
                federationId: federationId,
                signAssertion: signAssertion,
                encryptAssertion: false,
                signResponse: signResponse);

            var samlResponseBase64 = Convert.ToBase64String(Encoding.UTF8.GetBytes(samlResponse.ParentNode.OuterXml));

            var postData = new Dictionary<string, string> {
                { "RelayState", ssoFullPath },
                { "SAMLResponse", samlResponseBase64 },
            };

            driver.Post(ssoPath, postData);
        }

        public static void LogInThroughBlowfishSso(IWebDriver driver, string key, string accountNumber, string rrCode)
        {
            const string ssoPath = "/sys/sso/stockcross/acs.aspx";

            var paramString = $"account={accountNumber}&rrcode={rrCode}&timestamp={GetUnixEpochMilliseconds(DateTime.Now)}";
            var encryptedParamString = new Blowfish(key).Encipher(paramString);

            driver.Open(ssoPath, null, $"{paramString}&hash={encryptedParamString}");
        }

        public static bool IsTimestampCheckSkipped(DbSetup db)
        {
            return db.SchemaPropertiesRepository.GetSchemaPropertyValueByName("SKIP_TOKEN_AND_TIMESTAMP_CHECK", "OFF").Equals("ON", StringComparison.InvariantCultureIgnoreCase);
        }

        private static long GetUnixEpochMilliseconds(DateTime time)
        {
            var epoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            return (long)(time.ToUniversalTime() - epoch).TotalMilliseconds;
        }

        private static XmlElement CreateSamlResponse(string url, string issuer, string federationId, bool signAssertion, bool encryptAssertion, bool signResponse)
        {
            var samlAssertion = new SAMLAssertion();
            samlAssertion.Issuer = new Issuer(issuer);
            samlAssertion.Subject = new Subject(new NameID(federationId));

            var samlResponse = new SAMLResponse();
            samlResponse.Destination = url;
            samlResponse.Issuer = new Issuer(issuer);
            samlResponse.Status = new Status(SAMLIdentifiers.PrimaryStatusCodes.Success, null);
            samlResponse.Assertions.Add(samlAssertion);

            if (signAssertion)
            {
                var x509PrivateCertificate = new X509Certificate2(EnvironmentManager.Instance.GetInputFile("private.pfx"), "password", X509KeyStorageFlags.MachineKeySet | X509KeyStorageFlags.Exportable);

                var key = new RSACryptoServiceProvider(new CspParameters(24, "Microsoft Enhanced RSA and AES Cryptographic Provider"));
                key.FromXmlString(x509PrivateCertificate.PrivateKey.ToXmlString(true));
                x509PrivateCertificate.PrivateKey = key;

                var samlAssertionXml = samlAssertion.ToXml();
                SAMLAssertionSignature.Generate(samlAssertionXml, x509PrivateCertificate.PrivateKey, x509PrivateCertificate);
                samlResponse.Assertions.Clear();
                samlResponse.Assertions.Add(new SAMLAssertion(samlAssertionXml));
            }

            if (encryptAssertion)
            {
                var x509PublicCertificate = new X509Certificate2(EnvironmentManager.Instance.GetInputFile("public.cer"), "", X509KeyStorageFlags.MachineKeySet | X509KeyStorageFlags.Exportable);
                var encryptedAssertion = new EncryptedAssertion(samlAssertion.ToXml(), x509PublicCertificate, new EncryptionMethod(EncryptedXml.XmlEncTripleDESUrl));
                samlResponse.Assertions.Clear();
                samlResponse.Assertions.Add(encryptedAssertion);
            }

            var samlResponseXml = samlResponse.ToXml();

            if (signResponse)
            {
                var x509PrivateCertificate = new X509Certificate2(EnvironmentManager.Instance.GetInputFile("private.pfx"), "password", X509KeyStorageFlags.MachineKeySet | X509KeyStorageFlags.Exportable);

                var key = new RSACryptoServiceProvider(new CspParameters(24, "Microsoft Enhanced RSA and AES Cryptographic Provider"));
                key.FromXmlString(x509PrivateCertificate.PrivateKey.ToXmlString(true));
                x509PrivateCertificate.PrivateKey = key;

                SAMLMessageSignature.Generate(samlResponseXml, x509PrivateCertificate.PrivateKey, x509PrivateCertificate);
            }

            return samlResponseXml;
        }
    }
}
