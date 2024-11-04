using Certent.EM.Logging;
using ComponentSpace.SAML2.Assertions;
using ComponentSpace.SAML2.Protocols;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.Companies;
using EM.BusinessLogic.Enums;
using EM.BusinessLogic.Helpers;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Users.Enums;
using EM.BusinessLogic.Users.Validation;
using EM.Utilities.Extensions;
using FluentValidation.Results;
using System;
using System.Globalization;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Security.Cryptography.Xml;
using System.Text;
using System.Web;
using System.Xml;


namespace EM.BusinessLogic.Users
{
    public class SSOSession : BaseEntity
    {
        private static readonly Serilog.ILogger Log = Serilog.Log.ForContext<SSOSession>();
        private readonly IUserRepository _userRepository;
        private readonly ICompanyRepository _companyRepository;
        private readonly ILegacyRepository _legacyRepository;
        private readonly ISchemaPropertiesRepository _schemaPropertiesRepository;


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
                return _userCompanyRelations ?? (_userCompanyRelations = _userRepository.GetSsoUserCompanyRelations(LoginId, Issuer));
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

        [Trace]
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
                Log.Error(ex, "Cannot parse SAML XML into SAMLResponse");
                return SSOSignInResult.SAML_NOT_ABLE_TO_BE_CONVERTED_TO_OBJECT;
            }

            // check for multiple assertions
            int assertionCount = samlResponse.GetAssertions().Count + samlResponse.GetSignedAssertions().Count + samlResponse.GetEncryptedAssertions().Count;
            if (assertionCount != 1) return SSOSignInResult.MULTIPLE_ASSERTIONS;

            // check for missing signing/encryption
            if (!SAMLMessageSignature.IsSigned(samlResponseXml) &&
                samlResponse.GetSignedAssertions().Count + samlResponse.GetEncryptedAssertions().Count == 0)
            {
                _userRepository.LogSsoUpdate(ssoLogId, ResponseSigned: false);
                return SSOSignInResult.NEITHER_SAML_RESPONSE_NOR_ASSERTION_SIGNED;
            }
            _userRepository.LogSsoUpdate(ssoLogId, ResponseSigned: true);

            // verify we have a name identifier
            var samlResponseIssuer = samlResponse.Issuer.NameIdentifier;
            _userRepository.LogSsoUpdate(ssoLogId, Provider: samlResponseIssuer);

            DateTime samlResponseIssuerInstant = samlResponse.IssueInstant;
            if (samlResponseIssuer == "") return SSOSignInResult.RESPONSE_SIGNATURE_BUT_NO_ISSUER_SUPPLIED;

            // load the SSO provider
            int ssoCompanyId = _userRepository.GetSSOCompanyID(samlResponseIssuer);
            Provider = _userRepository.GetSSOProvider(ssoCompanyId);
            _userRepository.LogSsoUpdate(ssoLogId, CompanyID: ssoCompanyId);

            bool signingPresent = false;
            var x509Certificate = new X509Certificate2();
            if (SAMLMessageSignature.IsSigned(samlResponseXml))
            {

                // load the certificate
                try
                {
                    byte[] certBytes = Encoding.ASCII.GetBytes(Provider.CertificateString);
                    x509Certificate.Import(certBytes);
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "No public key available for the response");
                    return SSOSignInResult.UNABLE_TO_IMPORT_PROVIDERS_PUBLIC_KEY_FOR_RESPONSE;
                }

                try
                {
                    if (!SAMLMessageSignature.Verify(samlResponseXml, x509Certificate))
                    {
                        _userRepository.LogSsoUpdate(ssoLogId, ResponseVerified: false, CertificateResponse: Provider.CertificateString);
                        Log.Warning("Certificate Response: {Provider_CertificateString}. Cannot verify response signature for {provider}", Provider.CertificateString, Provider.Issuer);
                        return SSOSignInResult.RESPONSE_SIGNATURE_FAILED;
                    }

                    _userRepository.LogSsoUpdate(ssoLogId, ResponseVerified: true, CertificateResponse: Provider.CertificateString);
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Certificate Response: {Provider_CertificateString}. Cannot verify response signature for {provider}", Provider.CertificateString, Provider.Issuer);
                    return SSOSignInResult.RESPONSE_SIGNATURE_FAILED;
                }

