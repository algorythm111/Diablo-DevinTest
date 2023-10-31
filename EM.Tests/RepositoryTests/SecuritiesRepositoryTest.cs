using EM.BusinessLogic.Enums;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Securities.Enums;
using EM.Utilities.Extensions;
using System;
using System.Linq;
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
            Assert.Contains(securities, x => x.SecurityName == "Terracon Common Stock");
            Assert.Contains(securities, x => x.SecurityName == "Preferred");
            Assert.Contains(securities, x => x.SecurityName == "Common Stock");
            Assert.Contains(securities, x => x.SecurityName == "QA - C");
            Assert.Contains(securities, x => x.SecurityName == "Preferred BB");
            Assert.Contains(securities, x => x.SecurityName == "Preferred Series D");
            Assert.Contains(securities, x => x.SecurityName == "Common Stock - Class S");
            Assert.Contains(securities, x => x.SecurityName == "Preferred");
            Assert.Contains(securities, x => x.SecurityName == "Common stock-AAA");
            Assert.Contains(securities, x => x.SecurityName == "STWD 2018");
            Assert.Contains(securities, x => x.SecurityName == "STWD2019");
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetSecurityTest()
        {
            int companyId = 153774; // abcc
            int securityId = 67759;  // common stock - B

            var security = SecuritiesRepository.GetSecurity(securityId, companyId);
            Assert.Equal("Test Common Security", security.SecurityName);
            Assert.Equal(0, security.AdditionalConversionCostPerShare);
            Assert.Equal(1, security.ConversionShares);
            Assert.Equal(0, security.ParValue);
            Assert.Equal(10, security.OriginalPrice);
            Assert.Equal("A", security.Series);
            Assert.Equal("QQ", security.TickerSymbol);
            Assert.Equal(new DateTime(2016, 6, 28), security.DateCreated);
            Assert.True(string.IsNullOrEmpty(security.CertificatePrefix));
            Assert.Equal(10000000, security.CurrentAuthorizedShares);
            Assert.Equal(0, security.TreasuryShares);
            Assert.Equal(0, security.TotalOutstandingShares);
            Assert.False(security.VotingRights);
            Assert.Equal(5, security.CurrentDividendRate);
            Assert.Equal(0, security.CurrentDividendAmount);
            Assert.Equal(1, security.SequenceNumber);
            Assert.True(string.IsNullOrEmpty(security.ClientSecurityId));
            Assert.False(security.GeneratedStockCertLink);
            Assert.False(security.DefaultLongShareSecurity);
            Assert.Equal(0, security.TermMonths);
            Assert.Single(security.AuthorizedShares);
            Assert.Contains(security.AuthorizedShares, x => x.Shares == 10000000);
            Assert.Single(security.BlackoutPeriods);
            Assert.Contains(security.BlackoutPeriods, x => x.Name == "End of Year");
            Assert.DoesNotContain(security.BlackoutPeriods, x => x.BlackoutAssignment.AllEquityHolders);
            Assert.Empty(security.StockSplits);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetMarketPricesTest()
        {
            int companyId = 153412; // CDx, Inc.
            int securityId = 67023;  // common stock - B

            var prices = SecuritiesRepository.GetMarketPrices(securityId, companyId, 50);

            Assert.Equal(50, prices.Count);
            for (int i = 0; i > prices.Count - 1; i++)
            {
                Assert.True(prices[i].PriceDate > prices[i + 1].PriceDate);
            }
        }


        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void SaveSecurityTest()
        {
            ISaveResult result = null;
            var security = new Security();
            security.CompanyId = 106371; // ABCC Company
            security.SecurityName = Guid.NewGuid().ToString();
            security.GeneralBasis = GeneralBasis.Average;
            security.SecurityType = SecurityType.ConvertibleDebt;
            security.ConversionSecurityId = 8798;
            security.OriginalPrice = 100;
            security.PrinicipalSum = 10m;
            security.InterestRate = 2.2m;
            security.TermMonths = 3;
            security.ParticipationCapMultiple = 1;
            try
            {
                result = security.Save(SecuritiesRepository, 0, 22, 123, FeatureRepository,CompanyRepository);
                Assert.True(result.Successful);
                Assert.Single(result.CreatedIds);
                Assert.Equal(0, result.Errors.Count);
                var savedSecurity = SecuritiesRepository.GetSecurity(result.CreatedIds[0], security.CompanyId);
                Assert.Equal(security.SecurityName, savedSecurity.SecurityName);
                Assert.Equal(GeneralBasis.Average, savedSecurity.GeneralBasis);
                Assert.Equal(SecurityType.ConvertibleDebt, savedSecurity.SecurityType);
                Assert.Equal(10m, savedSecurity.PrinicipalSum);
                Assert.Equal(2.2m, savedSecurity.InterestRate);
                Assert.Equal(3, savedSecurity.TermMonths);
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
            security.SecurityName = Guid.NewGuid().ToString();
            security.GeneralBasis = GeneralBasis.Average;
            security.SecurityType = SecurityType.ConvertibleDebt;
            security.ConversionSecurityId = 8798;
            security.OriginalPrice = 100;
            security.PrinicipalSum = 10m;
            security.InterestRate = 2.2m;
            security.TermMonths = 3;
            security.ParticipationCapMultiple = 1;
            result = security.Save(SecuritiesRepository, 0, 22, 123,FeatureRepository, CompanyRepository);
            Assert.True(result.Successful);
            Assert.Single(result.CreatedIds);
            Assert.Empty(result.Errors);
            var deletedResult = SecuritiesRepository.DeleteSecurity(result.CreatedIds[0], security.CompanyId);
            Assert.Empty(deletedResult.Errors);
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

        [Trait("TestCategory", "IntegrationTest")]
        [Theory]
        [InlineData(SecurityType.CommonStock)]
        [InlineData(SecurityType.PreferredStockConvertible)]
        [InlineData(SecurityType.PreferredStockNonConvertible)]
        public void ConvertProposedSecurity(SecurityType securityType)
        {
            var companyName = "AAA Demo Company";
            var loginId = "ENGR";
            var roleId = (int)RoleEnum.Stock_Option_Admin;

            var companyId = Database.BS__EMS_COMPANIES.Single(x => x.COMPANYNAME == companyName).COMPANYID.ToInt();
            var userId = Database.BS__EMS_USERS.Single(x => x.LOGINID == loginId).USERID.ToInt();
            var conversionSecurityId = SecuritiesRepository.GetSecurityList(companyId).First().Id.ToInt();
            var equityHolderId = 0;

            // Create Security
            var security = CreateProposedSecurity(securityType, companyId, conversionSecurityId);
            var saveResult = SecuritiesRepository.SaveSecurity(security, userId, roleId, equityHolderId);
            Assert.True(saveResult.Successful);
            security.Id = saveResult.CreatedIds.Single();

            // Convert security
            var convertResult = SecuritiesRepository.ConvertProposedSecurity(security.Id, companyId, userId, roleId, equityHolderId);
            Assert.True(convertResult.Successful);
            Assert.Empty(convertResult.Warnings);
            var id = convertResult.CreatedIds.Single();

            // Check the converted security
            var convertedSecurity = SecuritiesRepository.GetSecurity(id, companyId);
            Assert.Equal(security.SecurityName, convertedSecurity.SecurityName);
            Assert.False(convertedSecurity.IsProposed);

            // Check that the proposed security is removed
            var securityList = SecuritiesRepository.GetSecurityList(companyId);
            Assert.DoesNotContain(securityList, s => s.Id == security.Id);

            // Delete the converted security
            var deleteResult = SecuritiesRepository.DeleteSecurity(convertedSecurity.Id, companyId);
            Assert.True(deleteResult.Successful);
        }

        private Security CreateProposedSecurity(SecurityType securityType, int companyId, int? conversionSecurityId = null)
        {
            return new Security()
            {
                IsProposed = true,
                CompanyId = companyId,
                SecurityName = Guid.NewGuid().ToString(),
                GeneralBasis = GeneralBasis.Average,
                SecurityType = securityType,
                ConversionSecurityId = conversionSecurityId,
                OriginalPrice = 100,
                PrinicipalSum = 10m,
                InterestRate = 2.2m,
                TermMonths = 3,
                ParticipationCapMultiple = 1,
            };
        }
    }
}
