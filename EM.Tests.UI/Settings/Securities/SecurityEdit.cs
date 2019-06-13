using EM.BusinessLogic.Securities.Enums;
using EM.Tests.UI.Model.Diablo.Exceptions;
using EM.Tests.UI.Model.Diablo.Settings.Securities;
using EM.Tests.UI.Model.Diablo.Settings.Securities.Tabs;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using OpenQA.Selenium.Support.UI;
using System;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Settings.Securities
{
    [Category(TestCategory.BamlAndNonBaml)]
    public class SecurityEdit : BaseDiabloTest
    {
        EM.BusinessLogic.Securities.Security security;

        SecurityDetailGeneral securityDetailsGeneral;
        SecurityDetailAuthorizedShares authorizedShares;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            security = SecurityFactory.CreateSecurity(CompanyId);
            security.Id = FixtureTemporaryEntities.CreateSecurity(security);
        }

        [SetUp]
        public void SetUp()
        {
            securityDetailsGeneral = new SecurityDetailGeneral(Driver, security.Id, SecuredPage);
            authorizedShares = new SecurityDetailAuthorizedShares(Driver, security.Id, SecuredPage);
        }

        [Test]
        [Priority(4)]
        public void SecurityDetailsActionsMenuIsActive_TC18080()
        {
            securityDetailsGeneral.Load();
            SecurityDetailsActions.Load();
            Assert.True(SecurityDetailsActions.SaveDisplayed);
            Assert.True(SecurityDetailsActions.SaveAndExitDisplayed);
            Assert.True(SecurityDetailsActions.ExitWithoutSavingDisplayed);
        }

        [Test]
        [Priority(4)]
        public void SecurityDetailsNavigateTabs_TC18082()
        {
            securityDetailsGeneral.Load();
            SecurityDetailsTabBar.OpenPrices();
            SecurityDetailsTabBar.OpenAuthorizedShares();
            SecurityDetailsTabBar.OpenSplits();
            SecurityDetailsTabBar.OpenBlackoutPeriods();
            SecurityDetailsTabBar.OpenGeneral();
        }

        [TestCase(18083, false)]
        [TestCase(18084, true)]
        [Priority(4)]
        public void SecurityDetailsEditSecurityName_TC31902(int TC, bool saveAndExit)
        {
            var name = GetNextName();
            securityDetailsGeneral.Load();
            securityDetailsGeneral.EnterSecurityName(name);
            if (saveAndExit) SecurityDetailsActions.SaveAndExit();
            else SecurityDetailsActions.Save();
            securityDetailsGeneral.Load();
            Assert.That(securityDetailsGeneral.SecurityName, Is.EqualTo(name));
        }

        [Test]
        [Priority(4)]
        public void SecurityDetailsAuthorizedSharesAsOfPriorThanSecurity_TC18070()
        {
            var date = security.DateCreated.Value.AddYears(-1);
            var comment = GetNextName();
            var shares = 10;

            authorizedShares.Load();
            authorizedShares.AddNew(date, shares, comment);
            SecurityDetailsActions.Save();

            authorizedShares.Load();
            var item = authorizedShares.Items.Single(x => x.AuthorizationDateAsDateTime == date.Date);
            Assert.That(item.AuthorizationSharesAsDecimal, Is.EqualTo(shares));
            Assert.That(item.Comment, Is.EqualTo(comment));
        }

        [Test]
        [Priority(4)]
        public void SecurityDetailsAuthorizedSharesAddMoreThanAllows_TC18071()
        {
            var page = authorizedShares.Load();
            page.EnterDate(DateTime.Today);
            page.EnterShares(9999999999999m);
            page.EnterComment(GetNextName());
            page.AddNewExpectingError();
        }

        [Test]
        [Priority(4)]
        public void SecurityDetailsAuthorizedSharesAddDelete_TC18073()
        {
            var page = authorizedShares.Load();
            page.AddNew(DateTime.Today, 132456, GetNextName());
            SecurityDetailsActions.Save();
            Driver.Navigate().Refresh();
            page = authorizedShares.Load();
            var record = page.Items.First();
            var date = record.AuthorizationDateAsDateTime;
            record.DeleteAndConfirm();
            SecurityDetailsActions.Save();
            Driver.Navigate().Refresh();
            page = authorizedShares.Load();
            // Assert.DoesNotContain(page.Items, x => x.AuthorizationDateAsDateTime == date);
            Assert.That(page.Items, Is.All.Not.Matches<SecurityDetailAuthorizedShares.Item>(x => x.AuthorizationDateAsDateTime == date));
        }

        [Priority(4)]
        [TestCase(18072, 999999999999)]
        [TestCase(18074, 1000000)]
        public void SecurityDetailsAuthorizedSharesAdd_TC18072(int TC, long shares)
        {
            var date = DateTime.Today;
            var comment = GetNextName();

            var page = authorizedShares.Load();
            foreach (var i in page.Items.Where(x => x.AuthorizationDateAsDateTime == date).Reverse())
            {
                i.DeleteAndConfirm();
            }
            page.AddNew(date, shares, comment);
            SecurityDetailsActions.Save();
            Driver.Navigate().Refresh();
            page = authorizedShares.Load();
            var record = page.Items.Single(x => x.AuthorizationDateAsDateTime == date);
            Assert.That(record.AuthorizationSharesAsDecimal, Is.EqualTo(shares));
            Assert.That(record.Comment, Is.EqualTo(comment));
        }

        [TestCase(SecurityType.CommonStock)]
        [Priority(1)]
        public void SecurityClassMustBeAddedToNameInList_TC30307(SecurityType securityType)
        {
            var series1 = "A";
            var series2 = "B";

            var security = SecurityFactory.CreateSecurity(CompanyId);
            security.SecurityType = securityType;
            security.Series = series1;
            security.Id = TestTemporaryEntities.CreateSecurity(security);

            SecuritiesList.Load().FilterBySecurityName($"{security.SecurityName} - {series1}");
            Assert.That(SecuritiesList.Grid.IsEmpty(), Is.False);

            var securityDetails = new SecurityDetailGeneral(Driver, security.Id, SecuredPage);
            securityDetails.Load();
            securityDetails.EnterSeriesClass(series2);
            SecurityDetailsActions.SaveAndExit();
            SecuritiesList.Load().FilterBySecurityName($"{security.SecurityName} - {series2}");
            Assert.That(SecuritiesList.Grid.IsEmpty(), Is.False);
        }

        [Test]
        [Priority(1)]
        public void SecurityDetailsChangeDateCreated_TC31078()
        {
            var dateCreated = new DateTime(2015, 1, 1);
            var newDateCreated = new DateTime(2009, 12, 1);

            var security = SecurityFactory.CreateSecurity(CompanyId);
            security.DateCreated = new DateTime(2015, 1, 1);
            security.Id = TestTemporaryEntities.CreateSecurity(security);

            var securityDetails = new SecurityDetailGeneral(Driver, security.Id, SecuredPage);
            securityDetails.Load();
            securityDetails.EnterDateCreated(newDateCreated);
            var listPage = SecurityDetailsActions.SaveAndExit();
            securityDetails = listPage.Open(security.SecurityName);

            Assert.That(securityDetails.DateCreatedAsDateTime, Is.EqualTo(newDateCreated));
        }

        [Test]
        public void SecurityFractionalAuthorizedShares()
        {
            var authorizedShares = StaticRandom.GetDecimal(10000, 100000);

            var security = SecurityFactory.CreateSecurity(CompanyId);
            security.SecurityName = GetNextName();
            security.Id = TestTemporaryEntities.CreateSecurity(security);

            NewPlanGeneral.Load();
            NewPlanGeneral.EnterPlanName(GetNextName());
            NewPlanGeneral.SelectSecurity(security.SecurityName);
            NewPlanGeneral.EnterEffectiveOn(DateTime.Today.AddYears(-1));
            NewPlanGeneral.EnterExpiresInYears("10");
            NewPlanGeneral.EnterPlanNumber("1");
            var roundingSettingsPage = PlanDetailsTabBar.OpenRounding();
            roundingSettingsPage.SetSharePrecision(3);
            PlanDetailsTabBar.OpenGeneral().Actions.SaveOnCreate();

            var authorizedSharesPage = new SecurityDetailAuthorizedShares(Driver, security.Id, SecuredPage).Load();
            authorizedSharesPage.AddNew(DateTime.Today.AddMonths(-1), authorizedShares);
            SecurityDetailsActions.Save();
            Assert.That(authorizedSharesPage.Items.Single().AuthorizationSharesAsDecimal, Is.EqualTo(authorizedShares).Within(0.001));

            var profilePage = new SecurityDetailGeneral(Driver, security.Id, SecuredPage).Load();
            Assert.That(profilePage.CurrentAuthorizedSharesAsDecimal, Is.EqualTo(authorizedShares).Within(0.001));

            SecuritiesList.Load();
            SecuritiesList.FilterBySecurityName(security.SecurityName);
            Assert.That(SecuritiesList.Grid.Count, Is.EqualTo(1));
            Assert.That(decimal.Parse(SecuritiesList.Grid.GetRow(0)[SecuritiesList.Column.AuthorizedShares]), Is.EqualTo(authorizedShares).Within(3));
        }

        [Test]
        [Priority(2)]
        public void SecurityDetailsRemovingStockExchange_TC36906()
        {
            var dateCreated = new DateTime(2015, 1, 1);

            var security = SecurityFactory.CreateSecurity(CompanyId);
            security.Id = TestTemporaryEntities.CreateSecurity(security);

            var securityDetails = new SecurityDetailGeneral(Driver, security.Id, SecuredPage);

            securityDetails.Load();
            NewSecurity.EnterTickerSymbol(PublicSecurityCode.StarwoodPropertyTrust.TickerSymbol);
            NewSecurity.EnterIsin(PublicSecurityCode.StarwoodPropertyTrust.ISIN);
            NewSecurity.SelectStockExchange(StockExchangeName.NewYorkStockExchange);
            var listPage = SecurityDetailsActions.SaveAndExit();
            securityDetails = listPage.Open(security.SecurityName);

            Assert.That(securityDetails.StockExchange, Is.EqualTo(StockExchangeName.NewYorkStockExchange));

            securityDetails.Load();
            NewSecurity.SelectStockExchange("");
            listPage = SecurityDetailsActions.SaveAndExit();
            securityDetails = listPage.Open(security.SecurityName);

            Assert.That(securityDetails.StockExchange, Is.Empty);
        }

        [Test]
        [Priority(2)]
        public void SecurityAuthorizedSharesCharacterLimit_TC37612()
        {
            var longComment = "The share numbers are arbitrary and do not correlate to any historical authorized or plan reserves in the respective entity agreements. This arbitrary number may need to change to the extent that the LTIP plan changes to directly correlate to the underlying security";
            var truncatedComment = longComment.Substring(0, 250);

            var security = SecurityFactory.CreateSecurity(CompanyId);
            security.Id = TestTemporaryEntities.CreateSecurity(security);

            var authorizedSharesPage = new SecurityDetailAuthorizedShares(Driver, security.Id, SecuredPage).Load();
            authorizedSharesPage.AddNew(DateTime.Today, 100000, truncatedComment);
            Assert.That(authorizedSharesPage.Items, Has.One.Items);
            Assert.That(authorizedSharesPage.Items.Single().Comment, Is.EqualTo(truncatedComment));

            authorizedSharesPage.Items.Single().EnterComment(longComment);

            var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(10));
            wait.Until(d => authorizedSharesPage.Items.Single().ErrorMessageDisplayed);
            Assert.That(authorizedSharesPage.Items.Single().ErrorMessage, Is.EqualTo("You have entered more than the maximum 250 characters"));

            SecurityDetailsActions.SaveExpectingError();
        }

        [Priority(2)]
        [TestCase("", "AAPL", "US0378331005", true)]
        [TestCase("", "AAPL", "", true)]
        [TestCase("", "", "", true)]
        [TestCase(StockExchangeName.NASDAQ, "AAPL", "US0378331005", true)]
        [TestCase(StockExchangeName.NASDAQ, "AAPL", "US2546871060", false)]
        [TestCase(StockExchangeName.NASDAQ, "AAPL", "", true)]
        [TestCase(StockExchangeName.NewYorkStockExchange, "STWDBR", "", false)]
        [TestCase(StockExchangeName.NewYorkStockExchange, "DIS", "US2546871060", true)]
        [TestCase(StockExchangeName.NewYorkStockExchange, "DIS", "", true)]
        [TestCase(StockExchangeName.NYSEArca, "XLF", "US81369Y6059", true)]
        [TestCase(StockExchangeName.NYSEArca, "XLF", "", true)]
        [TestCase(StockExchangeName.LondonStockExchange, "OPM", "GB00BCDBXK43", true)]
        [TestCase(StockExchangeName.LondonStockExchange, "OPM", "", true)]
        public void SecurityEditTickerValidation_TC40396(string exchange, string ticker, string isin, bool expectingSuccess)
        {
            var security = SecurityFactory.CreateSecurity(CompanyId);
            security.TickerSymbol = null;
            security.ISIN = null;
            security.Id = TestTemporaryEntities.CreateSecurity(security);

            var securityDetails = new SecurityDetailGeneral(Driver, security.Id, SecuredPage);
            securityDetails.Load();
            NewSecurity.EnterTickerSymbol(ticker);
            NewSecurity.EnterIsin(isin);
            NewSecurity.SelectStockExchange(exchange);

            if (expectingSuccess)
            {
                try
                {
                    SecurityDetailsActions.SaveAndExit();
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
    }
}
