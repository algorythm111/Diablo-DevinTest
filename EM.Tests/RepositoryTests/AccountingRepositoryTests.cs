using System;
using System.Collections.Generic;
using Xunit;
using EM.Entities.Accounting;
using EM.Entities.Plans;
using EM.Entities.Securities;
using EM.BusinessLogic.Accounting.ValuationAssumptions;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Enums;
using EM.BusinessLogic.Interfaces.Results;
using EM.Utilities.Extensions;
using System.Linq;
using EM.BusinessLogic.Accounting.Enums;
using EM.BusinessLogic.Accounting.PerformanceFactors;
using EM.BusinessLogic.Taxes;
using EM.Entities.Helpers;

namespace EM.Tests.RepositoryTests
{
    public class AccountingRepositoryTests : BaseTest
    {
        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetForfeiturePercetagesListTest()
        {
            var companyId = 153774; // ABCC
            var forfeiturePercentagesList = AccountingRepository.GetForfeiturePercetagesList(companyId);
            Assert.Equal(2, forfeiturePercentagesList.Count);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetForfeiturePercentageTest()
        {
            var forfeitureExpId = 1214683;
            var companyId = 106371; // ABCC
            var forfeiturePercentage = AccountingRepository.GetForfeiturePercentage(companyId, forfeitureExpId);
            Assert.Equal(0, forfeiturePercentage.ForfeitureExperiencePercentage);
            Assert.Equal(0, forfeiturePercentage.StatisticalForfeitureExperiencePercentage);
            Assert.Equal(0, forfeiturePercentage.VestingPeriod);
            Assert.Equal("Jeff-Imp", forfeiturePercentage.ExperienceGroup);
            Assert.Equal(DateTime.Parse("12/10/2015"), forfeiturePercentage.AsOfDate);
            Assert.Equal(AwardType.ALL, forfeiturePercentage.AwardType);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void ExpectedLivesListTest()
        {
            // This will break if data changes.
            var companyId = 153774; // QA Diablo unit test only 
            var expectedLivesList = AccountingRepository.GetExpectedLivesList(companyId);
            Assert.Equal(4, expectedLivesList.Count);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetExpectedLifeTest()
        {
            var companyId = 153774;
            var expectedLifeId = 84725;
            var expectedLife = AccountingRepository.GetExpectedLife(companyId, expectedLifeId);
            Assert.Equal(expectedLifeId, expectedLife.Id);
            Assert.Equal(1, expectedLife.VestingYears);
            Assert.Equal(DateTime.Parse("09/01/2016"), expectedLife.AsOfDate);
            Assert.Equal(2, expectedLife.ExpectedLife);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetDividendRatesTest()
        {
            var securityId = 67759;
            var dividendRates = AccountingRepository.GetDividendRates(securityId);
            Assert.Equal(2, dividendRates.Count);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetVolatilityRatesListTest()
        {
            var companyId = 153774;
            var volatilityRateList = AccountingRepository.GetVolatilityRatesList(companyId);
            Assert.Equal(2, volatilityRateList.Count);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetVolatilityRateTest()
        {
            var companyId = 106371;
            var asOfDate = new DateTime(2015, 12, 11);
            var volatilityRate = AccountingRepository.GetVolatilityRate(companyId, asOfDate);
            Assert.Equal(8798, volatilityRate.SecurityId);
            Assert.False(volatilityRate.AllExpectedTerms);
            Assert.Equal(6.1.ToDecimal(), volatilityRate.ExpectedTerm);
            Assert.Equal(48.5.ToDecimal(), volatilityRate.Rate);
            Assert.Null(volatilityRate.StatisticalVolatilityRate);
        }
        
        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetPeerGroupVolatilitiesListTest()
        {
            var companyId = 153774;
            var peerGroupVolatilies = AccountingRepository.GetPeerGroupVolatilitiesList(companyId);
            Assert.Equal(2, peerGroupVolatilies.Count);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetPeerGroupVolatilityTest()
        {
            var companyId = 153774;
            var peerGroupVolatilityId = 51789;
            var beginDate = new DateTime(2014, 9, 1);
            var endDate = new DateTime(2016, 9, 1);
            var volatilityRate = AccountingRepository.GetPeerGroupVolatility(companyId, peerGroupVolatilityId);
            Assert.Equal(51789, volatilityRate.Id);
            Assert.Equal(beginDate, volatilityRate.CalculationStartDate);
            Assert.Equal(endDate, volatilityRate.CalculationEndDate);
            Assert.Equal(2.0M, volatilityRate.DurationYears);
            Assert.Equal(VolatilityCalculationFrequency.Daily, volatilityRate.Frequency);
            Assert.Equal(23.28222M, Math.Round(volatilityRate.WeightedAverageVolatility, 5));
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetEvfPerformanceFactorsListTest()
        {
            var companyId = 153774;
            var EVFPerformanceFactorsList = AccountingRepository.GetEvfPerformanceFactorsList(companyId, 100, 1);
            Assert.Equal(2, EVFPerformanceFactorsList.Count);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetEvfPerformanceFactorTest()
        {
            var companyId = 106371;
            var EVFId = 9871;
            var grantDate = new DateTime(2010, 1, 1);
            var asOfDate = new DateTime(2010, 1, 1);
            var EVFPerformanceFactor = AccountingRepository.GetEvfPerformanceFactor(companyId, EVFId);
            Assert.Equal(EVFId, EVFPerformanceFactor.Id);
            Assert.Equal(AwardType.PSU, EVFPerformanceFactor.AwardType);
            Assert.Equal(grantDate, EVFPerformanceFactor.GrantDate);
            Assert.Equal(asOfDate, EVFPerformanceFactor.AsOfDate);
            Assert.Equal("55082200000026", EVFPerformanceFactor.AwardNumber);
            Assert.Equal(75, EVFPerformanceFactor.ExpectedVestFactor);
            Assert.Equal(0, EVFPerformanceFactor.Plan);
            Assert.Equal(0, EVFPerformanceFactor.GrantPackageCodeId);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetExpectedPerformanceFactorsListTest()
        {
            var companyId = 153774;
            var expectedPerfFactorsList = AccountingRepository.GetExpectedPerformanceFactorsList(companyId, 100, 1);
            Assert.Single(expectedPerfFactorsList);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetExpectedPerformanceFactorTest()
        {
            var companyId = 153774;
            var performanceFactorId = 70526;
            var grantDate = new DateTime(2016, 1, 1);
            var asOfDate  = new DateTime(2016, 1, 1);
            var expectedPerFactor = AccountingRepository.GetExpectedPerformanceFactor(companyId, performanceFactorId);
            Assert.Equal(70526, expectedPerFactor.Id);
            Assert.Equal(AwardType.PNQ, expectedPerFactor.AwardType);
            Assert.Equal(grantDate, expectedPerFactor.GrantDate);
            Assert.Equal(asOfDate, expectedPerFactor.AsOfDate);
            Assert.Equal(12, expectedPerFactor.PerformanceFactor);
            Assert.Equal(75252, expectedPerFactor.Plan);
            Assert.Equal(924261, expectedPerFactor.GrantPackageCodeId);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetExpectedPerformanceFlagsListTest()
        {
            var companyId = 106371;
            var performanceFlags = AccountingRepository.GetExpectedPerformanceFlagsList(companyId);
            Assert.Single(performanceFlags);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetExpectedPerformanceFlagTest()
        {
            var translator = new AccountingEnumTranslator();
            var companyId = 106371;
            var performanceFlagId = 35178;
            var grantDate = new DateTime(2010, 12, 23);
            var asOfDate = new DateTime(2010, 12, 23);
            var performanceFlag = AccountingRepository.GetExpectedPerformanceFlag(companyId, performanceFlagId);
            Assert.Equal(35178, performanceFlag.Id);
            Assert.Null(performanceFlag.AwardNumber);
            Assert.Equal(72442, performanceFlag.PlanId);
            Assert.Equal("P", translator.TranslatePerformanceFlagType(performanceFlag.Flag));
            Assert.Equal(asOfDate, performanceFlag.AsOfDate);
            Assert.Equal(grantDate, performanceFlag.GrantDate);

        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void CreateForfeiturePercentageTest()
        {
            var companyId = 106371;
            var percentage = new ForfeiturePercentage();
            percentage.CompanyId = companyId;
            percentage.VestingPeriod= 2;
            percentage.VestingPeriod = 3;
            percentage.AwardType = AwardType.PNQ;
            percentage.AsOfDate = new DateTime(2099, 1, 1);
            percentage.ForfeitureExperiencePercentage = Decimal.Parse("2.5");
            percentage.ExperienceGroup = "Employee";
            ISaveResult result = null;
            try
            {
                result = AccountingRepository.SaveForfeiturePercentage(percentage, true);
                Assert.True(result.Successful);
                Assert.Equal(1, result.RecordsChanged);
                var newlyCreatedId = result.CreatedIds[0];
                Assert.True(newlyCreatedId > 0);
                var newPercentage = AccountingRepository.GetForfeiturePercentage(companyId, newlyCreatedId);
                Assert.Equal(percentage.AsOfDate, newPercentage.AsOfDate);
                Assert.Equal(percentage.VestingPeriod, newPercentage.VestingPeriod);
                Assert.Equal(percentage.ForfeitureExperiencePercentage, newPercentage.ForfeitureExperiencePercentage);
                Assert.Equal(percentage.ExperienceGroup, newPercentage.ExperienceGroup);
                // saving a duplicate should not succeed.
                var result2 = AccountingRepository.SaveForfeiturePercentage(percentage, true);
                Assert.False(result2.Successful);
                Assert.Equal("Couldn't save record: The record you are trying to save already exists. You may only edit the existing record", result2.Errors[0]);
            }
            finally
            {
                if (result != null)
                {
                    AccountingRepository.DeleteForfeiturePercentage(result.CreatedIds[0], companyId);
                }
            }

        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void DeleteForfeiturePercentageTest()
        {
            var companyId = 106371;
            var percentage = new ForfeiturePercentage();
            percentage.CompanyId = companyId;
            percentage.VestingPeriod = 2;
            percentage.AwardType = AwardType.RSP;
            percentage.AsOfDate = new DateTime(2099, 1, 1);
            percentage.ForfeitureExperiencePercentage = Decimal.Parse("2.5");
            percentage.ExperienceGroup = "Employee";
            var result = AccountingRepository.SaveForfeiturePercentage(percentage, true);
            var deletedresult = AccountingRepository.DeleteForfeiturePercentage(result.CreatedIds[0], companyId);
            Assert.Equal(1, deletedresult.RecordsChanged);
            var returnedPercentage = AccountingRepository.GetForfeiturePercentage(companyId, result.CreatedIds[0]);
            Assert.Null(returnedPercentage);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void UpdateForfeiturePercentage()
        {
            var companyId = 106371;
            var percentage = new ForfeiturePercentage();
            percentage.CompanyId = companyId;
            percentage.VestingPeriod = 2;
            percentage.AwardType = AwardType.RSP;
            percentage.AsOfDate = new DateTime(2099, 1, 1);
            percentage.ForfeitureExperiencePercentage = Decimal.Parse("2.5");
            percentage.ExperienceGroup = "Employee";
            ISaveResult result = null;
            try
            {
                result = AccountingRepository.SaveForfeiturePercentage(percentage, true);
                percentage.AwardType = AwardType.RSU;
                percentage.Id = result.CreatedIds[0];
                AccountingRepository.SaveForfeiturePercentage(percentage, false);
                var updatedPercentage = AccountingRepository.GetForfeiturePercentage(companyId, result.CreatedIds[0]);
                Assert.Equal(AwardType.RSU, updatedPercentage.AwardType);
            }
            finally
            {
                AccountingRepository.DeleteForfeiturePercentage(result.CreatedIds[0], companyId);
            }

        }

        public void CalculateStatisticalForfeiturePercentageTest()
        {
            var companyId = 106371;
            var percentage = new ForfeiturePercentage();
            var calculationBeginDate = new DateTime(2015, 1, 1);
            percentage.VestingPeriod = 0;
            percentage.AwardType = AwardType.ALL;
            percentage.AsOfDate = new DateTime(2015, 12, 23);
            percentage.ForfeitureExperiencePercentage = Decimal.Parse("1.5");
            percentage.ExperienceGroup = "Employee";
            var statPercent = AccountingRepository.CalculateStatisticalForfeitureExperiencePercentage(percentage,
                calculationBeginDate, companyId);

        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void SaveExpectedLifeTest()
        {
            var companyId = 106371;
            var asOfDate = new DateTime(2099, 1, 1);
            var expectedLife = new PricingTermExpectedLife();
            expectedLife.CompanyId = companyId;
            expectedLife.ExperienceGroup = "Hank Aaron";
            expectedLife.VestingYears = 4;
            expectedLife.AsOfDate = new DateTime(2099, 1, 1);
            expectedLife.ExpectedLife = 3;
            var vestingSchedule = new ExpectedLifeVestingSchedule();
            vestingSchedule.AsOfDate = asOfDate;
            vestingSchedule.ExpectedLife = 3;
            vestingSchedule.VestingYears = 5;
            ISaveResult result = null;
            try
            {
                 result = AccountingRepository.SavePricingTermExpectedLife(expectedLife, 0);
                Assert.Equal(1, result.RecordsChanged);
                var savedExpectedLife = AccountingRepository.GetExpectedLife(companyId, result.CreatedIds[0]); // there should be only 1 idCreated
                Assert.Equal(asOfDate, savedExpectedLife.AsOfDate);
                Assert.Equal(3, expectedLife.ExpectedLife);
                Assert.Equal(4, expectedLife.VestingYears);
                Assert.Equal("Hank Aaron", expectedLife.ExperienceGroup);
            }
            finally
            {
                AccountingRepository.DeletePricingTermExpectedLife(result.CreatedIds[0]);
            }
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void DeleteExpectedLifeTest()
        {
            var companyId = 106371;
            var asOfDate = new DateTime(2099, 1, 1);
            var expectedLife = new PricingTermExpectedLife();
            expectedLife.CompanyId = companyId;
            expectedLife.ExperienceGroup = "Hank Aaron";
            expectedLife.VestingYears = 4;
            expectedLife.AsOfDate = new DateTime(2099, 1, 1);
            expectedLife.ExpectedLife = 3;
            var vestingSchedule = new ExpectedLifeVestingSchedule();
            vestingSchedule.AsOfDate = asOfDate;
            vestingSchedule.ExpectedLife = 3;
            vestingSchedule.VestingYears = 5;
            ISaveResult result = null;
            result = AccountingRepository.SavePricingTermExpectedLife(expectedLife, 0);
            AccountingRepository.DeletePricingTermExpectedLife(result.CreatedIds[0]);
            var newExpectedLife = AccountingRepository.GetExpectedLife(companyId, result.CreatedIds[0]);
            Assert.Null(newExpectedLife);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void CreateDividendRateTest()
        {
            var securityId = 8800;
            var asOfDate = new DateTime(2099, 1, 1);
            var dividend = new DividendRate();
            ISaveResult result = null;
            try
            {
                dividend.AsOfDate = asOfDate;
                dividend.Rate = 1.5M;
                dividend.SecurityId = securityId;
                result = AccountingRepository.SaveDividendRate(dividend, true);
                Assert.Equal(1, result.RecordsChanged);
            }
            finally
            {
                AccountingRepository.DeleteDividendRate(securityId, asOfDate, "F");
            }
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void UpdateDividendTest()
        {
            var securityId = 8800;
            var asOfDate = new DateTime(2099, 1, 1);
            var dividend = new DividendRate();
            ISaveResult result = null;
            try
            {
                dividend.AsOfDate = asOfDate;
                dividend.SecurityId = securityId;
                dividend.Rate = 1.5M;
                result = AccountingRepository.SaveDividendRate(dividend, true);
                dividend.Rate = 2.5M;
                AccountingRepository.SaveDividendRate(dividend, false);
                //var updatedDividend = AccountingRepository.GetDividendRate(securityId, asOfDate);
                //Assert.Equal(2.5M, updatedDividend.Rate);
            }
            finally
            {
                AccountingRepository.DeleteDividendRate(securityId, asOfDate, "F");
            }
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void DeleteDividendTest()
        {
            var securityId = 8800;
            var asOfDate = new DateTime(2099, 1, 1);
            var dividend = new DividendRate();
            ISaveResult result = null;
            dividend.AsOfDate = asOfDate;
            dividend.Rate = 1.5M;
            dividend.SecurityId = securityId;
            AccountingRepository.SaveDividendRate(dividend, true);
            result = AccountingRepository.DeleteDividendRate(securityId, asOfDate, "F");
            //var deletedDividend = AccountingRepository.GetDividendRate(securityId, asOfDate);
            //Assert.Equal(1, result.RecordsChanged);
            //Assert.Null(deletedDividend);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void CreateVolatilityRateTest()
        {
            var volatility = new VolatilityRate();
            var asOfDate = new DateTime(2099, 1, 1);
            ISaveResult result = null;
            try
            {
                volatility.SecurityId = 8800;
                volatility.ExpectedTerm = 12.3M;
                volatility.Rate = 22.45M;
                volatility.EffectiveDate = asOfDate;
                result = AccountingRepository.SaveVolatilityRate(volatility, true);
                Assert.Equal(1, result.RecordsChanged);
                Assert.True(result.CreatedIds[0] > 0);
            }
            finally
            {
                if (result != null)
                {
                    AccountingRepository.DeleteVolatilityRate(result.CreatedIds[0]);
                }
            }
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void DeleteVolatilityRateTest()
        {
            var volatility = new VolatilityRate();
            var asOfDate = new DateTime(2099, 1, 1);
            ISaveResult result = null;
            volatility.SecurityId = 8800;
            volatility.ExpectedTerm = 12.3M;
            volatility.Rate = 22.45M;
            volatility.EffectiveDate = asOfDate;
            result = AccountingRepository.SaveVolatilityRate(volatility, true);
            AccountingRepository.DeleteVolatilityRate(result.CreatedIds[0]);
            var deletedEntry = AccountingRepository.GetVolatilityRate(8800, asOfDate);
            Assert.Null(deletedEntry);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetPeerGroupProfileTest()
        {
            var companyId = 153774;
            var profile = AccountingRepository.GetPeerGroupProfile(companyId);
            Assert.Single(profile);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void AddProfileTickerTest()
        {
            
            var companyId = 153774;
            var tickerSymbol = "COH";
            var exchange = "XNYS";
            int? userId = 139135;
            int? peerGroupTickerId = null;
            try
            {
                var result = AccountingRepository.AddProfileTicker(tickerSymbol, exchange, companyId, userId.Value);
                var peerGroupProfile = AccountingRepository.GetPeerGroupProfile(companyId);
                Assert.Contains(peerGroupProfile, x => x.PeerGroupCalcTicker.TickerSymbol == "COH.XNYS");
                peerGroupTickerId =
                    peerGroupProfile.Where(x => x.PeerGroupCalcTicker.TickerSymbol == "COH.XNYS").Select(x => x.Id).FirstOrDefault();
                Assert.NotNull(peerGroupTickerId);
            }
            finally 
            {
                if (peerGroupTickerId != null) AccountingRepository.RemoveTicker(companyId, peerGroupTickerId.Value);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void RemoveTickerTest()
        {
            var companyId = 153774;
            var tickerSymbol = "COH";
            var exchange = "XNYS";
            int? userId = 139135;
            int? peerGroupTickerId = null;
            var result = AccountingRepository.AddProfileTicker(tickerSymbol, exchange, companyId, userId.Value);
            var peerGroupProfile = AccountingRepository.GetPeerGroupProfile(companyId);
            foreach (var profile in peerGroupProfile)
            {
                if (profile.PeerGroupCalcTicker.TickerSymbol == "COH.XNYS")
                {
                    peerGroupTickerId = profile.PeerGroupCalcTicker.PeerGroupTickerId;
                }
            }
            Assert.Equal(2, peerGroupProfile.Count);
            AccountingRepository.RemoveTicker(companyId, peerGroupTickerId.Value);
            var newPeerGroupProfile = AccountingRepository.GetPeerGroupProfile(companyId);
            Assert.Single(newPeerGroupProfile);

        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void SaveExpectedPerformanceFactorTest()
        {
            var companyId = 106371;
            ISaveResult result = null;
            var perfFactor = new ExpectedPerformanceFactor();
            perfFactor.CompanyId = companyId;
            perfFactor.AsOfDate = new DateTime(2099, 1, 1);
            perfFactor.GrantPackageCodeId = 608763;
            perfFactor.AwardType = AwardType.PSU;
            perfFactor.GrantDate = new DateTime(2099, 1, 1);
            perfFactor.PerformanceFactor = 50;
            try
            {
                result = AccountingRepository.SaveExpectedPerformanceFactor(perfFactor);
                Assert.Equal(1, result.RecordsChanged);
            }
            finally
            {
                AccountingRepository.DeleteExpectedPerformanceFactor(result.CreatedIds[0]);
            }
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void DeleteExpectedPerformanceFactorTest()
        {
            var companyId = 106371;
            ISaveResult result = null;
            var perfFactor = new ExpectedPerformanceFactor();
            perfFactor.CompanyId = companyId;
            perfFactor.AsOfDate = new DateTime(2099, 1, 1);
            perfFactor.GrantPackageCodeId = 608763;
            perfFactor.AwardType = AwardType.PSU;
            perfFactor.GrantDate = new DateTime(2099, 1, 1);
            perfFactor.PerformanceFactor = 50;
            result = AccountingRepository.SaveExpectedPerformanceFactor(perfFactor);
            AccountingRepository.DeleteExpectedPerformanceFactor(result.CreatedIds[0]);
            var deletedPerfFactor = AccountingRepository.GetExpectedPerformanceFactor(companyId, result.CreatedIds[0]);
            Assert.Null(deletedPerfFactor);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void SaveExpectedPerformanceFlagTest()
        {
            var companyId = 106371;
            ISaveResult result = null;
            var flag = new PerformanceFlag();
            flag.CompanyId = companyId;
            flag.AsOfDate = new DateTime(2099, 1, 1);
            flag.AwardType = AwardType.PSU;
            flag.GrantDate = new DateTime(2099, 1, 1);
            flag.Flag = PerformanceFlagType.Probable;
            flag.AwardNumber = "800";
            try
            {
                result = AccountingRepository.SavePerformanceFlag(flag);
                Assert.Equal(1, result.RecordsChanged);
            }
            finally
            {
                AccountingRepository.DeletePerformanceFlag(result.CreatedIds[0]);
            }
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void DeleteExpectedPerformanceFlagTest()
        {
            var companyId = 106371;
            ISaveResult result = null;
            var flag = new PerformanceFlag();
            flag.CompanyId = companyId;
            flag.AsOfDate = new DateTime(2099, 1, 1);
            flag.AwardType = AwardType.PSU;
            flag.GrantDate = new DateTime(2099, 1, 1);
            flag.Flag = PerformanceFlagType.Probable;
            flag.AwardNumber = "800";
            result = AccountingRepository.SavePerformanceFlag(flag);
            AccountingRepository.DeletePerformanceFlag(result.CreatedIds[0]);
            var deletedFlag = AccountingRepository.GetExpectedPerformanceFlag(companyId, result.CreatedIds[0]);
            Assert.Null(deletedFlag);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetAccountingSetupTest()
        {
            var companyId = 153774;
            var effectiveDate = new DateTime(2006, 1, 1);
            var method = Pre123RForfeitureMethod.Actual;
            var accountingDetails = AccountingRepository.GetAccountingSetupDetails(companyId);
            Assert.Equal(effectiveDate, accountingDetails.SFAS123REffectiveDate);
            Assert.Equal(method,accountingDetails.Pre123RForfeitureMethod);
            Assert.Equal(TransitionMethod.ProspectiveApplication, accountingDetails.TransitionMethod);
            Assert.True(accountingDetails.PreAdoptionExpenseRecognized);
            Assert.Equal(PreAdoptionExpenseMethod.APB25,accountingDetails.CalculatedValueMethod);
            Assert.Equal(APICPoolCalculationMethod.Alternative, accountingDetails.ApicPoolCalculationMethod);
            Assert.True(accountingDetails.UseTaxBenefitInCalculation);
            Assert.True(accountingDetails.IgnoreCETaxBenefit);
            Assert.Equal(25M, accountingDetails.DefaultPercentage);
            Assert.Equal(35, accountingDetails.DefaultEffectiveTaxRate);
            Assert.True(accountingDetails.UseFIFOForExpenseReversal);
            Assert.False(accountingDetails.UseSalePriceOnExcerciseReporting);
            Assert.True(accountingDetails.UseHyperbolicForfCalc);
            Assert.Equal(ForfeitureMethod.Blank, accountingDetails.ForfeitureMethod);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void SaveAccountingSetupTest()
        {
            var companyId = 106371;
            var effectiveDate = new DateTime(2006, 1, 1);
            //var method = Pre123RForfeitureMethod.Actual;
            var accountingDetails = AccountingRepository.GetAccountingSetupDetails(companyId);
            accountingDetails.TransitionMethod = TransitionMethod.ModifiedProspectiveApplication; // change the Transition Method
            var result = AccountingRepository.SaveAccountingSetup(accountingDetails);
            Assert.Equal(1, result.RecordsChanged);
            var newAccountingDetails = AccountingRepository.GetAccountingSetupDetails(companyId);
            Assert.Equal(TransitionMethod.ModifiedProspectiveApplication, newAccountingDetails.TransitionMethod);
            accountingDetails.TransitionMethod = TransitionMethod.ProspectiveApplication; // change it back
            accountingDetails.ForfeitureMethod = ForfeitureMethod.Blank;
            AccountingRepository.SaveAccountingSetup(accountingDetails);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetFiscalPeriodsTest()
        {
            var companyId = 153774;
            var fiscalPeriods = AccountingRepository.GetFiscalPeriods(companyId);
            Assert.Equal(3, fiscalPeriods.Count);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetFiscalPeriodTest()
        {
            var companyId = 153774;
            var FPId = 523741;
            var startDate = new DateTime(2016, 1, 1);
            var endDate = new DateTime(2016, 1, 31);
            var fiscalPeriod = AccountingRepository.GetFiscalPeriod(companyId, FPId);
            Assert.Equal(startDate, fiscalPeriod.StartDate);
            Assert.Equal(endDate, fiscalPeriod.EndDate);
            Assert.Equal(FiscalPeriodFrequency.Monthly, fiscalPeriod.FiscalPeriodFrequency);
            Assert.Equal("JAN", fiscalPeriod.FiscalPeriodCode);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void CreateFiscalPeriodTest()
        {
            var companyId = 106371;
            var code = "2099-00";
            var fiscalPeriod = new FiscalPeriod();
            fiscalPeriod.StartDate = new DateTime(2099, 12, 1);
            fiscalPeriod.EndDate = new DateTime(2099, 12, 31);
            fiscalPeriod.FiscalPeriodCode = code;
            fiscalPeriod.FiscalPeriodFrequency = FiscalPeriodFrequency.Monthly;
            ISaveResult result = null;
            try
            {
                result = AccountingRepository.SaveFiscalPeriod(fiscalPeriod, companyId, true);
                Assert.Equal(1, result.RecordsChanged);
                Assert.True(result.CreatedIds[0] > 0);
            }
            finally
            {
                AccountingRepository.DeleteFiscalPeriod(result.CreatedIds[0]);
            }
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void SaveFiscalPeriodTest()
        {
            var companyId = 153774;
            var FPId = 523741;
            var startDate = new DateTime(2016, 1, 1);
            var endDate = new DateTime(2016, 1, 31);
            var differentEndDate = new DateTime(2016, 12, 31);
            var fiscalPeriod = AccountingRepository.GetFiscalPeriod(companyId, FPId);
            fiscalPeriod.EndDate = differentEndDate;
            var result = AccountingRepository.SaveFiscalPeriod(fiscalPeriod, companyId, false);
            Assert.Equal(1, result.RecordsChanged);
            var savedFiscalPeriod = AccountingRepository.GetFiscalPeriod(companyId, FPId);
            Assert.Equal(differentEndDate, savedFiscalPeriod.EndDate);
            // Save it back to original because we're using the original date for GetFiscalPeriodTest() and this test.
            fiscalPeriod.EndDate = endDate;
            AccountingRepository.SaveFiscalPeriod(fiscalPeriod, companyId, false);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetTaxEntitiesTest()
        {
            var companyId = 153774;
            var taxEntities = AccountingRepository.GetTaxEntities(companyId);
            Assert.Equal(3, taxEntities.Count);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetTaxEntityTest()
        {
            var companyId = 153774;
            var taxEntityId = 48440;
            var taxEntity = AccountingRepository.GetTaxEntity(companyId, taxEntityId);
            Assert.Equal("CNT", taxEntity.TaxEntityCode);
            Assert.Equal("County", taxEntity.TaxEntityDescription);
            Assert.False(taxEntity.CorporateDefault);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void SaveTaxEntityTest()
        {
            var companyId = 106371;
            var taxEntity = new TaxEntity();
            taxEntity.CorporateDefault = false;
            taxEntity.TaxEntityCode = "XYZ";
            taxEntity.TaxEntityDescription = "Dummy entity";
            taxEntity.LastModUserId = 123456;
            ISaveResult result = null;
            try
            {
                result = AccountingRepository.SaveTaxEntity(taxEntity, companyId, true);
                Assert.Equal(1, result.RecordsChanged);
                Assert.True(result.CreatedIds[0] > 0);
            }
            finally
            {
                AccountingRepository.DeleteTaxEntity(result.CreatedIds[0]);
            }
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void DeleteTaxEntityTest()
        {
            var companyId = 106371;
            var taxEntity = new TaxEntity();
            taxEntity.CorporateDefault = false;
            taxEntity.TaxEntityCode = "XYZ";
            taxEntity.TaxEntityDescription = "Dummy entity";
            taxEntity.LastModUserId = 123456;
            var result = AccountingRepository.SaveTaxEntity(taxEntity, companyId, true);
            AccountingRepository.DeleteTaxEntity(result.CreatedIds[0]);
            var newTaxEntity = AccountingRepository.GetTaxEntity(companyId, result.CreatedIds[0]);
            Assert.Null(newTaxEntity);

        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetPeerGroupTickerPricesTest()
        {
            var peerGroupVolCalcId = 51790; // calculation for unit test only company
            var prices = AccountingRepository.GetPeerGroupTickerPrices(peerGroupVolCalcId);
            Assert.NotNull(prices);
            Assert.True(prices.Count > 1);
            Assert.Contains(prices, x => x.TickerSymbol == "BA.XNYS");
        }

        private void StageAccountingDetails()
        {
            var companyId = 106371; //ABCC Company
            var testDate = DateTime.Parse("01/01/2099");
            var securityId = 8800;

            // forfeiture rates
            var forfeitureRate1 = new EMS_FORFEITURE_EXP_PERCENTAGE();
            var forfeitureRate2 = new EMS_FORFEITURE_EXP_PERCENTAGE();
            var forfeitureRate3 = new EMS_FORFEITURE_EXP_PERCENTAGE();

            // Expected Lives
            var expectedLife1 = new EMS_OPTION_EXPECTED_LIFE();
            var expectedLife2 = new EMS_OPTION_EXPECTED_LIFE();
            var expectedLife3 = new EMS_OPTION_EXPECTED_LIFE();

            // Dividend Rates
            var dividendRate1 = new BS__EMS_DIVIDEND();
            var dividendRate2 = new BS__EMS_DIVIDEND();
            var dividendRate3 = new BS__EMS_DIVIDEND();

            // Volatility Rates
            var volatilityRate1 = new EMS_VOLATILITY_RATE();
            var volatilityRate2 = new EMS_VOLATILITY_RATE();
            var volatilityRate3 = new EMS_VOLATILITY_RATE();

            // Peer Group Volatility
            var PGVolatility1 = new EMS_PEER_GROUP_VOL_CALC();
            var PGVolatility2 = new EMS_PEER_GROUP_VOL_CALC();
            var PGVolatility3 = new EMS_PEER_GROUP_VOL_CALC();

            // Expected Vest Factor Performance
            var EVFPerformance1 = new EMS_EXPECTED_VEST_FACTOR();
            var EVFPerformance2 = new EMS_EXPECTED_VEST_FACTOR();
            var EVFPerformance3 = new EMS_EXPECTED_VEST_FACTOR();

            // Expected Performance Factor
            var ExpectedPerformanceFactor1 = new EMS_CE_PERFORMANCE();
            var ExpectedPerformanceFactor2 = new EMS_CE_PERFORMANCE();
            var ExpectedPerformanceFactor3 = new EMS_CE_PERFORMANCE();

            // PerformanceFlags
            var PerformanceFlag1 = new EMS_PERFORMANCE_FLAG();
            var PerformanceFlag2 = new EMS_PERFORMANCE_FLAG();
            var PerformanceFlag3 = new EMS_PERFORMANCE_FLAG();
            
            forfeitureRate1.COMPANYID = companyId;
            forfeitureRate1.FORFEITUREEXPPCTID = 1196621; // --All--
            forfeitureRate1.VESTINGYEARS = 4;
            forfeitureRate1.AWARDTYPE = "--All--";
            forfeitureRate1.ASOFDATE = testDate;
            forfeitureRate1.FORFEITUREPCT = Decimal.Parse("4.88");

            forfeitureRate2.COMPANYID = companyId;
            forfeitureRate2.FORFEITUREEXPPCTID = 1196621; // --All--
            forfeitureRate2.VESTINGYEARS = 5;
            forfeitureRate2.AWARDTYPE = "U"; // RSU
            forfeitureRate2.ASOFDATE = testDate;
            forfeitureRate2.FORFEITUREPCT = Decimal.Parse("2.5");

            forfeitureRate3.COMPANYID = companyId;
            forfeitureRate3.FORFEITUREEXPPCTID = 1196621; // --All--
            forfeitureRate3.VESTINGYEARS = 5;
            forfeitureRate3.AWARDTYPE = "I"; // ISO
            forfeitureRate3.ASOFDATE = testDate;
            forfeitureRate3.FORFEITUREPCT = Decimal.Parse("3.8");

            expectedLife1.EXPERIENCEGROUPID = 80813;
            expectedLife1.VESTINGYEARS = 4;
            expectedLife1.ASOFDATE = testDate;
            expectedLife1.EXPECTEDLIFE = Decimal.Parse("3.0");

            expectedLife2.EXPERIENCEGROUPID = 80813;
            expectedLife2.VESTINGYEARS = 3;
            expectedLife2.ASOFDATE = testDate;
            expectedLife2.EXPECTEDLIFE = Decimal.Parse("3.9");

            expectedLife3.EXPERIENCEGROUPID = 80813;
            expectedLife3.VESTINGYEARS = 2;
            expectedLife3.ASOFDATE = testDate;
            expectedLife3.EXPECTEDLIFE = Decimal.Parse("2.8899");

            dividendRate1.DIVIDENDRATE = Decimal.Parse("5.0");
            dividendRate1.DIVIDENDDATE = testDate;
            dividendRate1.SECURITYID = securityId;

            dividendRate2.DIVIDENDRATE = Decimal.Parse("3.0");
            dividendRate2.DIVIDENDDATE = testDate;
            dividendRate2.SECURITYID = securityId;

            dividendRate3.DIVIDENDRATE = Decimal.Parse("2.0");
            dividendRate3.DIVIDENDDATE = testDate;
            dividendRate3.SECURITYID = securityId;

            volatilityRate1.VOLATILITYDATE = testDate;
            volatilityRate1.EXPECTEDLIFE = Decimal.Parse("5.23");
            volatilityRate1.VOLATILITYRATE = Decimal.Parse("4.34");
            volatilityRate1.STATISTICALVOLATILITYRATE = Decimal.Parse("4.342");

            volatilityRate2.VOLATILITYDATE = testDate;
            volatilityRate2.EXPECTEDLIFE = Decimal.Parse("3.23");
            volatilityRate2.VOLATILITYRATE = Decimal.Parse("1.3");
            volatilityRate2.STATISTICALVOLATILITYRATE = Decimal.Parse("1.3242");

            volatilityRate3.VOLATILITYDATE = testDate;
            volatilityRate3.EXPECTEDLIFE = Decimal.Parse("5.23");
            volatilityRate3.VOLATILITYRATE = Decimal.Parse("3.44");
            volatilityRate3.STATISTICALVOLATILITYRATE = Decimal.Parse("4.42");

            PGVolatility1.COMPANYID = companyId;
            PGVolatility1.CALCULATIONASOFDATE = testDate;
            PGVolatility1.ENDDATE = testDate;
            PGVolatility1.LOOKBACKPERIOD = Decimal.Parse("0");
            PGVolatility1.FREQUENCY = "D"; // Daily

            PGVolatility2.COMPANYID = companyId;
            PGVolatility2.CALCULATIONASOFDATE = testDate;
            PGVolatility2.ENDDATE = testDate;
            PGVolatility2.LOOKBACKPERIOD = Decimal.Parse("0");
            PGVolatility2.FREQUENCY = "W6"; // Friday

            PGVolatility3.COMPANYID = companyId;
            PGVolatility3.CALCULATIONASOFDATE = DateTime.Parse("5/26/2010");
            PGVolatility3.ENDDATE = DateTime.Parse("8/25/2015");
            PGVolatility3.LOOKBACKPERIOD = Decimal.Parse("5.259");
            PGVolatility3.FREQUENCY = "W4"; // Wendnesdays

            EVFPerformance1.COMPANYID = companyId;
            EVFPerformance1.AWARDTYPE = "U"; // RSU
            EVFPerformance1.GRANTDATE = DateTime.Parse("01/01/2013");
            EVFPerformance1.ASOFDATE = DateTime.Parse("01/01/2013");
            EVFPerformance1.STOCKOPTIONPLANID = 84235; // RSA Reg
            EVFPerformance1.GRANTPACKAGECODEID = 661852; // ESPP

            EVFPerformance2.COMPANYID = companyId;
            EVFPerformance2.AWARDTYPE = "U"; // RSU
            EVFPerformance2.GRANTDATE = DateTime.Parse("01/01/2013");
            EVFPerformance2.ASOFDATE = DateTime.Parse("01/01/2013");
            EVFPerformance2.STOCKOPTIONPLANID = 84235; // RSA Reg
            EVFPerformance2.GRANTPACKAGECODEID = 661852; // ESPP

            EVFPerformance3.COMPANYID = companyId;
            EVFPerformance3.AWARDTYPE = "I"; // ISO
            EVFPerformance3.GRANTDATE = DateTime.Parse("01/01/2013");
            EVFPerformance3.ASOFDATE = DateTime.Parse("01/01/2013");
            EVFPerformance3.STOCKOPTIONPLANID = 84235; // RSA Reg
            EVFPerformance3.GRANTPACKAGECODEID = 839226; // 2015 Annual Grant

            ExpectedPerformanceFactor1.COMPANYID = companyId;
            ExpectedPerformanceFactor1.AWARDTYPE = "PNQ"; // Performance Non-Qualified
            ExpectedPerformanceFactor1.GRANTDATE = DateTime.Parse("01/01/2013");
            ExpectedPerformanceFactor1.ASOFDATE = DateTime.Parse("01/01/2013");
            ExpectedPerformanceFactor1.PERFORMANCEFACTORID = 50;
            ExpectedPerformanceFactor1.AWARDNUMBER = 5002.ToString();
            ExpectedPerformanceFactor1.STOCKOPTIONPLANID = 72442;

            ExpectedPerformanceFactor2.COMPANYID = companyId;
            ExpectedPerformanceFactor2.AWARDTYPE = "PNQ"; // Performance Non-Qualified
            ExpectedPerformanceFactor2.GRANTDATE = DateTime.Parse("01/01/2013");
            ExpectedPerformanceFactor2.ASOFDATE = DateTime.Parse("01/01/2013");
            ExpectedPerformanceFactor2.PERFORMANCEFACTORID = 58;
            ExpectedPerformanceFactor2.AWARDNUMBER = 5002.ToString();
            ExpectedPerformanceFactor2.STOCKOPTIONPLANID = 72442;

            ExpectedPerformanceFactor3.COMPANYID = companyId;
            ExpectedPerformanceFactor3.AWARDTYPE = "PNQ"; // Performance Non-Qualified
            ExpectedPerformanceFactor3.GRANTDATE = DateTime.Parse("01/01/2013");
            ExpectedPerformanceFactor3.ASOFDATE = DateTime.Parse("01/01/2013");
            ExpectedPerformanceFactor3.PERFORMANCEFACTORID = 44;
            ExpectedPerformanceFactor3.AWARDNUMBER = 5002.ToString();
            ExpectedPerformanceFactor3.STOCKOPTIONPLANID = 72442;

            PerformanceFlag1.AWARDTYPE = "PSS";
            PerformanceFlag1.AWARDNUMBER = 4469860.ToString();
            PerformanceFlag1.STOCKOPTIONPLANID = 72442;
            PerformanceFlag1.GRANTDATE = DateTime.Parse("01/01/2015");
            PerformanceFlag1.FLAG = "P"; // Probable

            PerformanceFlag2.AWARDTYPE = "PSS";
            PerformanceFlag2.AWARDNUMBER = 4469860.ToString();
            PerformanceFlag2.STOCKOPTIONPLANID = 72442;
            PerformanceFlag2.GRANTDATE = DateTime.Parse("01/01/2015");
            PerformanceFlag2.FLAG = "R"; // Reasonably Probable

            PerformanceFlag3.AWARDTYPE = "PSS";
            PerformanceFlag3.AWARDNUMBER = 4469860.ToString();
            PerformanceFlag3.STOCKOPTIONPLANID = 72442;
            PerformanceFlag3.GRANTDATE = DateTime.Parse("01/01/2015");
            PerformanceFlag3.FLAG = "i"; // Improbable

            Database.EMS_FORFEITURE_EXP_PERCENTAGES.Add(forfeitureRate1);
            Database.EMS_FORFEITURE_EXP_PERCENTAGES.Add(forfeitureRate2);
            Database.EMS_FORFEITURE_EXP_PERCENTAGES.Add(forfeitureRate3);

            Database.EMS_OPTION_EXPECTED_LIVES.Add(expectedLife1);
            Database.EMS_OPTION_EXPECTED_LIVES.Add(expectedLife2);
            Database.EMS_OPTION_EXPECTED_LIVES.Add(expectedLife3);

            Database.BS__EMS_DIVIDENDS.Add(dividendRate1);
            Database.BS__EMS_DIVIDENDS.Add(dividendRate2);
            Database.BS__EMS_DIVIDENDS.Add(dividendRate3);

            Database.EMS_VOLATILITY_RATES.Add(volatilityRate1);
            Database.EMS_VOLATILITY_RATES.Add(volatilityRate2);
            Database.EMS_VOLATILITY_RATES.Add(volatilityRate3);

            Database.EMS_PEER_GROUP_VOL_CALC.Add(PGVolatility1);
            Database.EMS_PEER_GROUP_VOL_CALC.Add(PGVolatility2);
            Database.EMS_PEER_GROUP_VOL_CALC.Add(PGVolatility3);

            Database.EMS_EXPECTED_VEST_FACTORS.Add(EVFPerformance1);
            Database.EMS_EXPECTED_VEST_FACTORS.Add(EVFPerformance2);
            Database.EMS_EXPECTED_VEST_FACTORS.Add(EVFPerformance3);

            Database.EMS_CE_PERFORMANCES.Add(ExpectedPerformanceFactor1);
            Database.EMS_CE_PERFORMANCES.Add(ExpectedPerformanceFactor2);
            Database.EMS_CE_PERFORMANCES.Add(ExpectedPerformanceFactor3);

            Database.EMS_PERFORMANCE_FLAGS.Add(PerformanceFlag1);
            Database.EMS_PERFORMANCE_FLAGS.Add(PerformanceFlag2);
            Database.EMS_PERFORMANCE_FLAGS.Add(PerformanceFlag3);
            Database.SaveChanges();
        }

        private void ClearAccountingDetails()
        {
            var companyId = 106371; //ABCC Company
            var testDateFloor = DateTime.Parse("01/01/2089");
            var securityId = 8800;

            var forfeiturePercentages =
                Database.EMS_FORFEITURE_EXP_PERCENTAGES.Where(x => x.COMPANYID == companyId && x.ASOFDATE > testDateFloor);
            Database.EMS_FORFEITURE_EXP_PERCENTAGES.RemoveRange(forfeiturePercentages);

            var expectedLives =
                Database.EMS_OPTION_EXPECTED_LIVES.Where(x => x.COMPANYID == companyId && x.ASOFDATE > testDateFloor);
            Database.EMS_OPTION_EXPECTED_LIVES.RemoveRange(expectedLives);

            var dividends =
                Database.BS__EMS_DIVIDENDS.Where(x => x.SECURITYID == securityId && x.DIVIDENDDATE > testDateFloor);
            Database.BS__EMS_DIVIDENDS.RemoveRange(dividends);

            var volatilityRates =
                Database.EMS_VOLATILITY_RATES.Where(x => x.SECURITYID == securityId && x.VOLATILITYDATE > testDateFloor);
            Database.EMS_VOLATILITY_RATES.RemoveRange(volatilityRates);

            var peerGroupVolCalcs =
                Database.EMS_PEER_GROUP_VOL_CALC.Where(x => x.COMPANYID == companyId && x.BEGINDATE > testDateFloor);
            Database.EMS_PEER_GROUP_VOL_CALC.RemoveRange(peerGroupVolCalcs);

            var expectedVestFactors =
                Database.EMS_EXPECTED_VEST_FACTORS.Where(x => x.COMPANYID == companyId && x.ASOFDATE > testDateFloor);
            Database.EMS_EXPECTED_VEST_FACTORS.RemoveRange(expectedVestFactors);

            var expectedPerformanceFactors =
                Database.EMS_CE_PERFORMANCES.Where(x => x.COMPANYID == companyId && x.ASOFDATE > testDateFloor);
            Database.EMS_CE_PERFORMANCES.RemoveRange(expectedPerformanceFactors);

            var performanceFlags =
                Database.EMS_PERFORMANCE_FLAGS.Where(x => x.COMPANYID == companyId && x.ASOFDATE > testDateFloor);
            Database.EMS_PERFORMANCE_FLAGS.RemoveRange(performanceFlags);

        }
    }
}