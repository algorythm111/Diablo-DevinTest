using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using EM.DTO.Users;
using EM.Services.Controllers;
using EM.Tests.Fixtures;
using EM.Tests.Helpers;
using Xunit;

namespace EM.Tests.APIControllerTests.SSO
{
    public class SAMLTests : BaseTest
    {
        public SAMLTests()
        {
            AutomapperFixture.Initialize();
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void SSOSAMLLoginSignedResponseUsingSubjectTest()
        {
            string issuerIdentifier = "QASSOISSUERFEDID";
            string subject = "FEY_SSO1";
            string loginId = "TFEY_SSO1";
            bool signAssertion = false;
            bool encryptAssertion = false;
            bool signResponse = true;

            // prep the test account
            StageSAMLUser(loginId);
            CleanOldSSOTokens(issuerIdentifier);
            StagePrivateCertificate(issuerIdentifier, encryptAssertion);
            var helper = new SAMLHelper();

            var samlResponse = helper.CreateResponse(issuerIdentifier, signAssertion, encryptAssertion, signResponse, subject);

            var context = new ContextGenerator().GenerateEmptyControllerContext();
            var controller = new AccountController(UserRepository, CompanyRepository, LegacyRepository, PathProvider, SiteRepository, SchemaPropertiesRepository,
                FeatureService, FeatureRepository, GetLogger<AccountController>(), UserValidationRepository)
            { ControllerContext = context };


            var response = controller.SSOSAMLLogin(samlResponse, "127.0.0.1", 0);
            var result = response.Content.ReadAsAsync<SSOSignInResultDTO>().Result;
            ClearPrivateCertAssignment(issuerIdentifier);

            Assert.Equal("SUCCESS", result.Message);
            Assert.NotNull(result.TokenResponse);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void SSOSAMLLoginSignedResponseEncryptedUsingSubjectSuccessTest()
        {
            string issuerIdentifier = "QASSOISSUERFEDID";
            string subject = "FEY_SSO1";
            string loginId = "TFEY_SSO1";
            bool signAssertion = false;
            bool encryptAssertion = true;
            bool signResponse = true;

            // prep the test account
            StageSAMLUser(loginId);
            CleanOldSSOTokens(issuerIdentifier);
            StagePrivateCertificate(issuerIdentifier, encryptAssertion);

            var helper = new SAMLHelper();
            var samlResponse = helper.CreateResponse(issuerIdentifier, signAssertion, encryptAssertion, signResponse, subject);

            var context = new ContextGenerator().GenerateEmptyControllerContext();
            var controller = new AccountController(UserRepository, CompanyRepository, LegacyRepository, PathProvider, SiteRepository, SchemaPropertiesRepository,
                FeatureService, FeatureRepository, GetLogger<AccountController>(), UserValidationRepository)
            { ControllerContext = context };

            var response = controller.SSOSAMLLogin(samlResponse, "127.0.0.1", 0);
            var result = response.Content.ReadAsAsync<SSOSignInResultDTO>().Result;
            ClearPrivateCertAssignment(issuerIdentifier);

            Assert.Equal("SUCCESS", result.Message);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void SSOSAMLLoginSignedResponseEncryptedUsingSubjectFailTest()
        {
            string issuerIdentifier = "QASSOISSUERFEDID";
            string subject = "FEY_SSO1";
            string loginId = "TFEY_SSO1";
            bool signAssertion = false;
            bool encryptAssertion = true;
            bool signResponse = true;

            // prep the test account
            StageSAMLUser(loginId);
            CleanOldSSOTokens(issuerIdentifier);
            StagePrivateCertificate(issuerIdentifier, false); // this will disassocate the private key

            var helper = new SAMLHelper();
            var samlResponse = helper.CreateResponse(issuerIdentifier, signAssertion, encryptAssertion, signResponse, subject);

            var context = new ContextGenerator().GenerateEmptyControllerContext();
            var controller = new AccountController(UserRepository, CompanyRepository, LegacyRepository, PathProvider, SiteRepository, SchemaPropertiesRepository,
                FeatureService, FeatureRepository, GetLogger<AccountController>(), UserValidationRepository)
            { ControllerContext = context };

            var response = controller.SSOSAMLLogin(samlResponse, "127.0.0.1", 0);
            var result = response.Content.ReadAsAsync<SSOSignInResultDTO>().Result;
            ClearPrivateCertAssignment(issuerIdentifier);

            Assert.Equal("PROVIDER_USING_ENCRYPTED_ASSERTIONS_AND_NOT_ASSOCIATED_WITH_PRIVATE_CERT", result.Message);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void SSOSAMLLoginSignedAssertionUsingSubjectTest()
        {
            string issuerIdentifier = "QASSOISSUERFEDID";
            string subject = "FEY_SSO1";
            string loginId = "TFEY_SSO1";
            bool signAssertion = true;
            bool encryptAssertion = false;
            bool signResponse = false;

            // prep the test account
            StageSAMLUser(loginId);
            CleanOldSSOTokens(issuerIdentifier);
            StagePrivateCertificate(issuerIdentifier, encryptAssertion);
            StagePublicCert(issuerIdentifier);

            var helper = new SAMLHelper();
            var samlResponse = helper.CreateResponse(issuerIdentifier, signAssertion, encryptAssertion, signResponse, subject);

            var context = new ContextGenerator().GenerateEmptyControllerContext();
            var controller = new AccountController(UserRepository, CompanyRepository, LegacyRepository, PathProvider, SiteRepository, SchemaPropertiesRepository,
                FeatureService, FeatureRepository, GetLogger<AccountController>(), UserValidationRepository)
            { ControllerContext = context };


            var response = controller.SSOSAMLLogin(samlResponse, "127.0.0.1", 0);
            var result = response.Content.ReadAsAsync<SSOSignInResultDTO>().Result;
            ClearPrivateCertAssignment(issuerIdentifier);

            Assert.Equal("SUCCESS", result.Message);

        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void SSOSAMLLoginSignedAssertionEncryptedUsingSubjectTest()
        {
            string issuerIdentifier = "QASSOISSUERFEDID";
            string subject = "FEY_SSO1";
            string loginId = "TFEY_SSO1";
            bool signAssertion = true;
            bool encryptAssertion = true;
            bool signResponse = false;

            // prep the test account
            StageSAMLUser(loginId);
            CleanOldSSOTokens(issuerIdentifier);
            StagePrivateCertificate(issuerIdentifier, encryptAssertion);

            var helper = new SAMLHelper();
            var samlResponse = helper.CreateResponse(issuerIdentifier, signAssertion, encryptAssertion, signResponse, subject);

            var context = new ContextGenerator().GenerateEmptyControllerContext();
            var controller = new AccountController(UserRepository, CompanyRepository, LegacyRepository, PathProvider, SiteRepository, SchemaPropertiesRepository,
                FeatureService, FeatureRepository, GetLogger<AccountController>(), UserValidationRepository)
            { ControllerContext = context };


            var response = controller.SSOSAMLLogin(samlResponse, "127.0.0.1", 0);
            var result = response.Content.ReadAsAsync<SSOSignInResultDTO>().Result;
            ClearPrivateCertAssignment(issuerIdentifier);

            Assert.Equal("SUCCESS", result.Message);
            Assert.NotNull(result.TokenResponse);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void SSOSAMLLoginEncryptOnlyUsingSubjectTest()
        {
            string issuerIdentifier = "QASSOISSUERFEDID";
            string subject = "FEY_SSO1";
            string loginId = "TFEY_SSO1";
            bool signAssertion = false;
            bool encryptAssertion = true;
            bool signResponse = false;

            // prep the test account
            StageSAMLUser(loginId);
            CleanOldSSOTokens(issuerIdentifier);
            StagePrivateCertificate(issuerIdentifier, encryptAssertion);

            var helper = new SAMLHelper();
            var samlResponse = helper.CreateResponse(issuerIdentifier, signAssertion, encryptAssertion, signResponse, subject);

            var context = new ContextGenerator().GenerateEmptyControllerContext();
            var controller = new AccountController(UserRepository, CompanyRepository, LegacyRepository, PathProvider, SiteRepository, SchemaPropertiesRepository,
                FeatureService, FeatureRepository, GetLogger<AccountController>(), UserValidationRepository)
            { ControllerContext = context };


            var response = controller.SSOSAMLLogin(samlResponse, "127.0.0.1", 0);
            var result = response.Content.ReadAsAsync<SSOSignInResultDTO>().Result;
            ClearPrivateCertAssignment(issuerIdentifier);

            Assert.Equal("NEITHER_SAML_RESPONSE_NOR_ASSERTION_SIGNED", result.Message);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void SSOSAMLLoginSignEverythingUsingSubjectTest()
        {
            string issuerIdentifier = "QASSOISSUERFEDID";
            string subject = "FEY_SSO1";
            string loginId = "TFEY_SSO1";
            bool signAssertion = true;
            bool encryptAssertion = true;
            bool signResponse = true;

            // prep the test account
            StageSAMLUser(loginId);
            CleanOldSSOTokens(issuerIdentifier);
            StagePrivateCertificate(issuerIdentifier, encryptAssertion);

            var helper = new SAMLHelper();
            var samlResponse = helper.CreateResponse(issuerIdentifier, signAssertion, encryptAssertion, signResponse, subject);

            var context = new ContextGenerator().GenerateEmptyControllerContext();
            var controller = new AccountController(UserRepository, CompanyRepository, LegacyRepository, PathProvider, SiteRepository, SchemaPropertiesRepository,
                FeatureService, FeatureRepository, GetLogger<AccountController>(), UserValidationRepository)
            { ControllerContext = context };

            var response = controller.SSOSAMLLogin(samlResponse, "127.0.0.1", 0);
            var result = response.Content.ReadAsAsync<SSOSignInResultDTO>().Result;
            ClearPrivateCertAssignment(issuerIdentifier);

            Assert.Equal("SUCCESS", result.Message);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void SSOSAMLLoginSignNothingUsingSubjectTest()
        {
            string issuerIdentifier = "QASSOISSUERFEDID";
            string subject = "FEY_SSO1";
            string loginId = "TFEY_SSO1";
            bool signAssertion = false;
            bool encryptAssertion = false;
            bool signResponse = false;

            // prep the test account
            StageSAMLUser(loginId);
            CleanOldSSOTokens(issuerIdentifier);
            StagePrivateCertificate(issuerIdentifier, encryptAssertion);

            var helper = new SAMLHelper();
            var samlResponse = helper.CreateResponse(issuerIdentifier, signAssertion, encryptAssertion, signResponse, subject);

            var context = new ContextGenerator().GenerateEmptyControllerContext();
            var controller = new AccountController(UserRepository, CompanyRepository, LegacyRepository, PathProvider, SiteRepository, SchemaPropertiesRepository,
                FeatureService, FeatureRepository, GetLogger<AccountController>(), UserValidationRepository)
            { ControllerContext = context };

            var response = controller.SSOSAMLLogin(samlResponse, "127.0.0.1", 0);
            var result = response.Content.ReadAsAsync<SSOSignInResultDTO>().Result;
            ClearPrivateCertAssignment(issuerIdentifier);

            Assert.Equal("NEITHER_SAML_RESPONSE_NOR_ASSERTION_SIGNED", result.Message);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void SSOSAMLLoginUsingMissingSubjectTest()
        {
            string issuerIdentifier = "QASSOISSUERFEDID";
            string subject = ""; // I'm gone!
            bool signAssertion = false;
            bool encryptAssertion = false;
            bool signResponse = true;

            // prep the test account
            StageSAMLUser("TFEY_SSO1");
            CleanOldSSOTokens(issuerIdentifier);
            StagePrivateCertificate(issuerIdentifier, encryptAssertion);


            var helper = new SAMLHelper();
            var samlResponse = helper.CreateResponse(issuerIdentifier, signAssertion, encryptAssertion, signResponse, subject);

            var context = new ContextGenerator().GenerateEmptyControllerContext();
            var controller = new AccountController(UserRepository, CompanyRepository, LegacyRepository, PathProvider, SiteRepository, SchemaPropertiesRepository,
                FeatureService, FeatureRepository, GetLogger<AccountController>(), UserValidationRepository)
            { ControllerContext = context };

            var response = controller.SSOSAMLLogin(samlResponse, "127.0.0.1", 0);
            var result = response.Content.ReadAsAsync<SSOSignInResultDTO>().Result;
            ClearPrivateCertAssignment(issuerIdentifier);

            Assert.Equal("USER_SHOULD_BE_IN_ASSERTION_ISSUER", result.Message);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void SSOSAMLLoginUsingAttributeSuccessTest()
        {
            string issuerIdentifier = "RAYMOND_JAMES";
            string user = "GFLOCK1"; //userid = 2454127, company = 107011 (Flotek Industries, Inc.), eqhid = 2577023
            string company = "Flo15999";
            string accountNumber = "test12345";
            string role = "PARTICIPANT";
            bool signAssertion = false;
            bool encryptAssertion = false;
            bool signResponse = true;

            // stage the RJ company relation
            Database.Database.ExecuteSqlCommand("INSERT INTO EMS_SSO_COMPANY_RELATION(providercompanyid,companyid) SELECT 103871,107011 FROM DUAL WHERE NOT EXISTS(SELECT * FROM EMS_SSO_COMPANY_RELATION WHERE companyid = 107011)");
            // stage the account #
            Database.Database.ExecuteSqlCommand("update ems_participant_advisor set accountnumber = crypt('test12345') where equityholderid = 2577023");

            // prep the test account
            StageSAMLUser(user);
            CleanOldSSOTokens(issuerIdentifier);
            StagePrivateCertificate(issuerIdentifier, encryptAssertion);
            StagePublicCert(issuerIdentifier);

            string subject = "";
            var attributes = new Dictionary<string, string>();
            attributes.Add("USER", accountNumber);
            attributes.Add("ROLE", role);
            attributes.Add("COMPANY", company);

            var helper = new SAMLHelper();
            var samlResponse = helper.CreateResponse(issuerIdentifier, signAssertion, encryptAssertion, signResponse, subject, attributes);

            var context = new ContextGenerator().GenerateEmptyControllerContext();
            var controller = new AccountController(UserRepository, CompanyRepository, LegacyRepository, PathProvider, SiteRepository, SchemaPropertiesRepository,
                FeatureService, FeatureRepository, GetLogger<AccountController>(), UserValidationRepository)
            { ControllerContext = context };

            var response = controller.SSOSAMLLogin(samlResponse, "127.0.0.1", 0);
            var result = response.Content.ReadAsAsync<SSOSignInResultDTO>().Result;
            ClearPrivateCertAssignment(issuerIdentifier);

            Assert.Equal("SUCCESS", result.Message);
            Assert.NotNull(result.TokenResponse);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void SSOSAMLLoginUsingAttributeMissingCompanyTest()
        {
            var setup = SessionScaffolder;
            string issuerIdentifier = "RAYMOND_JAMES";
            string user = "GFLOCK1"; //userid = 2454127, company = 107011 (Flotek Industries, Inc.), eqhid = 2577023
            string accountNumber = "test12345";
            string role = "PARTICIPANT";
            bool signAssertion = false;
            bool encryptAssertion = false;
            bool signResponse = true;

            // stage the RJ company relation
            Database.Database.ExecuteSqlCommand("INSERT INTO EMS_SSO_COMPANY_RELATION(providercompanyid,companyid) SELECT 103871,107011 FROM DUAL WHERE NOT EXISTS(SELECT * FROM EMS_SSO_COMPANY_RELATION WHERE companyid = 107011)");
            // stage the account #
            Database.Database.ExecuteSqlCommand("update ems_participant_advisor set accountnumber = crypt('test12345') where equityholderid = 2577023");

            // prep the test account
            StageSAMLUser(user);
            CleanOldSSOTokens(issuerIdentifier);
            StagePrivateCertificate(issuerIdentifier, encryptAssertion);
            StagePublicCert(issuerIdentifier);

            string subject = "";
            var attributes = new Dictionary<string, string>();
            attributes.Add("USER", accountNumber);
            attributes.Add("ROLE", role);
            // company is missing!

            var helper = new SAMLHelper();
            var samlResponse = helper.CreateResponse(issuerIdentifier, signAssertion, encryptAssertion, signResponse, subject, attributes);

            var suid = setup.DirectSessionGeneration(DefaultUser);
            var context = new ContextGenerator().GenerateControllerContext(suid);
            var controller = new AccountController(UserRepository, CompanyRepository, LegacyRepository, PathProvider, SiteRepository, SchemaPropertiesRepository,
                FeatureService, FeatureRepository, GetLogger<AccountController>(), UserValidationRepository)
            { ControllerContext = context };


            var response = controller.SSOSAMLLogin(samlResponse, "127.0.0.1", 0);
            var result = response.Content.ReadAsAsync<SSOSignInResultDTO>().Result;
            ClearPrivateCertAssignment(issuerIdentifier);
            setup.CleanupSession(suid);

            Assert.Equal("TOKEN_INVALID_2", result.Message);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void SSOSAMLLoginUsingAttributeMissingRoleTest()
        {
            var setup = SessionScaffolder;
            string issuerIdentifier = "RAYMOND_JAMES";
            string user = "GFLOCK1"; //userid = 2454127, company = 107011 (Flotek Industries, Inc.), eqhid = 2577023
            string company = "Flo15999";
            string accountNumber = "test12345";
            bool signAssertion = false;
            bool encryptAssertion = false;
            bool signResponse = true;

            // stage the RJ company relation
            Database.Database.ExecuteSqlCommand("INSERT INTO EMS_SSO_COMPANY_RELATION(providercompanyid,companyid) SELECT 103871,107011 FROM DUAL WHERE NOT EXISTS(SELECT * FROM EMS_SSO_COMPANY_RELATION WHERE companyid = 107011)");
            // stage the account #
            Database.Database.ExecuteSqlCommand("update ems_participant_advisor set accountnumber = crypt('test12345') where equityholderid = 2577023");

            // prep the test account
            StageSAMLUser(user);
            CleanOldSSOTokens(issuerIdentifier);
            StagePrivateCertificate(issuerIdentifier, encryptAssertion);
            StagePublicCert(issuerIdentifier);

            string subject = "";
            var attributes = new Dictionary<string, string>();
            attributes.Add("USER", accountNumber);
            // role is missing!
            attributes.Add("COMPANY", company);

            var helper = new SAMLHelper();
            var samlResponse = helper.CreateResponse(issuerIdentifier, signAssertion, encryptAssertion, signResponse, subject, attributes);

            var suid = setup.DirectSessionGeneration(DefaultUser);
            var context = new ContextGenerator().GenerateControllerContext(suid);
            var controller = new AccountController(UserRepository, CompanyRepository, LegacyRepository, PathProvider, SiteRepository, SchemaPropertiesRepository,
                FeatureService, FeatureRepository, GetLogger<AccountController>(), UserValidationRepository)
            { ControllerContext = context };


            var response = controller.SSOSAMLLogin(samlResponse, "127.0.0.1", 0);
            var result = response.Content.ReadAsAsync<SSOSignInResultDTO>().Result;
            ClearPrivateCertAssignment(issuerIdentifier);
            setup.CleanupSession(suid);

            Assert.Equal("SAML_ASSERTION_ID_NOT_FOUND", result.Message);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void SSOSAMLLoginUsingAttributeMissingUserTest()
        {
            var setup = SessionScaffolder;
            string issuerIdentifier = "RAYMOND_JAMES";
            string user = "GFLOCK1"; //userid = 2454127, company = 107011 (Flotek Industries, Inc.), eqhid = 2577023
            string company = "Flo15999";
            string role = "PARTICIPANT";
            bool signAssertion = false;
            bool encryptAssertion = false;
            bool signResponse = true;

            // stage the RJ company relation
            Database.Database.ExecuteSqlCommand("INSERT INTO EMS_SSO_COMPANY_RELATION(providercompanyid,companyid) SELECT 103871,107011 FROM DUAL WHERE NOT EXISTS(SELECT * FROM EMS_SSO_COMPANY_RELATION WHERE companyid = 107011)");
            // stage the account #
            Database.Database.ExecuteSqlCommand("update ems_participant_advisor set accountnumber = crypt('test12345') where equityholderid = 2577023");

            // prep the test account
            StageSAMLUser(user);
            CleanOldSSOTokens(issuerIdentifier);
            StagePrivateCertificate(issuerIdentifier, encryptAssertion);
            StagePublicCert(issuerIdentifier);

            string subject = "";
            var attributes = new Dictionary<string, string>();
            // user is missing!
            attributes.Add("ROLE", role);
            attributes.Add("COMPANY", company);

            var helper = new SAMLHelper();
            var samlResponse = helper.CreateResponse(issuerIdentifier, signAssertion, encryptAssertion, signResponse, subject, attributes);

            var suid = setup.DirectSessionGeneration(DefaultUser);
            var context = new ContextGenerator().GenerateControllerContext(suid);
            var controller = new AccountController(UserRepository, CompanyRepository, LegacyRepository, PathProvider, SiteRepository, SchemaPropertiesRepository,
                FeatureService, FeatureRepository, GetLogger<AccountController>(), UserValidationRepository)
            { ControllerContext = context };

            var response = controller.SSOSAMLLogin(samlResponse, "127.0.0.1", 0);
            var result = response.Content.ReadAsAsync<SSOSignInResultDTO>().Result;
            ClearPrivateCertAssignment(issuerIdentifier);
            setup.CleanupSession(suid);

            Assert.Equal("SAML_ASSERTION_ID_NOT_FOUND", result.Message);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void SSOSAMLLoginTDATest()
        {
            var setup = SessionScaffolder;
            string issuerIdentifier = @"http://auth.tdameritrade.com";
            string subject = @"ocC4Y3RJrRYfYF2609jrLBZpVkpUb1PxxEq3ihB+ZQ0="; // company id = 152943 (TDA SSO test), userid = 3285230 (amy comstock), eqhcode = 777515546
            string loginId = "ACOMSTOCK9";
            bool signAssertion = false;
            bool encryptAssertion = false;
            bool signResponse = true;

            // prep the test account
            StageSAMLUser(loginId);
            CleanOldSSOTokens(issuerIdentifier);
            StagePrivateCertificate(issuerIdentifier, encryptAssertion);
            StagePublicCert(issuerIdentifier);
            var helper = new SAMLHelper();

            var samlResponse = helper.CreateResponse(issuerIdentifier, signAssertion, encryptAssertion, signResponse, subject);

            var suid = setup.DirectSessionGeneration(DefaultUser);
            var context = new ContextGenerator().GenerateControllerContext(suid);
            var controller = new AccountController(UserRepository, CompanyRepository, LegacyRepository, PathProvider, SiteRepository, SchemaPropertiesRepository,
                FeatureService, FeatureRepository, GetLogger<AccountController>(), UserValidationRepository)
            { ControllerContext = context };

            var response = controller.SSOSAMLLogin(samlResponse, "127.0.0.1", 0);
            var result = response.Content.ReadAsAsync<SSOSignInResultDTO>().Result;
            ClearPrivateCertAssignment(issuerIdentifier);
            setup.CleanupSession(suid);

            Assert.Equal("SUCCESS", result.Message);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void SSOSAMLLoginTDAFailTest()
        {
            var setup = SessionScaffolder;
            string issuerIdentifier = @"http://auth.tdameritrade.com";
            string subject = @"notaTDAid"; // company id = 152943 (TDA SSO test), userid = 3285230 (amy comstock), eqhcode = 777515546
            string loginId = "ACOMSTOCK9";
            bool signAssertion = false;
            bool encryptAssertion = false;
            bool signResponse = true;

            // prep the test account
            StageSAMLUser(loginId);
            CleanOldSSOTokens(issuerIdentifier);
            StagePrivateCertificate(issuerIdentifier, encryptAssertion);
            StagePublicCert(issuerIdentifier);
            var helper = new SAMLHelper();

            var samlResponse = helper.CreateResponse(issuerIdentifier, signAssertion, encryptAssertion, signResponse, subject);

            var suid = setup.DirectSessionGeneration(DefaultUser);
            var context = new ContextGenerator().GenerateControllerContext(suid);
            var controller = new AccountController(UserRepository, CompanyRepository, LegacyRepository, PathProvider, SiteRepository, SchemaPropertiesRepository,
                FeatureService, FeatureRepository, GetLogger<AccountController>(), UserValidationRepository)
            { ControllerContext = context };

            var response = controller.SSOSAMLLogin(samlResponse, "127.0.0.1", 0);
            var result = response.Content.ReadAsAsync<SSOSignInResultDTO>().Result;
            setup.CleanupSession(suid);
            ClearPrivateCertAssignment(issuerIdentifier);

            Assert.Equal("FEDERATED_USER_LOOKUP_ERROR", result.Message);
            Assert.Equal(@"https://invest.ameritrade.com/grid/m/contentLoader?file=container/data/util/spsError.xml&key=SPS_ERROR", result.UnauthorizedURL);
        }

        private void StagePrivateCertificate(string issuerIdentifier, bool mapPrivateCert, int certId = 100)
        {
            var cert = UserRepository.GetPrivateCertificate(certId);
            if (string.IsNullOrEmpty(cert.PrivateKeyPassword))
            {
                var loader = new CertificateLoader();
                loader.StagePrivateCert(certId);
            }
            var provider = Database.EMS_SSO_PROVIDERS.FirstOrDefault(x => x.UNIQUENAMEIDENTIFIER == issuerIdentifier);
            Assert.NotNull(provider);
            if (mapPrivateCert)
            {
                provider.PRIVATECERTID = certId;
            }
            else
            {
                provider.PRIVATECERTID = null;
            }

            Database.SaveChanges();
            Database.Entry(provider).Reload();
        }

        private void ClearPrivateCertAssignment(string issuerIdentifier)
        {
            var provider = Database.EMS_SSO_PROVIDERS.FirstOrDefault(x => x.UNIQUENAMEIDENTIFIER == issuerIdentifier);
            Assert.NotNull(provider);
            provider.PRIVATECERTID = null;
            Database.SaveChanges();
            Database.Entry(provider).Reload();
        }

        public void StagePublicCert(string issuerIdentifier)
        {
            var provider = Database.EMS_SSO_PROVIDERS.FirstOrDefault(x => x.UNIQUENAMEIDENTIFIER == issuerIdentifier);
            Assert.NotNull(provider);

            // backup the cert, as cert2 is null in dev environments
            if (string.IsNullOrEmpty(provider.CERTIFICATE2))
            {
                provider.CERTIFICATE2 = provider.CERTIFICATE;
                Database.SaveChanges();
            }

            var loader = new CertificateLoader();
            var publicCert = loader.LoadPublicCertificateString();
            provider.CERTIFICATE = publicCert;
            Database.SaveChanges();
            Database.Entry(provider).Reload();

        }

        private void StageSAMLUser(string loginId)
        {
            var entity = Database.BS__EMS_USERS.FirstOrDefault(x => x.LOGINID == loginId);
            Assert.NotNull(entity);
            entity.ACCOUNTDISABLED = "N";
            entity.LASTMODDATETIME = DateTime.Now;
            entity.PASSWORDMODIFIEDDATE = DateTime.Now;
            entity.UNSUCCESSFULLOGINATTEMPTS = 0;
            entity.PASSWORDMUSTCHANGE = "N";
            Database.SaveChanges();
            Database.Entry(entity).Reload();
        }

        private void CleanOldSSOTokens(string providerUniqueId)
        {
            var ssoTokens = Database.EMS_SSO_TOKEN_TRACKING.Where(x => x.UNIQUETOKEN.Contains(providerUniqueId)).ToList();
            foreach (var ssoToken in ssoTokens)
            {
                Database.EMS_SSO_TOKEN_TRACKING.Remove(ssoToken);
            }
            Database.SaveChanges();
        }
    }
}
