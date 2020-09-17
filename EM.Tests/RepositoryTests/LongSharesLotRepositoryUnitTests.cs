using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.BusinessLogic.Features;
using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Taxes.Enums;
using EM.Entities;
using EM.Entities.Repositories;
using NSubstitute;
using NSubstitute.Extensions;
using Xunit;

namespace EM.Tests.RepositoryTests
{
    public class LongSharesLotRepositoryUnitTests
    {
        [Theory]
        [InlineData(TaxPaymentMethod.WithholdToCover, 100, 80, 10, 30)]
        [InlineData(TaxPaymentMethod.CashCheck, 100, 80, 10, 110)]
        [InlineData(TaxPaymentMethod.FromAccount, 100, 80, 10, 110)]
        [InlineData(TaxPaymentMethod.Loan, 100, 80, 10, 110)]
        [InlineData(TaxPaymentMethod.StockSwap, 100, 80, 10, 110)]
        [InlineData(TaxPaymentMethod.Undefined, 100, 80, 10, 110)]
        [Trait("TestCategory", "UnitTest")]
        public void RecalculateLotSharesForRSEvent(TaxPaymentMethod taxPm, decimal sharesReleased, decimal sharesWithheld, decimal deuShares, decimal expectedNewLotShares)
        {
            int companyId = 1;
            int rsEventId = 1;

            var rsLotData = new RsLotRecalcData
            {
                Lot = new Entities.LongShares.EMS_LONG_SHARES_LOT(),
                RsEventSharesTaxed = sharesReleased,
                RsEventSharesWithheldForTax = sharesWithheld,
                DeuShares = deuShares,
                TaxPaymentMethod = taxPm
            };

            var dbSub = Substitute.For<IOracleContext>();
            dbSub.SaveChanges().Returns(1);
            var feaSub = Substitute.For<IFeatureRepository>();
            feaSub.IsFeatureEnabled(FeatureCode.LongShares, companyId)
                .Returns(new IsFeatureEnabledResult(new Feature(), true, true, new List<int>()));

            var uut = Substitute.ForPartsOf<LongSharesLotRepository>(dbSub, feaSub, null, null);
            uut.When(x => x.GetRsLotInformation(Arg.Any<decimal>())).DoNotCallBase();
            uut.GetRsLotInformation(rsEventId).Returns(rsLotData);

            var result = uut.RecalculateLotSharesForRSEvent(rsEventId, companyId);

            Assert.True(result.Successful);
            Assert.Equal(1, result.RecordsChanged);
            Assert.Empty(result.Messages);
            Assert.Empty(result.Errors);
            Assert.Empty(result.Warnings);

            feaSub.Received(1).IsFeatureEnabled(FeatureCode.LongShares, companyId);
            uut.Received(1).GetRsLotInformation(rsEventId);
            dbSub.Received(1).SaveChanges();

            Assert.Equal(expectedNewLotShares, rsLotData.Lot.NUMBEROFSHARES);
        }

