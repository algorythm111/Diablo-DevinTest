using ComponentSpace.SAML2;
using ComponentSpace.SAML2.Assertions;
using ComponentSpace.SAML2.Protocols;
using System;
using System.Collections.Generic;
using System.Security.Cryptography.Xml;
using System.Xml;
using Serilog;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.NetSuite
{
    public static class SAMLHelper
    {
        public const string SAML_PREFIX_FOR_LOGGER = "[SAMLSSO]";
        private static ILogger _logger = Log.Logger.ForContext(typeof(SAMLHelper));

        [Transaction]
        public static XmlElement CreateResponse(string issuerIdentifier,
            string nameId,
            string spNameQualifier,
            string resipientUri,
            string encryptThumbprint,
            string signThumbprint,
            Dictionary<string, string> attributes = null)
        {
            _logger.Information(SAML_PREFIX_FOR_LOGGER + "Start creating SAML response.");
            SAMLResponse _samlResponse = new SAMLResponse();
            Issuer _issuer = new Issuer(issuerIdentifier);
            _issuer.Format = SAMLIdentifiers.NameIdentifierFormats.Entity;
            _samlResponse.Issuer = _issuer;
            _samlResponse.Status = new Status(SAMLIdentifiers.PrimaryStatusCodes.Success, null);

            SAMLAssertion _samlAssertion = Assertion.CreateAssertion(issuerIdentifier, nameId, spNameQualifier, resipientUri, attributes);
            _samlResponse.Assertions.Add(_samlAssertion);

            if (!string.IsNullOrEmpty(signThumbprint))
            {
                AddSigningAssertion(_samlResponse, signThumbprint);
                _logger.Information(SAML_PREFIX_FOR_LOGGER + "Added Signing Assertion.");
            }

            if (!string.IsNullOrEmpty(encryptThumbprint))
            {
                AddEncryptAssertion(_samlResponse, encryptThumbprint);
                _logger.Information(SAML_PREFIX_FOR_LOGGER + "Added encrypt Assertion.");
            }
            _logger.Information(SAML_PREFIX_FOR_LOGGER + "SAML response was created.");
            return _samlResponse.ToXml();
        }
        
        private static class Assertion
        {
            [Transaction]
            public static SAMLAssertion CreateAssertion(string issuerIdentifier, string nameId, string spNameQualifier, string resipientUri, Dictionary<string, string> attributes = null)
            {
                SAMLAssertion _samlAssertion = new SAMLAssertion();

                AddIssuer(issuerIdentifier, _samlAssertion);

                AddSubjectConfirmation(nameId, spNameQualifier, _samlAssertion, resipientUri);

                AddAudience(spNameQualifier, _samlAssertion);

                AddAuthnContext(_samlAssertion);

                if (attributes != null)
                {
                    AddAttributes(attributes, _samlAssertion);
                }

                return _samlAssertion;
            }

            [Trace]
            private static void AddIssuer(string issuerIdentifier, SAMLAssertion samlAssertion)
            {
                Issuer _issuer = new Issuer(issuerIdentifier);
                _issuer.Format = SAMLIdentifiers.NameIdentifierFormats.Entity;
                samlAssertion.Issuer = _issuer;
            }

            [Trace]
            private static void AddSubjectConfirmation(string nameId, string spNameQualifier, SAMLAssertion samlAssertion, string resipientUri)
            {
                DateTime _currTime = DateTime.UtcNow;

                Subject _samlSubject = new Subject(new NameID(nameId, "", spNameQualifier, SAMLIdentifiers.NameIdentifierFormats.EmailAddress, ""));

                SubjectConfirmation _subjectConfirmation = new SubjectConfirmation(SAMLIdentifiers.SubjectConfirmationMethods.Bearer)
                {
                    SubjectConfirmationData = new SubjectConfirmationData()
                    {
                        Recipient = resipientUri,
                        NotOnOrAfter = _currTime.AddMinutes(5)
                    }
                };
                _samlSubject.SubjectConfirmations.Add(_subjectConfirmation);

                samlAssertion.Subject = _samlSubject;
            }

            [Trace]
            private static void AddAudience(string spNameQualifier, SAMLAssertion samlAssertion)
            {
                DateTime _currTime = DateTime.UtcNow;
                Audience _audince = new Audience(spNameQualifier);

                AudienceRestriction _audinceRest = new AudienceRestriction();
                _audinceRest.Audiences.Add(_audince);

                Conditions _cond = new Conditions(_currTime.AddMinutes(-5), _currTime.AddMinutes(5));
                _cond.ConditionsList.Add(_audinceRest);

                samlAssertion.Conditions = _cond;
            }

            [Trace]
            private static void AddAuthnContext(SAMLAssertion samlAssertion)
            {
                AuthnStatement _authnStatement = new AuthnStatement()
                {
                    AuthnContext = new AuthnContext()
                    {
                        AuthnContextClassRef = new AuthnContextClassRef(SAMLIdentifiers.AuthnContextClasses.Password)
                    }
                };

                samlAssertion.Statements.Add(_authnStatement);
            }

            [Trace]
            private static void AddAttributes(Dictionary<string, string> attributes, SAMLAssertion samlAssertion)
            {
                const string _attributeStringType = "xs:string";

                foreach (var kvp in attributes)
                {
                    samlAssertion.SetAttributeValue(kvp.Key, _attributeStringType, kvp.Value);
                }
            }
        }

        [Trace]
        private static void AddSigningAssertion(SAMLResponse samlResponse, string thumbprint)
        {
            var _privateCert = CertificateLoader.LoadCertificate(thumbprint);
            if (_privateCert.NotAfter <= DateTime.Now.AddDays(30))
            {
                string notafter = _privateCert.NotAfter.ToString("MM/dd/yy");
                _logger.Warning(SAML_PREFIX_FOR_LOGGER + "Certificate to generate SAML assertion signature will be expired - {notafter}, thumbprint - {thumbprint}", notafter, thumbprint);
            }
            XmlElement _xmlSamlAssertion = getSAMLAssertion(samlResponse).ToXml();
            try
            {
                SAMLAssertionSignature.Generate(_xmlSamlAssertion, _privateCert.PrivateKey, _privateCert, null, SignedXml.XmlDsigSHA1Url, SignedXml.XmlDsigRSASHA1Url);
            }
            catch (Exception e)
            {
                _logger.Error(e, SAML_PREFIX_FOR_LOGGER + "Failed to generate SAML assertion signature");
                throw;
            }
            SAMLAssertion _signedAssertion = new SAMLAssertion(_xmlSamlAssertion);
            ReplaceAssertionsInRepsponse(_signedAssertion, samlResponse);
        }

        [Trace]
        private static void AddEncryptAssertion(SAMLResponse samlResponse, string thumbprint)
        {
            var _publicCert = CertificateLoader.LoadCertificate(thumbprint);
            if (_publicCert.NotAfter <= DateTime.Now.AddDays(30))
            {
                string notafter = _publicCert.NotAfter.ToString("MM/dd/yy");
                _logger.Warning(SAML_PREFIX_FOR_LOGGER + "Certificate to encrypt SAML assertion will be expired - {notafter}, thumbprint - {thumbprint}", notafter, thumbprint);
            }
            SAMLAssertion _assertion = getSAMLAssertion(samlResponse);
            try
            {
                var _encryptedAssertion = new EncryptedAssertion(_assertion, _publicCert, new EncryptionMethod(EncryptedXml.XmlEncTripleDESUrl));
                ReplaceAssertionsInRepsponse(_encryptedAssertion, samlResponse);
            }
            catch (Exception e)
            {
                _logger.Error(e, SAML_PREFIX_FOR_LOGGER + "Failed to encrypt SAML assertion");
                throw;
            }
        }

        [Trace]
        private static void ReplaceAssertionsInRepsponse(object assertions, SAMLResponse samlResponse)
        {
            samlResponse.Assertions.Clear();
            samlResponse.Assertions.Add(assertions);
        }

        [Trace]
        private static SAMLAssertion getSAMLAssertion(SAMLResponse samlResponse)
        {
            if (samlResponse.GetAssertions().Count > 0)
            {
                return samlResponse.GetAssertions()[0];
            }
            else
            {
                return new SAMLAssertion(samlResponse.GetSignedAssertions()[0]);
            }

        }

    }
}
