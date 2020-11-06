using ComponentSpace.SAML2;
using ComponentSpace.SAML2.Assertions;
using ComponentSpace.SAML2.Profiles.SSOBrowser;
using ComponentSpace.SAML2.Protocols;
using System.Collections.Generic;
using System.Security.Cryptography.Xml;
using System.Xml;

namespace EM.BusinessLogic.NetSuite
{
    public class SAMLHelper
    {
        public string CreateResponse(string issuerIdentifier, bool signAssertion, bool encryptAssertion, string nameId, string spNameQualifier, Dictionary<string, string> attributes = null)
        {
            var resipientUri = "https://system.netsuite.com/saml2/acs";
            //Create SAML Responce
            var samlResponse = new SAMLResponse();
            //Add issuer
            var issuer = new Issuer(issuerIdentifier);
            samlResponse.Issuer = issuer;
            //Add success status
            samlResponse.Status = new Status(SAMLIdentifiers.PrimaryStatusCodes.Success, null);
            //Setup assertion
            var samlAssertion = new SAMLAssertion();
            samlAssertion.Issuer = issuer;
            //Setup Subject, add NameID and Confirmation to Subject
            var samlSubject = new Subject(new NameID(nameId, "", spNameQualifier, SAMLIdentifiers.NameIdentifierFormats.EmailAddress,""));           
            var subjectConfirmation = new SubjectConfirmation(SAMLIdentifiers.SubjectConfirmationMethods.Bearer);
            var subjectConfirmationData = new SubjectConfirmationData();
            subjectConfirmationData.Recipient = resipientUri;
            subjectConfirmation.SubjectConfirmationData = subjectConfirmationData;
            samlSubject.SubjectConfirmations.Add(subjectConfirmation);            
            samlAssertion.Subject = samlSubject;
            //Setup audince
            var audince = new Audience(spNameQualifier);
            var audinceRest = new AudienceRestriction();
            audinceRest.Audiences.Add(audince);
            var cond = new Conditions();
            cond.ConditionsList.Add(audinceRest);
            samlAssertion.Conditions = cond;
            //Setup authnStatement
            var authnStatement = new AuthnStatement();
            var authnContext = new AuthnContext();
            var authnContextClassRef = new AuthnContextClassRef(SAMLIdentifiers.AuthnContextClasses.Password);
            authnContext.AuthnContextClassRef = authnContextClassRef;
            authnStatement.AuthnContext = authnContext;
            authnStatement.SessionNotOnOrAfter = authnStatement.AuthnInstant.AddHours(8);
            samlAssertion.Statements.Add(authnStatement);
            //Setup attributes
            if (attributes != null)
            {
                foreach (var kvp in attributes)
                {
                    samlAssertion.SetAttributeValue(kvp.Key, "xs:string", kvp.Value);
                }
            }
            samlResponse.Assertions.Add(samlAssertion);
            //Load Certificate
            var loader = new CertificateLoader();
            var publicCert = loader.LoadPublicCertificate();
            var privateCert = loader.LoadPrivateCertificate();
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

                SAMLAssertionSignature.Generate(xmlSamlAssertion, privateCert.PrivateKey, privateCert, null, SignedXml.XmlDsigSHA1Url, SignedXml.XmlDsigRSASHA1Url);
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

                var encryptedAssertion = new EncryptedAssertion(assertion, publicCert, new EncryptionMethod(EncryptedXml.XmlEncTripleDESUrl));//, new EncryptionMethod(EncryptedXml.XmlEncAES128Url));
                samlResponse.Assertions.Clear();
                samlResponse.Assertions.Add(encryptedAssertion);
            }
           
            return samlResponse.ToXml().OuterXml;
        }
    }
}
