using System;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography.X509Certificates;
using System.Security.Cryptography.Xml;
using System.Text;
using System.Web;
using System.Xml;
using Certent.EM.Logging;
using ComponentSpace.SAML2.Assertions;
using ComponentSpace.SAML2.Protocols;
using EM.BusinessLogic.Companies;
using EM.BusinessLogic.Enums;
using EM.BusinessLogic.Helpers;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Users.Enums;
using EM.BusinessLogic.Users.Validation;
using EM.Utilities.Extensions;
using FluentValidation.Results;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.Users
{
    public class SSOSession : BaseEntity
    {
        private static readonly Serilog.ILogger log = Serilog.Log.ForContext<SSOSession>();
        private readonly IUserRepository _userRepository;
        private readonly ICompanyRepository _companyRepository;
        private readonly ILegacyRepository _legacyRepository;
        private readonly ISchemaPropertiesRepository _schemaPropertiesRepository;
        private int _ssoLogId;
        private int _messageCount;

        public string SUID { get; private set; }
        public Role Role { get; private set; }
        public Company Company { get; private set; }
        public string LoginId { get; private set; }
        public string Issuer { get; private set; }

        private SSOUserCompanyRelations _userCompanyRelations;
        public SSOUserCompanyRelations UserCompanyRelations
        {
            get
            {
                return _userCompanyRelations ??
                       (_userCompanyRelations = _userRepository.GetSsoUserCompanyRelations(LoginId, Issuer));
            }
        }

        public SSOProvider Provider { get; private set; }

        public string UnauthorizedURL
        {
            get
            {
                if (Provider != null)
                {
                    return Provider.AuthFailURL;
                }
                return "";
            }
        }

        public SSOSession(IUserRepository userRepository, ICompanyRepository companyRepository, ILegacyRepository legacyRepository, ISchemaPropertiesRepository schemaPropertiesRepository)
        {
            _userRepository = userRepository;
            _companyRepository = companyRepository;
            _legacyRepository = legacyRepository;
            _schemaPropertiesRepository = schemaPropertiesRepository;
        }

        [Transaction]
        public SSOSignInResult SAMLSignIn(XmlElement samlResponseXml, string ipAddress, int ssoLogId = -1)
        {
            // deserialize xml to a response object
            SAMLResponse samlResponse;

            var skipTokenAndTimestampTest = _schemaPropertiesRepository.GetSchemaPropertyValueByName("SKIP_TOKEN_AND_TIMESTAMP_CHECK") != "OFF";

            try
            {
                samlResponse = new SAMLResponse(samlResponseXml);
            }
            catch (Exception ex)
            {
                log.Error(ex, "Cannot parse SAML XML into SAMLResponse");
                return SSOSignInResult.SAML_NOT_ABLE_TO_BE_CONVERTED_TO_OBJECT;
            }

            _userRepository.LogSsoTestDiabloMessages("3000 - After parsing samlresponsexml", _ssoLogId, ref _messageCount);
            // check for multiple assertions
            int assertionCount = samlResponse.GetAssertions().Count + samlResponse.GetSignedAssertions().Count + samlResponse.GetEncryptedAssertions().Count;
            if (assertionCount != 1) return SSOSignInResult.MULTIPLE_ASSERTIONS;

            _userRepository.LogSsoTestDiabloMessages("3001 - After checking the assertion count", _ssoLogId, ref _messageCount);

            // check for missing signing/encryption
            if (!SAMLMessageSignature.IsSigned(samlResponseXml) &&
                samlResponse.GetSignedAssertions().Count + samlResponse.GetEncryptedAssertions().Count == 0)
            {
                _userRepository.LogSsoUpdate(ssoLogId, ResponseSigned: false);
                return SSOSignInResult.NEITHER_SAML_RESPONSE_NOR_ASSERTION_SIGNED;
            }
            else
            {
                _userRepository.LogSsoUpdate(ssoLogId, ResponseSigned: true);
            }

            _userRepository.LogSsoTestDiabloMessages("3002 - After checking the SAMLMessageSignature.IsSigned(samlResponseXml) samlResponse.GetSignedAssertions().Count + samlResponse.GetEncryptedAssertions().Count == 0)", _ssoLogId, ref _messageCount);

            // verify we have a name identifier
            var samlResponseIssuer = samlResponse.Issuer.NameIdentifier;
            _userRepository.LogSsoUpdate(ssoLogId, Provider: samlResponseIssuer);

            DateTime samlResponseIssuerInstant = samlResponse.IssueInstant;
            if (samlResponseIssuer == "") return SSOSignInResult.RESPONSE_SIGNATURE_BUT_NO_ISSUER_SUPPLIED;

            _userRepository.LogSsoTestDiabloMessages("3003 - After checking DateTime samlResponseIssuerInstant = samlResponse.IssueInstant", _ssoLogId, ref _messageCount);

            // load the SSO provider
            int ssoCompanyId = _userRepository.GetSSOCompanyID(samlResponseIssuer);
            Provider = _userRepository.GetSSOProvider(ssoCompanyId);
            _userRepository.LogSsoUpdate(ssoLogId, CompanyID: ssoCompanyId);

            _userRepository.LogSsoTestDiabloMessages("3004 - After getting ssocompanyid and provider", _ssoLogId, ref _messageCount);

            bool signingPresent = false;
            var x509Certificate = new X509Certificate2();
            if (SAMLMessageSignature.IsSigned(samlResponseXml))
            {

                _userRepository.LogSsoTestDiabloMessages("3005 - inside if (SAMLMessageSignature.IsSigned(samlResponseXml))", _ssoLogId, ref _messageCount);

                // load the certificate
                try
                {
                    byte[] certBytes = Encoding.ASCII.GetBytes(Provider.CertificateString);
                    x509Certificate.Import(certBytes);
                }
                catch (Exception ex)
                {
                    log.Error(ex, "No public key available for the response");
                    return SSOSignInResult.UNABLE_TO_IMPORT_PROVIDERS_PUBLIC_KEY_FOR_RESPONSE;
                }

                _userRepository.LogSsoTestDiabloMessages("3006 - after x509Certificate.Import(certBytes);", _ssoLogId, ref _messageCount);

                try
                {
                    if (!SAMLMessageSignature.Verify(samlResponseXml, x509Certificate))
                    {
                        _userRepository.LogSsoUpdate(ssoLogId, ResponseVerified: false, CertificateResponse: Provider.CertificateString);
                        return SSOSignInResult.RESPONSE_SIGNATURE_FAILED;
                    }
                    else
                    {
                        _userRepository.LogSsoUpdate(ssoLogId, ResponseVerified: true, CertificateResponse: Provider.CertificateString);
                    }
                }
                catch (Exception ex)
                {
                    log.Error(ex, "Cannot verify response signature");
                    return SSOSignInResult.RESPONSE_SIGNATURE_FAILED;
                }

                _userRepository.LogSsoTestDiabloMessages("3007 - after SAMLMessageSignature.Verify(samlResponseXml, x509Certificate)", _ssoLogId, ref _messageCount);
                signingPresent = true;
            }

            // test for encrypted assertion requirements
            if (samlResponse.GetEncryptedAssertions().Count == 0 && Provider.PrivateCertID != 0)
            {
                return SSOSignInResult.PROVIDER_REQUIRED_TO_USE_ENCRYPTED_ASSERTIONS_AND_NO_ENCRYPTED_ASSERTIONS_EXIST;
            }

            _userRepository.LogSsoTestDiabloMessages("3008 - after if (samlResponse.GetEncryptedAssertions().Count == 0 && Provider.PrivateCertID != 0)", _ssoLogId, ref _messageCount);

            if (samlResponse.GetEncryptedAssertions().Count > 0 && Provider.PrivateCertID == 0)
            {
                return SSOSignInResult.PROVIDER_USING_ENCRYPTED_ASSERTIONS_AND_NOT_ASSOCIATED_WITH_PRIVATE_CERT;
            }

            _userRepository.LogSsoTestDiabloMessages("3009 - after if (samlResponse.GetEncryptedAssertions().Count > 0 && Provider.PrivateCertID == 0)", _ssoLogId, ref _messageCount);
            // retrieve the single assertion
            SAMLAssertion samlAssertion = null;
            if (samlResponse.GetEncryptedAssertions().Count == 1)
            {
                var encryptedAssertion = samlResponse.GetEncryptedAssertions().First();
                var privateCert = _userRepository.GetPrivateCertificate(Provider.PrivateCertID);


                try
                {
                    x509Certificate.Import(privateCert.PrivateKey, privateCert.PrivateKeyPassword, X509KeyStorageFlags.MachineKeySet);
                }
                catch
                {
                    x509Certificate.Import(privateCert.PrivateKey, privateCert.PrivateKeyPassword, X509KeyStorageFlags.DefaultKeySet);
                }


                samlAssertion = encryptedAssertion.Decrypt(x509Certificate,
                    new EncryptionMethod(EncryptedXml.XmlEncTripleDESUrl));
                _userRepository.LogSsoUpdate(ssoLogId, AssertionEncrypted: true, CertificateResponse: Provider.CertificateString);

                _userRepository.LogSsoTestDiabloMessages("3010 - if (samlResponse.GetEncryptedAssertions().Count == 1) & x509Certificate.Import(privateCert.PrivateKey, privateCert.PrivateKeyPassword, X509KeyStorageFlags.MachineKeySet);", _ssoLogId, ref _messageCount);

            }
            else if (samlResponse.GetSignedAssertions().Count == 1)
            {
                var signedAssertionElement = samlResponse.GetSignedAssertions().First();
                samlAssertion = new SAMLAssertion(signedAssertionElement);
                _userRepository.LogSsoTestDiabloMessages("3011 - after else if (samlResponse.GetSignedAssertions().Count == 1) & samlAssertion = new SAMLAssertion(signedAssertionElement);", _ssoLogId, ref _messageCount);
            }
            else if (samlResponse.GetAssertions().Count == 1)
            {
                samlAssertion = samlResponse.GetAssertions().First();
                _userRepository.LogSsoTestDiabloMessages("3012 - after else if (samlResponse.GetAssertions().Count == 1)", _ssoLogId, ref _messageCount);
            }

            // check for a missing assertion
            if (samlAssertion == null) return SSOSignInResult.ASSERTION_NOT_FOUND;
            _userRepository.LogSsoTestDiabloMessages("3013 - after if (samlAssertion == null)", _ssoLogId, ref _messageCount);

            // if its signed, switch over to the assertion issuer and verify it
            string samlAssertionIssuer = "";
            DateTime samlAssertionIssuerInstant = DateTime.MinValue;
            if (SAMLAssertionSignature.IsSigned(samlAssertion.ToXml()))
            {
                _userRepository.LogSsoUpdate(ssoLogId, AssertionSigned: true);
                _userRepository.LogSsoTestDiabloMessages("3014 - inside if (SAMLAssertionSignature.IsSigned(samlAssertion.ToXml()))", _ssoLogId, ref _messageCount);
                var signedAssertionElement = samlAssertion.ToXml();
                samlAssertionIssuer = samlAssertion.Issuer.NameIdentifier;
                samlAssertionIssuerInstant = samlAssertion.IssueInstant;

                // if the assertion issuer is different the response issuer, update our provider
                if (samlResponseIssuer != samlAssertionIssuer)
                {
                    ssoCompanyId = _userRepository.GetSSOCompanyID(samlAssertionIssuer);
                    Provider = _userRepository.GetSSOProvider(ssoCompanyId);
                    _userRepository.LogSsoUpdate(ssoLogId, CompanyID: ssoCompanyId, Provider: samlAssertionIssuer);
                }
                _userRepository.LogSsoTestDiabloMessages("3015 - afetr ssocompanyid and provider load", _ssoLogId, ref _messageCount);

                // load the cert
                try
                {
                    x509Certificate = new X509Certificate2();
                    byte[] certBytes = Encoding.ASCII.GetBytes(Provider.CertificateString);
                    x509Certificate.Import(certBytes);
                }
                catch (Exception ex)
                {
                    log.Error(ex, "No public key available for the response");
                    return SSOSignInResult.UNABLE_TO_IMPORT_PROVIDERS_PUBLIC_KEY_FOR_ASSERTION;
                }
                _userRepository.LogSsoTestDiabloMessages("3015 - after x509Certificate.Import(certBytes);", _ssoLogId, ref _messageCount);

                // verify the sig of the assertion
                try
                {
                    //this will run veriry and continue regardless verify returns true or false. it execution will error out only if there is an exception
                    _userRepository.LogSsoUpdate(ssoLogId,
                        AssertionVerified: SAMLAssertionSignature.Verify(signedAssertionElement, x509Certificate),
                        CertificateAssertion: Provider.CertificateString);
                    _userRepository.LogSsoTestDiabloMessages("3016 - after if (!SAMLAssertionSignature.Verify(signedAssertionElement, x509Certificate))", _ssoLogId, ref _messageCount);
                }
                catch (Exception ex)
                {
                    log.Error(ex, "Cannot verify assertion signature");
                    return SSOSignInResult.ASSERTION_SIGNATURE_FAILED;
                }
                signingPresent = true;
            }
            else
            {
                _userRepository.LogSsoUpdate(ssoLogId, AssertionSigned: false);
            }

            _userRepository.LogSsoTestDiabloMessages("3017 - after if (SAMLMessageSignature.IsSigned(samlResponseXml))", _ssoLogId, ref _messageCount);

            // if neither the response or assertion is signed, that's bad
            if (!signingPresent) return SSOSignInResult.NEITHER_SAML_RESPONSE_NOR_ASSERTION_SIGNED;

            _userRepository.LogSsoTestDiabloMessages("3018 - after if (!signingPresent)", _ssoLogId, ref _messageCount);


            if (!skipTokenAndTimestampTest)
            {
                // confirm the token is valid based on allowable time lapse
                decimal secondsSinceAssertionIssued;
                try
                {
                    TimeSpan span;
                    span = DateTime.UtcNow.Subtract(samlAssertionIssuer != "" ? samlAssertionIssuerInstant : samlResponseIssuerInstant);
                    secondsSinceAssertionIssued = span.TotalSeconds.ToDecimal();
                }
                catch (Exception ex)
                {
                    log.Error(ex, "Bad timestamp");
                    return SSOSignInResult.INVALID_TIMESTAMP;
                }
                _userRepository.LogSsoTestDiabloMessages("3019 - after secondsSinceAssertionIssued = span.TotalSeconds.ToDecimal();", _ssoLogId, ref _messageCount);
                // verify we're still in our time window
                if (secondsSinceAssertionIssued > Provider.SecondsUntilTokenExpiration)
                {
                    return SSOSignInResult.TOKEN_EXPIRED;
                }
                _userRepository.LogSsoTestDiabloMessages("3020 - if (secondsSinceAssertionIssued > Provider.SecondsUntilTokenExpiration)", _ssoLogId, ref _messageCount);

                // If provided in the assertion, add NotBefore/NotAfter check in addition to the agreed upon timeout
                if (samlAssertion.Conditions != null)
                {
                    if (samlAssertion.Conditions.NotBefore != DateTime.MinValue)
                    {
                        if (DateTime.UtcNow < samlAssertion.Conditions.NotBefore) return SSOSignInResult.TOKEN_EXPIRED;
                    }
                    if (samlAssertion.Conditions.NotOnOrAfter != DateTime.MinValue)
                    {
                        if (DateTime.UtcNow <= samlAssertion.Conditions.NotBefore) return SSOSignInResult.TOKEN_EXPIRED;
                    }
                }

                _userRepository.LogSsoTestDiabloMessages("3021 - if (samlAssertion.Conditions != null)", _ssoLogId, ref _messageCount);

            }

            // get the user
            string federationUser = "";
            try
            {
                switch (Provider.UserLocation)
                {
                    case SSOLocationType.SAMLAttribute:
                        federationUser = samlAssertion.GetAttributeValue(Provider.AttributeNameContainingUser);
                        _userRepository.LogSsoUpdate(ssoLogId, AttributeParticipant: federationUser);
                        break;
                    case SSOLocationType.SAMLSubject:
                        federationUser = samlAssertion.Subject.NameID.NameIdentifier;
                        _userRepository.LogSsoUpdate(ssoLogId, FedMap: federationUser);
                        break;
                    case SSOLocationType.SAMLIssuer:
                        federationUser = samlAssertion.Issuer.NameIdentifier;
                        _userRepository.LogSsoUpdate(ssoLogId, FedMap: federationUser);
                        break;
                }
            }
            catch (Exception ex)
            {
                log.Error(ex, "Unable to map to federeated user");
                switch (Provider.UserLocation)
                {
                    case SSOLocationType.SAMLAttribute:
                        return SSOSignInResult.USER_SHOULD_BE_IN_ASSERTION_ATTRIBUTE;
                    case SSOLocationType.SAMLSubject:
                        return SSOSignInResult.USER_SHOULD_BE_IN_ASSERTION_ISSUER;
                    case SSOLocationType.SAMLIssuer:
                        return SSOSignInResult.USER_SHOULD_BE_IN_ASSERTION_SUBJECT;
                }
            }

            _userRepository.LogSsoTestDiabloMessages("3022 - switch (Provider.UserLocation)", _ssoLogId, ref _messageCount);

            // get the company
            string federationCompany = "";
            try
            {
                switch (Provider.CompanyLocation)
                {
                    case SSOLocationType.SAMLAttribute:
                        federationCompany = samlAssertion.GetAttributeValue(Provider.AttributeNameContainingCompany);
                        _userRepository.LogSsoUpdate(ssoLogId, AttributeCompany: federationCompany);
                        break;
                    case SSOLocationType.SAMLSubject:
                        federationCompany = samlAssertion.Subject.NameID.NameIdentifier;
                        _userRepository.LogSsoUpdate(ssoLogId, Provider: federationCompany);
                        break;
                    case SSOLocationType.SAMLIssuer:
                        federationCompany = samlAssertion.Issuer.NameIdentifier;
                        _userRepository.LogSsoUpdate(ssoLogId, Provider: federationCompany);
                        break;
                }
            }
            catch (Exception ex)
            {
                log.Error(ex, "Unable to map to company");
                return SSOSignInResult.COMPANY_ELEMENT_NOT_IN_SSO_PROVIDER_SPECIFIED_LOCATION;
            }

            _userRepository.LogSsoTestDiabloMessages("3023 - switch (Provider.CompanyLocation)", _ssoLogId, ref _messageCount);

            // get the role
            string federationRole = "";
            if (samlAssertion.GetAttributeValue(Provider.AttributeNameContainingRole) != null)
            {
                federationRole = samlAssertion.GetAttributeValue(Provider.AttributeNameContainingRole);
                _userRepository.LogSsoUpdate(ssoLogId, AttributeRole: federationRole);
            }
            _userRepository.LogSsoTestDiabloMessages("3024 - after if (samlAssertion.GetAttributeValue(Provider.AttributeNameContainingRole) != null)", _ssoLogId, ref _messageCount);
            if (!skipTokenAndTimestampTest)
            {
                // verify tokens are only used once
                string tokenString = samlResponse.Issuer.NameIdentifier + federationCompany + federationRole +
                                     federationUser + samlAssertion.IssueInstant;
                bool hasBeenUsed = _userRepository.HasSAMLTokenBeenUsed(tokenString);
                if (hasBeenUsed) return SSOSignInResult.TOKEN_HAS_BEEN_USED;
                _userRepository.SaveSAMLToken(tokenString);
            }

            _userRepository.LogSsoTestDiabloMessages("3025 - after _userRepository.SaveSAMLToken(tokenString);", _ssoLogId, ref _messageCount);

            // special handling for TDA
            LoginId = "";
            if (Provider.UserLocation == SSOLocationType.SAMLSubject &&
                Provider.CompanyLocation == SSOLocationType.SAMLIssuer)
            {
                // lookup federated user
                try
                {
                    LoginId = _userRepository.LookupFederatedLoginId(federationUser, samlResponse.Issuer.NameIdentifier);
                    _userRepository.LogSsoTestDiabloMessages("3026 - after LoginId = _userRepository.LookupFederatedLoginId(federationUser, samlResponse.Issuer.NameIdentifier);", _ssoLogId, ref _messageCount);
                    _userRepository.LogSsoUpdate(ssoLogId, LoginID: LoginId);
                }
                catch (Exception ex)
                {
                    log.Error(ex, "Unable to lookup federated user");
                    return SSOSignInResult.FEDERATED_USER_LOOKUP_ERROR;
                }

                if (LoginId == "") return SSOSignInResult.FEDERATED_USER_NOT_FOUND;
                _userRepository.LogSsoTestDiabloMessages("3027 - after if (LoginId == \"\") return SSOSignInResult.FEDERATED_USER_NOT_FOUND;", _ssoLogId, ref _messageCount);

                Issuer = Provider.Issuer;
                var federatedLoginResult = SSOLogin(ipAddress, 0, 0, SSOLoginType.Federated);
                _userRepository.LogSsoTestDiabloMessages("3028 - after var federatedLoginResult = SSOLogin(ipAddress,0, 0, SSOLoginType.Federated);", _ssoLogId, ref _messageCount);
                return federatedLoginResult;
            }
            // end special handling for TDA

            // if the federated company is blank, try to fish it out of the database
            int companyId;
            if (string.IsNullOrEmpty(federationCompany))
            {
                companyId = Provider.CompanyId;
                _userRepository.LogSsoTestDiabloMessages("3029 - after  if (string.IsNullOrEmpty(federationCompany))", _ssoLogId, ref _messageCount);
            }
            else
            {
                companyId = _userRepository.MapFederatedCompanyId(federationCompany);
                _userRepository.LogSsoTestDiabloMessages("3030 - after companyId = _userRepository.MapFederatedCompanyId(federationCompany);", _ssoLogId, ref _messageCount);

                // test to see if it is a private provider - if so, the client companyid must equal the SSOProvider's companyid.
                if (Provider.IsPrivateProvider && companyId != Provider.CompanyId)
                {
                    return SSOSignInResult.PROVIDER_IS_PRIVATE;
                }

                // verify that a relationship exists with the provider's SSO configuration
                bool relationshipVerified = _userRepository.VerifySSOCompanyRelation(Provider.CompanyId, companyId);
                _userRepository.LogSsoTestDiabloMessages("3031 - after bool relationshipVerified = _userRepository.VerifySSOCompanyRelation(Provider.CompanyId, companyId);", _ssoLogId, ref _messageCount);
                if (!relationshipVerified) return SSOSignInResult.COMPANY_NOT_ASSOCIATED_WITH_AUTH_CREDENTIALS;
            }
            _userRepository.LogSsoUpdate(ssoLogId, CompanyID: companyId);

            _userRepository.LogSsoTestDiabloMessages("3032 - after if (!relationshipVerified) return SSOSignInResult.COMPANY_NOT_ASSOCIATED_WITH_AUTH_CREDENTIALS;", _ssoLogId, ref _messageCount);

            // make sure we got a company & user & role
            if (companyId == 0) return SSOSignInResult.TOKEN_INVALID_1;
            if (string.IsNullOrEmpty(federationUser) || string.IsNullOrEmpty(federationRole)) return SSOSignInResult.SAML_ASSERTION_ID_NOT_FOUND;
            _userRepository.LogSsoTestDiabloMessages("3032 - after if (string.IsNullOrEmpty(federationUser) || string.IsNullOrEmpty(federationRole)) return SSOSignInResult.SAML_ASSERTION_ID_NOT_FOUND;", _ssoLogId, ref _messageCount);

            int roleId;
            switch (federationRole)
            {
                case "PARTICIPANT":
                    roleId = (int)RoleEnum.Employee; // employee
                    break;
                case "STOCK_OPTION_ADMIN":
                    roleId = (int)RoleEnum.Stock_Option_Admin; // SOA
                    break;
                case "ADVISOR":
                    roleId = (int)RoleEnum.Advisor; // advisror
                    break;
                case "RAI_EMPLOYEE":
                    roleId = (int)RoleEnum.RAI_Employee; // rai employee
                    break;
                case "RAI_LTIP":
                    roleId = (int)RoleEnum.RAI_LTIP; // rai long term incentive
                    break;
                default:
                    return SSOSignInResult.TOKEN_INVALID_ROLE;
            }
            _userRepository.LogSsoTestDiabloMessages("3033 - after switch (federationRole)", _ssoLogId, ref _messageCount);
            // figure out the loginId the non-TDA way
            if (federationRole == "PARTICIPANT")
            {
                LoginId = "";
                RoleEnum roleEnum = (RoleEnum)roleId;
                if (roleEnum == RoleEnum.Employee ||
                    roleEnum == RoleEnum.RAI_Employee || roleEnum == RoleEnum.RAI_LTIP)
                {
                    switch (Provider.FederationMapFieldType)
                    {
                        case SSOFederationMapFieldType.EquityholderCode:
                            LoginId = _userRepository.MapFederatedLoginId(companyId, federationUser);
                            break;
                        case SSOFederationMapFieldType.ParticipantsBrokerAccountNumber:
                            LoginId = _userRepository.MapFederatedLoginInByBroker(companyId, federationUser);
                            break;
                        case SSOFederationMapFieldType.LoginID:
                            LoginId = federationUser;
                            break;
                        default:
                            LoginId = "";
                            break;
                    }
                }

            }
            _userRepository.LogSsoTestDiabloMessages("3034 - after if (federationRole == \"PARTICIPANT\")", _ssoLogId, ref _messageCount);
            _userRepository.LogSsoUpdate(ssoLogId, LoginID: LoginId);

            if (string.IsNullOrEmpty(LoginId)) return SSOSignInResult.TOKEN_INVALID_2;

            Issuer = Provider.Issuer;
            var loginResult = SSOLogin(ipAddress, roleId, companyId);
            _userRepository.LogSsoTestDiabloMessages("3035 - var loginResult = SSOLogin(ipAddress, roleId, companyId);", _ssoLogId, ref _messageCount);
            return loginResult;
        }

        [Transaction]
        public SSOSignInResult StockCrossSignIn(string hashedQueryString, string ipAddress)
        {
            if (string.IsNullOrEmpty(hashedQueryString)) return SSOSignInResult.NO_DATA;

            var providerId = _userRepository.GetSSOCompanyID("STOCKCROSS");
            var provider = _userRepository.GetSSOProvider(providerId);
            Issuer = provider.Issuer;

            string unencryptedHash;
            try
            {
                var blowfish = new Blowfish(provider.CertificateString);
                unencryptedHash = blowfish.Decipher(hashedQueryString);
            }
            catch (Exception ex)
            {
                log.Error(ex, "Unable to decipher hashed query string");
                using (log.CreateContext(cb => cb.WithPii()))
                {
                    log.Error(ex, "Unable to decipher {HashedQueryString}", hashedQueryString);
                }
               
                return SSOSignInResult.DECRYPTION_FAILED;
            }

            var queryStringItems = HttpUtility.ParseQueryString(unencryptedHash);
            if (queryStringItems.Count != 3) return SSOSignInResult.INCORRECT_DATA_FORMAT;

            // check timestamp
            decimal requestMsSinceEpoch;
            bool isNumeric = decimal.TryParse(queryStringItems[2], out requestMsSinceEpoch);
            if (!isNumeric) return SSOSignInResult.TOKEN_INVALID;

            try
            {
                var span = DateTime.UtcNow.Subtract(new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddMilliseconds(requestMsSinceEpoch.ToDouble()));
                var seconds = span.TotalSeconds.ToDecimal();
                if (seconds == -1 || seconds > provider.SecondsUntilTokenExpiration) return SSOSignInResult.TOKEN_EXPIRED;
            }
            catch (Exception ex)
            {
                log.Error(ex, "Invalid timestamp");
                return SSOSignInResult.INVALID_TIMESTAMP;
            }

            // lookup company code
            var clientCompanyIdCode = "STOCKX_" + queryStringItems[1];
            if (clientCompanyIdCode.Length > 12) return SSOSignInResult.TOKEN_INVALID_1;

            Company = _companyRepository.GetCompanyByClientCompanyID(clientCompanyIdCode);
            if (Company.Id == 0) return SSOSignInResult.TOKEN_INVALID_1;

            // lookup loginid
            var account = queryStringItems[0];
            LoginId = _userRepository.GetLoginIdByAccount(account, Company.Id);
            if (string.IsNullOrEmpty(LoginId)) return SSOSignInResult.FEDERATED_USER_NOT_FOUND;

            var loginResult = SSOLogin(ipAddress, (int)RoleEnum.Employee, Company.Id);
            return loginResult;
        }

        [Trace]
        private SSOSignInResult SSOLogin(string ipAddress, int roleId = 0, int companyId = 0, SSOLoginType loginType = SSOLoginType.Undefined)
        {

            int providerId = 0;

            // unfederated verifications
            if (loginType == SSOLoginType.EASi || loginType == SSOLoginType.Undefined)
            {
                bool active = _companyRepository.GetCompanyStatus(companyId) == "A";
                if (!active) return SSOSignInResult.COMPANY_NOT_ACTIVE;

                // check to see if we have a SA role. If so, bail.
                var roles = _userRepository.GetAvailableRolesByLogin(LoginId);
                if (roles.Any(x => x.Id == 1 || x.ParentRoleId == 1)) return SSOSignInResult.SYSADMIN_NOT_ALLOWED;
            }

            _userRepository.LogSsoTestDiabloMessages("3036 - if (loginType == SSOLoginType.EASi || loginType == SSOLoginType.Undefined)", _ssoLogId, ref _messageCount);

            // federated verifications
            if (loginType == SSOLoginType.Federated)
            {
                var providerIdAsString =
                    _schemaPropertiesRepository.GetSchemaPropertyValueByName("SSO_PROVIDER_ID_FOR_OKTA_EM", "162355");

                var parseInternalProviderIdSuccess = int.TryParse(providerIdAsString, out int internalUserProviderId);
                var internalProvider = parseInternalProviderIdSuccess &&
                                       UserCompanyRelations.ProviderID == internalUserProviderId;

                // test if we are a sysadmin and get company/roles
                if (!internalProvider && UserCompanyRelations.AdminRoleCount > 0) return SSOSignInResult.SYSADMIN_NOT_ALLOWED;

                if (UserCompanyRelations.RoleCount == 1 && roleId == 0)
                    Role = _userRepository.GetRoleById(UserCompanyRelations.SingleRoleID);
                if (UserCompanyRelations.CompanyCount == 1 && companyId == 0)
                    Company = _companyRepository.GetCompanyById(UserCompanyRelations.SingleCompanyID);
                providerId = UserCompanyRelations.ProviderID;

                // test to see if user has a relationship with IdP
                if (providerId > 0 && LoginId.Length > 0)
                {
                    bool hasUserRelation = _userRepository.VerifySSOUserRelation(LoginId, providerId);
                    if (!hasUserRelation) return SSOSignInResult.USER_NO_RELATION_TO_IDP;
                }
                else
                {
                    return SSOSignInResult.MISSING_PROVIDER;
                }
            }

            _userRepository.LogSsoTestDiabloMessages("3037 - if (loginType == SSOLoginType.Federated)", _ssoLogId, ref _messageCount);

            // load role/company if supplied
            if (roleId != 0)
            {
                Role = _userRepository.GetRoleById(roleId);
            }
            else
            {
                Role = new Role(_userRepository);
            }

            _userRepository.LogSsoTestDiabloMessages("3038 - if (roleId != 0) ", _ssoLogId, ref _messageCount);

            if (companyId != 0)
            {
                Company = _companyRepository.GetCompanyById(companyId);
            }
            else
            {
                Company = new Company();
            }

            _userRepository.LogSsoTestDiabloMessages("3039 - if (companyId != 0) ", _ssoLogId, ref _messageCount);

            // verification of role/company happens in the manual login sequence
            string password = _userRepository.GetPassword(LoginId);
            var userSession = new UserSession(_userRepository, _companyRepository, _legacyRepository, "");
            var success = userSession.ManualLogin(LoginId, password, Role.Id, Company.Id, ipAddress);

            _userRepository.LogSsoTestDiabloMessages("3040 - var success = userSession.ManualLogin(LoginId, password,Role.Id,Company.Id,ipAddress);", _ssoLogId, ref _messageCount);

            if (!success) return SSOSignInResult.LOGIN_FAILED;

            SUID = userSession.SUID;

            // set legacy session vars
            if (providerId > 0)
            {
                _legacyRepository.RegisterSessionVar(SUID, "PROVIDERID", providerId.ToString(CultureInfo.InvariantCulture));
            }

            if (Role.Id != 0)
            {
                _legacyRepository.RegisterSessionVar(SUID, "ROLEID", Role.Id.ToString(CultureInfo.InvariantCulture));
                _legacyRepository.RegisterSessionVar(SUID, "ROLECOUNT", "1");
            }
            else
            {
                _legacyRepository.RegisterSessionVar(SUID, "ROLECOUNT", UserCompanyRelations.RoleCount.ToString());
            }

            if (Company.Id != 0)
            {
                _legacyRepository.RegisterSessionVar(SUID, "COMPANYCOUNT", "1");
            }
            else
            {
                _legacyRepository.RegisterSessionVar(SUID, "COMPANYCOUNT", UserCompanyRelations.CompanyCount.ToString());
            }
            _legacyRepository.RegisterSessionVar(SUID, "VALIDIPADDRESS", "Y");
            _userRepository.LogSsoTestDiabloMessages("3041 - _legacyRepository.RegisterSessionVar", _ssoLogId, ref _messageCount);
            // update the sso session table
            int sessionId = _userRepository.RegisterSSOSession(SUID, Issuer, Company.Id);
            _userRepository.LogSsoTestDiabloMessages("3042 - int sessionId = _userRepository.RegisterSSOSession(SUID, Issuer, Company.Id);", _ssoLogId, ref _messageCount);
            Id = sessionId;

            return SSOSignInResult.SUCCESS;
        }

        [Transaction]
        public ValidationResult Validate()
        {
            var validator = new SSOSessionValidator();
            return validator.Validate(this);
        }

        [Transaction]
        public void SetSessionIdentifier(int ssoLogId, int messageCount)
        {
            _ssoLogId = ssoLogId;
            _messageCount = messageCount;
        }
    }
}