        [Theory]
        [InlineData(TaxPaymentMethod.FromSaleProceeds)]
        [InlineData(TaxPaymentMethod.SellAll)]
        [InlineData(TaxPaymentMethod.SellToCover)]
        [Trait("TestCategory", "UnitTest")]
        public void RecalculateLotSharesForRSEvent_PROCEEDSSTC(TaxPaymentMethod taxPm)
        {
            int companyId = 1;
            int rsEventId = 1;

            var rsLotData = new RsLotRecalcData
            {
                Lot = new Entities.LongShares.EMS_LONG_SHARES_LOT(),
                RsEventSharesTaxed = 100,
                RsEventSharesWithheldForTax = 10,
                DeuShares = 10,
                TaxPaymentMethod = taxPm
            };

            var dbSub = Substitute.For<IOracleContext>();
            dbSub.SaveChanges().Returns(1);
            var feaSub = Substitute.For<IFeatureRepository>();
            feaSub.IsFeatureEnabled(FeatureCode.LongShares, companyId)
                .Returns(new IsFeatureEnabledResult(new Feature(), true, true, new List<int>()));

            var uut = Substitute.ForPartsOf<LongSharesLotRepository>(dbSub, feaSub, null, null);
            uut.When(x => x.GetRsLotInformation(Arg.Any<decimal>())).DoNotCallBase();
            uut.GetRsLotInformation(rsEventId).Returns(rsLotData);

            var result = uut.RecalculateLotSharesForRSEvent(rsEventId, companyId);

            Assert.True(result.Successful);
            Assert.Equal(0, result.RecordsChanged);
            Assert.Empty(result.Messages);
            Assert.Empty(result.Errors);
            Assert.Equal(1, result.Warnings.Count);

            feaSub.Received(1).IsFeatureEnabled(FeatureCode.LongShares, companyId);
            uut.Received(1).GetRsLotInformation(rsEventId);
            dbSub.Received(0).SaveChanges();
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void RecalculateLotSharesForRSEvent_NoLsFeature()
        {
            int companyId = 1;
            int rsEventId = 1;
            decimal rsSharesReleased = 100;
            decimal rsSharesTaxed = 20;

            var rsLotData = new RsLotRecalcData
            {
                Lot = new Entities.LongShares.EMS_LONG_SHARES_LOT(),
                RsEventSharesTaxed = rsSharesReleased,
                RsEventSharesWithheldForTax = rsSharesTaxed
            };

            var dbSub = Substitute.For<IOracleContext>();
            dbSub.SaveChanges().Returns(1);
            var feaSub = Substitute.For<IFeatureRepository>();
            feaSub.IsFeatureEnabled(FeatureCode.LongShares, companyId)
                .Returns(new IsFeatureEnabledResult(new Feature(), false, true, new List<int>()));

            var uut = Substitute.ForPartsOf<LongSharesLotRepository>(dbSub, feaSub, null, null);
            uut.When(x => x.GetRsLotInformation(Arg.Any<decimal>())).DoNotCallBase();
            uut.GetRsLotInformation(rsEventId).Returns(rsLotData);

            var result = uut.RecalculateLotSharesForRSEvent(rsEventId, companyId);

            Assert.True(result.Successful);
            Assert.Equal(0, result.RecordsChanged);
            Assert.Empty(result.Messages);
            Assert.Empty(result.Errors);
            Assert.Single(result.Warnings);

            feaSub.Received(1).IsFeatureEnabled(FeatureCode.LongShares, companyId);
            uut.Received(0).GetRsLotInformation(rsEventId);
            dbSub.Received(0).SaveChanges();
            // value did not change
            Assert.Null(rsLotData.Lot.NUMBEROFSHARES);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void RecalculateLotSharesForRSEvent_NoLot()
        {
            int companyId = 1;
            int rsEventId = 1;
            RsLotRecalcData nullRsLotRecalcData = null;

            var dbSub = Substitute.For<IOracleContext>();
            dbSub.SaveChanges().Returns(1);
            var feaSub = Substitute.For<IFeatureRepository>();
            feaSub.IsFeatureEnabled(FeatureCode.LongShares, companyId)
                .Returns(new IsFeatureEnabledResult(new Feature(), true, true, new List<int>()));

            var uut = Substitute.ForPartsOf<LongSharesLotRepository>(dbSub, feaSub, null, null);
            uut.When(x => x.GetRsLotInformation(Arg.Any<decimal>())).DoNotCallBase();
            uut.GetRsLotInformation(rsEventId).Returns(nullRsLotRecalcData);

            var result = uut.RecalculateLotSharesForRSEvent(rsEventId, companyId);

            Assert.True(result.Successful);
            Assert.Equal(0, result.RecordsChanged);
            Assert.Empty(result.Messages);
            Assert.Empty(result.Errors);
            Assert.Single(result.Warnings);

            feaSub.Received(1).IsFeatureEnabled(FeatureCode.LongShares, companyId);
            uut.Received(1).GetRsLotInformation(rsEventId);
            dbSub.Received(0).SaveChanges();
        }
    }
}
