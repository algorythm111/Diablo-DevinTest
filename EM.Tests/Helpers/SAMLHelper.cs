using System.Collections.Generic;
using System.Security.Cryptography.Xml;
using System.Xml;
using ComponentSpace.SAML2;
using ComponentSpace.SAML2.Assertions;
using ComponentSpace.SAML2.Protocols;

namespace EM.Tests.Helpers
{
    public class SAMLHelper
    {
        public string CreateResponse(string issuerIdentifier, bool signAssertion, bool encryptAssertion, bool signResponse, string subject = "", Dictionary<string,string> attributes = null)
        {
            var samlResponse = new SAMLResponse();
            var issuer = new Issuer(issuerIdentifier);
            samlResponse.Issuer = issuer;
            samlResponse.Status = new Status(SAMLIdentifiers.PrimaryStatusCodes.Success, null);

            // setup assertion
            var samlAssertion = new SAMLAssertion();
            samlAssertion.Issuer = issuer;
            if (!string.IsNullOrWhiteSpace(subject))
            {
                var samlSubject = new Subject(new NameID(subject));
                samlAssertion.Subject = samlSubject;
            }
            if (attributes != null)
            {
                foreach (var kvp in attributes)
                {
                    samlAssertion.SetAttributeValue(kvp.Key,kvp.Value);
                }
            }
            samlResponse.Assertions.Add(samlAssertion);

            var loader = new CertificateLoader();
            var privateCert = loader.LoadPrivateCertificate();
            var publicCert = loader.LoadPublicCertificate();
            if (signAssertion)
            {
                XmlElement xmlSamlAssertion;
                if (samlResponse.GetAssertions().Count > 0)
                {
                    xmlSamlAssertion = samlResponse.GetAssertions()[0].ToXml();
                }
                else
                {
                    xmlSamlAssertion = samlResponse.GetEncryptedAssertions()[0].ToXml();
                }

                SAMLAssertionSignature.Generate(xmlSamlAssertion,privateCert.PrivateKey,privateCert);
                var signedAssertion = new SAMLAssertion(xmlSamlAssertion);
                samlResponse.Assertions.Clear();
                samlResponse.Assertions.Add(signedAssertion);
            }

            if (encryptAssertion)
            {
                SAMLAssertion assertion;
                if (samlResponse.GetAssertions().Count > 0)
                {
                    assertion = samlResponse.GetAssertions()[0];
                }
                else
                {
                    assertion = new SAMLAssertion(samlResponse.GetSignedAssertions()[0]);
                }

                var encryptedAssertion = new EncryptedAssertion(assertion, publicCert,new EncryptionMethod(EncryptedXml.XmlEncTripleDESUrl));
                samlResponse.Assertions.Clear();
                samlResponse.Assertions.Add(encryptedAssertion);
            }

            if (signResponse)
            {
                XmlElement responseXml = samlResponse.ToXml();
                SAMLMessageSignature.Generate(responseXml,privateCert.PrivateKey,privateCert);
                return responseXml.OuterXml;
            }


            return samlResponse.ToXml().OuterXml;
        }


    }
}
