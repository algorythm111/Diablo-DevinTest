using System;
using System.Collections.Generic;
using System.Linq;
using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Dividends;
using EM.BusinessLogic.Dividends.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Services;
using EM.Entities;
using EM.Entities.Companies;
using EM.Entities.Plans;
using EM.Entities.Repositories;
using EM.Entities.Results;
using EM.Entities.Securities;
using NSubstitute;
using Xunit;
using DEU = EM.BusinessLogic.Dividends.DEU;

namespace EM.Tests.RepositoryTests
{
    public class DividendRepositoryTests : BaseTest
    {
        private readonly int CompanyId = 106371;
        private readonly IOracleContext _dbContextMock;
        public DividendRepositoryTests() {
            _dbContextMock = Substitute.For<IOracleContext>();
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetDividendDetailsTest()
        {
            var dividend = DividendRepository.GetDividendDetails(37556, CompanyId, false);
            var recordDate = new DateTime(2015, 3, 16);
            var paymentDate = new DateTime(2015, 3, 18);
            Assert.NotNull(dividend);
            Assert.Equal("Q1 2015", dividend.Identifier);
            Assert.Equal(DividendAppliesTo.Security, dividend.AppliesTo);
            Assert.Equal(recordDate, dividend.RecordDate);
            Assert.Equal(paymentDate, dividend.PaymentDate);
            Assert.Equal(DividendOrDividendEquivalent.Dividend, dividend.DividendOrDividendEquivalent);
            Assert.Equal(DividendEquivalentType.Cash, dividend.PaymentMethod);
            Assert.Equal(0.5m, dividend.PaymentAmountPerUnit);
            Assert.Equal(3, dividend.Transactions.Count);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetDividendEquivalentDetailsTest()
        {
            var dividend = DividendRepository.GetDividendEquivalentDetails(41158, CompanyId, false);
            var recordDate = new DateTime(2015, 12, 28);
            var paymentDate = new DateTime(2015, 12, 28);
            Assert.NotNull(dividend);
            Assert.Equal("Test123", dividend.Identifier);
            Assert.Equal(recordDate, dividend.RecordDate);
            Assert.Equal(paymentDate, dividend.PaymentDate);
            Assert.Equal(DividendOrDividendEquivalent.DividendEquivalent, dividend.DividendOrDividendEquivalent);
            Assert.Equal(DividendEquivalentType.Stock, dividend.PaymentMethod);
            Assert.Equal(1.23m, dividend.PaymentAmountPerUnit);
            Assert.Single(dividend.Transactions);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void CreateDividendPreviewSecurityTest()
        {
            var dividend = new Dividend();
            var security = SecuritiesRepository.GetSecurity(8798, CompanyId); // Common Stock
            dividend.Identifier = "XXXX";
            dividend.DeclarationDate = new DateTime(2017, 1, 1);
            dividend.PaymentDate = new DateTime(2017, 1, 1);
            dividend.DividendOrDividendEquivalent = DividendOrDividendEquivalent.Dividend;
            dividend.AppliesTo = DividendAppliesTo.Security;
            dividend.SecurityId = 8798;
            dividend.RecordDate = new DateTime(2017, 1, 1);
            dividend.PaymentMethod = DividendEquivalentType.Cash;
            dividend.CalculationMethod = CalculationMethod.CashPerShare;
            dividend.PaymentAmountPerUnit = 10m;
            int userId = SessionScaffolder.GetUserId("ENGR");

            var dividendPreview = DividendRepository.CreateDividendPreview(dividend, CompanyId, userId);
            Assert.NotNull(dividendPreview);
            Assert.True(dividendPreview.Count > 30);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void CreateDividendPreviewAwardTest()
        {
            var dividend = new Dividend();
            var security = SecuritiesRepository.GetSecurity(8798, CompanyId); // Common Stock
            dividend.Identifier = "XXXX";
            dividend.DeclarationDate = new DateTime(2017, 1, 1);
            dividend.PaymentDate = new DateTime(2017, 1, 1);
            dividend.DividendOrDividendEquivalent = DividendOrDividendEquivalent.Dividend;
            dividend.AppliesTo = DividendAppliesTo.Grant;
            dividend.StockOptionPlanId = 72716;
            dividend.RestrictedStockTypeCode = AwardType.RSA;
            dividend.RecordDate = new DateTime(2017, 1, 1);
            dividend.PaymentMethod = DividendEquivalentType.Cash;
            dividend.CalculationMethod = CalculationMethod.Rate;
            dividend.CalculationPrice = CalculationPrice.FMVForPurchaseDate;
            dividend.PaymentAmountPerUnit = 10m;
            int userId = SessionScaffolder.GetUserId("ENGR");

            var dividendPreview = DividendRepository.CreateDividendPreview(dividend, CompanyId, userId);
            Assert.True(dividendPreview.Count > 100);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void CreateDividendEquivalentPreviewTest()
        {
            var dividend = new DEU();
            dividend.Identifier = "XXXX";
            dividend.PaymentDate = new DateTime(2017, 1, 1);
            dividend.DividendOrDividendEquivalent = DividendOrDividendEquivalent.DividendEquivalent;
            dividend.StockOptionPlanId = 72716;
            dividend.GrantType = AwardType.RSU;
            dividend.RecordDate = new DateTime(2017, 1, 1);
            dividend.GrantBeginDate = new DateTime(2015, 1, 1);
            dividend.GrantEndDate = new DateTime(2016, 1, 1);
            dividend.PaymentMethod = DividendEquivalentType.Cash;
            dividend.CalculateCashDivEquivOnVestedOnly = false;
            dividend.PaymentAmountPerUnit= 1.35m;
            dividend.FmvForRecordDate = 12.00m;
            int userId = SessionScaffolder.GetUserId("ENGR");

            var dividendPreview = DividendRepository.CreateDividendEquivalentPreview(dividend, CompanyId, userId);
            Assert.NotNull(dividendPreview);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void CreateDividendAwardTest()
        {
            ISaveResult result = new SaveResult();
            var dividend = new Dividend();
            dividend.Identifier = "XXXX";
            dividend.DeclarationDate = new DateTime(2017, 1, 1);
            dividend.PaymentDate = new DateTime(2017, 1, 1);
            dividend.DividendOrDividendEquivalent = DividendOrDividendEquivalent.Dividend;
            dividend.AppliesTo = DividendAppliesTo.Security;
            dividend.SecurityId = 8798;
            dividend.RecordDate = new DateTime(2017, 1, 1);
            dividend.PaymentMethod = DividendEquivalentType.Cash;
            dividend.CalculationMethod = CalculationMethod.CashPerShare;
            dividend.PaymentAmountPerUnit = 10m;

            var dividendPreview = new DividendTransaction();
            dividendPreview.StockOptionPlanId = 72716;
            dividendPreview.RestrictedStockTypeCode = "RSU";
            dividendPreview.EquityHolderId = 2485865;
            dividendPreview.SharesHeld = 1092m;
            dividendPreview.UnvestedUnits = 1092m;
            dividendPreview.AwardId = 0;
            dividend.Transactions.Add(dividendPreview);

            try
            {
                result = DividendRepository.CreateDividend(dividend, CompanyId, 100);
                Assert.True(result.Successful);
            }
            finally
            {
                DividendRepository.DeleteDividend(result.CreatedIds[0], 100);
            }
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void CreateDEUTest()
        {
            ISaveResult result = new SaveResult();
            var dividend = new DEU();
            dividend.Identifier = "XXXX";
            dividend.PaymentDate = new DateTime(2017, 1, 1);
            dividend.DividendOrDividendEquivalent = DividendOrDividendEquivalent.DividendEquivalent;
            dividend.GrantType = AwardType.ALL;
            dividend.PaymentMethod = DividendEquivalentType.Cash;
            dividend.PaymentAmountPerUnit = 10m;
            dividend.RecordDate = new DateTime(2017, 1, 1);
            dividend.PaymentMethod = DividendEquivalentType.Cash;
            dividend.PaymentAmountPerUnit = 10m;

            var dividendPreview = new DividendTransaction();
            dividendPreview.StockOptionPlanId = 72716;
            dividendPreview.RestrictedStockTypeCode = "RSU";
            dividendPreview.EquityHolderId = 2485865;
            dividendPreview.SharesHeld = 1092m;
            dividendPreview.UnvestedUnits = 1092m;
            dividendPreview.AwardId = 4757608; // award number 874 for hank aaron
            dividend.Transactions.Add(dividendPreview);

            try
            {
                result = DividendRepository.CreateDividendEquivalent(dividend, CompanyId, 100);
                Assert.True(result.Successful);
            }
            finally
            {
                foreach (var id in result.CreatedIds)
                {
                    DividendRepository.DeleteDividendEquivalent(result.CreatedIds[0], 100, CompanyId);
                }
            }
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void DeleteDividendTransactionPreview_DividendTest()
        {
            //Arrange
            var id = 1;
            _dbContextMock.WithMockData(x =>
              x.EMS_DIVIDEND_TRANSACTS, new EMS_DIVIDEND_TRANSACT
              {
                  DIVIDENDXACTID = id
              });

            //Act
            var sut = CreateSubjectUnderTest(_dbContextMock);
            var result = sut.DeleteDividendAndDeuTransactionPreview(id, false);

            //Assert
            Assert.True(result.Successful);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void DeleteDividendTransactionPreview_DeuTest()
        {
            //Arrange
            var id = 1;
            _dbContextMock.WithMockData(x =>
              x.EMS_DIV_EQUIVALENTS, new EMS_DIV_EQUIVALENTS
              {
                  DIVEQUIVALENTSID = id
              });
            _dbContextMock.WithMockData(x =>
              x.EMS_DIV_EQUIV_PAYMENTS, new EMS_DIV_EQUIV_PAYMENT
              {
                  DIVEQUIVPAYMENTID = id
              });

            //Act
            var sut = CreateSubjectUnderTest(_dbContextMock);
            var result = sut.DeleteDividendAndDeuTransactionPreview(id, true);

            //Assert
            Assert.True(result.Successful);
        }
        private static DividendRepository CreateSubjectUnderTest(IOracleContext oracleContext = null, IAwardRepository awardRepository = null, IFeatureRepository featureRepository = null,
            IFieldLevelRestrictionFilterRepository fieldLevelRestrictionFilterRepository = null, ITransactionRepository transactionRepository = null)
        {
            return new DividendRepository(oracleContext, awardRepository, featureRepository, fieldLevelRestrictionFilterRepository, transactionRepository);
        }
    }
}

