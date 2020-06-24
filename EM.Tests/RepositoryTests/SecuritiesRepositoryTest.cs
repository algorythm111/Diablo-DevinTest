using System;
using System.Linq;
using System.Xml.XPath;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Securities.Enums;
using EM.BusinessLogic.Transactions.Enums;
using Xunit;

namespace EM.Tests.RepositoryTests
{
    public class SecuritiesRepositoryTest : BaseTest
    {
        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetSecuritiesListTest()
        {
            int companyId = 106371; // abcc

            var securities = SecuritiesRepository.GetSecurityList(companyId);

            // if staged changes, this test will break
            Assert.Equal(true, securities.Any(x => x.SecurityName == "Terracon Common Stock"));
            Assert.Equal(true, securities.Any(x => x.SecurityName == "Preferred"));
            Assert.Equal(true, securities.Any(x => x.SecurityName == "Common Stock"));
            Assert.Equal(true, securities.Any(x => x.SecurityName == "QA - C"));
            Assert.Equal(true, securities.Any(x => x.SecurityName == "Preferred BB"));
            Assert.Equal(true, securities.Any(x => x.SecurityName == "Preferred Series D"));
            Assert.Equal(true, securities.Any(x => x.SecurityName == "Common Stock - Class S"));
            Assert.Equal(true, securities.Any(x => x.SecurityName == "Preferred"));
            Assert.Equal(true, securities.Any(x => x.SecurityName == "Common stock-AAA"));
            Assert.Equal(true, securities.Any(x => x.SecurityName == "STWD 2018"));
            Assert.Equal(true, securities.Any(x => x.SecurityName == "STWD2019"));
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetSecurityTest()
        {
            int companyId = 153774; // abcc
            int securityId = 67759;  // common stock - B

            var security = SecuritiesRepository.GetSecurity(securityId, companyId);
            Assert.Equal("Test Common Security", security.SecurityName);
            Assert.Equal(0,security.AdditionalConversionCostPerShare);
            Assert.Equal(1, security.ConversionShares);
            Assert.Equal(0, security.ParValue);
            Assert.Equal(10, security.OriginalPrice);
            Assert.Equal("A", security.Series);
            Assert.Equal("QQ", security.TickerSymbol);
            Assert.Equal(new DateTime(2016,6,28), security.DateCreated);
            Assert.True(String.IsNullOrEmpty(security.CertificatePrefix));
            Assert.Equal(10000000, security.CurrentAuthorizedShares);
            Assert.Equal(0, security.TreasuryShares);
            Assert.Equal(0, security.TotalOutstandingShares);
            Assert.Equal(false, security.VotingRights);
            Assert.Equal(5, security.CurrentDividendRate);
            Assert.Equal(0, security.CurrentDividendAmount);
            Assert.Equal(1, security.SequenceNumber);
            Assert.True(String.IsNullOrEmpty(security.ClientSecurityId));
            Assert.Equal(false, security.GeneratedStockCertLink);
            Assert.Equal(false, security.DefaultLongShareSecurity);
            Assert.Equal(0, security.TermMonths);
            Assert.Equal(1, security.AuthorizedShares.Count);
            Assert.Equal(true, security.AuthorizedShares.Any(x => x.Shares == 10000000));
            Assert.Equal(1, security.BlackoutPeriods.Count);
            Assert.True(security.BlackoutPeriods.Any(x => x.Name == "End of Year"));
            Assert.False(security.BlackoutPeriods.Any(x => x.BlackoutAssignment.AllEquityHolders));
            Assert.Equal(0, security.StockSplits.Count);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetMarketPricesTest()
        {
            int companyId = 153412; // CDx, Inc.
            int securityId = 67023;  // common stock - B

            var prices = SecuritiesRepository.GetMarketPrices(securityId, companyId, 50);

            Assert.Equal(50,prices.Count);
            for (int i = 0; i > prices.Count - 1; i++)
            {
                Assert.True(prices[i].PriceDate > prices[i+1].PriceDate);
            }
        }


        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void SaveSecurityTest()
        {
            ISaveResult result = null;
            var security = new Security();
            security.CompanyId = 106371; // ABCC Company
            security.SecurityName = "Test Security";
            security.GeneralBasis = GeneralBasis.Average;
            security.SecurityType = SecurityType.ConvertibleDebt;
            security.ConversionSecurityId = 8798;
            security.OriginalPrice = 100;
            security.PrinicipalSum = 10m;
            security.InterestRate = 2.2m;
            security.TermMonths = 3;
            try
            {
                result = security.Save(SecuritiesRepository, 0, 22, 123);
                Assert.True(result.Successful);
                Assert.Equal(1, result.CreatedIds.Count);
                Assert.Equal(0, result.Errors.Count);
                var savedSecurity = SecuritiesRepository.GetSecurity(result.CreatedIds[0], security.CompanyId);
                Assert.Equal(savedSecurity.SecurityName, "Test Security");
                Assert.Equal(savedSecurity.GeneralBasis, GeneralBasis.Average);
                Assert.Equal(savedSecurity.SecurityType, SecurityType.ConvertibleDebt);
                Assert.Equal(savedSecurity.PrinicipalSum, 10m);
                Assert.Equal(savedSecurity.InterestRate, 2.2m);
                Assert.Equal(savedSecurity.TermMonths, 3);
            }
            finally
            {
                if (result != null && result.Successful)
                {
                    SecuritiesRepository.DeleteSecurity(result.CreatedIds[0], 106371);
                }
            }
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void DeleteSecurityTest()
        {
            ISaveResult result = null;
            var security = new Security();
            security.CompanyId = 106371; // ABCC Company
            security.SecurityName = "Test Security";
            security.GeneralBasis = GeneralBasis.Average;
            security.SecurityType = SecurityType.ConvertibleDebt;
            security.ConversionSecurityId = 8798;
            security.OriginalPrice = 100;
            security.PrinicipalSum = 10m;
            security.InterestRate = 2.2m;
            security.TermMonths = 3;
            result = security.Save(SecuritiesRepository, 0, 22, 123);
            Assert.True(result.Successful);
            Assert.Equal(1, result.CreatedIds.Count);
            Assert.Equal(0, result.Errors.Count);
            var deletedResult = SecuritiesRepository.DeleteSecurity(result.CreatedIds[0], security.CompanyId);
            Assert.Equal(deletedResult.Errors.Count, 0);
            Assert.True(deletedResult.Successful);
            var savedSecurity = SecuritiesRepository.GetSecurity(result.CreatedIds[0], security.CompanyId);
            Assert.Null(savedSecurity);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetMarketPriceTest()
        {
            var asOfDate = new DateTime(2016, 8, 19);
            var stockOptionPlanId = 75252;
            var marketPrice = SecuritiesRepository.GetMarketPrice(asOfDate, stockOptionPlanId, "RGRANTPRICE");
            Assert.Equal(2.28805m, marketPrice);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void DeleteMarketPrice()
        {
            var companyId = 153774;
            var asOfDate = new DateTime(2016, 8, 19);
            var securityId = 67759;
            try
            {
                var result = SecuritiesRepository.DeleteMarketPrice(companyId, securityId, asOfDate);
                Assert.True(result.Successful);
            }
            finally
            {
                var marketPrice = new MarketPrice();
                marketPrice.SecurityId = securityId;
                marketPrice.PriceDate = asOfDate;
                marketPrice.HighPrice = 2.3091m;
                marketPrice.LowPrice = 2.2725m;
                marketPrice.ClosePrice = 2.286m;
                marketPrice.SpecialPrice = 0;
                SecuritiesRepository.SaveMarketPrice(companyId, marketPrice);
            }
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void UpdateMarketPrice()
        {

            var companyId = 153774;
            var asOfDate = new DateTime(2016, 8, 19);
            var securityId = 67759;

            var newMarketPrice = new MarketPrice();
            newMarketPrice.SecurityId = securityId;
            newMarketPrice.PriceDate = asOfDate;
            newMarketPrice.HighPrice = 2m;
            newMarketPrice.LowPrice = 2m;
            newMarketPrice.ClosePrice = 2.286m;
            newMarketPrice.SpecialPrice = 0;
            var stockOptionPlanId = 75252;
            var result = SecuritiesRepository.SaveMarketPrice(companyId, newMarketPrice);
            try
            {
                Assert.True(result.Successful);
                var marketPrice = SecuritiesRepository.GetMarketPrice(asOfDate, stockOptionPlanId, "RGRANTPRICE");
                Assert.Equal(2, marketPrice); // this plan uses the average price
            }
            finally
            {
                var marketPrice = new MarketPrice();
                marketPrice.SecurityId = securityId;
                marketPrice.PriceDate = asOfDate;
                marketPrice.HighPrice = 2.3091m;
                marketPrice.LowPrice = 2.2725m;
                marketPrice.ClosePrice = 2.286m;
                marketPrice.SpecialPrice = 0;
                SecuritiesRepository.SaveMarketPrice(companyId, marketPrice);

            }

        }
    }
}
