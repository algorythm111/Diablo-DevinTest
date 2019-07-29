using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Plans.Enums;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Securities.Enums;
using EM.BusinessLogic.Taxes.Enums;
using EM.BusinessLogic.Transactions.Enums;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Settings.Securities;
using EM.Tests.UI.Model.Diablo.Settings.Securities.Tabs;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Configuration;
using EM.Tests.Core.Db;
using EM.Tests.Core.Factory;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Settings.Securities
{
    public class SecurityMisc : BaseDiabloTest
    {
        [Test]
        [Priority(2)]
        public void SecurityUpdateCommonStock_TC18085()
        {
            var securityType = SecurityType.CommonStock;
            var security = SecurityFactory.CreateSecurity(CompanyId, securityType);
            security.SecurityName = GetNextName();
            security.Id = TestTemporaryEntities.CreateSecurity(security);
            var securityDetailGeneral = new SecurityDetailGeneral(Driver, security.Id, SecuredPage);

            var seriesClass = "C";
            var tickerSymbol = PublicSecurityCode.Intel.TickerSymbol;
            var isin = PublicSecurityCode.Intel.ISIN;
            var stockExchange = StockExchangeName.NASDAQ;
            var name = GetNextName();
            var nextCertificateNumber = "9001";
            var dateCreated = new DateTime(2012, 1, 4);
            var clientSecurityId = "DBA1";
            var certificatePrefix = "C";

            securityDetailGeneral.Load();
            securityDetailGeneral.EnterSeriesClass(seriesClass);
            securityDetailGeneral.EnterTickerSymbol(tickerSymbol);
            securityDetailGeneral.EnterIsin(isin);
            securityDetailGeneral.SelectStockExchange(stockExchange);
            securityDetailGeneral.EnterSecurityName(name);
            securityDetailGeneral.EnterNextCertificateNumber(nextCertificateNumber);
            securityDetailGeneral.EnterDateCreated(dateCreated);
            securityDetailGeneral.EnterClientSecurityId(clientSecurityId);
            securityDetailGeneral.EnterCertificatePrefix(certificatePrefix);
            SecurityDetailsActions.Save();

            securityDetailGeneral.Reload();
            Assert.Multiple(() =>
            {
                Assert.That(securityDetailGeneral.SeriesClass, Is.EqualTo(seriesClass));
                Assert.That(securityDetailGeneral.TickerSymbol, Is.EqualTo(tickerSymbol));
                Assert.That(securityDetailGeneral.Isin, Is.EqualTo(isin));
                Assert.That(securityDetailGeneral.StockExchange, Is.EqualTo(stockExchange));
                Assert.That(securityDetailGeneral.SecurityName, Is.EqualTo(name));
                Assert.That(securityDetailGeneral.NextCertificateNumber, Is.EqualTo(nextCertificateNumber));
                Assert.That(securityDetailGeneral.DateCreatedAsDateTime, Is.EqualTo(dateCreated));
                Assert.That(securityDetailGeneral.ClientSecurityId, Is.EqualTo(clientSecurityId));
                Assert.That(securityDetailGeneral.CertificatePrefix, Is.EqualTo(certificatePrefix));
            });
        }

        [Priority(4)]
        [TestCase(18480, SecurityType.CommonStock)]
        [TestCase(18482, SecurityType.ConvertibleDebt)]
        [TestCase(18484, SecurityType.PreferredStockConvertible)]
        [TestCase(18486, SecurityType.PreferredStockNonConvertible)]
        public void SecurityUpdate(int TC, SecurityType securityType)
        {
            if (securityType == SecurityType.ConvertibleDebt)
            {
                var seedCapitalEnabled = Db.GetSchemaProperty(EnvironmentManager.Instance.TestingEnvironment.DefaultSchema, "ENABLE_SEED_CAPITAL").Equals("ON", StringComparison.InvariantCultureIgnoreCase);
                Assume.That(!seedCapitalEnabled, "This test is only valid when ENABLE_SEED_CAPITAL = OFF");
            }

            var security = SecurityFactory.CreateSecurity(CompanyId, securityType);
            security.SecurityName = GetNextName();
            security.AddStockSplit();
            security.MarketPrices = new List<MarketPrice>();
            security.Id = TestTemporaryEntities.CreateSecurity(security);
            var securityDetailGeneral = new SecurityDetailGeneral(Driver, security.Id, SecuredPage);

            // General
            var seriesClass = "B";
            var tickerSymbol = PublicSecurityCode.SiriusXMRadio.TickerSymbol;
            var isin = PublicSecurityCode.SiriusXMRadio.ISIN;
            var stockExchange = StockExchangeName.NASDAQ;
            var securityName = GetNextName();
            var nextCertificateNumber = "2500";
            var securityDate = new DateTime(2016, 1, 1);
            var certificatePrefix = "U1111";
            var conversionSecurity = TestData.SecurityName.OptionShares;
            var parValue = 135;

            // Prices
            var highPrice = 99;
            var lowPrice = 55;
            var closePrice = 88;
            var specialPrice = 77;

            // Authorized Shares
            decimal authorizedShares = 100500;
            var authorizedSharesComment = GetNextName();

            // Splits
            var splitRecordDate = new DateTime(2016, 01, 01);
            decimal conversionFactorPostSplit = 2;
            decimal conversionFactorPreSplit = 1;
            var fractionalShareRounding = RoundingRule.Up;
            var stockPriceRounding = RoundingRule.Up;
            int priceRoundingPrecision = 6;
            var declarationDate = new DateTime(2016, 1, 15);
            var payableDate = new DateTime(2016, 1, 15);
            var exDate = new DateTime(2016, 1, 15);

            // Blackout Periods
            var blackoutPeriodName = GetNextName();
            var blackoutPeriodBeginDate = securityDate.AddDays(1);
            var blackoutPeriodEndDate = blackoutPeriodBeginDate.AddDays(1);

            // General
            securityDetailGeneral.Load();

            if (securityType == SecurityType.ConvertibleDebt || securityType == SecurityType.PreferredStockConvertible)
            {
                securityDetailGeneral.SelectConversionSecurity(conversionSecurity);
            }

            if (securityType != SecurityType.ConvertibleDebt)
            {
                securityDetailGeneral.EnterSeriesClass(seriesClass);
                securityDetailGeneral.EnterParValue(parValue);
            }

            securityDetailGeneral.EnterTickerSymbol(tickerSymbol);
            securityDetailGeneral.EnterIsin(isin);
            securityDetailGeneral.SelectStockExchange(stockExchange);
            securityDetailGeneral.EnterSecurityName(securityName);
            securityDetailGeneral.EnterNextCertificateNumber(nextCertificateNumber);
            securityDetailGeneral.EnterDateCreated(securityDate);
            securityDetailGeneral.EnterCertificatePrefix(certificatePrefix);
            securityDetailGeneral.DeselectVotingRights();
            securityDetailGeneral.DeselectIncludeInBrokerInterface();
            securityDetailGeneral.DeselectGeneratedStockCertificateLink();
            securityDetailGeneral.SelectAveragePrice();

            // Prices
            var securityDetailPrices = SecurityDetailsTabBar.OpenPrices();
            securityDetailPrices.Add(securityDate, highPrice, lowPrice, closePrice, specialPrice);

            // Authorized Shares
            var securityDetailAuthorizedShares = SecurityDetailsTabBar.OpenAuthorizedShares();
            securityDetailAuthorizedShares.AddNew(securityDate, authorizedShares, authorizedSharesComment);

            // Blackout Periods
            var securityDetailBlackoutPeriods = SecurityDetailsTabBar.OpenBlackoutPeriods();
            var blackoutPeriodModal = securityDetailBlackoutPeriods.Actions.AddBlackoutPeriod();
            blackoutPeriodModal.EnterPeriodName(blackoutPeriodName);
            blackoutPeriodModal.EnterBeginDate(blackoutPeriodBeginDate);
            blackoutPeriodModal.EnterEndDate(blackoutPeriodEndDate);
            blackoutPeriodModal.IgnoreTerminationNonSection16Insiders.Select();
            blackoutPeriodModal.SellAll.Select();
            blackoutPeriodModal.SellRemaining.Select();
            blackoutPeriodModal.SellToCover.Select();
            blackoutPeriodModal.StockSwap.Select();
            blackoutPeriodModal.WithholdToCover.Select();
            blackoutPeriodModal.Cash.Select();
            blackoutPeriodModal.Account.Select();
            blackoutPeriodModal.Payroll.Select();
            blackoutPeriodModal.Loan.Select();
            blackoutPeriodModal.AllEquityHolders.Deselect();
            blackoutPeriodModal.SaveAndClose();

            // Splits
            var securityDetailSplits = SecurityDetailsTabBar.OpenSplits();
            var splitEditModal = securityDetailSplits.Items.Last().Edit();
            splitEditModal.SetRecordSplitDate(splitRecordDate);
            splitEditModal.SetConversionFactorPostSplit(conversionFactorPostSplit);
            splitEditModal.SetConversionFactorPreSplit(conversionFactorPreSplit);
            splitEditModal.SelectFractionalSharesRoundingRule(fractionalShareRounding);
            splitEditModal.SelectStockPriceRoundingRule(stockPriceRounding);
            splitEditModal.SetPriceRoundingPrecision(priceRoundingPrecision);
            splitEditModal.SetDeclarationDate(declarationDate);
            splitEditModal.SetPayableDate(payableDate);
            splitEditModal.SetExDate(exDate);
            splitEditModal.SaveAndClose();

            securityDetailGeneral.Load();
            SecurityDetailsActions.Save();

            Assert.Multiple(() =>
            {
                // General
                securityDetailGeneral.Load();

                if (securityType != SecurityType.ConvertibleDebt)
                {
                    Assert.That(securityDetailGeneral.SeriesClass, Is.EqualTo(seriesClass));
                    Assert.That(securityDetailGeneral.ParValueAsInt, Is.EqualTo(parValue));
                }

                Assert.That(securityDetailGeneral.TickerSymbol, Is.EqualTo(tickerSymbol));
                Assert.That(securityDetailGeneral.Isin, Is.EqualTo(isin));
                Assert.That(securityDetailGeneral.StockExchange, Is.EqualTo(stockExchange));
                Assert.That(securityDetailGeneral.SecurityName, Is.EqualTo(securityName));
                Assert.That(securityDetailGeneral.NextCertificateNumber, Is.EqualTo(nextCertificateNumber));
                Assert.That(securityDetailGeneral.DateCreatedAsDateTime, Is.EqualTo(securityDate));
                Assert.That(securityDetailGeneral.CertificatePrefix, Is.EqualTo(certificatePrefix));
                Assert.That(securityDetailGeneral.VotingRightsSelected, Is.False);
                Assert.That(securityDetailGeneral.IncludeInBrokerInterfaceSelected, Is.False);
                Assert.That(securityDetailGeneral.GeneratedStockCertificateLinkSelected, Is.False);
                Assert.That(securityDetailGeneral.DefaultMarketPriceAverageSelected, Is.True);
                Assert.That(securityDetailGeneral.DefaultMarketPriceCloseSelected, Is.False);

                // Prices
                securityDetailPrices = SecurityDetailsTabBar.OpenPrices();
                Assert.That(securityDetailPrices.Grid, Has.Count.EqualTo(1));
                var price = securityDetailPrices.GetPrice(securityDate);
                Assert.That(price.HighPrice, Is.EqualTo(highPrice));
                Assert.That(price.LowPrice, Is.EqualTo(lowPrice));
                Assert.That(price.ClosePrice, Is.EqualTo(closePrice));
                Assert.That(price.SpecialPrice, Is.EqualTo(specialPrice));

                // Authorized Shares
                securityDetailAuthorizedShares = SecurityDetailsTabBar.OpenAuthorizedShares();
                Assert.That(securityDetailAuthorizedShares.Items, Has.Exactly(1).Items);
                var authorizedSharesRecord = securityDetailAuthorizedShares.Items.Single();
                Assert.That(authorizedSharesRecord.AuthorizationSharesAsDecimal, Is.EqualTo(authorizedShares));
                Assert.That(authorizedSharesRecord.Comment, Is.EqualTo(authorizedSharesComment));

                // Splits
                securityDetailSplits = SecurityDetailsTabBar.OpenSplits();
                Assert.That(securityDetailSplits.Items, Has.Exactly(1).Items);
                var splitRecord = securityDetailSplits.Items.Single();
                Assert.That(splitRecord.RecordDate, Is.EqualTo(splitRecordDate));
                Assert.That(splitRecord.PostSplit, Is.EqualTo(conversionFactorPostSplit));
                Assert.That(splitRecord.PreSplit, Is.EqualTo(conversionFactorPreSplit));
                var splitDetailsModal = splitRecord.Edit();
                Assert.That(splitDetailsModal.RecordSplitDateAsDateTime, Is.EqualTo(splitRecordDate));
                Assert.That(splitDetailsModal.ConversionFactorPostSplitAsDecimal, Is.EqualTo(conversionFactorPostSplit));
                Assert.That(splitDetailsModal.ConversionFactorPreSplitAsDecimal, Is.EqualTo(conversionFactorPreSplit));
                Assert.That(splitDetailsModal.FractionalSharesRoundingRule, Is.EqualTo(fractionalShareRounding));
                Assert.That(splitDetailsModal.StockPriceRoundingRule, Is.EqualTo(stockPriceRounding));
                Assert.That(splitDetailsModal.PriceRoundingPrecisionAsInt, Is.EqualTo(priceRoundingPrecision));
                Assert.That(splitDetailsModal.DeclarationDateAsDateTime, Is.EqualTo(declarationDate));
                Assert.That(splitDetailsModal.PayableDateAsDateTime, Is.EqualTo(payableDate));
                Assert.That(splitDetailsModal.ExDateAsDateTime, Is.EqualTo(exDate));
                splitDetailsModal.Dispose();

                // Blackout Periods
                securityDetailBlackoutPeriods = SecurityDetailsTabBar.OpenBlackoutPeriods();
                var blackoutPeriodsModal = securityDetailBlackoutPeriods.Open(0);
                Assert.That(blackoutPeriodsModal.BlackoutPeriodName, Is.EqualTo(blackoutPeriodName));
                Assert.That(blackoutPeriodsModal.BeginDateAsDateTime, Is.EqualTo(blackoutPeriodBeginDate));
                Assert.That(blackoutPeriodsModal.EndDateAsDateTime, Is.EqualTo(blackoutPeriodEndDate));

                Assert.That(blackoutPeriodsModal.IgnoreTerminationNonSection16Insiders.Selected);
                Assert.That(blackoutPeriodsModal.SellAll.Selected);
                Assert.That(blackoutPeriodsModal.SellRemaining.Selected);
                Assert.That(blackoutPeriodsModal.SellToCover.Selected);
                Assert.That(blackoutPeriodsModal.StockSwap.Selected);
                Assert.That(blackoutPeriodsModal.WithholdToCover.Selected);
                Assert.That(blackoutPeriodsModal.Cash.Selected);
                Assert.That(blackoutPeriodsModal.Account.Selected);
                Assert.That(blackoutPeriodsModal.Payroll.Selected);
                Assert.That(blackoutPeriodsModal.Loan.Selected);
                Assert.That(blackoutPeriodsModal.AllEquityHolders.Selected, Is.False);
                blackoutPeriodsModal.Dispose();
            });
        }

        [TestCase(18477, false)]
        [TestCase(18478, true)]
        [Priority(4)]
        public void SecurityNewNoAbleToSaveEmpty(int TC, bool saveAndExit)
        {
            NewSecurity.Reload();
            var alert = saveAndExit ?
                SecurityDetailsActions.SaveAndExitExpectingError() :
                SecurityDetailsActions.SaveExpectingError();

            Assert.That(alert.MessageText,
                Is.EqualTo("A Ticker Symbol is required when Security Name is not present."));
            Assert.That(NewSecurity.TickerSymbolFlagged, Is.True);
            Assert.That(NewSecurity.OriginalPriceFlagged, Is.True);
        }

        [Test]
        [Priority(4)]
        public void SecurityNewActionEnabled_TC18472()
        {
            SecuritiesList.Load();
            SecuritiesListActions.Load();
            Assert.True(SecuritiesListActions.NewSecurityEnabled);
        }

        [Test]
        [Priority(4)]
        public void SecurityNewActionEnabledAfterSelectingSecurities_TC18473()
        {
            SecuritiesList.Load();
            SecuritiesList.Grid.SelectAll();
            SecuritiesListActions.Load();
            Assert.True(SecuritiesListActions.NewSecurityEnabled);
        }

        [Test]
        [Priority(4)]
        public void SecurityListFilterBySecurityName_TC18474()
        {
            var name = TestData.SecurityName.OptionShares;

            SecuritiesList.Load();
            SecuritiesList.Grid.FilterReset(SecuritiesList.Column.SecurityName, name);
            var lastSecurityName = SecuritiesList.Grid.GetRow(0)[SecuritiesList.Column.SecurityName];
            Assert.That(lastSecurityName, Is.EqualTo(name));
        }

        [Test]
        [Priority(4)]
        public void SecurityNewConvertibleDebt_TC18475()
        {
            var seedCapitalEnabled = Db.GetSchemaProperty(EnvironmentManager.Instance.TestingEnvironment.DefaultSchema, "ENABLE_SEED_CAPITAL").Equals("ON", StringComparison.InvariantCultureIgnoreCase);
            Assume.That(!seedCapitalEnabled, "This test is only valid when ENABLE_SEED_CAPITAL = OFF");

            var page = NewSecurity.Load();
            page.SelectSecurityType(SecurityType.ConvertibleDebt);

            Assert.False(page.SeriesClassEnabled);
            Assert.True(page.TickerSymbolEnabled);
            Assert.True(page.StockExchangeEnabled);
            Assert.True(page.SecurityNameEnabled);
            Assert.True(page.NextCertificateNumberEnabled);
            Assert.True(page.DateCreatedEnabled);
            Assert.True(page.ClientSecurityIdEnabled);
            Assert.True(page.OriginalPriceEnabled);
            Assert.True(page.CertificatePrefixEnabled);
            Assert.False(page.ParValueEnabled);
            Assert.True(page.IncludeInBrokerInterfaceEnabled);
            Assert.True(page.GeneratedStockCertificateLinkEnabled);
            Assert.True(page.DefaultMarketPriceCloseEnabled);
            Assert.True(page.DefaultMarketPriceAverageEnabled);
            Assert.False(page.IdNumberEnabled);
            Assert.True(page.ConversionPriceEnabled);
            Assert.False(page.CurrentAuthorizedSharesEnabled);
            Assert.True(page.ConversionSecurityEnabled);
            Assert.False(page.TreasurySharesEnabled);
            Assert.True(page.ConversionSharesEnabled);
            Assert.False(page.TotalOutstandingSharesEnabled);
            Assert.True(page.AdditionalConversionCostEnabled);
            Assert.False(page.VotingRightsSelected);
            Assert.False(page.CurrentDividendRateEnabled);
            Assert.True(page.PrincipalSumEnabled);
            Assert.False(page.CurrentDividendAmountEnabled);
            Assert.True(page.InterestRateEnabled);
            Assert.True(page.TermInMonthsEnabled);
        }
        [Test]
        [Priority(4)]
        public void SecurityNewPreferredStockConvertible_TC18475()
        {
            var page = NewSecurity.Load();
            page.SelectSecurityType(SecurityType.PreferredStockConvertible);

            Assert.True(page.SeriesClassEnabled);
            Assert.True(page.TickerSymbolEnabled);
            Assert.True(page.StockExchangeEnabled);
            Assert.True(page.SecurityNameEnabled);
            Assert.True(page.NextCertificateNumberEnabled);
            Assert.True(page.DateCreatedEnabled);
            Assert.True(page.ClientSecurityIdEnabled);
            Assert.True(page.OriginalPriceEnabled);
            Assert.True(page.CertificatePrefixEnabled);
            Assert.True(page.ParValueEnabled);
            Assert.True(page.IncludeInBrokerInterfaceEnabled);
            Assert.True(page.GeneratedStockCertificateLinkEnabled);
            Assert.True(page.DefaultMarketPriceCloseEnabled);
            Assert.True(page.DefaultMarketPriceAverageEnabled);
            Assert.False(page.IdNumberEnabled);
            Assert.True(page.ConversionPriceEnabled);
            Assert.False(page.CurrentAuthorizedSharesEnabled);
            Assert.True(page.ConversionSecurityEnabled);
            Assert.False(page.TreasurySharesEnabled);
            Assert.True(page.ConversionSharesEnabled);
            Assert.False(page.TotalOutstandingSharesEnabled);
            Assert.True(page.AdditionalConversionCostEnabled);
            Assert.False(page.VotingRightsSelected);
            Assert.False(page.CurrentDividendRateEnabled);
            Assert.False(page.PrincipalSumEnabled);
            Assert.False(page.CurrentDividendAmountEnabled);
            Assert.False(page.InterestRateEnabled);
            Assert.False(page.TermInMonthsEnabled);
        }

        [Test]
        [Priority(4)]
        public void SecurityNewPreferredStockNonconvertible_TC18475()
        {
            var page = NewSecurity.Load();
            page.SelectSecurityType(SecurityType.PreferredStockNonConvertible);

            Assert.True(page.SeriesClassEnabled);
            Assert.True(page.TickerSymbolEnabled);
            Assert.True(page.StockExchangeEnabled);
            Assert.True(page.SecurityNameEnabled);
            Assert.True(page.NextCertificateNumberEnabled);
            Assert.True(page.DateCreatedEnabled);
            Assert.True(page.ClientSecurityIdEnabled);
            Assert.True(page.OriginalPriceEnabled);
            Assert.True(page.CertificatePrefixEnabled);
            Assert.True(page.ParValueEnabled);
            Assert.True(page.IncludeInBrokerInterfaceEnabled);
            Assert.True(page.GeneratedStockCertificateLinkEnabled);
            Assert.True(page.DefaultMarketPriceCloseEnabled);
            Assert.True(page.DefaultMarketPriceAverageEnabled);
            Assert.False(page.IdNumberEnabled);
            Assert.False(page.ConversionPriceEnabled);
            Assert.False(page.CurrentAuthorizedSharesEnabled);
            Assert.False(page.ConversionSecurityEnabled);
            Assert.False(page.TreasurySharesEnabled);
            Assert.False(page.ConversionSharesEnabled);
            Assert.False(page.TotalOutstandingSharesEnabled);
            Assert.False(page.AdditionalConversionCostEnabled);
            Assert.False(page.VotingRightsSelected);
            Assert.False(page.CurrentDividendRateEnabled);
            Assert.False(page.PrincipalSumEnabled);
            Assert.False(page.CurrentDividendAmountEnabled);
            Assert.False(page.InterestRateEnabled);
            Assert.False(page.TermInMonthsEnabled);
        }

        [Test]
        [Priority(4)]
        public void SecurityNewCommonStock_TC18475()
        {
            var page = NewSecurity.Load();
            page.SelectSecurityType(SecurityType.CommonStock);

            Assert.True(page.SeriesClassEnabled);
            Assert.True(page.TickerSymbolEnabled);
            Assert.True(page.StockExchangeEnabled);
            Assert.True(page.SecurityNameEnabled);
            Assert.True(page.NextCertificateNumberEnabled);
            Assert.True(page.DateCreatedEnabled);
            Assert.True(page.ClientSecurityIdEnabled);
            Assert.True(page.OriginalPriceEnabled);
            Assert.True(page.CertificatePrefixEnabled);
            Assert.True(page.ParValueEnabled);
            Assert.True(page.IncludeInBrokerInterfaceEnabled);
            Assert.True(page.GeneratedStockCertificateLinkEnabled);
            Assert.True(page.DefaultMarketPriceCloseEnabled);
            Assert.True(page.DefaultMarketPriceAverageEnabled);
            Assert.False(page.IdNumberEnabled);
            Assert.False(page.ConversionPriceEnabled);
            Assert.False(page.CurrentAuthorizedSharesEnabled);
            Assert.False(page.ConversionSecurityEnabled);
            Assert.False(page.TreasurySharesEnabled);
            Assert.False(page.ConversionSharesEnabled);
            Assert.False(page.TotalOutstandingSharesEnabled);
            Assert.False(page.AdditionalConversionCostEnabled);
            Assert.False(page.VotingRightsSelected);
            Assert.False(page.CurrentDividendRateEnabled);
            Assert.False(page.PrincipalSumEnabled);
            Assert.False(page.CurrentDividendAmountEnabled);
            Assert.False(page.InterestRateEnabled);
            Assert.False(page.TermInMonthsEnabled);
        }

        [Test]
        [Priority(4)]
        public void SecurityNewNavigateTabs_18079()
        {
            NewSecurity.Load();
            SecurityDetailsTabBar.OpenPrices();
            SecurityDetailsTabBar.OpenAuthorizedShares();
            SecurityDetailsTabBar.OpenSplits();
            SecurityDetailsTabBar.OpenBlackoutPeriods();
            SecurityDetailsTabBar.OpenGeneral();
        }

        [Test]
        [Priority(2)]
        public void SecurityListFilteringSecurities_TC18062()
        {
            SecuritiesList.Load();
            var ids = SecuritiesList.Grid.GetColumn(SecuritiesList.Column.IdNumber);
            var names = SecuritiesList.Grid.GetColumn(SecuritiesList.Column.SecurityName);
            var tickers = SecuritiesList.Grid.GetColumn(SecuritiesList.Column.TickerSymbol);
            Assert.That(ids, Is.Not.Empty);
            Assert.That(names, Is.Not.Empty);
            Assert.That(tickers, Is.Not.Empty);
            string id = ids[ids.Count / 2];
            string name = names[ids.Count / 2];
            string ticker = tickers.Where(x => !string.IsNullOrEmpty(x)).DefaultIfEmpty("STWD").First();
            SecuritiesList.Grid.FilterReset();
            SecuritiesList.Grid.FilterBySendingKeys(SecuritiesList.Column.IdNumber, id);
            Assert.True(SecuritiesList.Grid.Count > 0);
            SecuritiesList.Grid.FilterReset();
            SecuritiesList.Grid.FilterBySendingKeys(SecuritiesList.Column.SecurityName, name);
            Assert.True(SecuritiesList.Grid.Count > 0);
            SecuritiesList.Grid.FilterReset();
            SecuritiesList.Grid.FilterBySendingKeys(SecuritiesList.Column.TickerSymbol, ticker);
            Assert.True(SecuritiesList.Grid.Count > 0);
        }

        [Test]
        [Priority(2)]
        public void SecurityListFilteringPrices_TC18069()
        {
            SecuritiesList.Load();
            SecuritiesList.Open(TestData.SecurityName.OptionShares);
            var pricesPage = SecurityDetailsTabBar.OpenPrices();

            pricesPage.Grid.FilterReset();
            pricesPage.Grid.FilterBySendingKeys(SecurityDetailPrices.Column.Date, "1/1/2015", "1/1/2017");
            Assert.That(pricesPage.Grid, Has.Count.GreaterThan(0));

            pricesPage.Grid.FilterReset();
            var highPrices = pricesPage.Grid.GetColumn(SecurityDetailPrices.Column.HighPrice);
            Assert.That(highPrices, Is.Not.Empty);
            string highPrice = decimal.Parse(highPrices[highPrices.Count / 2]).ToString("G0");

            pricesPage.Grid.FilterBySendingKeys(SecurityDetailPrices.Column.HighPrice, highPrice);
            Assume.That(pricesPage.Grid, Has.Count.GreaterThan(0),
                "Bug 33805:UX - Security Prices table cannot be filtered by price with decimal part");

            pricesPage.Grid.FilterReset();
            var averagePrices = pricesPage.Grid.GetColumn(SecurityDetailPrices.Column.AveragePrice);
            Assert.That(averagePrices, Is.Not.Empty);
            string averagePrice = decimal.Parse(averagePrices[averagePrices.Count / 2]).ToString("G0");

            pricesPage.Grid.FilterBySendingKeys(SecurityDetailPrices.Column.AveragePrice, averagePrice);

            Assume.That(pricesPage.Grid, Has.Count.GreaterThan(0),
                "Bug 33805:UX - Security Prices table cannot be filtered by price with decimal part");
        }

        [ExcludeBrowser(Browser.Firefox)]
        [Test]
        [Priority(4)]
        public void SecurityListExport_TC18061()
        {
            SecuritiesList.Load();
            SecuritiesList.Grid.FilterReset();
            SecuritiesList.Grid.DeselectAll();
            int rowCount = Math.Min(5, SecuritiesList.Grid.Count);
            for (int rowIndex = 0; rowIndex < rowCount; ++rowIndex)
            {
                SecuritiesList.Grid.SelectRow(rowIndex);
            }
            var gridData = SecuritiesList.Grid.GetData();
            var exportedData = SecuritiesListActions.ExportSelected();
            Assert.That(exportedData.Rows.Count, Is.EqualTo(rowCount));
            for (int rowIndex = 0; rowIndex < rowCount; ++rowIndex)
            {
                var gridRow = gridData.Rows[rowIndex];
                var exportedRow = exportedData.Rows[rowIndex];
                Assert.That(gridRow[SecuritiesList.Column.SecurityName], Is.EqualTo(exportedRow[SecuritiesList.Column.SecurityName]));
                Assert.That(gridRow[SecuritiesList.Column.TickerSymbol], Is.EqualTo(exportedRow[SecuritiesList.Column.TickerSymbol]));
                Assert.That(decimal.Parse((string)gridRow[SecuritiesList.Column.OutstandingShares]), Is.EqualTo(decimal.Parse((string)exportedRow[SecuritiesList.Column.OutstandingShares])).Within(0.001));
            }
        }

        [Test]
        [Priority(4)]
        public void SecurityDetailsNavigateThroughAllTabs_TC18476()
        {
            var name = TestData.SecurityName.OptionShares;

            SecuritiesList.Load();
            var page = SecuritiesList.Open(name);
            Assert.True(SecurityDetailsTabBar.GeneralDisplayed);
            Assert.True(SecurityDetailsTabBar.PricesDisplayed);
            Assert.True(SecurityDetailsTabBar.AuthorizedSharesDisplayed);
            Assert.True(SecurityDetailsTabBar.SplitsDisplayed);
            Assert.True(SecurityDetailsTabBar.BlackoutPeriodsDisplayed);
            Assert.True(page.SecurityTypeDisplayed);

            var prices = SecurityDetailsTabBar.OpenPrices();
            Assert.True(prices.PriceDateFilterDisplayed);

            var authorizedShares = SecurityDetailsTabBar.OpenAuthorizedShares();
            Assert.True(authorizedShares.AddNewButtonDisplayed);

            var splits = SecurityDetailsTabBar.OpenSplits();
            Assert.True(splits.RequestNewButtonDisplayed);

            var blackoutPeriods = SecurityDetailsTabBar.OpenBlackoutPeriods();
        }

        [Test]
        [Priority(2)]
        public void SecurityNewOpenPage_TC20562()
        {
            SecuritiesList.Load();
            SecuritiesListActions.NewSecurity();
        }

        [Test]
        [Priority(2)]
        // Bug 27282:UX - Prices when sorting Date and using a range display shows duplicate values -- fixed in 16.8
        public void SecurityPricesWhenSortingDateAndUsingRangeDisplayShowsDuplicateValues_TC27283()
        {
            var column = SecurityDetailPrices.Column.Date;
            var securityId = TestData.SecurityId.OptionShares;
            var securityDetailPrices = new SecurityDetailPrices(Driver, securityId, SecuredPage);

            securityDetailPrices.Load();
            new WebDriverWait(Driver, TimeSpan.FromSeconds(10)).Until(d => securityDetailPrices.Grid.Count > 0);
            var date = securityDetailPrices.Grid.GetRow(0)[column];
            securityDetailPrices.Grid.FilterBy(column, date, date);
            Assert.That(securityDetailPrices.Grid, Has.Count.EqualTo(1));
        }

        [Test]
        [Priority(1)]
        public void SecurityTreasurySharesIsNotNegative_TC28360()
        {
            var page = new SecurityDetailGeneral(Driver, TestData.SecurityId.OptionShares, SecuredPage);
            page.Load();

            Assert.That(page.CurrentAuthorizedSharesAsDecimal, Is.AtLeast(0), "CurrentAuthorizedShares");
            Assert.That(page.TreasurySharesAsDecimal, Is.AtLeast(0), "TreasuryShares");
            Assert.That(page.TotalOutstandingSharesAsDecimal, Is.AtLeast(0), "TotalOutstandingShares");
            Assert.That(page.ConversionSharesAsDecimal, Is.AtLeast(0), "ConversionShares");
        }

        [Test]
        public void SecurityFractionalOutstandingAndTreasuryShares()
        {
            var sharesGranted = StaticRandom.GetDecimal(10, 100);
            var sharesRepurchased = StaticRandom.GetDecimal(5, sharesGranted);

            var security = SecurityFactory.CreateSecurity(CompanyId);
            security.SecurityName = GetNextName();
            security.Id = TestTemporaryEntities.CreateSecurity(security);

            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id);
            plan.PlanName = GetNextName();
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var award = AwardFactory.CreateRSA(equityHolder.Id, plan.Id, TestData.VestingTemplateId.Cliff, DateTime.Today.AddMonths(-1));
            award.AwardNumber = GetNextName();
            award.SetSharesGranted(sharesGranted);
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            SecurityTransactionsList.Load();
            SecurityTransactionsList.FilterByParticipant(equityHolder.EquityHolderCode);
            Assert.That(SecurityTransactionsList.Grid.Count, Is.EqualTo(1));
            SecurityTransactionsList.Grid.SelectRow(0);
            var repurchasePage = SecurityTransactionsListActions.Load().RepurchaseSelectedShares();
            repurchasePage.EnterPurchaseDate(DateTime.Today.AddDays(-14));
            repurchasePage.EnterSharesToRepurchase(sharesRepurchased);
            SecurityTransactionsRepurchaseSharesActions.ProcessRepurchase();

            var securityDetailPage = new SecurityDetailGeneral(Driver, security.Id, SecuredPage).Load();
            Assert.That(securityDetailPage.TotalOutstandingSharesAsDecimal, Is.EqualTo(sharesGranted - sharesRepurchased).Within(0.001));
            Assert.That(securityDetailPage.TreasurySharesAsDecimal, Is.EqualTo(sharesRepurchased).Within(0.001));

            SecuritiesList.Load();
            SecuritiesList.FilterBySecurityName(security.SecurityName);
            Assert.That(SecuritiesList.Grid.Count, Is.EqualTo(1));
            Assert.That(decimal.Parse(SecuritiesList.Grid.GetRow(0)[SecuritiesList.Column.OutstandingShares]), Is.EqualTo(sharesGranted - sharesRepurchased).Within(3));
        }

        [Test]
        [Priority(2)]
        public void BlackoutPeriodApplyingToAllTransactions_TC36747()
        {
            var grantDate = new DateTime(2017, 8, 1);

            var security = SecurityFactory.CreateSecurity(CompanyId);
            security.SecurityName = GetNextName();
            security.Id = TestTemporaryEntities.CreateSecurity(security);

            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id);
            plan.PlanName = GetNextName();
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var award = AwardFactory.CreateNQSO(equityHolder.Id, plan.Id, TestData.VestingTemplateId.FourYear25, grantDate);
            award.AwardNumber = GetNextName();
            award.GrantPrice = 1;
            award.SetSharesGranted(100);
            award.PlanProvisionOverride.RequireExerciseApproval = true;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            var blackoutPeriodsPage = new SecurityDetailBlackoutPeriods(Driver, security.Id, SecuredPage).Load();
            var blackoutPeriodModal = blackoutPeriodsPage.Actions.AddBlackoutPeriod();
            blackoutPeriodModal.EnterPeriodName(GetNextName());
            blackoutPeriodModal.EnterBeginDate(DateTime.Today.AddMonths(-1));
            blackoutPeriodModal.EnterEndDate(DateTime.Today.AddMonths(1));
            blackoutPeriodModal.AllEquityHolders.Select();
            blackoutPeriodModal.SaveAndClose();

            NewOptionExercisePage.Load();
            NewOptionExercisePage.SetParticipant(equityHolder.EquityHolderCode);
            NewOptionExercisePage.SelectGrant(award.AwardNumber);
            NewOptionExercisePage.EnterExerciseDate(DateTime.Today);
            NewOptionExercisePage.EnterSharesToExercise(1);
            NewOptionExercisePage.SelectExerciseMode(ExerciseStatus.Transacted);
            NewOptionExercisePage.SelectGrantPricePaymentMethod(AwardPaymentMethod.CashCheck);
            NewOptionExercisePage.SelectTaxesDuePaymentMethod(TaxPaymentMethod.CashCheck);
            var alert = NewOptionExercisePage.SaveExerciseExpectingError();
            Assert.That(alert.MessageText, Is.EqualTo("Currently in Black Out"));
        }

        [Test]
        [Priority(2)]
        public void BlackoutPeriodGridColumns_TC44339()
        {
            var expectedColumns = new[] {
                SecurityDetailBlackoutPeriods.Column.Name,
                SecurityDetailBlackoutPeriods.Column.BlackoutBegin,
                SecurityDetailBlackoutPeriods.Column.BlackoutEnd
            };

            var blackoutPeriodsPage = new SecurityDetailBlackoutPeriods(Driver, FixtureEntityBin.Security.Id, SecuredPage).Load();
            Assert.That(blackoutPeriodsPage.Grid.Headers, Is.EquivalentTo(expectedColumns));
        }
    }
}
