using System;
using System.Collections.Generic;
using System.Linq;
using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Dividends;
using EM.BusinessLogic.Dividends.Enums;
using EM.BusinessLogic.Interfaces.Results;
using EM.Entities.Results;
using Xunit;
using DEU = EM.BusinessLogic.Dividends.DEU;

namespace EM.Tests.RepositoryTests
{
    public class DividendRepositoryTests : BaseTest
    {
        private readonly int CompanyId = 106371;
        [Fact]
        public void GetDividendsListTest()
        {
            int pageSize = 100;
            int deuAndDivsLoaded = 1;
            var filters = new Dictionary<string, List<string>>();
            DateTime asOfDate = DateTime.Now;
            string sortColumn = "Id";
            bool sortDescending = false;
            bool loadAll = false;

            var dividends = DividendRepository.GetDividendsList(CompanyId, pageSize, deuAndDivsLoaded,
                filters, asOfDate, sortColumn, sortDescending, loadAll);
            Assert.True(dividends.Count > 0);
            Assert.True(dividends.Any(x => x.StockOptionPlanId != 0));
        }

        [Fact]
        public void GetDividendEquivalentsTest()
        {
            int pageSize = 100;
            int deuAndDivsLoaded = 1;
            var filters = new Dictionary<string, List<string>>();
            DateTime asOfDate = DateTime.Now;
            string sortColumn = "Id";
            bool sortDescending = false;
            bool loadAll = false;

            var dividends = DividendRepository.GetDividendEquivalentsList(CompanyId, pageSize, deuAndDivsLoaded,
                filters, asOfDate, sortColumn, sortDescending, loadAll);
            Assert.True(dividends.Count > 1);
        }
        [Fact]
        public void GetDividendDetailsTest()
        {
            var dividend = DividendRepository.GetDividendDetails(37556, CompanyId);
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
        public void GetDividendEquivalentDetailsTest()
        {
            var dividend = DividendRepository.GetDividendEquivalentDetails(41158, CompanyId);
            var recordDate = new DateTime(2015, 12, 28);
            var paymentDate = new DateTime(2015, 12, 28);
            Assert.NotNull(dividend);
            Assert.Equal("Test123", dividend.Identifier);
            Assert.Equal(recordDate, dividend.RecordDate);
            Assert.Equal(paymentDate, dividend.PaymentDate);
            Assert.Equal(DividendOrDividendEquivalent.DividendEquivalent, dividend.DividendOrDividendEquivalent);
            Assert.Equal(DividendEquivalentType.Stock, dividend.PaymentMethod);
            Assert.Equal(1.23m, dividend.PaymentAmountPerUnit);
            Assert.Equal(1, dividend.Transactions.Count);
        }

        [Fact]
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

            var dividendPreview = DividendRepository.CreateDividendPreview(dividend, CompanyId);
            Assert.NotNull(dividendPreview);
            Assert.True(dividendPreview.Count > 30);
        }

        [Fact]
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
            var dividendPreview = DividendRepository.CreateDividendPreview(dividend, CompanyId);
            Assert.True(dividendPreview.Count > 100);
        }

        [Fact]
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
            var dividendPreview = DividendRepository.CreateDividendEquivalentPreview(dividend, CompanyId);
            Assert.NotNull(dividendPreview);
        }

        [Fact]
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
                    DividendRepository.DeleteDividendEquivalent(result.CreatedIds[0], 100);
                }
            }
        }
    }
}

