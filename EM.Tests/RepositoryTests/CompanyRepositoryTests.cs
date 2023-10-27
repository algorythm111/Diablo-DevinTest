using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using EM.BusinessLogic.Common;
using EM.BusinessLogic.Companies;
using EM.BusinessLogic.Companies.Enums;
using EM.BusinessLogic.Enums;
using EM.BusinessLogic.Plans.Enums;
using EM.Tests.DataGeneration;
using Xunit;

namespace EM.Tests.RepositoryTests
{

    public class CompanyRepositoryTests : BaseTest
    {


        public CompanyRepositoryTests()
        {

        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetCompanyStatusTest()
        {
            int companyId = 106371; // abcc
            var status = CompanyRepository.GetCompanyStatus(companyId);
            Assert.Equal("A", status);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetCompanyById()
        {
            int companyId = 153560;
            var company = CompanyRepository.GetCompanyById(companyId);
            Assert.Equal("QA-Lego Team 1", company.CompanyName);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetCompanyStatusNoCompanyTest()
        {
            int companyId = 0; // garbage should default to A
            var status = CompanyRepository.GetCompanyStatus(companyId);
            Assert.Equal("A", status);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetCompanyByClientCompanyIDTest()
        {
            string clientCompanyId = "ABCC1234";
            var company = CompanyRepository.GetCompanyByClientCompanyID(clientCompanyId);
            Assert.Equal(106371, company.Id);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetCompanyByClientCompanyIDFailTest()
        {
            string clientCompanyId = "dontexistlalalala";
            var company = CompanyRepository.GetCompanyByClientCompanyID(clientCompanyId);
            Assert.Equal(0, company.Id);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetCompanyByIdTest()
        {
            int companyId = 106371; // abcc
            var company = CompanyRepository.GetCompanyById(companyId);
            Assert.Equal("ABCC1234", company.ClientCompanyId);
            Assert.Equal(companyId, company.Id);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetCompanyByIdFailTest()
        {
            int companyId = 106371; // abcc
            var company = CompanyRepository.GetCompanyById(companyId);
            Assert.Equal(companyId, company.Id);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetCompanyIdByURLTest()
        {
            // stage the data
            var entity = Database.EMS_COMPANY_EXTENDED.FirstOrDefault(x => x.COMPANYID == 139957);
            Assert.NotNull(entity);
            entity.VANITYURLPREFIX = "comp1";
            Database.SaveChanges();

            string vanityUrl = "comp1";
            var companyId = CompanyRepository.GetCompanyIdByURL(vanityUrl);
            Assert.Equal(139957, companyId);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetCompanyIdByURFailLTest()
        {
            string vanityUrl = "garbage";
            var companyId = CompanyRepository.GetCompanyIdByURL(vanityUrl);
            Assert.Equal(0, companyId);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetCompanyOptions()
        {
            int companyId = 106371;
            bool hasSeedCapitalSetup = true;
            var companyOptions = CompanyRepository.GetCompanyOptions(companyId, hasSeedCapitalSetup, null);

            Assert.Equal(106371, 106371);
            Assert.False(companyOptions.HasSeedCapital);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void Test_GetCompanyCurrencies()
        {
            int companyId = 111751;
            var result = CompanyRepository.GetCompanyCurriencies(companyId);

            Assert.True(result.Count > 0);
        }


        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void UpdateCompany()
        {
            var userId = SessionScaffolder.GetUserId("ENGR");
            int companyId = 153535;
            var company = CompanyRepository.GetCompanyById(companyId);
            var initialWs = company.WebAddress;
            company.WebAddress = "www.diablo.com";

            var result = CompanyRepository.Update(company, userId, 0);
            company = CompanyRepository.GetCompanyById(companyId);

            Assert.NotEqual(initialWs, company.WebAddress);
            company.WebAddress = initialWs;

            result = CompanyRepository.Update(company, userId, 0);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void CreateCompany()
        {
            var userId = SessionScaffolder.GetUserId("ENGR");
            Company company = CreateTestCompany();
            var creationResult = CompanyRepository.Create(company, userId, 0);
            Assert.True(creationResult.Successful);

            try
            {
                var receivedCompany = CompanyRepository.GetCompanyById(company.Id);
                Assert.Equal(company.CompanyName, receivedCompany.CompanyName);
                Assert.Equal(company.TaxId, receivedCompany.TaxId);
                Assert.Equal(company.PrimaryContactInfo.FirstName, receivedCompany.PrimaryContactInfo.FirstName);
            }
            finally
            {
                var deletionResult = CompanyRepository.Delete(company.Id);
                Assert.True(deletionResult.Successful);
            }
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetAccessCountTest()
        {
            var userId = SessionScaffolder.GetUserId("ENGR");
            var count = CompanyRepository.GetAccessCount(userId);
            Assert.True(count > 0);

        }

        private static Company CreateTestCompany()
        {
            var company = new Company
            {
                GrantLabelInfo = new LabelInfo(),
                ParticipantLabelInfo = new LabelInfo(),

                CompanyName = "~" + Randomizer.RandomString(8),
                ClientCompanyId = Randomizer.RandomString(8),
                FiscalYearEnd = "12/31",
                TaxId = "00-0000000",
                CUSIP = "123456789",
                Currency = "United States Dollar($)",
                CompanyAddress = new Address
                {
                    AddressLine1 = "B Street",
                    AsOfDate = DateTime.Now,
                    City = "Sacramento",
                    State = "CA",
                    PostalCode = "54321"
                },
                FtpProfile = new FtpProfile
                {
                    ExpirationDate = DateTime.Now.AddYears(10).ToString(CultureInfo.InvariantCulture),
                    FtpDomain = "a",
                    Password = "Xxxxxx1",
                    PasswordDBI = "Yyyyyy1",
                    Username = "d",
                    UseSFTP = false
                },
                PubliclyTradedFlag = true,
                ExecutiveCompDisclosureInfo = new ExecutiveCompDisclosureInfo
                {
                    UseMarketPrice = true,
                    UseTaxableGainFMVFromTransaction = true,
                    PriceDay = PriceDay.TransactionDay,
                    FMVBasis = FMVBasis.Close,
                    ExchangeClosedRule = ExchangeClosedRule.NextBusinessDayAfter
                },
                FixSettings = new FixSettings
                {
                    ParticipantTaxLocation = ParticipantTaxLocation.Business,
                    FixTickerSymbol = "ABCD",
                    AutomaticDBIApprovalFlag = true
                },
                FixExerciseSettings = new FixExerciseSettings
                {
                    CompanyAttestation = true,
                    CompanyTransAttestationDate = new DateTime(2010, 1, 1),
                    NonSale_MinTransactionSpreadAmt = 1,
                    NonSale_RequireSOAReleaseForSettlement = false,
                    Sale_MinSaleProceedsAmt = 1,
                    Sale_MinTransactionSpreadAmt = 1,
                    Sale_RequireSOAReleaseForSettlement = false,
                    ExerciseDateNonSaleMarketClosedRule = ExerciseRule.AllowExerciseOnCurrentDate
                },
                IsActive = true,
                IsProxyCompany = false,
                ParticipantPortalChoice = 2,
                ParticipantPortalConfiguration = new ParticipantPortalConfiguration
                {
                    DashboardSettings = new DashboardSettings
                    {
                        ActivityStartDate = new DateTime(2010, 1, 1),
                        MethodForEstimatedValueColumn = EstimatedValueMethod.Market,
                        ShowActionsWidget = true,
                        ShowActivityWidget = true,
                        ShowChartWidget = true,
                        ShowEstimatedValueColumn = true,
                        ShowFMVEstimatedValueColumnHeader = true,
                        ShowFMVModeler = true,
                        ShowNewsAndUpdatesWidget = true,
                    },
                    LegacyPortalOptions = new LegacyPortalOptions(),
                    OtherSettings = new OtherSettings
                    {
                        EnablePublicCompanyExerciseWizard = true,
                        EnableExerciseVisibility = true,
                        ShowRSTaxElectionWizard = true
                    },
                    PortfolioColumnsSettings = new PortfolioColumnsSettings(),
                    StatementsSettings = new StatementsSettings
                    {
                        ShowCustomDatesForStatements = true,
                        ShowExerciseStatement = true,
                        ShowParticipantHoldings = true,
                        ShowParticipantGrantStatus = false,
                        ShowPortfolioStatement = true,
                        ShowRestrictedBasedAwardTransaction = true,
                        ShowTaxForm6039Form3921ISOExercises = true,
                        ShowTaxForm6039Form3922ESPPTransactions = true
                    },
                    TabsSettings = new TabsSettings(),
                },
                PrimaryContactInfo = new ContactInfo
                {
                    FirstName = "First",
                    LastName = "Last",
                    Title = "Dr.",
                    Address = new Address
                    {
                        AddressLine1 = "A Street",
                        AsOfDate = DateTime.Now,
                        City = "Sacramento",
                        State = "CA",
                        PostalCode = "12345"
                    }
                }
            };
            return company;
        }
    }
}