                signingPresent = true;
            }
            

            // test for encrypted assertion requirements
            if (samlResponse.GetEncryptedAssertions().Count == 0 && Provider.PrivateCertID != 0)
            {
                return SSOSignInResult.PROVIDER_REQUIRED_TO_USE_ENCRYPTED_ASSERTIONS_AND_NO_ENCRYPTED_ASSERTIONS_EXIST;
            }


            if (samlResponse.GetEncryptedAssertions().Count > 0 && Provider.PrivateCertID == 0)
            {
                return SSOSignInResult.PROVIDER_USING_ENCRYPTED_ASSERTIONS_AND_NOT_ASSOCIATED_WITH_PRIVATE_CERT;
            }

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


            }
            else if (samlResponse.GetSignedAssertions().Count == 1)
            {
                var signedAssertionElement = samlResponse.GetSignedAssertions().First();
                samlAssertion = new SAMLAssertion(signedAssertionElement);
            }
            else if (samlResponse.GetAssertions().Count == 1)
            {
                samlAssertion = samlResponse.GetAssertions().First();
            }

            // check for a missing assertion
            if (samlAssertion == null) return SSOSignInResult.ASSERTION_NOT_FOUND;

            // if its signed, switch over to the assertion issuer and verify it
            string samlAssertionIssuer = "";
            DateTime samlAssertionIssuerInstant = DateTime.MinValue;
            if (SAMLAssertionSignature.IsSigned(samlAssertion.ToXml()))
            {
                _userRepository.LogSsoUpdate(ssoLogId, AssertionSigned: true);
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

                // load the cert
                try
                {
                    x509Certificate = new X509Certificate2();
                    byte[] certBytes = Encoding.ASCII.GetBytes(Provider.CertificateString);
                    x509Certificate.Import(certBytes);
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "SSO Company ID: {ssoCompanyId}, Certificate Response: {Provider_CertificateString}. No public key available for the response", ssoCompanyId, Provider.CertificateString);
                    return SSOSignInResult.UNABLE_TO_IMPORT_PROVIDERS_PUBLIC_KEY_FOR_ASSERTION;
                }

                // verify the sig of the assertion
                try
                {

                    var samlAssertionVerified = SAMLAssertionSignature.Verify(signedAssertionElement, x509Certificate);
                    
                    // custom code just for BAML which will verify Assertion. If the assertion verfiied does not match the signature on the
                    // saml and the certificate in the SAML then we fail the authentication and send an assertion signature failed response
                    var environment = _schemaPropertiesRepository.GetDbaEnvironment();
                    
                    // within BAML environment
                    if (environment.Equals("BAML"))
                    {
                        //check baml provider
                        var isBamlProvider = Provider.CompanyId ==  664627;
                        
                        //check only for BAML provider
                        if (!samlAssertionVerified && isBamlProvider)
                        {
                            _userRepository.LogSsoUpdate(ssoLogId, AssertionVerified: false, CertificateAssertion: Provider.CertificateString);
                            Log.Warning("Certificate Assertion: {Provider_CertificateString}. Cannot verify assertion signature for the {provider}", Provider.CertificateString, Provider.Issuer);
                            return SSOSignInResult.ASSERTION_SIGNATURE_FAILED;
                        }
                    }

                    Log.Warning("Assertion verification failed. Authentication allowed after assertion verification failed for the  SSO provider {provider}", Provider.Issuer);
                    _userRepository.LogSsoUpdate(ssoLogId,  AssertionVerified: samlAssertionVerified, CertificateAssertion: Provider.CertificateString);

                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Certificate Assertion: {Provider_CertificateString}. Cannot verify assertion signature for the {provider}", Provider.CertificateString, Provider.Issuer);
                    return SSOSignInResult.ASSERTION_SIGNATURE_FAILED;
                }
                signingPresent = true;
            }
            else
            {
                _userRepository.LogSsoUpdate(ssoLogId, AssertionSigned: false);
            }

            // if neither the response or assertion is signed, that's bad
            if (!signingPresent) return SSOSignInResult.NEITHER_SAML_RESPONSE_NOR_ASSERTION_SIGNED;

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
                    Log.Error(ex, "SSO Company ID: {ssoCompanyId}, Timestamp Information: Assertion Issuer: {samlAssertionIssuer}, Assertion Issued Instant: {samlAssertionIssuerInstant}, Response Issuer Instant: {samlResponseIssuerInstant}. Bad timestamp", ssoCompanyId, samlAssertionIssuer, samlAssertionIssuerInstant, samlResponseIssuerInstant);
                    return SSOSignInResult.INVALID_TIMESTAMP;
                }
                // verify we're still in our time window
                if (secondsSinceAssertionIssued > Provider.SecondsUntilTokenExpiration)
                {
                    return SSOSignInResult.TOKEN_EXPIRED;
                }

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
                Log.Error(ex, "User Location Type: {Provider_UserLocation}. Unable to map to federated user", Provider.UserLocation);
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
                Log.Error(ex, "Company Location Type: {Provider_CompanyLocation}. Unable to map to company", Provider.CompanyLocation);
                return SSOSignInResult.COMPANY_ELEMENT_NOT_IN_SSO_PROVIDER_SPECIFIED_LOCATION;
            }

            // get the role
            string federationRole = "";
            if (samlAssertion.GetAttributeValue(Provider.AttributeNameContainingRole) != null)
            {
                federationRole = samlAssertion.GetAttributeValue(Provider.AttributeNameContainingRole);
                _userRepository.LogSsoUpdate(ssoLogId, AttributeRole: federationRole);
            }

            if (!skipTokenAndTimestampTest)
            {
                // verify tokens are only used once
                string tokenString = samlResponse.Issuer.NameIdentifier + federationCompany + federationRole +
                                     federationUser + samlAssertion.IssueInstant;
                bool hasBeenUsed = _userRepository.HasSAMLTokenBeenUsed(tokenString);
                if (hasBeenUsed) return SSOSignInResult.TOKEN_HAS_BEEN_USED;
                _userRepository.SaveSAMLToken(tokenString);
            }


            // special handling for TDA
            LoginId = "";
            if (Provider.UserLocation == SSOLocationType.SAMLSubject &&
                Provider.CompanyLocation == SSOLocationType.SAMLIssuer)
            {
                // lookup federated user
                try
                {
                    LoginId = _userRepository.LookupFederatedLoginId(federationUser, samlResponse.Issuer.NameIdentifier);
                    _userRepository.LogSsoUpdate(ssoLogId, LoginID: LoginId);
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "SAML Issuer: {samlResponse_Issuer_NameIdentifier}. Unable to lookup federated user", samlResponse.Issuer.NameIdentifier);
                    return SSOSignInResult.FEDERATED_USER_LOOKUP_ERROR;
                }

                if (LoginId == "")
                {
                    return SSOSignInResult.FEDERATED_USER_NOT_FOUND;
                }

                Issuer = Provider.Issuer;
                var federatedLoginResult = SSOLogin(ipAddress, 0, 0, SSOLoginType.Federated);
                Log.Debug("Login ID: {LoginId}, Federation User: {federationUser}, SAML Issuer: {samlResponse_Issuer_NameIdentifier}. SAML 2.0 exit", LoginId, federationUser, samlResponse.Issuer.NameIdentifier);
                return federatedLoginResult;
            }
            // end special handling for TDA

            // if the federated company is blank, try to fish it out of the database
            int companyId;
            if (string.IsNullOrEmpty(federationCompany))
            {
                companyId = Provider.CompanyId;
            }
            else
            {
                companyId = _userRepository.MapFederatedCompanyId(federationCompany);

                // test to see if it is a private provider - if so, the client companyid must equal the SSOProvider's companyid.
                if (Provider.IsPrivateProvider && companyId != Provider.CompanyId)
                {
                    return SSOSignInResult.PROVIDER_IS_PRIVATE;
                }

                // verify that a relationship exists with the provider's SSO configuration
                bool relationshipVerified = _userRepository.VerifySSOCompanyRelation(Provider.CompanyId, companyId);
                if (!relationshipVerified)
                {
                    return SSOSignInResult.COMPANY_NOT_ASSOCIATED_WITH_AUTH_CREDENTIALS;
                }
            }
            _userRepository.LogSsoUpdate(ssoLogId, CompanyID: companyId);


            // make sure we got a company & user & role
            if (companyId == 0) return SSOSignInResult.TOKEN_INVALID_1;
            if (string.IsNullOrEmpty(federationUser) || string.IsNullOrEmpty(federationRole)) return SSOSignInResult.SAML_ASSERTION_ID_NOT_FOUND;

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


            _userRepository.LogSsoUpdate(ssoLogId, LoginID: LoginId);

            if (string.IsNullOrEmpty(LoginId)) return SSOSignInResult.TOKEN_INVALID_2;

            Issuer = Provider.Issuer;
            var loginResult = SSOLogin(ipAddress, roleId, companyId);
            Log.Debug("Login ID: {LoginId}, CompanyID: {companyId}, Federation User: {federationUser}, FederationMapFieldType: {Provider_FederationMapFieldType}, FederationRole: {federationRole}. SAML 1.0 exit", LoginId, companyId, federationUser, Provider.FederationMapFieldType, federationRole);
            return loginResult;
        }

        [Trace]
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
                Log.WithPii().Error(ex, "Unable to decipher {HashedQueryString}", hashedQueryString);   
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
                Log.Error(ex, "Invalid timestamp");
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


            // load role/company if supplied
            if (roleId != 0)
            {
                Role = _userRepository.GetRoleById(roleId);
            }
            else
            {
                Role = new Role(_userRepository);
            }


            if (companyId != 0)
            {
                Company = _companyRepository.GetCompanyById(companyId);
            }
            else
            {
                Company = new Company();
            }


            // verification of role/company happens in the manual login sequence
            string password = _userRepository.GetPassword(LoginId);
            var userSession = new UserSession(_userRepository, _companyRepository, _legacyRepository, "");
            var success = userSession.ManualLogin(LoginId, password, Role.Id, Company.Id, ipAddress);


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
            // update the sso session table
            int sessionId = _userRepository.RegisterSSOSession(SUID, Issuer, Company.Id);
            Id = sessionId;

            return SSOSignInResult.SUCCESS;
        }

        [Trace]
        public ValidationResult Validate()
        {
            var validator = new SSOSessionValidator();
            return validator.Validate(this);
        }

        [Trace]
        public void SetSessionIdentifier(int ssoLogId, int messageCount)
        {
        }
    }
}
