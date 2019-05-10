using EM.BusinessLogic.Securities.Enums;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Exceptions;
using EM.Tests.UI.Model.Diablo.Settings.Securities;
using EM.Tests.UI.Model.Diablo.Settings.Securities.Tabs;
using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Linq;
using System.Text;
using EM.Tests.Core;
using EM.Tests.Core.Configuration;
using EM.Tests.Core.Db;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;
using static EM.Tests.UI.Model.Diablo.Settings.Securities.SecuritiesList;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Settings.Securities
{
    [Category(TestCategory.BamlAndNonBaml)]
    public class SecurityCreate : BaseDiabloTest
    {
        private string createdSecurityName;

        [SetUp]
        public void SetUp()
        {
            createdSecurityName = GetNextName();
        }

        [TearDown]
        public void TearDown()
        {
            var securities = ApiClient.GetSecuritiesList().Where(s => s.SecurityName == createdSecurityName);
            if (securities.Any())
            {
                ApiClient.DeleteSecurity(securities.Single().Id).CheckSuccess();
            }
        }

        [Priority(1)]
        [Category(TestCategory.BamlAndNonBaml)]
        [TestCase(18081, SecurityType.CommonStock, false)] // 18086 18479
        [TestCase(18081, SecurityType.ConvertibleDebt, false)] // 18481
        [TestCase(18081, SecurityType.PreferredStockConvertible, false)] // 18483
        [TestCase(18081, SecurityType.PreferredStockNonConvertible, false)] // 18485

        [TestCase(31902, SecurityType.CommonStock, true)]
        [TestCase(31902, SecurityType.ConvertibleDebt, true)]
        [TestCase(31902, SecurityType.PreferredStockConvertible, true)]
        [TestCase(31902, SecurityType.PreferredStockNonConvertible, true)]
        public void SecurityCreateType(int TC, SecurityType securityType, bool saveAndExit)
        {
            if (securityType == SecurityType.ConvertibleDebt)
            {
                var seedCapitalEnabled = Db.GetSchemaProperty(EnvironmentManager.Instance.TestingEnvironment.DefaultSchema, "ENABLE_SEED_CAPITAL").Equals("ON", StringComparison.InvariantCultureIgnoreCase);
                Assume.That(!seedCapitalEnabled, "This test is only valid when ENABLE_SEED_CAPITAL = OFF");
            }

            string conversionSecurity = null;
            if (securityType == SecurityType.PreferredStockConvertible || securityType == SecurityType.ConvertibleDebt)
            {
                conversionSecurity = FixtureEntityBin.Security.BusinessObject.SecurityName;
            }

            var expectedName = createdSecurityName;
            var seriesClass = "E";

            DashboardPage.Load();
            NewSecurity.Load();
            NewSecurity.SelectSecurityType(securityType);
            NewSecurity.EnterSecurityName(createdSecurityName);
            NewSecurity.EnterDateCreated(DateTime.Today);
            NewSecurity.EnterOriginalPrice(0);

            if (securityType == SecurityType.ConvertibleDebt)
            {
                NewSecurity.EnterPrincipalSum("1");
                NewSecurity.EnterInterestRate("1");
                NewSecurity.EnterTermInMonths("1");
            }
            else
            {
                NewSecurity.EnterSeriesClass(seriesClass);
                expectedName += " - " + seriesClass;
            }

            if (securityType == SecurityType.PreferredStockConvertible || securityType == SecurityType.ConvertibleDebt)
            {
                NewSecurity.EnterConversionPrice(0);
                NewSecurity.SelectConversionSecurity(conversionSecurity);
                NewSecurity.EnterConversionShares(1);
            }

            NewSecurity.SelectClosePrice();

            if (saveAndExit)
            {
                Assume.That(SecurityDetailsActions.SaveAndExit, Throws.Nothing,
                    "Bug 32189:UX - New Security Save And Exit does not return to Security list");
            }
            else
            {
                SecurityDetailsActions.Save<SecurityDetailGeneral>();
            }

            SecuritiesList.Load();
            SecuritiesList.Grid.FilterReset(Column.SecurityName, expectedName);
            var row = SecuritiesList.Grid.GetRow(0);
            Assert.That(row[Column.SecurityName], Is.EqualTo(expectedName));
        }


        [Test]
        [Priority(4)]
        public void SecurityCreateConvertibleDebtWithoutTickerSymbol_TC18063()
        {
            var seedCapitalEnabled = Db.GetSchemaProperty(EnvironmentManager.Instance.TestingEnvironment.DefaultSchema, "ENABLE_SEED_CAPITAL").Equals("ON", StringComparison.InvariantCultureIgnoreCase);
            Assume.That(!seedCapitalEnabled, "This test is only valid when ENABLE_SEED_CAPITAL = OFF");

            DashboardPage.Load();
            NewSecurity.Load();
            NewSecurity.SelectSecurityType(SecurityType.ConvertibleDebt);
            NewSecurity.EnterSecurityName(createdSecurityName);
            NewSecurity.EnterTickerSymbol("STWDBR");
            NewSecurity.SelectStockExchange(StockExchangeName.NewYorkStockExchange);
            NewSecurity.EnterOriginalPrice("1000");
            NewSecurity.EnterCertificatePrefix("D");
            NewSecurity.EnterConversionPrice("900");
            NewSecurity.EnterConversionShares("1000000");
            NewSecurity.EnterPrincipalSum("500000");
            NewSecurity.SelectConversionSecurity(TestData.SecurityName.OptionShares);
            NewSecurity.EnterAdditionalConversionCost("0.05");
            NewSecurity.SelectVotingRights();
            NewSecurity.EnterInterestRate("0.0475");
            NewSecurity.SelectIncludeInBrokerInterface();
            NewSecurity.SelectGeneratedStockCertificateLink();
            NewSecurity.EnterTermInMonths("12");
            NewSecurity.SelectClosePrice();
            SecurityDetailsActions.SaveExpectingError();

            NewSecurity.EnterTickerSymbol("");
            SecurityDetailsActions.SaveNew();

            var details = SecuritiesList.Load().Open(createdSecurityName);
            Assert.That(details.SecurityName, Is.EqualTo(createdSecurityName));
        }

        [Priority(4)]
        [TestCase(18065, StockExchangeName.NASDAQ, StockExchangeName.CboeStockExchange, "AAPL", "US0378331005")]
        [TestCase(18075, StockExchangeName.LondonStockExchange, StockExchangeName.NASDAQ, "OPM", ""/*, Category = TestCategory.ActiveBug)*/)]
        public void SecurityCreateTickerValidationWhenChangingExchange(int TC, string oldExchange, string newExchange, string ticker, string isin)
        {
            DashboardPage.Load();
            NewSecurity.Load();
            NewSecurity.SelectSecurityType(SecurityType.CommonStock);
            NewSecurity.EnterSecurityName(createdSecurityName);
            NewSecurity.EnterTickerSymbol(ticker);
            NewSecurity.EnterIsin(isin);
            NewSecurity.SelectStockExchange(oldExchange);
            NewSecurity.EnterOriginalPrice("1");
            NewSecurity.SelectClosePrice();

            var securityDetailsPage = SecurityDetailsActions.SaveNew();
            securityDetailsPage.SelectStockExchange(newExchange);

            Alert alert = null;
            Assume.That(() => alert = SecurityDetailsActions.SaveExpectingError(), Throws.Nothing,
                "Bug 31506:UX - Validation of Ticker NASDAQ is not working");
            Assert.That(alert.MessageText, Is.EqualTo("Ticker symbol is not valid."));
        }

        [Priority(2)]
        [TestCase(40396, "", "AAPL", "US0378331005", true)]
        [TestCase(40396, "", "AAPL", "", true)]
        [TestCase(40396, "", "", "", true)]
        [TestCase(18064, StockExchangeName.NASDAQ, "AAPL", "US0378331005", true)]
        [TestCase(40396, StockExchangeName.NASDAQ, "AAPL", "US2546871060", false)]
        [TestCase(18064, StockExchangeName.NASDAQ, "AAPL", "", true)]
        [TestCase(18076, StockExchangeName.NewYorkStockExchange, "STWDBR", "", false)]
        [TestCase(40396, StockExchangeName.NewYorkStockExchange, "DIS", "US2546871060", true)]
        [TestCase(40396, StockExchangeName.NewYorkStockExchange, "DIS", "", true)]
        [TestCase(18077, StockExchangeName.NYSEArca, "XLF", "US81369Y6059", true)]
        [TestCase(18077, StockExchangeName.NYSEArca, "XLF", "", true)]
        [TestCase(18078, StockExchangeName.LondonStockExchange, "OPM", "GB00BCDBXK43", true)]
        [TestCase(18078, StockExchangeName.LondonStockExchange, "OPM", "", true)]
        [TestCase(40396, StockExchangeName.NYSEAmexEquities, "BTX", "", true)]
        public void SecurityCreateTickerValidation(int TC, string exchange, string ticker, string isin, bool expectingSuccess)
        {
            DashboardPage.Load();
            NewSecurity.Load();
            NewSecurity.SelectSecurityType(SecurityType.CommonStock);
            NewSecurity.EnterSecurityName(createdSecurityName);
            NewSecurity.EnterTickerSymbol(ticker);
            NewSecurity.EnterIsin(isin);
            NewSecurity.SelectStockExchange(exchange);
            NewSecurity.EnterOriginalPrice("1");
            NewSecurity.SelectClosePrice();
            if (expectingSuccess)
            {
                try
                {
                    SecurityDetailsActions.SaveNew();
                }
                catch (AlertException ex)
                {
                    if (exchange == StockExchangeName.LondonStockExchange && ex.Message == "ISIN is not valid.")
                        Assert.Inconclusive("TODO: Why does the ISIN for OPM fails validation?");
                    throw;
                }
            }
            else
            {
                var alert = SecurityDetailsActions.SaveExpectingError();
                Assert.That(alert.MessageText, Is.EqualTo("Ticker symbol is not valid.").Or.EqualTo("Ticker symbol and ISIN do not identify the same security."));
            }
        }

        [Test]
        [Priority(4)]
        public void SecurityCreateConvertibleDebt_TC18087()
        {
            var seedCapitalEnabled = Db.GetSchemaProperty(EnvironmentManager.Instance.TestingEnvironment.DefaultSchema, "ENABLE_SEED_CAPITAL").Equals("ON", StringComparison.InvariantCultureIgnoreCase);
            Assume.That(!seedCapitalEnabled, "This test is only valid when ENABLE_SEED_CAPITAL = OFF");

            DashboardPage.Load();
            NewSecurity.Load();
            NewSecurity.SelectSecurityType(SecurityType.ConvertibleDebt);
            NewSecurity.EnterTickerSymbol(PublicSecurityCode.BankOfAmerica.TickerSymbol);
            NewSecurity.EnterIsin(PublicSecurityCode.BankOfAmerica.ISIN);
            NewSecurity.EnterSecurityName(createdSecurityName);
            NewSecurity.SelectStockExchange(StockExchangeName.NewYorkStockExchange);
            NewSecurity.EnterNextCertificateNumber("2001");
            NewSecurity.EnterDateCreated("01/13/2010");
            NewSecurity.EnterClientSecurityId("DBA2");
            NewSecurity.EnterOriginalPrice("1000");
            NewSecurity.EnterCertificatePrefix("D");
            NewSecurity.EnterConversionPrice("900");
            NewSecurity.EnterConversionShares("1000000");
            NewSecurity.EnterPrincipalSum("500000");
            NewSecurity.SelectConversionSecurity(TestData.SecurityName.OptionShares);
            NewSecurity.EnterAdditionalConversionCost("0.05");
            NewSecurity.SelectVotingRights();
            NewSecurity.EnterInterestRate("0.0475");
            NewSecurity.SelectIncludeInBrokerInterface();
            NewSecurity.SelectGeneratedStockCertificateLink();
            NewSecurity.EnterTermInMonths("12");
            NewSecurity.SelectClosePrice();
            SecurityDetailsActions.SaveNew();

            var details = SecuritiesList.Load().Open(createdSecurityName);
            Assert.That(details.SecurityName, Is.EqualTo(createdSecurityName));
        }


        [Test]
        [Priority(4)]
        public void SecurityCreatePreferredStockConvertible_TC18088()
        {
            string conversionSecurity = FixtureEntityBin.Security.BusinessObject.SecurityName;

            DashboardPage.Load();
            NewSecurity.Load();
            NewSecurity.SelectSecurityType(SecurityType.PreferredStockConvertible);
            NewSecurity.EnterSeriesClass("A");
            NewSecurity.EnterTickerSymbol(PublicSecurityCode.StarwoodPropertyTrust.TickerSymbol);
            NewSecurity.EnterIsin(PublicSecurityCode.StarwoodPropertyTrust.ISIN);
            NewSecurity.EnterSecurityName(createdSecurityName);
            NewSecurity.SelectStockExchange(StockExchangeName.NewYorkStockExchange);
            NewSecurity.EnterNextCertificateNumber("3001");
            NewSecurity.EnterDateCreated("01/13/2010");
            NewSecurity.EnterClientSecurityId("DBA3");
            NewSecurity.EnterOriginalPrice("0.01");
            NewSecurity.EnterCertificatePrefix("A");
            NewSecurity.EnterConversionPrice("0.02");
            NewSecurity.EnterConversionShares("1000000");
            NewSecurity.SelectConversionSecurity(conversionSecurity);
            NewSecurity.EnterAdditionalConversionCost("0.02");
            NewSecurity.SelectVotingRights();
            NewSecurity.EnterParValue("0.01");
            NewSecurity.SelectIncludeInBrokerInterface();
            NewSecurity.SelectGeneratedStockCertificateLink();
            NewSecurity.SelectClosePrice();
            SecurityDetailsActions.SaveNew();

            var details = SecuritiesList.Load().Open(createdSecurityName + " - A");
            Assert.That(details.SecurityName, Is.EqualTo(createdSecurityName));
        }

        [Test]
        [Priority(4)]
        public void SecurityCreatePreferredStockNonconvertible_TC18089()
        {
            DashboardPage.Load();
            NewSecurity.Load();
            NewSecurity.SelectSecurityType(SecurityType.PreferredStockNonConvertible);
            NewSecurity.EnterSeriesClass("B");
            NewSecurity.EnterTickerSymbol(PublicSecurityCode.StarwoodPropertyTrust.TickerSymbol);
            NewSecurity.EnterIsin(PublicSecurityCode.StarwoodPropertyTrust.ISIN);
            NewSecurity.EnterSecurityName(createdSecurityName);
            NewSecurity.SelectStockExchange(StockExchangeName.NewYorkStockExchange);
            NewSecurity.EnterNextCertificateNumber("4001");
            NewSecurity.EnterDateCreated("01/13/2010");
            NewSecurity.EnterClientSecurityId("DBA4");
            NewSecurity.EnterOriginalPrice("0.01");
            NewSecurity.EnterCertificatePrefix("B");
            NewSecurity.SelectVotingRights();
            NewSecurity.EnterParValue("0.01");
            NewSecurity.SelectIncludeInBrokerInterface();
            NewSecurity.SelectGeneratedStockCertificateLink();
            NewSecurity.SelectClosePrice();
            SecurityDetailsActions.SaveNew();

            var details = SecuritiesList.Load().Open(createdSecurityName + " - B");
            Assert.That(details.SecurityName, Is.EqualTo(createdSecurityName));
        }

        [Test]
        [Priority(2)]
        public void SecurityCreateAddAuthorizedSharesMoreThanAllowed_TC20548()
        {
            DashboardPage.Load();
            NewSecurity.Load();
            NewSecurity.SelectSecurityType(SecurityType.CommonStock);
            NewSecurity.EnterTickerSymbol(PublicSecurityCode.AdvantageOilAndGas.TickerSymbol);
            NewSecurity.EnterSecurityName(createdSecurityName);
            NewSecurity.EnterDateCreated(DateTime.Today);
            NewSecurity.EnterOriginalPrice(10);
            NewSecurity.SelectClosePrice();

            var authorizedShares = SecurityDetailsTabBar.OpenAuthorizedShares();
            authorizedShares.EnterDate(DateTime.Today);
            authorizedShares.EnterShares("9999999999999");
            var alert = authorizedShares.AddNewExpectingError();

            Assert.That(alert.MessageText, Is.EqualTo("There are missing or invalid fields required for save. See the tabs and fields indicated below."));
            Assert.That(authorizedShares.AuthorizedSharesFlagged, Is.True, "AuthorizedSharesFlagged");
        }

        [Test]
        [Priority(2)]
        public void SecurityCreateCommonSecurity_TC20554()
        {
            DashboardPage.Load();
            NewSecurity.Load();
            NewSecurity.SelectSecurityType(SecurityType.CommonStock);
            NewSecurity.EnterSeriesClass("C");
            NewSecurity.EnterTickerSymbol(PublicSecurityCode.StarwoodPropertyTrust.TickerSymbol);
            NewSecurity.EnterIsin(PublicSecurityCode.StarwoodPropertyTrust.ISIN);
            NewSecurity.SelectStockExchange(StockExchangeName.NewYorkStockExchange);
            NewSecurity.EnterSecurityName(createdSecurityName);
            NewSecurity.EnterNextCertificateNumber("1001");
            NewSecurity.EnterDateCreated("4/01/2012");
            NewSecurity.EnterClientSecurityId("DBA1");
            NewSecurity.EnterOriginalPrice("0.01");
            NewSecurity.EnterCertificatePrefix("C");
            NewSecurity.SelectAveragePrice();
            SecurityDetailsActions.SaveNew();
        }

        [Test]
        [Priority(1)]
        public void SecurityCreateNameAsLongAsCharacterLimit_TC31081()
        {
            StringBuilder securityNameBuilder = new StringBuilder(createdSecurityName);
            for (int i = 0; i < 100; ++i)
                securityNameBuilder.Append((i % 10).ToString());
            var overlyLongSecurityName = securityNameBuilder.ToString();

            DashboardPage.Load();
            NewSecurity.Load();
            NewSecurity.SelectSecurityType(SecurityType.CommonStock);
            NewSecurity.EnterSecurityName(overlyLongSecurityName);
            NewSecurity.EnterTickerSymbol(PublicSecurityCode.BankOfAmerica.TickerSymbol);
            NewSecurity.EnterIsin(PublicSecurityCode.BankOfAmerica.ISIN);
            NewSecurity.SelectStockExchange(StockExchangeName.NewYorkStockExchange);
            NewSecurity.EnterOriginalPrice("1");
            NewSecurity.EnterNextCertificateNumber("1");
            NewSecurity.SelectClosePrice();

            createdSecurityName = NewSecurity.SecurityName;
            Assert.True(createdSecurityName.Length < overlyLongSecurityName.Length);
            Assert.That(overlyLongSecurityName, Does.StartWith(createdSecurityName));

            SecurityDetailsActions.SaveNew();
            var detailsPage = SecuritiesList.Load().Open(createdSecurityName);
            Assert.That(detailsPage.SecurityName, Is.EqualTo(createdSecurityName));
        }

        [Test]
        public void CreateFractionalConvertibleDebt()
        {
            var seedCapitalEnabled = Db.GetSchemaProperty(EnvironmentManager.Instance.TestingEnvironment.DefaultSchema, "ENABLE_SEED_CAPITAL").Equals("ON", StringComparison.InvariantCultureIgnoreCase);
            Assume.That(!seedCapitalEnabled, "This test is only valid when ENABLE_SEED_CAPITAL = OFF");

            var conversionShares = StaticRandom.GetDecimal(1000, 10000);

            NewSecurity.Load();
            NewSecurity.SelectSecurityType(SecurityType.ConvertibleDebt);
            NewSecurity.EnterSecurityName(createdSecurityName);
            NewSecurity.EnterOriginalPrice("1000");
            NewSecurity.EnterConversionShares(conversionShares);
            NewSecurity.EnterPrincipalSum("500000");
            NewSecurity.SelectConversionSecurity(TestData.SecurityName.OptionShares);
            NewSecurity.EnterInterestRate("0.0475");
            NewSecurity.EnterTermInMonths("12");
            NewSecurity.SelectClosePrice();
            SecurityDetailsActions.SaveNew();

            var details = SecuritiesList.Load().Open(createdSecurityName);
            Assert.That(details.ConversionSharesAsDecimal, Is.EqualTo(conversionShares).Within(1e-3));
        }
    }
}
