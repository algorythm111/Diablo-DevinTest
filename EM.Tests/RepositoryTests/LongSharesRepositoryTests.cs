using EM.BusinessLogic.LongShares;
using EM.BusinessLogic.LongShares.Enums;
using EM.Entities.Repositories;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace EM.Tests.RepositoryTests
{
    public class LongSharesRepositoryTests : BaseTest
    {
        [Theory]
        [InlineData(10, 0, 0, 0, 0, 10)]
        [InlineData(10, 10, 0, 0, 0, 20)]
        [InlineData(10, 10, 0, 0, 10, 10)]
        [InlineData(10, 0, 10, 0, 0, 0)]
        [InlineData(10, 10, 10, 10, 0, 0)]
        [InlineData(20, 10, 10, 10, 10, 0)]
        public void CalculateSharesAvailableForSaleTestValidValues(decimal lotShares, decimal sharesTransferedInto, decimal sharesSold, decimal sharesPending, decimal sharesTransferedOut, decimal expected)
        {
            // Arrange
            // Act
            decimal actual = ((LongSharesRepository)LongSharesRepository).CalculateSharesAvailableForSale(lotShares, sharesTransferedInto, sharesSold, sharesPending, sharesTransferedOut);
            // Assert
            Assert.Equal(expected, actual);
        }


        [Theory]
        [InlineData(10, 0, 10)]
        [InlineData(10, 10, 20)]
        [InlineData(0, 10, 10)]
        public void CalculateSharesSoldOrTransferedValidValues(decimal sharesSold, decimal transferedOut, decimal expected)
        {
            // Arrange
            // Act
            decimal actual = ((LongSharesRepository)LongSharesRepository).CalculateSharesSoldOrTransfered(sharesSold, transferedOut);
            // Assert
            Assert.Equal(expected, actual);
        }

        [Theory(Skip ="Invalid data handling will be handled in the follow up stories")]
        [InlineData(10, 0, 20, 0, 0, 0)]
        [InlineData(0, -10, 0, 0, 0, 0)]
        [InlineData(10, 0, 10, -10, 0, 0)]
        [InlineData(10, 0, -10, 0, 0, 10)]
        public void CalculateSharesAvailableForSaleTestInvalidValues(decimal lotShares, decimal sharesTransferedInto, decimal sharesSold, decimal sharesPending, decimal sharesTransferedOut, decimal expected)
        {
            // Arrange
            // Act
            decimal actual = ((LongSharesRepository)LongSharesRepository).CalculateSharesAvailableForSale(lotShares, sharesTransferedInto, sharesSold, sharesPending, sharesTransferedOut);
            // Assert
            Assert.Equal(expected, actual);
        }

        [Theory(Skip = "Invalid data handling will be handled in the follow up stories")]
        [InlineData(-10, 0, 0)]
        [InlineData(0, -10, 0)]
        [InlineData(-10, -10, 0)]
        public void CalculateSharesSoldOrTransferedInvalidValues(decimal sharesSold, decimal transferedOut, decimal expected)
        {
            // Arrange
            // Act
            decimal actual = ((LongSharesRepository)LongSharesRepository).CalculateSharesSoldOrTransfered(sharesSold, transferedOut);
            // Assert
            Assert.Equal(expected, actual);
        }

        [Theory]
        [InlineData("ESPP", 10.0, "10", null, null, "OP10PP10")]
        [InlineData("OptionExercise", null, null, "oe", null, "oe")]
        [InlineData("RSRelease", null, null, null, "rs", "rs")]
        public void CalculateLotSourceIdValidInput(string source, double? pp, string op, string grantNum, string awardNum, string expected)
        {
            // Arrange
            // Act
            string actual = ((LongSharesRepository)LongSharesRepository).GetLotSourceId(source, (decimal?)pp, op, grantNum, awardNum);

            // Assert
            Assert.Equal(expected, actual);
        }

        [Theory]
        [InlineData(null, 10.0, "10", "invalid", "invalid", null)]
        [InlineData("ESPP", null, "10", null, null, null)]
        [InlineData("ESPP", 10.0, null, null, null, null)]
        [InlineData("OptionExercise", null, null, null, null, null)]
        [InlineData("RSRelease", null, null, null, null, null)]
        public void CalculateLotSourceIdInvalidInput(string source, double? pp, string op, string grantNum, string awardNum, string expected)
        {
            // Arrange
            // Act
            string actual = ((LongSharesRepository)LongSharesRepository).GetLotSourceId(source, (decimal?)pp, op, grantNum, awardNum);

            // Assert
            Assert.Equal(expected, actual);
        }

        [Theory]
        [InlineData(0, 1000, true, 10, 0, 0, 100)]          // Tier 1 per shares (10 shares * $10 = $100)
        [InlineData(0, 1000, false, 0, 500, 0, 500)]        // Tier 2 per sale ($500 * 1 = $500)
        [InlineData(0, 1000, true, 1000, 0, 0, 100)]        // Tier 3 per shares (1000 shares * $0.1 = $100)
        [InlineData(0, 100, true, 500, 0, 0, 100)]          // Max fees reached (500 shares * $1 = $500 but max is $100)
        [InlineData(100, 100000, true, 1, 0, 0, 100)]       // Min fees (1 share * 10 = $10 but min is $100)
        [InlineData(0, 10000, false, 0, 1000, 1000, 1100)]  // Per trans fees ($1000 * 0.1 + $1000 = $1100)
        public void CalculateFeesAndCommissionsWithThreeTiers(
            decimal min, decimal max,
            bool commissionsPerNumOfShares,
            decimal totalShares,
            decimal grossSaleAmount,
            decimal totalFeesPerTransaction,
            decimal expected)
        {
            // Arrange
            var tiers = new List<BrokerFeeTier>()
            {
                new BrokerFeeTier{ tierlbound = 1, cost = 10},
                new BrokerFeeTier{ tierlbound = 100, cost = 1},
                new BrokerFeeTier{ tierlbound = 1000, cost = .1m}
            };

            // Act
            decimal actual = ((LongSharesRepository)LongSharesRepository).CalculateFeesAndCommissions(
                min, max, tiers, commissionsPerNumOfShares, totalShares, grossSaleAmount, totalFeesPerTransaction);

            // Assert
            Assert.Equal(expected, actual);
        }

        [Fact]
        public void CategorizeLSTransactionShares()
        {
            // Arrange
            var saleType = LongSharesEnumTranslator.TranslateLSTransactionType(LSTransactionType.Sale);
            var transInType = LongSharesEnumTranslator.TranslateLSTransactionType(LSTransactionType.TransferIntoPartnerAccount);
            var transOutType = LongSharesEnumTranslator.TranslateLSTransactionType(LSTransactionType.TransferOutOfPartnerAccount);
            var completedStatus = LongSharesEnumTranslator.TranslateLSTransactionStatus(LSTransactionStatus.Completed);
            var cancelledStatus = LongSharesEnumTranslator.TranslateLSTransactionStatus(LSTransactionStatus.Cancelled);
            var pendingStatus = LongSharesEnumTranslator.TranslateLSTransactionStatus(LSTransactionStatus.Pending);

            var completedSaleTrx = new LotTransaction
            {
                type = saleType,
                status = completedStatus,
                sharesRequested = 100,
                sharesFilled = 50
            };

            var cancelledSaleTrx = new LotTransaction
            {
                type = saleType,
                status = cancelledStatus,
                sharesRequested = 100,
                sharesFilled = 10
            };

            var pendingSaleTrx = new LotTransaction
            {
                type = saleType,
                status = pendingStatus,
                sharesRequested = 100,
                sharesFilled = 0
            };

            var transInTrx = new LotTransaction
            {
                type = transInType,
                status = completedStatus,
                sharesRequested = 200,
                sharesFilled = 200
            };

            var transOutTrx = new LotTransaction
            {
                type = transOutType,
                status = completedStatus,
                sharesRequested = 10,
                sharesFilled = 10
            };

            var lotTrx = new List<LotTransaction>
            {
                completedSaleTrx,
                cancelledSaleTrx,
                pendingSaleTrx,
                transInTrx,
                transOutTrx
            };
            
            // Act
            var actual = ((LongSharesRepository)LongSharesRepository).CategorizeLSTransactionShares(lotTrx);

            // Assert
            Assert.Equal(50, actual.Sold);
            Assert.Equal(100, actual.PendingSale);
            Assert.Equal(200, actual.TransferedIntoPartner);
            Assert.Equal(10, actual.TransferedOutPartner);
        }

        [Fact(Skip = "Dev Only")]
        public void GetTrxProjector()
        {
            var lots = LongSharesRepository.GetLongSharesForEquityHolder(152943, 2, 3782161);
            Assert.NotEmpty(lots);
        }

        [Fact(Skip = "Dev Only")]
        public void UpdateLots()
        {
            //UpdateLots(int companyId, int userId, Lot bo)
            Lot l = new Lot
            {
                LotId = 1000054,
                UpdateType = LongSharesEnumTranslator.TranslateLSTransactionType(LSTransactionType.TransferOutOfPartnerAccount),
                NumberOfShares = 10000000
            };
            int i = LongSharesRepository.UpdateLots(152943, 2, l);
            Assert.True(i > 0);
        }

        [Fact(Skip = "Dev Only")]
        public void GetEquityHolderLongshares()
        {
            var lots = LongSharesRepository.GetEquityHolderLongshares(3782161);
            Assert.NotEmpty(lots);
            bool hasSoldLots = lots.Any(l => l.SharesSold > 0);
            Assert.True(hasSoldLots);
        }

        [Fact]
        public void CheckOrderAndUpdateSaleStatusTest()
        {
            LongSharesRepository.CheckOrderAndUpdateSaleStatus();
        }

        [Fact]
        public void LotSaleOrdersSplitDayAndCancelExpiredTest()
        {
            LongSharesRepository.LotSaleOrdersSplitDayAndCancelExpired();
        }
    }
}
