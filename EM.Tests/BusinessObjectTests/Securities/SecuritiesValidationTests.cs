using System;
using System.Collections.Generic;
using System.Linq;
using EM.BusinessLogic.Features;
using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Plans.Enums;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Securities.Enums;
using NSubstitute;
using Xunit;

namespace EM.Tests.BusinessObjectTests.Securities
{
    public class SecuritiesValidationTests : BaseTest
    {

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "UnitTest")]
        public void ValidateSecurityPassTest()
        {
            // setup
            var security = new Security();
            security.Id = 5;
            security.SecurityType = SecurityType.ConvertibleDebt;
            security.ConversionSecurityId = 5;
            security.PrinicipalSum = 4m;
            security.InterestRate = 4m;
            security.TermMonths = 4;
            security.OriginalPrice = 100;
            security.GeneralBasis = GeneralBasis.Average;
            security.TickerSymbol = "TEST";

            var share = new AuthorizedShares();
            share.AuthorizationDate = DateTime.MaxValue;
            share.SecurityId = 5;
            share.Shares = 2;
            security.AuthorizedShares.Add(share);

            // test
            var validation = security.Validate(CompanyRepository);

            // assert
            Assert.True(validation.IsValid);
            Assert.Equal(0, validation.Errors.Count);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "UnitTest")]
        public void ValidateSecurityFailTest()
        {
            // setup
            var security = new Security();
            security.Id = 0;
            security.SecurityType = SecurityType.ConvertibleDebt;

            var share = new AuthorizedShares();
            share.SecurityId = 0;
            security.AuthorizedShares.Add(share);

            // test
            var validation = security.Validate(CompanyRepository);

            // assert
            Assert.False(validation.IsValid);
            Assert.Equal(9, validation.Errors.Count);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void ValidateBlackoutPeriodPassTest()
        {
            var period = new BlackoutPeriod();
            var methods = new List<BlackoutTransactionType>();
            methods.Add(BlackoutTransactionType.CashCheck);
            period.Id = 5;
            period.BlackoutStart = DateTime.MaxValue;
            period.BlackoutEnd = DateTime.MaxValue;
            period.Name = "Test";
            period.BlackoutAssignment = new BlackoutAssignment();
            period.BlackoutMethods = methods;
            var validation = period.Validate(null, -1);

            Assert.True(validation.IsValid);
            Assert.Equal(0, validation.Errors.Count);
        }

        [Theory]
        [Trait("TestCategory", "UnitTest")]
        [InlineData(true, true)]
        [InlineData(false, false)]
        public void ValidateBlackoutPeriodLongShares(bool lsFeatureEnabled, bool expectedValid)
        {
            int companyid = 10;
            var period = new BlackoutPeriod();
            var methods = new List<BlackoutTransactionType> { BlackoutTransactionType.LongShares };
            period.Id = 5;
            period.BlackoutStart = DateTime.MaxValue;
            period.BlackoutEnd = DateTime.MaxValue;
            period.Name = "Test";
            period.BlackoutAssignment = new BlackoutAssignment();
            period.BlackoutMethods = methods;

            var featureEnabledResult = new IsFeatureEnabledResult(
                new Feature { }, lsFeatureEnabled, true, new List<int>() { 1, 2, 3 });

            var featureRepoSub = Substitute.For<IFeatureRepository>();
            featureRepoSub.IsFeatureEnabled(FeatureCode.LongShares, companyid)
                .Returns(featureEnabledResult);
            var validation = period.Validate(featureRepoSub, companyid);

            featureRepoSub.Received(1).IsFeatureEnabled(FeatureCode.LongShares, companyid);
            Assert.Equal(expectedValid, validation.IsValid);
            Assert.Equal(expectedValid, !validation.Errors.Any());
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "UnitTest")]
        public void ValidateBlackoutPeriodFailTest()
        {
            var period = new BlackoutPeriod();
            period.Id = 0;
            var validation = period.Validate(null, -1);

            Assert.False(validation.IsValid);
            Assert.Equal(5, validation.Errors.Count);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void ValidateStockSplitPassTest()
        {
            var split = new StockSplit();
            split.SplitRecordDate = DateTime.MaxValue;
            split.DeclarationDate = DateTime.MaxValue;
            split.PayableDate = DateTime.MaxValue;
            split.ExDate = DateTime.MaxValue;
            split.FractionalShareRounding = RoundingRule.Down;
            split.StockPriceRounding = RoundingRule.Down;
            split.ConversionFactorPostSplit = 2m;
            split.ConversionFactorPreSplit = 1m;

            var validation = split.Validate();

            Assert.True(validation.IsValid);
            Assert.Equal(0, validation.Errors.Count);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void ValidateStockSplitFailTest()
        {
            var split = new StockSplit();
            split.ConversionFactorPostSplit = 1m;
            split.ConversionFactorPreSplit = 1m;

            var validation = split.Validate();
            Assert.False(validation.IsValid);
            Assert.Equal(5, validation.Errors.Count);
        }

        [Trait("TestCategory", "UnitTest")]
        [Theory]
        [InlineData(true, LiquidationRightsPreference.FixedMultiple, null, true)]
        [InlineData(true, LiquidationRightsPreference.FixedPricePerShare, 1, true)]
        [InlineData(true, LiquidationRightsPreference.PreferenceVariesOverTime, null, true)]
        [InlineData(false, LiquidationRightsPreference.FixedMultiple, 1, false)]
        [InlineData(false, LiquidationRightsPreference.FixedPricePerShare, 1, false)]
        [InlineData(false, LiquidationRightsPreference.PreferenceVariesOverTime, 1, false)]
        [InlineData(true, LiquidationRightsPreference.FixedMultiple, 1, false)]
        [InlineData(true, LiquidationRightsPreference.FixedPricePerShare, null, false)]
        [InlineData(true, LiquidationRightsPreference.PreferenceVariesOverTime, 1, false)]
        public void ValidateSecurityLiquidationPrefPricePerShare(bool liquidationPreference, LiquidationRightsPreference preference, int? price, bool isValid)
        {
            var security = new Security();
            security.OriginalPrice = 1;
            security.SecurityName = Guid.NewGuid().ToString();
            security.LiquidationPrefPricePerShare = price;
            security.LiquidationPreference = liquidationPreference;
            security.LiquidationRightsPreference = preference;

            if (preference != LiquidationRightsPreference.FixedPricePerShare)
            {
                security.LiquidationRightsSchedules.Add(new SecuritySchedule()
                {
                    ScheduleType = SecurtiyScheduleType.Liquidation,
                    StartDate = DateTime.Now,
                    Value = 1,
                });
            }

            var CompanyRepository = NSubstitute.Substitute.For<ICompanyRepository>();
            CompanyRepository.IsMulticurrencyEnabled(Arg.Any<int>()).ReturnsForAnyArgs(false);

            var result = security.Validate(CompanyRepository);
            Assert.Equal(isValid, result.IsValid);
        }
    }
}

