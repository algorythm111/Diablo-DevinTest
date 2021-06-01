using System;
using System.Collections.Generic;
using System.Linq;
using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Awards.Helpers;
using EM.BusinessLogic.Awards.Overrides;
using EM.BusinessLogic.Common.Enums;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Plans;
using EM.BusinessLogic.Plans.Enums;
using EM.BusinessLogic.Transactions.Enums;
using EM.Tests.BusinessObjectTests.Awards;
using EM.Tests.DataGeneration;
using Xunit;

namespace EM.Tests.RepositoryTests
{
    public class AwardRepositoryTests : BaseTest
    {
        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetRestrictedAwardsTest()
        {
            int companyId = 106371; // ABCC
            int pageSize = 1000;
            int pageNum = 1;

            var nonPerfAwardTypes = new[] { AwardType.RSA, AwardType.RSU, AwardType.RSP, AwardType.CRSU };
            var awards = AwardRepository.GetRestrictedAwards(companyId, pageSize, pageNum);
            Assert.NotEmpty(awards);
            Assert.True(awards.All(x => nonPerfAwardTypes.Contains(x.AwardType)));
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetRestrictedAwardTest()
        {
            int companyId = 106371; // ABCC
            int awardId = 4212613; // RSA with award num of "2"

            var award = AwardRepository.GetRestrictedAward(companyId, awardId);
            Assert.NotNull(award);
            Assert.Equal(3270526, award.EquityHolder.Id);
            Assert.Equal(106371, award.CompanyId);
            Assert.Equal(new DateTime(2014, 3, 5), award.GrantDate);
            Assert.Equal(4148, award.SharesGranted);
            Assert.Equal(AwardType.RSA, award.AwardType);
            Assert.Equal(24.11M, award.MarketPriceAtAward);
            Assert.Equal(9921905, award.VestingScheduleId);
            Assert.Equal(new DateTime(2014, 3, 5), award.VestingStartDate);
            Assert.Equal(false, award.Opted83bElection);
            Assert.Equal(false, award.ReleaseAtTermination);
            Assert.Equal(GrantStatus.Active, award.GrantStatus);
            Assert.Equal("2", award.AwardNumber);
            Assert.Equal(72665, award.PlanId);
            Assert.Equal(EmployeeAwardAccountingMethod.Fixed, award.EmployeeAwardAccountingMethod);
            Assert.Equal(true, award.AwardProcessingDefaults.Any());
            Assert.Equal(TransactionType.FullRSTax, award.AwardProcessingDefaults[0].TaxEvent);
            Assert.Equal(TransactionType._83bElection, award.AwardProcessingDefaults[1].TaxEvent);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetPerformanceRestrictedAwardsTest()
        {
            int companyId = 106371; // ABCC
            int pageSize = 5;
            int pageNum = 2;

            var nonPerfAwardTypes = new[] { AwardType.RSA, AwardType.RSU, AwardType.RSP, AwardType.CRSU };
            var awards = AwardRepository.GetPerformanceRestrictedAwards(companyId, pageSize, pageNum);
            Assert.NotEmpty(awards);
            Assert.False(awards.Any(x => nonPerfAwardTypes.Contains(x.AwardType)));
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetPerformanceRestrictedAwardTest()
        {
            int companyId = 106371; // ABCC
            int awardId = 4463947; // PSS with award num of "811"

            var award = AwardRepository.GetPerformanceRestrictedAward(companyId, awardId);
            Assert.NotNull(award);
            Assert.Equal(2428024, award.EquityHolder.Id);
            Assert.Equal(106371, award.CompanyId);
            Assert.Equal(new DateTime(2014, 2, 1), award.GrantDate);
            Assert.Equal(1000, award.SharesGranted);
            Assert.Equal(AwardType.PSUB, award.AwardType);
            Assert.Equal(PerformanceAwardType.Banking, award.PerformanceAwardType);
            Assert.Equal(5, award.MarketPriceAtAward);
            Assert.Equal(10484681, award.VestingScheduleId);
            Assert.Equal(new DateTime(2014, 2, 1), award.VestingStartDate);
            Assert.Equal(false, award.Opted83bElection);
            Assert.Equal(false, award.ReleaseAtTermination);
            Assert.Equal(GrantStatus.Active, award.GrantStatus);
            Assert.Equal("811", award.AwardNumber);
            Assert.Equal(72716, award.PlanId);
            Assert.Equal(EmployeeAwardAccountingMethod.Fixed, award.EmployeeAwardAccountingMethod);
            Assert.Equal(0, award.MinimumPerformanceFactor);
            Assert.Equal(100, award.MaximumPerformanceFactor);
            Assert.Equal(true, award.AwardProcessingDefaults.Any());
            Assert.Equal(TransactionType.FullRSTax, award.AwardProcessingDefaults[0].TaxEvent);
            Assert.Equal(AwardPaymentMethod.WithholdToCover, award.AwardProcessingDefaults[0].TaxPaymentMethod);
            Assert.Equal(ShareElectionMethod.SellRemaining, award.AwardProcessingDefaults[0].ShareElection);
            Assert.Equal(ElectionMethod.WithholdToCover, award.AwardProcessingDefaults[0].ElectionMethod);

            var perfCycle = award.PerformanceCycleSegments.Single();
            Assert.Equal(1500, perfCycle.BankedSharesForCycle);
            Assert.Equal(500, perfCycle.CycleIncrementalShares);
            Assert.Equal(1, perfCycle.CycleNumber);
            Assert.Equal(0, perfCycle.CycleSharesCancelled);
            Assert.Equal(1000, perfCycle.CycleTargetShares);
            Assert.Equal(100, perfCycle.PercentSharesGranted);
            Assert.Equal(new DateTime(2014, 2, 1), perfCycle.CycleBeginDate);
            Assert.Equal(new DateTime(2015, 1, 31), perfCycle.CycleEndDate);
            Assert.Equal(1, perfCycle.PerformanceMetricSegments.Count);

            var segment = perfCycle.PerformanceMetricSegments.Single();
            Assert.Equal(1, segment.MetricNumber);
            Assert.Equal(150, segment.ActualPerformanceFactor);
            Assert.Equal(100, segment.MaximumPerformanceFactor);
            Assert.Equal(0, segment.MinimumPerformanceFactor);
            Assert.Equal(0, segment.MetricCancelledShares);
            Assert.Equal(500, segment.MetricIncrementalShares);
            Assert.Equal(1000, segment.MetricTargetShares);
            Assert.Equal(100, segment.PercentOfCycleSegmentShares);
            Assert.Equal("1yrcliff", segment.MetricName);
            Assert.Equal(new DateTime(2015, 2, 19), segment.ProcessedDate.Value.Date);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetStockOptionsTest()
        {
            int companyId = 106371; // ABCC
            int pageSize = 1000;
            int pageNum = 1;

            var awards = AwardRepository.GetStockOptions(companyId, pageSize, pageNum);
            Assert.NotEmpty(awards);
            var perfTypes = new[] { AwardType.PNQ };
            Assert.False(awards.Any(x => perfTypes.Contains(x.AwardType)));
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetStockOptionTest()
        {
            int companyId = 106371; // ABCC
            int awardId = 6998287; // NQSO with award num of "987654"

            var option = AwardRepository.GetStockOption(companyId, awardId);
            Assert.NotNull(option);
            Assert.Equal(106371, option.CompanyId);
            Assert.Equal(72716, option.PlanId);
            Assert.Equal(AwardType.NQSO, option.AwardType);
            Assert.Equal(10672536, option.VestingScheduleId);
            Assert.Equal(new DateTime(2012, 11, 30), option.GrantDate);
            Assert.Equal(new DateTime(2012, 11, 30), option.VestingStartDate);
            Assert.Equal(500.65432M, option.SharesGranted);
            Assert.Equal(new DateTime(2022, 11, 30), option.OptionExpirationDate);
            Assert.Equal(GrantStatus.Active, option.GrantStatus);
            Assert.Equal(EmployeeAwardAccountingMethod.Fixed, option.EmployeeAwardAccountingMethod);
            Assert.Equal(2485865, option.EquityHolder.Id);
            Assert.Equal(10.78M, option.GrantPrice);
            Assert.Equal("987654", option.AwardNumber);
            Assert.Equal(new DateTime(2012, 11, 30), option.AccountingCreateDate);
            Assert.Equal(ExpenseStartType.GrantDate, option.ExpenseStartType);


        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetStockOptionsForEquityHolderTest()
        {
            int companyId = 106371; // ABCC
            int equityholder = 3643154; // Hue Jackson

            var awards = AwardRepository.GetStockOptionsForEquityHolder(companyId, equityholder);
            Assert.NotEmpty(awards);
            Assert.Equal(10, awards.Count);


            equityholder = 2485865; // hank aaron for a speed test
            awards = AwardRepository.GetStockOptionsForEquityHolder(companyId, equityholder);
            Assert.NotEmpty(awards);

        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetPerformanceStockOptionsTest()
        {
            int companyId = 106371; // ABCC
            int pageSize = 1000;
            int pageNum = 1;

            var awards = AwardRepository.GetPerformanceStockOptions(companyId, pageSize, pageNum);
            Assert.NotEmpty(awards);
            var perfTypes = new[] { AwardType.PNQ };
            Assert.True(awards.All(x => perfTypes.Contains(x.AwardType)));
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetPerformanceStockOptionTest()
        {
            int companyId = 106371; // ABCC
            int awardId = 7250929; // PNQ with award num of "101017"

            var option = AwardRepository.GetPerformanceStockOption(companyId, awardId);
            Assert.NotNull(option);
            Assert.Equal(106371, option.CompanyId);
            Assert.Equal(72746, option.PlanId);
            Assert.Equal(AwardType.PNQ, option.AwardType);
            Assert.Equal(11293571, option.VestingScheduleId);
            Assert.Equal(new DateTime(2015, 1, 1), option.GrantDate);
            Assert.Equal(new DateTime(2015, 1, 1), option.VestingStartDate);
            Assert.Equal(100, option.SharesGranted);
            Assert.Equal(new DateTime(2025, 1, 1), option.OptionExpirationDate);
            Assert.Equal(GrantStatus.Active, option.GrantStatus);
            Assert.Equal(EmployeeAwardAccountingMethod.Fixed, option.EmployeeAwardAccountingMethod);
            Assert.Equal(3445257, option.EquityHolder.Id);
            Assert.Equal(20M, option.GrantPrice);
            Assert.Equal("101017", option.AwardNumber);
            Assert.Equal(new DateTime(2015, 1, 1), option.AccountingCreateDate);
            Assert.Equal(ExpenseStartType.GrantDate, option.ExpenseStartType);
            Assert.Equal(0, option.MinimumPerformanceFactor);
            Assert.Equal(200, option.MaximumPerformanceFactor);
            Assert.Equal(1, option.PerformanceCycleSegments.Count);

            var perfCycle = option.PerformanceCycleSegments.Single();
            Assert.Equal(0, perfCycle.BankedSharesForCycle);
            Assert.Equal(0, perfCycle.CycleIncrementalShares);
            Assert.Equal(1, perfCycle.CycleNumber);
            Assert.Equal(0, perfCycle.CycleSharesCancelled);
            Assert.Equal(100, perfCycle.CycleTargetShares);
            Assert.Equal(100, perfCycle.PercentSharesGranted);
            Assert.Equal(new DateTime(2015, 1, 2), perfCycle.CycleBeginDate);
            Assert.Equal(new DateTime(2016, 1, 1), perfCycle.CycleEndDate);
            Assert.Equal(1, perfCycle.PerformanceMetricSegments.Count);

            var segment = perfCycle.PerformanceMetricSegments.Single();
            Assert.Equal(1, segment.MetricNumber);
            Assert.Equal(0, segment.ActualPerformanceFactor);
            Assert.Equal(200, segment.MaximumPerformanceFactor);
            Assert.Equal(0, segment.MinimumPerformanceFactor);
            Assert.Equal(0, segment.MetricCancelledShares);
            Assert.Equal(0, segment.MetricIncrementalShares);
            Assert.Equal(100, segment.MetricTargetShares);
            Assert.Equal(100, segment.PercentOfCycleSegmentShares);
            Assert.Equal("1 year cliff", segment.MetricName);
            Assert.Equal(null, segment.ProcessedDate);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetAwardOptionsTest()
        {
            int companyId = 153774; // Unit Test
            var options = AwardRepository.GetAwardOptions(companyId);
            Assert.NotNull(options);
            Assert.True(options.GrantPackageCodes.Any(x => x.Value == "CODE"));
            Assert.True(options.PerformanceSchedules.Any(x => x.CycleScheduleName == "Single Tranche Thingy"));
            Assert.True(options.PerformanceSchedules.Any(x => x.CycleScheduleName == "Multitranche Perf Cycle"));
            Assert.True(options.VestingTemplates.Any(x => x.ScheduleName == "1 Day Vest"));
            Assert.True(options.VestingTemplates.Any(x => x.ScheduleName == "1 Year Cliff"));
            Assert.True(options.VestingTemplates.Any(x => x.ScheduleName == "4 Year Vest"));

        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetISODisqualifyingDispositionsTest()
        {
            int companyId = 104131; // 10 AD test
            int grantId = 6464479;

            var isodds = AwardRepository.GetISODisqualifyingDispositions(companyId, grantId);
            Assert.Equal(1, isodds.Count);
            var iso = isodds.First();
            Assert.Equal(78, iso.ExerciseSequenceNumber);
            Assert.Equal(23, iso.MarketPriceOnDispositionDate);
            Assert.Equal(2300, iso.TransactionAmount);
            Assert.Equal(4, iso.DispositionNumber);
            Assert.Equal("", iso.ClientDispositionNumber);
            Assert.Equal(DispositionSource.AtExerciseSDS, iso.Source);
            Assert.Equal(new DateTime(2015, 4, 7), iso.DispositionDate);
            Assert.Equal(100, iso.SharesDisposed);

        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetDividendEquivalentsTest()
        {
            int companyId = 106371; // abcc
            int awardId = 4757608;

            var divequivs = AwardRepository.GetDividendEquivalents(companyId, awardId);
            Assert.NotEmpty(divequivs);
            var divequiv = divequivs.First();

            Assert.Equal(awardId, divequiv.AwardId);
            Assert.Equal(398938, divequiv.Id);
            Assert.Equal(0.5M, divequiv.PaymentRate);
            Assert.Equal(4, divequiv.SequenceNumber);
            Assert.Equal(0, divequiv.SharesAwarded);
            Assert.Equal(0, divequiv.SharesCancelled);
            Assert.Equal(10000, divequiv.UnvestedAwardSharesOnRecordDate);
            Assert.Equal(5000, divequiv.CashValue);
            Assert.Equal(0, divequiv.FairMarketValue);
            Assert.Equal(DividendEquivalentType.Cash, divequiv.PayoutType);
            Assert.Equal(new DateTime(2015, 2, 12), divequiv.PaymentDate);

        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetVestingTemplatesTest()
        {
            var companyId = 106371; // abcc

            var templates = AwardRepository.GetVestingTemplates(companyId);

            Assert.NotEmpty(templates);
            Assert.Equal(true, templates.Any(x => x.ScheduleName == "IAC"));
            Assert.Equal(true, templates.Any(x => x.ScheduleName == "8 year"));
            Assert.Equal(true, templates.Any(x => x.ScheduleName == "Immediate"));
            var tester = templates.First(x => x.ScheduleName == "4 year cliff");
            Assert.NotEmpty(tester.VestingTemplateSegments);
            Assert.Equal("", tester.Description);
            Assert.Equal(false, tester.IsDefault);
            Assert.Equal(1, tester.VestingTemplateSegments.Count);
            var testSeg = tester.VestingTemplateSegments.Single();
            Assert.Equal(CommonDateType.Years, testSeg.PeriodicUnitType);
            Assert.Equal(4, testSeg.PeriodicUnits);
            Assert.Equal(1, testSeg.SegmentNumber);
            Assert.Equal(VestFrequency.OnceAtEnd, testSeg.VestFrequency);
            Assert.Equal(100, testSeg.VestingPercent);

        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetNextGrantNumberTest()
        {
            int companyId = 111751; // AAA Demo
            int userId = SessionScaffolder.GetUserId("ENGR");
            int planId = 22038; // dividend reinvest

            var nextNum = AwardRepository.GetNextGrantNumber(planId, AwardType.RSA, userId, companyId);
            Assert.NotEqual("0", nextNum);
            nextNum = AwardRepository.GetNextGrantNumber(planId, AwardType.ISO, userId, companyId);
            Assert.NotEqual("0", nextNum);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GeneralCreateOptionTest()
        {
            // this is a general test of the repo. the repo will be exercised much more in the individual award type persistence operations

            var gen = new AwardDataGenerator();
            var uid = "#generaloptiondummy#";
            int companyId = 106371; // ABCC
            int equityHolderId = 2485865; // hank aaron
            int userId = SessionScaffolder.GetUserId("ENGR");

            var baseAward = new NQSO();
            var award = gen.CreateDummyOption(equityHolderId, companyId, uid, baseAward);
            award.GrantStatus = GrantStatus.Pending;
            award.AwardComment = "test comment";
            award.AwardLabels = new List<string>() { "SG", "10b5-1" };
            award.CancelledShares = 0;
            award.CompanyId = companyId;
            award.EmployeeAwardAccountingMethod = EmployeeAwardAccountingMethod.Variable;
            award.EquityHolder = new EquityHolder() { Id = equityHolderId };
            award.ExpenseStartType = ExpenseStartType.VestingStartDate;
            award.GrantActionDate = DateTime.Now.Date.AddDays(10);
            award.GrantActionSetup = GrantActionSetup.AcceptanceRequested;
            award.GrantPackageCode = "RDOM";
            award.RetirementEligibilityDate = DateTime.Now.Date.AddYears(20);
            award.SpecialInstructions = SpecialInstructions.NoReporting;
            award.SystemEntryDate = award.AccountingCreateDate;
            award.VestingStartDate = DateTime.Now.Date.AddDays(1);
            award.VestingStopDate = DateTime.Now.Date.AddYears(4);
            award.PlanProvisionOverride = new PlanProvisionOverride() { AccelerateCalendarYears = 5, AccelerateVesting = true, AllowEarlyExercise = true, RequireExerciseApproval = true };
            award.FairValueOverrides.Add(new OptionFairValueOverride()
            {
                AsOfDate = DateTime.Now.Date,
                DividendRate = 5,
                FairValue = 3,
                MarketPriceAtGrant = 11,
                PricingTerm = 3,
                RiskFreeInterestRate = 2,
                VolatilityRate = 10
            });
            award.ExpenseOverrides.Add(new ExpenseOverride()
            {
                AsOfDate = DateTime.Now.Date,
                CommonEquivalentExpenseToDate = 11,
                ExpenseToDate = 12,
                VestedExpense = 2
            });
            award.ForfeitureRateOverrides.Add(new ForfeitureRateOverride()
            {
                AsOfDate = DateTime.Now.Date,
                AllExperienceGroups = true,
                AllVestingYears = true,
                BeginDate = DateTime.Now.Date.AddYears(1),
                ForfeiturePercentage = 11,
                VestingYears = 2
            });
            award.ServicePeriodOverrides.Add(new ServicePeriodOverride()
            {
                AsOfDate = DateTime.Now.Date,
                RecognizeUnamortizedExpenseStraightline = true,
                ServicePeriodBeginDate = DateTime.Now.Date.AddMonths(1),
                ServicePeriodEndDate = DateTime.Now.Date.AddMonths(9).AddYears(4)
            });

            try
            {
                var result = AwardRepository.CreateStockOption(companyId, userId, award);
                Assert.Equal(true, result.Successful);

                // reload the award and verify
                var reload = AwardRepository.GetStockOption(companyId, result.CreatedIds.First());
                Assert.Equal(award.PlanProvisionOverride.AccelerateCalendarYears, reload.PlanProvisionOverride.AccelerateCalendarYears);
                Assert.Equal(award.PlanProvisionOverride.AccelerateVesting, reload.PlanProvisionOverride.AccelerateVesting);
                Assert.Equal(award.PlanProvisionOverride.AllowEarlyExercise, reload.PlanProvisionOverride.AllowEarlyExercise);
                Assert.Equal(award.PlanProvisionOverride.RequireExerciseApproval, reload.PlanProvisionOverride.RequireExerciseApproval);
                Assert.Equal(award.GrantPrice, reload.GrantPrice);
                Assert.Equal(award.GrantStatus, reload.GrantStatus);
                Assert.Equal(award.OptionExpirationDate, reload.OptionExpirationDate);
                Assert.Equal(award.SharesGranted, reload.SharesGranted);
                Assert.Equal(award.AccountingCreateDate, reload.AccountingCreateDate);
                Assert.Equal(award.AwardComment, reload.AwardComment);
                Assert.Equal(award.AwardNumber, reload.AwardNumber);
                Assert.Equal(award.AwardLabels.Count, reload.AwardLabels.Count);
                Assert.Equal(award.AwardType, reload.AwardType);
                Assert.Equal(award.AwardSuspensionType, reload.AwardSuspensionType);
                Assert.Equal(award.CancelledShares, reload.CancelledShares);
                Assert.Equal(award.CompanyId, reload.CompanyId);
                Assert.Equal(award.EmployeeAwardAccountingMethod, reload.EmployeeAwardAccountingMethod);
                Assert.Equal(award.EquityHolder.Id, reload.EquityHolder.Id);
                Assert.Equal(award.ExpenseStartType, reload.ExpenseStartType);
                Assert.Equal(award.GrantActionDate, reload.GrantActionDate);
                Assert.Equal(award.GrantActionSetup, reload.GrantActionSetup);
                Assert.Equal(award.GrantActionStatus, reload.GrantActionStatus);
                Assert.Equal(award.GrantDate, reload.GrantDate);
                Assert.Equal(award.GrantPackageCode, reload.GrantPackageCode);
                Assert.Equal(award.LinkedCancelledGrantId, reload.LinkedCancelledGrantId);
                Assert.Equal(award.LinkedReGrantId, reload.LinkedReGrantId);
                Assert.Equal(award.PlanId, reload.PlanId);
                Assert.Equal(award.RetirementEligibilityDate, reload.RetirementEligibilityDate);
                Assert.Equal(award.SharesGranted, reload.ShareBalance); // not identical fields on purpose
                Assert.Equal(award.SpecialInstructions, reload.SpecialInstructions);
                Assert.Equal(award.SuspenseEffectiveDate, reload.SuspenseEffectiveDate);
                Assert.Equal(award.SuspenseReleaseDate, reload.SuspenseReleaseDate);
                Assert.NotEqual(award.SystemEntryDate, reload.SystemEntryDate);
                Assert.Equal(award.VestingScheduleId, reload.VestingScheduleId);
                Assert.Equal(award.VestingStartDate, reload.VestingStartDate);
                Assert.Equal(award.VestingStopDate, reload.VestingStopDate);
                Assert.Equal(award.VestingTemplateId, reload.VestingTemplateId);
                Assert.Equal(award.FairValueOverrides.First().AsOfDate, reload.FairValueOverrides.First().AsOfDate);
                Assert.Equal(award.FairValueOverrides.First().DividendRate, reload.FairValueOverrides.First().DividendRate);
                Assert.Equal(award.FairValueOverrides.First().FairValue, reload.FairValueOverrides.First().FairValue);
                Assert.Equal(award.FairValueOverrides.First().MarketPriceAtGrant, reload.FairValueOverrides.First().MarketPriceAtGrant);
                Assert.Equal(award.FairValueOverrides.First().PricingTerm, reload.FairValueOverrides.First().PricingTerm);
                Assert.Equal(award.FairValueOverrides.First().RiskFreeInterestRate, reload.FairValueOverrides.First().RiskFreeInterestRate);
                Assert.Equal(award.FairValueOverrides.First().VolatilityRate, reload.FairValueOverrides.First().VolatilityRate);
                Assert.Equal(award.ExpenseOverrides.First().AsOfDate, reload.ExpenseOverrides.First().AsOfDate);
                Assert.Equal(award.ExpenseOverrides.First().CommonEquivalentExpenseToDate, reload.ExpenseOverrides.First().CommonEquivalentExpenseToDate);
                Assert.Equal(award.ExpenseOverrides.First().ExpenseToDate, reload.ExpenseOverrides.First().ExpenseToDate);
                Assert.Equal(award.ExpenseOverrides.First().VestedExpense, reload.ExpenseOverrides.First().VestedExpense);
                Assert.Equal(award.ForfeitureRateOverrides.First().AsOfDate, reload.ForfeitureRateOverrides.First().AsOfDate);
                Assert.Equal(award.ForfeitureRateOverrides.First().AllExperienceGroups, reload.ForfeitureRateOverrides.First().AllExperienceGroups);
                Assert.Equal(award.ForfeitureRateOverrides.First().AllVestingYears, reload.ForfeitureRateOverrides.First().AllVestingYears);
                Assert.Equal(award.ForfeitureRateOverrides.First().BeginDate, reload.ForfeitureRateOverrides.First().BeginDate);
                Assert.Equal(award.ForfeitureRateOverrides.First().ExperienceGroup, reload.ForfeitureRateOverrides.First().ExperienceGroup);
                Assert.Equal(award.ForfeitureRateOverrides.First().ForfeiturePercentage, reload.ForfeitureRateOverrides.First().ForfeiturePercentage);
                Assert.Equal(award.ForfeitureRateOverrides.First().StatisticalForfeiturePercentage, reload.ForfeitureRateOverrides.First().StatisticalForfeiturePercentage);
                Assert.Equal(award.ForfeitureRateOverrides.First().VestingYears, reload.ForfeitureRateOverrides.First().VestingYears);
                Assert.Equal(award.ServicePeriodOverrides.First().AsOfDate, reload.ServicePeriodOverrides.First().AsOfDate);
                Assert.Equal(award.ServicePeriodOverrides.First().RecognizeUnamortizedExpenseStraightline, reload.ServicePeriodOverrides.First().RecognizeUnamortizedExpenseStraightline);
                Assert.Equal(award.ServicePeriodOverrides.First().ServicePeriodBeginDate, reload.ServicePeriodOverrides.First().ServicePeriodBeginDate);
                Assert.Equal(award.ServicePeriodOverrides.First().ServicePeriodEndDate, reload.ServicePeriodOverrides.First().ServicePeriodEndDate);
            }
            finally
            {
                gen.CleanupCreatedAwards(companyId, equityHolderId, uid, Database);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GeneralUpdateOptionTest()
        {
            // this is a general test of the repo. the repo will be exercised much more in the individual award type persistence operations

            var gen = new AwardDataGenerator();
            var uid = "#generaloptiondummy#";
            int companyId = 106371; // ABCC
            int equityHolderId = 2485865; // hank aaron
            int userId = SessionScaffolder.GetUserId("ENGR");

            var baseAward = new NQSO();
            var originalAward = gen.CreateDummyOption(equityHolderId, companyId, uid, baseAward);
            originalAward.GrantStatus = GrantStatus.Pending;
            originalAward.AwardComment = "test comment";
            originalAward.AwardLabels = new List<string>() { "SG", "10b5-1" };
            originalAward.CancelledShares = 0;
            originalAward.CompanyId = companyId;
            originalAward.EmployeeAwardAccountingMethod = EmployeeAwardAccountingMethod.Variable;
            originalAward.EquityHolder = new EquityHolder() { Id = equityHolderId };
            originalAward.ExpenseStartType = ExpenseStartType.VestingStartDate;
            originalAward.GrantActionDate = DateTime.Now.Date.AddDays(10);
            originalAward.GrantActionSetup = GrantActionSetup.AcceptanceRequested;
            originalAward.GrantPackageCode = "RDOM";
            originalAward.RetirementEligibilityDate = DateTime.Now.Date.AddYears(20);
            originalAward.SpecialInstructions = SpecialInstructions.NoReporting;
            originalAward.SystemEntryDate = originalAward.AccountingCreateDate;
            originalAward.VestingStartDate = DateTime.Now.Date.AddDays(1);
            originalAward.VestingStopDate = DateTime.Now.Date.AddYears(4);
            originalAward.PlanProvisionOverride = new PlanProvisionOverride() { AccelerateCalendarYears = 5, AccelerateVesting = true, AllowEarlyExercise = true, RequireExerciseApproval = true };
            originalAward.FairValueOverrides.Add(new OptionFairValueOverride()
            {
                AsOfDate = DateTime.Now.Date,
                DividendRate = 5,
                FairValue = 3,
                MarketPriceAtGrant = 11,
                PricingTerm = 3,
                RiskFreeInterestRate = 2,
                VolatilityRate = 10
            });
            originalAward.ExpenseOverrides.Add(new ExpenseOverride()
            {
                AsOfDate = DateTime.Now.Date,
                CommonEquivalentExpenseToDate = 11,
                ExpenseToDate = 12,
                VestedExpense = 2
            });
            originalAward.ForfeitureRateOverrides.Add(new ForfeitureRateOverride()
            {
                AsOfDate = DateTime.Now.Date,
                AllExperienceGroups = true,
                AllVestingYears = true,
                BeginDate = DateTime.Now.Date.AddYears(1),
                ForfeiturePercentage = 11,
                VestingYears = 2
            });
            originalAward.ServicePeriodOverrides.Add(new ServicePeriodOverride()
            {
                AsOfDate = DateTime.Now.Date,
                RecognizeUnamortizedExpenseStraightline = true,
                ServicePeriodBeginDate = DateTime.Now.Date.AddMonths(1),
                ServicePeriodEndDate = DateTime.Now.Date.AddMonths(9).AddYears(4)
            });

            baseAward = new NQSO();
            var updatedAward = gen.CreateDummyOption(equityHolderId, companyId, uid, baseAward);
            updatedAward.GrantStatus = GrantStatus.Active;
            updatedAward.AwardComment = "test comment2";
            updatedAward.AwardLabels = new List<string>() { "IFRS" };
            updatedAward.CancelledShares = 0;
            updatedAward.CompanyId = companyId;
            updatedAward.EmployeeAwardAccountingMethod = EmployeeAwardAccountingMethod.Variable;
            updatedAward.EquityHolder = new EquityHolder() { Id = equityHolderId };
            updatedAward.ExpenseStartType = ExpenseStartType.GrantDate;
            updatedAward.GrantActionDate = DateTime.Now.Date.AddDays(15);
            updatedAward.GrantActionSetup = GrantActionSetup.Acknowledgement;
            updatedAward.GrantPackageCode = "RDOM";
            updatedAward.RetirementEligibilityDate = DateTime.Now.Date.AddYears(25);
            updatedAward.SpecialInstructions = SpecialInstructions.Bypass;
            updatedAward.SystemEntryDate = updatedAward.AccountingCreateDate;
            updatedAward.VestingStartDate = DateTime.Now.Date.AddDays(1);
            updatedAward.VestingStopDate = DateTime.Now.Date.AddYears(4);
            updatedAward.PlanProvisionOverride = new PlanProvisionOverride() { AccelerateCalendarYears = 3, AccelerateVesting = false, AllowEarlyExercise = false, RequireExerciseApproval = false };
            updatedAward.FairValueOverrides.Add(new OptionFairValueOverride()
            {
                AsOfDate = DateTime.Now.Date,
                DividendRate = 4,
                FairValue = 2,
                MarketPriceAtGrant = 10,
                PricingTerm = 2,
                RiskFreeInterestRate = 1,
                VolatilityRate = 11
            });
            updatedAward.ExpenseOverrides.Add(new ExpenseOverride()
            {
                AsOfDate = DateTime.Now.Date,
                CommonEquivalentExpenseToDate = 13,
                ExpenseToDate = 16,
                VestedExpense = 4
            });
            updatedAward.ForfeitureRateOverrides.Add(new ForfeitureRateOverride()
            {
                AsOfDate = DateTime.Now.Date,
                AllExperienceGroups = false,
                AllVestingYears = false,
                BeginDate = DateTime.Now.Date.AddYears(2),
                ForfeiturePercentage = 12,
                VestingYears = 3
            });
            updatedAward.ServicePeriodOverrides.Add(new ServicePeriodOverride()
            {
                AsOfDate = DateTime.Now.Date,
                RecognizeUnamortizedExpenseStraightline = true,
                ServicePeriodBeginDate = DateTime.Now.Date.AddMonths(2),
                ServicePeriodEndDate = DateTime.Now.Date.AddMonths(7).AddYears(3)
            });
            updatedAward.PlanProvisionOverride.TerminationOverrides.Clear();
            updatedAward.PlanProvisionOverride.TerminationOverrides.Add(new TerminationConfiguration
            {
                TerminationAction = TerminationAction.Accelerate,
                TerminationExercisePeriod = TerminationExercisePeriod.Days,
                TerminationExercisePeriodUnits = 33,
                TerminationType = TerminationType.ForCause
            });
            updatedAward.PlanProvisionOverride.TerminationOverrides.Add(new TerminationConfiguration
            {
                TerminationAction = TerminationAction.Accelerate,
                TerminationExercisePeriod = TerminationExercisePeriod.Months,
                TerminationExercisePeriodUnits = 33,
                TerminationType = TerminationType.Voluntary
            });
            updatedAward.PlanProvisionOverride.TerminationOverrides.Add(new TerminationConfiguration
            {
                TerminationAction = TerminationAction.Accelerate,
                TerminationExercisePeriod = TerminationExercisePeriod.Months,
                TerminationExercisePeriodUnits = 33,
                TerminationType = TerminationType.Involuntary
            });
            updatedAward.PlanProvisionOverride.TerminationOverrides.Add(new TerminationConfiguration
            {
                TerminationAction = TerminationAction.Accelerate,
                TerminationExercisePeriod = TerminationExercisePeriod.Months,
                TerminationExercisePeriodUnits = 33,
                TerminationType = TerminationType.Death
            });
            updatedAward.PlanProvisionOverride.TerminationOverrides.Add(new TerminationConfiguration
            {
                TerminationAction = TerminationAction.Accelerate,
                TerminationExercisePeriod = TerminationExercisePeriod.Months,
                TerminationExercisePeriodUnits = 33,
                TerminationType = TerminationType.Disability
            });
            updatedAward.PlanProvisionOverride.TerminationOverrides.Add(new TerminationConfiguration
            {
                TerminationAction = TerminationAction.Accelerate,
                TerminationExercisePeriod = TerminationExercisePeriod.Months,
                TerminationExercisePeriodUnits = 33,
                TerminationType = TerminationType.Retirement
            });

            try
            {
                var result = AwardRepository.CreateStockOption(companyId, userId, originalAward);
                Assert.Equal(true, result.Successful);
                var id = result.CreatedIds.First();
                updatedAward.Id = id;
                result = AwardRepository.UpdateStockOption(companyId, userId, updatedAward);
                Assert.Equal(true, result.Successful);

                // reload the award and verify
                var reload = AwardRepository.GetStockOption(companyId, id);
                Assert.Equal(updatedAward.PlanProvisionOverride.AccelerateCalendarYears, reload.PlanProvisionOverride.AccelerateCalendarYears);
                Assert.Equal(updatedAward.PlanProvisionOverride.AccelerateVesting, reload.PlanProvisionOverride.AccelerateVesting);
                Assert.Equal(updatedAward.PlanProvisionOverride.AllowEarlyExercise, reload.PlanProvisionOverride.AllowEarlyExercise);
                Assert.Equal(updatedAward.PlanProvisionOverride.RequireExerciseApproval, reload.PlanProvisionOverride.RequireExerciseApproval);
                Assert.Equal(updatedAward.GrantPrice, reload.GrantPrice);
                Assert.Equal(updatedAward.GrantStatus, reload.GrantStatus);
                Assert.Equal(updatedAward.OptionExpirationDate, reload.OptionExpirationDate);
                Assert.Equal(updatedAward.SharesGranted, reload.SharesGranted);
                Assert.Equal(updatedAward.AccountingCreateDate, reload.AccountingCreateDate);
                Assert.Equal(updatedAward.AwardComment, reload.AwardComment);
                Assert.Equal(updatedAward.AwardNumber, reload.AwardNumber);
                Assert.Equal(updatedAward.AwardLabels.Count, reload.AwardLabels.Count);
                Assert.Equal(updatedAward.AwardType, reload.AwardType);
                Assert.Equal(updatedAward.AwardSuspensionType, reload.AwardSuspensionType);
                Assert.Equal(updatedAward.CancelledShares, reload.CancelledShares);
                Assert.Equal(updatedAward.CompanyId, reload.CompanyId);
                Assert.Equal(updatedAward.EmployeeAwardAccountingMethod, reload.EmployeeAwardAccountingMethod);
                Assert.Equal(updatedAward.EquityHolder.Id, reload.EquityHolder.Id);
                Assert.Equal(updatedAward.ExpenseStartType, reload.ExpenseStartType);
                Assert.Equal(updatedAward.GrantActionDate, reload.GrantActionDate);
                Assert.Equal(updatedAward.GrantActionSetup, reload.GrantActionSetup);
                Assert.Equal(updatedAward.GrantActionStatus, reload.GrantActionStatus);
                Assert.Equal(updatedAward.GrantDate, reload.GrantDate);
                Assert.Equal(updatedAward.GrantPackageCode, reload.GrantPackageCode);
                Assert.Equal(updatedAward.LinkedCancelledGrantId, reload.LinkedCancelledGrantId);
                Assert.Equal(updatedAward.LinkedReGrantId, reload.LinkedReGrantId);
                Assert.Equal(updatedAward.PlanId, reload.PlanId);
                Assert.Equal(updatedAward.RetirementEligibilityDate, reload.RetirementEligibilityDate);
                Assert.Equal(updatedAward.SharesGranted, reload.ShareBalance); // not identical fields on purpose
                Assert.Equal(updatedAward.SpecialInstructions, reload.SpecialInstructions);
                Assert.Equal(updatedAward.SuspenseEffectiveDate, reload.SuspenseEffectiveDate);
                Assert.Equal(updatedAward.SuspenseReleaseDate, reload.SuspenseReleaseDate);
                Assert.NotEqual(updatedAward.SystemEntryDate, reload.SystemEntryDate);
                Assert.Equal(updatedAward.VestingScheduleId, reload.VestingScheduleId);
                Assert.Equal(updatedAward.VestingStartDate, reload.VestingStartDate);
                Assert.Equal(updatedAward.VestingStopDate, reload.VestingStopDate);
                Assert.Equal(updatedAward.VestingTemplateId, reload.VestingTemplateId);
                Assert.Equal(updatedAward.FairValueOverrides.First().AsOfDate, reload.FairValueOverrides.First().AsOfDate);
                Assert.Equal(updatedAward.FairValueOverrides.First().DividendRate, reload.FairValueOverrides.First().DividendRate);
                Assert.Equal(updatedAward.FairValueOverrides.First().FairValue, reload.FairValueOverrides.First().FairValue);
                Assert.Equal(updatedAward.FairValueOverrides.First().MarketPriceAtGrant, reload.FairValueOverrides.First().MarketPriceAtGrant);
                Assert.Equal(updatedAward.FairValueOverrides.First().PricingTerm, reload.FairValueOverrides.First().PricingTerm);
                Assert.Equal(updatedAward.FairValueOverrides.First().RiskFreeInterestRate, reload.FairValueOverrides.First().RiskFreeInterestRate);
                Assert.Equal(updatedAward.FairValueOverrides.First().VolatilityRate, reload.FairValueOverrides.First().VolatilityRate);
                Assert.Equal(updatedAward.ExpenseOverrides.First().AsOfDate, reload.ExpenseOverrides.First().AsOfDate);
                Assert.Equal(updatedAward.ExpenseOverrides.First().CommonEquivalentExpenseToDate, reload.ExpenseOverrides.First().CommonEquivalentExpenseToDate);
                Assert.Equal(updatedAward.ExpenseOverrides.First().ExpenseToDate, reload.ExpenseOverrides.First().ExpenseToDate);
                Assert.Equal(updatedAward.ExpenseOverrides.First().VestedExpense, reload.ExpenseOverrides.First().VestedExpense);
                Assert.Equal(updatedAward.ForfeitureRateOverrides.First().AsOfDate, reload.ForfeitureRateOverrides.First().AsOfDate);
                Assert.Equal(updatedAward.ForfeitureRateOverrides.First().AllExperienceGroups, reload.ForfeitureRateOverrides.First().AllExperienceGroups);
                Assert.Equal(updatedAward.ForfeitureRateOverrides.First().AllVestingYears, reload.ForfeitureRateOverrides.First().AllVestingYears);
                Assert.Equal(updatedAward.ForfeitureRateOverrides.First().BeginDate, reload.ForfeitureRateOverrides.First().BeginDate);
                Assert.Equal(updatedAward.ForfeitureRateOverrides.First().ExperienceGroup, reload.ForfeitureRateOverrides.First().ExperienceGroup);
                Assert.Equal(updatedAward.ForfeitureRateOverrides.First().ForfeiturePercentage, reload.ForfeitureRateOverrides.First().ForfeiturePercentage);
                Assert.Equal(updatedAward.ForfeitureRateOverrides.First().StatisticalForfeiturePercentage, reload.ForfeitureRateOverrides.First().StatisticalForfeiturePercentage);
                Assert.Equal(updatedAward.ForfeitureRateOverrides.First().VestingYears, reload.ForfeitureRateOverrides.First().VestingYears);
                Assert.Equal(updatedAward.ServicePeriodOverrides.First().AsOfDate, reload.ServicePeriodOverrides.First().AsOfDate);
                Assert.Equal(updatedAward.ServicePeriodOverrides.First().RecognizeUnamortizedExpenseStraightline, reload.ServicePeriodOverrides.First().RecognizeUnamortizedExpenseStraightline);
                Assert.Equal(updatedAward.ServicePeriodOverrides.First().ServicePeriodBeginDate, reload.ServicePeriodOverrides.First().ServicePeriodBeginDate);
                Assert.Equal(updatedAward.ServicePeriodOverrides.First().ServicePeriodEndDate, reload.ServicePeriodOverrides.First().ServicePeriodEndDate);
                Assert.Equal(updatedAward.PlanProvisionOverride.TerminationOverrides.First(x => x.TerminationType == TerminationType.Death).TerminationAction,
                    reload.PlanProvisionOverride.TerminationOverrides.First(x => x.TerminationType == TerminationType.Death).TerminationAction);
                Assert.Equal(updatedAward.PlanProvisionOverride.TerminationOverrides.First(x => x.TerminationType == TerminationType.Death).TerminationExercisePeriod,
                    reload.PlanProvisionOverride.TerminationOverrides.First(x => x.TerminationType == TerminationType.Death).TerminationExercisePeriod);
                Assert.Equal(updatedAward.PlanProvisionOverride.TerminationOverrides.First(x => x.TerminationType == TerminationType.Death).TerminationExercisePeriodUnits,
                    reload.PlanProvisionOverride.TerminationOverrides.First(x => x.TerminationType == TerminationType.Death).TerminationExercisePeriodUnits);
                Assert.Equal(updatedAward.PlanProvisionOverride.TerminationOverrides.First(x => x.TerminationType == TerminationType.Disability).TerminationAction,
                    reload.PlanProvisionOverride.TerminationOverrides.First(x => x.TerminationType == TerminationType.Disability).TerminationAction);
                Assert.Equal(updatedAward.PlanProvisionOverride.TerminationOverrides.First(x => x.TerminationType == TerminationType.Disability).TerminationExercisePeriod,
                    reload.PlanProvisionOverride.TerminationOverrides.First(x => x.TerminationType == TerminationType.Disability).TerminationExercisePeriod);
                Assert.Equal(updatedAward.PlanProvisionOverride.TerminationOverrides.First(x => x.TerminationType == TerminationType.Disability).TerminationExercisePeriodUnits,
                    reload.PlanProvisionOverride.TerminationOverrides.First(x => x.TerminationType == TerminationType.Disability).TerminationExercisePeriodUnits);
                Assert.Equal(updatedAward.PlanProvisionOverride.TerminationOverrides.First(x => x.TerminationType == TerminationType.ForCause).TerminationAction,
                    reload.PlanProvisionOverride.TerminationOverrides.First(x => x.TerminationType == TerminationType.ForCause).TerminationAction);
                Assert.Equal(updatedAward.PlanProvisionOverride.TerminationOverrides.First(x => x.TerminationType == TerminationType.ForCause).TerminationExercisePeriod,
                    reload.PlanProvisionOverride.TerminationOverrides.First(x => x.TerminationType == TerminationType.ForCause).TerminationExercisePeriod);
                Assert.Equal(updatedAward.PlanProvisionOverride.TerminationOverrides.First(x => x.TerminationType == TerminationType.ForCause).TerminationExercisePeriodUnits,
                    reload.PlanProvisionOverride.TerminationOverrides.First(x => x.TerminationType == TerminationType.ForCause).TerminationExercisePeriodUnits);
                Assert.Equal(updatedAward.PlanProvisionOverride.TerminationOverrides.First(x => x.TerminationType == TerminationType.Involuntary).TerminationAction,
                    reload.PlanProvisionOverride.TerminationOverrides.First(x => x.TerminationType == TerminationType.Involuntary).TerminationAction);
                Assert.Equal(updatedAward.PlanProvisionOverride.TerminationOverrides.First(x => x.TerminationType == TerminationType.Involuntary).TerminationExercisePeriod,
                    reload.PlanProvisionOverride.TerminationOverrides.First(x => x.TerminationType == TerminationType.Involuntary).TerminationExercisePeriod);
                Assert.Equal(updatedAward.PlanProvisionOverride.TerminationOverrides.First(x => x.TerminationType == TerminationType.Involuntary).TerminationExercisePeriodUnits,
                    reload.PlanProvisionOverride.TerminationOverrides.First(x => x.TerminationType == TerminationType.Involuntary).TerminationExercisePeriodUnits);
                Assert.Equal(updatedAward.PlanProvisionOverride.TerminationOverrides.First(x => x.TerminationType == TerminationType.Retirement).TerminationAction,
                    reload.PlanProvisionOverride.TerminationOverrides.First(x => x.TerminationType == TerminationType.Retirement).TerminationAction);
                Assert.Equal(updatedAward.PlanProvisionOverride.TerminationOverrides.First(x => x.TerminationType == TerminationType.Retirement).TerminationExercisePeriod,
                    reload.PlanProvisionOverride.TerminationOverrides.First(x => x.TerminationType == TerminationType.Retirement).TerminationExercisePeriod);
                Assert.Equal(updatedAward.PlanProvisionOverride.TerminationOverrides.First(x => x.TerminationType == TerminationType.Retirement).TerminationExercisePeriodUnits,
                    reload.PlanProvisionOverride.TerminationOverrides.First(x => x.TerminationType == TerminationType.Retirement).TerminationExercisePeriodUnits);
                Assert.Equal(updatedAward.PlanProvisionOverride.TerminationOverrides.First(x => x.TerminationType == TerminationType.Voluntary).TerminationAction,
                    reload.PlanProvisionOverride.TerminationOverrides.First(x => x.TerminationType == TerminationType.Voluntary).TerminationAction);
                Assert.Equal(updatedAward.PlanProvisionOverride.TerminationOverrides.First(x => x.TerminationType == TerminationType.Voluntary).TerminationExercisePeriod,
                    reload.PlanProvisionOverride.TerminationOverrides.First(x => x.TerminationType == TerminationType.Voluntary).TerminationExercisePeriod);
                Assert.Equal(updatedAward.PlanProvisionOverride.TerminationOverrides.First(x => x.TerminationType == TerminationType.Voluntary).TerminationExercisePeriodUnits,
                    reload.PlanProvisionOverride.TerminationOverrides.First(x => x.TerminationType == TerminationType.Voluntary).TerminationExercisePeriodUnits);
            }
            finally
            {
                gen.CleanupCreatedAwards(companyId, equityHolderId, uid, Database);
            }
        }

        // performance general create has been relegated to the PNQTests as there is only 1 kind of performance option. same with update

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GeneralCreateRSTest()
        {
            // this is a general test of the repo. the repo will be exercised much more in the individual award type persistence operations

            var gen = new AwardDataGenerator();
            var uid = "#generalrsdummy#";
            int companyId = 106371; // ABCC
            int equityHolderId = 2485865; // hank aaron
            int userId = SessionScaffolder.GetUserId("ENGR");

            var baseAward = new RSA();
            var award = gen.CreateDummyRestrictedAward(equityHolderId, companyId, uid, baseAward);
            award.GrantStatus = GrantStatus.Pending;
            award.AwardComment = "test comment";
            award.AwardLabels = new List<string>() { "SG", "10b5-1" };
            award.CancelledShares = 0;
            award.CompanyId = companyId;
            award.EmployeeAwardAccountingMethod = EmployeeAwardAccountingMethod.Variable;
            award.EquityHolder = new EquityHolder() { Id = equityHolderId };
            award.ExpenseStartType = ExpenseStartType.VestingStartDate;
            award.GrantActionDate = DateTime.Now.Date.AddDays(10);
            award.GrantActionSetup = GrantActionSetup.AcceptanceRequested;
            award.GrantPackageCode = "RDOM";
            award.RetirementEligibilityDate = DateTime.Now.Date.AddYears(20);
            award.SpecialInstructions = SpecialInstructions.NoReporting;
            award.SystemEntryDate = award.AccountingCreateDate;
            award.VestingStartDate = DateTime.Now.Date.AddDays(1);
            award.VestingStopDate = DateTime.Now.Date.AddYears(4);
            award.PlanProvisionOverride = new PlanProvisionOverride() { AccelerateCalendarYears = 5, AccelerateVesting = true, AllowEarlyExercise = true, RequireExerciseApproval = true };
            award.FairValueOverrides.Add(new AwardFairValueOverride()
            {
                AsOfDate = DateTime.Now.Date,
                FairMarketValue = 5,
                FairValue = 7,
                PurchasePrice = 11,
                TrancheDate = new DateTime(2011, 1, 1)
            });
            award.ExpenseOverrides.Add(new ExpenseOverride()
            {
                AsOfDate = DateTime.Now.Date,
                CommonEquivalentExpenseToDate = 11,
                ExpenseToDate = 12,
                VestedExpense = 2
            });
            award.ForfeitureRateOverrides.Add(new ForfeitureRateOverride()
            {
                AsOfDate = DateTime.Now.Date,
                AllExperienceGroups = true,
                AllVestingYears = true,
                BeginDate = DateTime.Now.Date.AddYears(1),
                ForfeiturePercentage = 11,
                VestingYears = 2
            });
            award.ServicePeriodOverrides.Add(new ServicePeriodOverride()
            {
                AsOfDate = DateTime.Now.Date,
                RecognizeUnamortizedExpenseStraightline = true,
                ServicePeriodEndDate = DateTime.Now.Date.AddMonths(9).AddYears(4)
            });

            try
            {
                var result = AwardRepository.CreateRestrictedAward(companyId, userId, award);
                Assert.Equal(true, result.Successful);

                // reload the award and verify
                var reload = AwardRepository.GetRestrictedAward(companyId, result.CreatedIds.First());
                Assert.Equal(award.PlanProvisionOverride.AccelerateCalendarYears, reload.PlanProvisionOverride.AccelerateCalendarYears);
                Assert.Equal(award.PlanProvisionOverride.AccelerateVesting, reload.PlanProvisionOverride.AccelerateVesting);
                Assert.Equal(false, reload.PlanProvisionOverride.AllowEarlyExercise); // early exer unsupported for awards
                Assert.Equal(false, reload.PlanProvisionOverride.RequireExerciseApproval); // unsupported for awards
                Assert.Equal(award.GrantStatus, reload.GrantStatus);
                Assert.Equal(award.SharesGranted, reload.SharesGranted);
                Assert.Equal(award.AccountingCreateDate, reload.AccountingCreateDate);
                Assert.Equal(award.AwardComment, reload.AwardComment);
                Assert.Equal(award.AwardNumber, reload.AwardNumber);
                Assert.Equal(award.AwardLabels.Count, reload.AwardLabels.Count);
                Assert.Equal(award.AwardType, reload.AwardType);
                Assert.Equal(award.AwardSuspensionType, reload.AwardSuspensionType);
                Assert.Equal(award.CancelledShares, reload.CancelledShares);
                Assert.Equal(award.CompanyId, reload.CompanyId);
                Assert.Equal(award.EmployeeAwardAccountingMethod, reload.EmployeeAwardAccountingMethod);
                Assert.Equal(award.EquityHolder.Id, reload.EquityHolder.Id);
                Assert.Equal(award.ExpenseStartType, reload.ExpenseStartType);
                Assert.Equal(award.GrantActionDate, reload.GrantActionDate);
                Assert.Equal(award.GrantActionSetup, reload.GrantActionSetup);
                Assert.Equal(award.GrantActionStatus, reload.GrantActionStatus);
                Assert.Equal(award.GrantDate, reload.GrantDate);
                Assert.Equal(award.GrantPackageCode, reload.GrantPackageCode);
                Assert.Equal(award.LinkedCancelledGrantId, reload.LinkedCancelledGrantId);
                Assert.Equal(award.LinkedReGrantId, reload.LinkedReGrantId);
                Assert.Equal(award.PlanId, reload.PlanId);
                Assert.Equal(award.RetirementEligibilityDate, reload.RetirementEligibilityDate);
                Assert.Equal(0, reload.ShareBalance); // repo doesn't make vesting schedules
                Assert.Equal(award.SpecialInstructions, reload.SpecialInstructions);
                Assert.Equal(award.SuspenseEffectiveDate, reload.SuspenseEffectiveDate);
                Assert.Equal(award.SuspenseReleaseDate, reload.SuspenseReleaseDate);
                Assert.NotEqual(award.SystemEntryDate, reload.SystemEntryDate);
                Assert.Equal(award.VestingScheduleId, reload.VestingScheduleId);
                Assert.Equal(award.VestingStartDate, reload.VestingStartDate);
                Assert.Equal(award.VestingStopDate, reload.VestingStopDate);
                Assert.Equal(award.VestingTemplateId, reload.VestingTemplateId);
                Assert.Equal(award.FairValueOverrides.First().AsOfDate, reload.FairValueOverrides.First().AsOfDate);
                Assert.Equal(award.FairValueOverrides.First().FairMarketValue, reload.FairValueOverrides.First().FairMarketValue);
                Assert.Equal(award.FairValueOverrides.First().FairValue, reload.FairValueOverrides.First().FairValue);
                Assert.Equal(award.FairValueOverrides.First().PurchasePrice, reload.FairValueOverrides.First().PurchasePrice);
                Assert.Equal(award.FairValueOverrides.First().TrancheDate, reload.FairValueOverrides.First().TrancheDate);
                Assert.Equal(award.ExpenseOverrides.First().AsOfDate, reload.ExpenseOverrides.First().AsOfDate);
                Assert.Equal(award.ExpenseOverrides.First().CommonEquivalentExpenseToDate, reload.ExpenseOverrides.First().CommonEquivalentExpenseToDate);
                Assert.Equal(award.ExpenseOverrides.First().ExpenseToDate, reload.ExpenseOverrides.First().ExpenseToDate);
                Assert.Equal(award.ExpenseOverrides.First().VestedExpense, reload.ExpenseOverrides.First().VestedExpense);
                Assert.Equal(award.ForfeitureRateOverrides.First().AsOfDate, reload.ForfeitureRateOverrides.First().AsOfDate);
                Assert.Equal(award.ForfeitureRateOverrides.First().AllExperienceGroups, reload.ForfeitureRateOverrides.First().AllExperienceGroups);
                Assert.Equal(award.ForfeitureRateOverrides.First().AllVestingYears, reload.ForfeitureRateOverrides.First().AllVestingYears);
                Assert.Equal(award.ForfeitureRateOverrides.First().BeginDate, reload.ForfeitureRateOverrides.First().BeginDate);
                Assert.Equal(award.ForfeitureRateOverrides.First().ExperienceGroup, reload.ForfeitureRateOverrides.First().ExperienceGroup);
                Assert.Equal(award.ForfeitureRateOverrides.First().ForfeiturePercentage, reload.ForfeitureRateOverrides.First().ForfeiturePercentage);
                Assert.Equal(award.ForfeitureRateOverrides.First().StatisticalForfeiturePercentage, reload.ForfeitureRateOverrides.First().StatisticalForfeiturePercentage);
                Assert.Equal(award.ForfeitureRateOverrides.First().VestingYears, reload.ForfeitureRateOverrides.First().VestingYears);
                Assert.Equal(award.ServicePeriodOverrides.First().AsOfDate, reload.ServicePeriodOverrides.First().AsOfDate);
                Assert.Equal(award.ServicePeriodOverrides.First().RecognizeUnamortizedExpenseStraightline, reload.ServicePeriodOverrides.First().RecognizeUnamortizedExpenseStraightline);
                Assert.Equal(award.ServicePeriodOverrides.First().AsOfDate, reload.ServicePeriodOverrides.First().ServicePeriodBeginDate);
                Assert.Equal(award.ServicePeriodOverrides.First().ServicePeriodEndDate, reload.ServicePeriodOverrides.First().ServicePeriodEndDate);
            }
            finally
            {
                gen.CleanupCreatedAwards(companyId, equityHolderId, uid, Database);
            }
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GeneralUpdateRSTest()
        {
            // this is a general test of the repo. the repo will be exercised much more in the individual award type persistence operations

            var gen = new AwardDataGenerator();
            var uid = "#gnrlupdrsdummy#";
            int companyId = 106371; // ABCC
            int equityHolderId = 2485865; // hank aaron
            int userId = SessionScaffolder.GetUserId("ENGR");

            var baseAward = new RSA();
            var originalAward = gen.CreateDummyRestrictedAward(equityHolderId, companyId, uid, baseAward);
            originalAward.GrantStatus = GrantStatus.Pending;
            originalAward.AwardComment = "test comment";
            originalAward.AwardLabels = new List<string>() { "SG", "10b5-1" };
            originalAward.CancelledShares = 0;
            originalAward.CompanyId = companyId;
            originalAward.EmployeeAwardAccountingMethod = EmployeeAwardAccountingMethod.Variable;
            originalAward.EquityHolder = new EquityHolder() { Id = equityHolderId };
            originalAward.ExpenseStartType = ExpenseStartType.VestingStartDate;
            originalAward.GrantActionDate = DateTime.Now.Date.AddDays(10);
            originalAward.GrantActionSetup = GrantActionSetup.AcceptanceRequested;
            originalAward.GrantPackageCode = "RDOM";
            originalAward.RetirementEligibilityDate = DateTime.Now.Date.AddYears(20);
            originalAward.SpecialInstructions = SpecialInstructions.NoReporting;
            originalAward.SystemEntryDate = originalAward.AccountingCreateDate;
            originalAward.VestingStartDate = DateTime.Now.Date.AddDays(1);
            originalAward.VestingStopDate = DateTime.Now.Date.AddYears(4);
            originalAward.PlanProvisionOverride = new PlanProvisionOverride() { AccelerateCalendarYears = 5, AccelerateVesting = true, AllowEarlyExercise = true, RequireExerciseApproval = true };
            originalAward.FairValueOverrides.Add(new AwardFairValueOverride()
            {
                AsOfDate = DateTime.Now.Date,
                FairMarketValue = 5,
                FairValue = 7,
                PurchasePrice = 11,
                TrancheDate = new DateTime(2011, 1, 1)
            });
            originalAward.ExpenseOverrides.Add(new ExpenseOverride()
            {
                AsOfDate = DateTime.Now.Date,
                CommonEquivalentExpenseToDate = 11,
                ExpenseToDate = 12,
                VestedExpense = 2
            });
            originalAward.ForfeitureRateOverrides.Add(new ForfeitureRateOverride()
            {
                AsOfDate = DateTime.Now.Date,
                AllExperienceGroups = true,
                AllVestingYears = true,
                BeginDate = DateTime.Now.Date.AddYears(1),
                ForfeiturePercentage = 11,
                VestingYears = 2
            });
            originalAward.ServicePeriodOverrides.Add(new ServicePeriodOverride()
            {
                AsOfDate = DateTime.Now.Date,
                RecognizeUnamortizedExpenseStraightline = true,
                ServicePeriodBeginDate = DateTime.Now.Date.AddMonths(1),
                ServicePeriodEndDate = DateTime.Now.Date.AddMonths(9).AddYears(4)
            });

            baseAward = new RSA();
            var updatedAward = gen.CreateDummyRestrictedAward(equityHolderId, companyId, uid, baseAward);
            updatedAward.GrantStatus = GrantStatus.Pending;
            updatedAward.AwardComment = "test comment2";
            updatedAward.AwardLabels = new List<string>() { "IFRS" };
            updatedAward.CancelledShares = 0;
            updatedAward.CompanyId = companyId;
            updatedAward.EmployeeAwardAccountingMethod = EmployeeAwardAccountingMethod.Fixed;
            updatedAward.EquityHolder = new EquityHolder() { Id = equityHolderId };
            updatedAward.ExpenseStartType = ExpenseStartType.GrantDate;
            updatedAward.GrantActionDate = DateTime.Now.Date.AddDays(4);
            updatedAward.GrantActionSetup = GrantActionSetup.Acknowledgement;
            updatedAward.GrantPackageCode = "RDOM";
            updatedAward.RetirementEligibilityDate = DateTime.Now.Date.AddYears(19);
            updatedAward.SpecialInstructions = SpecialInstructions.Bypass;
            updatedAward.SystemEntryDate = updatedAward.AccountingCreateDate;
            updatedAward.VestingStartDate = DateTime.Now.Date.AddDays(3);
            updatedAward.VestingStopDate = DateTime.Now.Date.AddYears(7);
            updatedAward.PlanProvisionOverride = new PlanProvisionOverride() { AccelerateCalendarYears = 3, AccelerateVesting = false, AllowEarlyExercise = false, RequireExerciseApproval = false };
            updatedAward.FairValueOverrides.Add(new AwardFairValueOverride()
            {
                AsOfDate = DateTime.Now.Date,
                FairMarketValue = 4,
                FairValue = 5,
                PurchasePrice = 10,
                TrancheDate = new DateTime(2011, 1, 1)
            });
            updatedAward.ExpenseOverrides.Add(new ExpenseOverride()
            {
                AsOfDate = DateTime.Now.Date,
                CommonEquivalentExpenseToDate = 12,
                ExpenseToDate = 13,
                VestedExpense = 3
            });
            updatedAward.ForfeitureRateOverrides.Add(new ForfeitureRateOverride()
            {
                AsOfDate = DateTime.Now.Date,
                AllExperienceGroups = false,
                AllVestingYears = false,
                BeginDate = DateTime.Now.Date.AddYears(2),
                ForfeiturePercentage = 12,
                VestingYears = 3
            });
            updatedAward.ServicePeriodOverrides.Add(new ServicePeriodOverride()
            {
                AsOfDate = DateTime.Now.Date,
                RecognizeUnamortizedExpenseStraightline = false,
                ServicePeriodBeginDate = DateTime.Now.Date.AddMonths(2),
                ServicePeriodEndDate = DateTime.Now.Date.AddMonths(10).AddYears(5)
            });

            try
            {
                var result = AwardRepository.CreateRestrictedAward(companyId, userId, originalAward);
                Assert.Equal(true, result.Successful);
                var id = result.CreatedIds.First();
                updatedAward.Id = id;
                result = AwardRepository.UpdateRestrictedAward(companyId, userId, updatedAward);
                Assert.Equal(true, result.Successful);

                // reload the originalAward and verify
                var reload = AwardRepository.GetRestrictedAward(companyId, result.CreatedIds.First());
                Assert.Equal(updatedAward.PlanProvisionOverride.AccelerateCalendarYears, reload.PlanProvisionOverride.AccelerateCalendarYears);
                Assert.Equal(updatedAward.PlanProvisionOverride.AccelerateVesting, reload.PlanProvisionOverride.AccelerateVesting);
                Assert.Equal(false, reload.PlanProvisionOverride.AllowEarlyExercise); // early exer unsupported for awards
                Assert.Equal(false, reload.PlanProvisionOverride.RequireExerciseApproval); // unsupported for awards
                Assert.Equal(updatedAward.GrantStatus, reload.GrantStatus);
                Assert.Equal(updatedAward.SharesGranted, reload.SharesGranted);
                Assert.Equal(updatedAward.AccountingCreateDate, reload.AccountingCreateDate);
                Assert.Equal(updatedAward.AwardComment, reload.AwardComment);
                Assert.Equal(updatedAward.AwardNumber, reload.AwardNumber);
                Assert.Equal(updatedAward.AwardLabels.Count, reload.AwardLabels.Count);
                Assert.Equal(updatedAward.AwardType, reload.AwardType);
                Assert.Equal(updatedAward.AwardSuspensionType, reload.AwardSuspensionType);
                Assert.Equal(updatedAward.CancelledShares, reload.CancelledShares);
                Assert.Equal(updatedAward.CompanyId, reload.CompanyId);
                Assert.Equal(updatedAward.EmployeeAwardAccountingMethod, reload.EmployeeAwardAccountingMethod);
                Assert.Equal(updatedAward.EquityHolder.Id, reload.EquityHolder.Id);
                Assert.Equal(updatedAward.ExpenseStartType, reload.ExpenseStartType);
                Assert.Equal(updatedAward.GrantActionDate, reload.GrantActionDate);
                Assert.Equal(updatedAward.GrantActionSetup, reload.GrantActionSetup);
                Assert.Equal(updatedAward.GrantActionStatus, reload.GrantActionStatus);
                Assert.Equal(updatedAward.GrantDate, reload.GrantDate);
                Assert.Equal(updatedAward.GrantPackageCode, reload.GrantPackageCode);
                Assert.Equal(updatedAward.LinkedCancelledGrantId, reload.LinkedCancelledGrantId);
                Assert.Equal(updatedAward.LinkedReGrantId, reload.LinkedReGrantId);
                Assert.Equal(updatedAward.PlanId, reload.PlanId);
                Assert.Equal(updatedAward.RetirementEligibilityDate, reload.RetirementEligibilityDate);
                Assert.Equal(0, reload.ShareBalance); // repo doesn't make vesting schedules
                Assert.Equal(updatedAward.SpecialInstructions, reload.SpecialInstructions);
                Assert.Equal(updatedAward.SuspenseEffectiveDate, reload.SuspenseEffectiveDate);
                Assert.Equal(updatedAward.SuspenseReleaseDate, reload.SuspenseReleaseDate);
                Assert.NotEqual(updatedAward.SystemEntryDate, reload.SystemEntryDate);
                Assert.Equal(updatedAward.VestingScheduleId, reload.VestingScheduleId);
                Assert.Equal(updatedAward.VestingStartDate, reload.VestingStartDate);
                Assert.Equal(updatedAward.VestingStopDate, reload.VestingStopDate);
                Assert.Equal(updatedAward.VestingTemplateId, reload.VestingTemplateId);
                Assert.Equal(updatedAward.FairValueOverrides.First().AsOfDate, reload.FairValueOverrides.First().AsOfDate);
                Assert.Equal(updatedAward.FairValueOverrides.First().FairMarketValue, reload.FairValueOverrides.First().FairMarketValue);
                Assert.Equal(updatedAward.FairValueOverrides.First().FairValue, reload.FairValueOverrides.First().FairValue);
                Assert.Equal(updatedAward.FairValueOverrides.First().PurchasePrice, reload.FairValueOverrides.First().PurchasePrice);
                Assert.Equal(updatedAward.FairValueOverrides.First().TrancheDate, reload.FairValueOverrides.First().TrancheDate);
                Assert.Equal(updatedAward.ExpenseOverrides.First().AsOfDate, reload.ExpenseOverrides.First().AsOfDate);
                Assert.Equal(updatedAward.ExpenseOverrides.First().CommonEquivalentExpenseToDate, reload.ExpenseOverrides.First().CommonEquivalentExpenseToDate);
                Assert.Equal(updatedAward.ExpenseOverrides.First().ExpenseToDate, reload.ExpenseOverrides.First().ExpenseToDate);
                Assert.Equal(updatedAward.ExpenseOverrides.First().VestedExpense, reload.ExpenseOverrides.First().VestedExpense);
                Assert.Equal(updatedAward.ForfeitureRateOverrides.First().AsOfDate, reload.ForfeitureRateOverrides.First().AsOfDate);
                Assert.Equal(updatedAward.ForfeitureRateOverrides.First().AllExperienceGroups, reload.ForfeitureRateOverrides.First().AllExperienceGroups);
                Assert.Equal(updatedAward.ForfeitureRateOverrides.First().AllVestingYears, reload.ForfeitureRateOverrides.First().AllVestingYears);
                Assert.Equal(updatedAward.ForfeitureRateOverrides.First().BeginDate, reload.ForfeitureRateOverrides.First().BeginDate);
                Assert.Equal(updatedAward.ForfeitureRateOverrides.First().ExperienceGroup, reload.ForfeitureRateOverrides.First().ExperienceGroup);
                Assert.Equal(updatedAward.ForfeitureRateOverrides.First().ForfeiturePercentage, reload.ForfeitureRateOverrides.First().ForfeiturePercentage);
                Assert.Equal(updatedAward.ForfeitureRateOverrides.First().StatisticalForfeiturePercentage, reload.ForfeitureRateOverrides.First().StatisticalForfeiturePercentage);
                Assert.Equal(updatedAward.ForfeitureRateOverrides.First().VestingYears, reload.ForfeitureRateOverrides.First().VestingYears);
                Assert.Equal(updatedAward.ServicePeriodOverrides.First().AsOfDate, reload.ServicePeriodOverrides.First().AsOfDate);
                Assert.Equal(updatedAward.ServicePeriodOverrides.First().RecognizeUnamortizedExpenseStraightline, reload.ServicePeriodOverrides.First().RecognizeUnamortizedExpenseStraightline);
                Assert.Equal(updatedAward.ServicePeriodOverrides.First().ServicePeriodBeginDate, reload.ServicePeriodOverrides.First().ServicePeriodBeginDate);
                Assert.Equal(updatedAward.ServicePeriodOverrides.First().ServicePeriodEndDate, reload.ServicePeriodOverrides.First().ServicePeriodEndDate);
            }
            finally
            {
                gen.CleanupCreatedAwards(companyId, equityHolderId, uid, Database);
            }
        }

        
        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GeneralCreatePIUTest()
        {
            // this is a general test of the repo. the repo will be exercised much more in the individual award type persistence operations

            var gen = new AwardDataGenerator();
            var uid = "#generalpiudummy#";
            int companyId = 106371; // ABCC
            int equityHolderId = 2485865; // hank aaron
            int userId = SessionScaffolder.GetUserId("ENGR");

            var baseAward = new PIU();
            var award = gen.CreateDummyRestrictedAward(equityHolderId, companyId, uid, baseAward);
            award.GrantStatus = GrantStatus.Pending;
            award.AwardComment = "test comment";
            award.AwardLabels = new List<string>() { "SG", "10b5-1" };
            award.CancelledShares = 0;
            award.CompanyId = companyId;
            award.EmployeeAwardAccountingMethod = EmployeeAwardAccountingMethod.Variable;
            award.EquityHolder = new EquityHolder() { Id = equityHolderId };
            award.ExpenseStartType = ExpenseStartType.VestingStartDate;
            award.GrantActionDate = DateTime.Now.Date.AddDays(10);
            award.GrantActionSetup = GrantActionSetup.AcceptanceRequested;
            award.GrantPackageCode = "RDOM";
            award.RetirementEligibilityDate = DateTime.Now.Date.AddYears(20);
            award.SpecialInstructions = SpecialInstructions.NoReporting;
            award.SystemEntryDate = award.AccountingCreateDate;
            award.VestingStartDate = DateTime.Now.Date.AddDays(1);
            award.VestingStopDate = DateTime.Now.Date.AddYears(4);
            award.PlanProvisionOverride = new PlanProvisionOverride() { AccelerateCalendarYears = 5, AccelerateVesting = true, AllowEarlyExercise = true, RequireExerciseApproval = true };
            award.FairValueOverrides.Add(new AwardFairValueOverride()
            {
                AsOfDate = DateTime.Now.Date,
                FairMarketValue = 5,
                FairValue = 7,
                PurchasePrice = 11,
                TrancheDate = new DateTime(2011, 1, 1)
            });
            award.ExpenseOverrides.Add(new ExpenseOverride()
            {
                AsOfDate = DateTime.Now.Date,
                CommonEquivalentExpenseToDate = 11,
                ExpenseToDate = 12,
                VestedExpense = 2
            });
            award.ForfeitureRateOverrides.Add(new ForfeitureRateOverride()
            {
                AsOfDate = DateTime.Now.Date,
                AllExperienceGroups = true,
                AllVestingYears = true,
                BeginDate = DateTime.Now.Date.AddYears(1),
                ForfeiturePercentage = 11,
                VestingYears = 2
            });
            award.ServicePeriodOverrides.Add(new ServicePeriodOverride()
            {
                AsOfDate = DateTime.Now.Date,
                RecognizeUnamortizedExpenseStraightline = true,
                ServicePeriodEndDate = DateTime.Now.Date.AddMonths(9).AddYears(4)
            });

            try
            {
                var result = AwardRepository.CreateRestrictedAward(companyId, userId, award);
                Assert.True(result.Successful);

                // reload the award and verify
                var reload = AwardRepository.GetRestrictedAward(companyId, result.CreatedIds.First());
                Assert.Equal(award.PlanProvisionOverride.AccelerateCalendarYears, reload.PlanProvisionOverride.AccelerateCalendarYears);
                Assert.Equal(award.PlanProvisionOverride.AccelerateVesting, reload.PlanProvisionOverride.AccelerateVesting);
                Assert.False(reload.PlanProvisionOverride.AllowEarlyExercise); // early exer unsupported for awards
                Assert.False(reload.PlanProvisionOverride.RequireExerciseApproval); // unsupported for awards
                Assert.Equal(award.GrantStatus, reload.GrantStatus);
                Assert.Equal(award.SharesGranted, reload.SharesGranted);
                Assert.Equal(award.AccountingCreateDate, reload.AccountingCreateDate);
                Assert.Equal(award.AwardComment, reload.AwardComment);
                Assert.Equal(award.AwardNumber, reload.AwardNumber);
                Assert.Equal(award.AwardLabels.Count, reload.AwardLabels.Count);
                Assert.Equal(award.AwardType, reload.AwardType);
                Assert.Equal(award.AwardSuspensionType, reload.AwardSuspensionType);
                Assert.Equal(award.CancelledShares, reload.CancelledShares);
                Assert.Equal(award.CompanyId, reload.CompanyId);
                Assert.Equal(award.EmployeeAwardAccountingMethod, reload.EmployeeAwardAccountingMethod);
                Assert.Equal(award.EquityHolder.Id, reload.EquityHolder.Id);
                Assert.Equal(award.ExpenseStartType, reload.ExpenseStartType);
                Assert.Equal(award.GrantActionDate, reload.GrantActionDate);
                Assert.Equal(award.GrantActionSetup, reload.GrantActionSetup);
                Assert.Equal(award.GrantActionStatus, reload.GrantActionStatus);
                Assert.Equal(award.GrantDate, reload.GrantDate);
                Assert.Equal(award.GrantPackageCode, reload.GrantPackageCode);
                Assert.Equal(award.LinkedCancelledGrantId, reload.LinkedCancelledGrantId);
                Assert.Equal(award.LinkedReGrantId, reload.LinkedReGrantId);
                Assert.Equal(award.PlanId, reload.PlanId);
                Assert.Equal(award.RetirementEligibilityDate, reload.RetirementEligibilityDate);
                Assert.Equal(0, reload.ShareBalance); // repo doesn't make vesting schedules
                Assert.Equal(award.SpecialInstructions, reload.SpecialInstructions);
                Assert.Equal(award.SuspenseEffectiveDate, reload.SuspenseEffectiveDate);
                Assert.Equal(award.SuspenseReleaseDate, reload.SuspenseReleaseDate);
                Assert.NotEqual(award.SystemEntryDate, reload.SystemEntryDate);
                Assert.Equal(award.VestingScheduleId, reload.VestingScheduleId);
                Assert.Equal(award.VestingStartDate, reload.VestingStartDate);
                Assert.Equal(award.VestingStopDate, reload.VestingStopDate);
                Assert.Equal(award.VestingTemplateId, reload.VestingTemplateId);
                Assert.Equal(award.FairValueOverrides.First().AsOfDate, reload.FairValueOverrides.First().AsOfDate);
                Assert.Equal(award.FairValueOverrides.First().FairMarketValue, reload.FairValueOverrides.First().FairMarketValue);
                Assert.Equal(award.FairValueOverrides.First().FairValue, reload.FairValueOverrides.First().FairValue);
                Assert.Equal(award.FairValueOverrides.First().PurchasePrice, reload.FairValueOverrides.First().PurchasePrice);
                Assert.Equal(award.FairValueOverrides.First().TrancheDate, reload.FairValueOverrides.First().TrancheDate);
                Assert.Equal(award.ExpenseOverrides.First().AsOfDate, reload.ExpenseOverrides.First().AsOfDate);
                Assert.Equal(award.ExpenseOverrides.First().CommonEquivalentExpenseToDate, reload.ExpenseOverrides.First().CommonEquivalentExpenseToDate);
                Assert.Equal(award.ExpenseOverrides.First().ExpenseToDate, reload.ExpenseOverrides.First().ExpenseToDate);
                Assert.Equal(award.ExpenseOverrides.First().VestedExpense, reload.ExpenseOverrides.First().VestedExpense);
                Assert.Equal(award.ForfeitureRateOverrides.First().AsOfDate, reload.ForfeitureRateOverrides.First().AsOfDate);
                Assert.Equal(award.ForfeitureRateOverrides.First().AllExperienceGroups, reload.ForfeitureRateOverrides.First().AllExperienceGroups);
                Assert.Equal(award.ForfeitureRateOverrides.First().AllVestingYears, reload.ForfeitureRateOverrides.First().AllVestingYears);
                Assert.Equal(award.ForfeitureRateOverrides.First().BeginDate, reload.ForfeitureRateOverrides.First().BeginDate);
                Assert.Equal(award.ForfeitureRateOverrides.First().ExperienceGroup, reload.ForfeitureRateOverrides.First().ExperienceGroup);
                Assert.Equal(award.ForfeitureRateOverrides.First().ForfeiturePercentage, reload.ForfeitureRateOverrides.First().ForfeiturePercentage);
                Assert.Equal(award.ForfeitureRateOverrides.First().StatisticalForfeiturePercentage, reload.ForfeitureRateOverrides.First().StatisticalForfeiturePercentage);
                Assert.Equal(award.ForfeitureRateOverrides.First().VestingYears, reload.ForfeitureRateOverrides.First().VestingYears);
                Assert.Equal(award.ServicePeriodOverrides.First().AsOfDate, reload.ServicePeriodOverrides.First().AsOfDate);
                Assert.Equal(award.ServicePeriodOverrides.First().RecognizeUnamortizedExpenseStraightline, reload.ServicePeriodOverrides.First().RecognizeUnamortizedExpenseStraightline);
                Assert.Equal(award.ServicePeriodOverrides.First().AsOfDate, reload.ServicePeriodOverrides.First().ServicePeriodBeginDate);
                Assert.Equal(award.ServicePeriodOverrides.First().ServicePeriodEndDate, reload.ServicePeriodOverrides.First().ServicePeriodEndDate);
            }
            finally
            {
                gen.CleanupCreatedAwards(companyId, equityHolderId, uid, Database);
            }
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GeneralUpdatePIUTest()
        {
            // this is a general test of the repo. the repo will be exercised much more in the individual award type persistence operations

            var gen = new AwardDataGenerator();
            var uid = "#gnrlupdpiudummy#";
            int companyId = 106371; // ABCC
            int equityHolderId = 2485865; // hank aaron
            int userId = SessionScaffolder.GetUserId("ENGR");

            var baseAward = new PIU();
            var originalAward = gen.CreateDummyRestrictedAward(equityHolderId, companyId, uid, baseAward);
            originalAward.GrantStatus = GrantStatus.Pending;
            originalAward.AwardComment = "test comment";
            originalAward.AwardLabels = new List<string>() { "SG", "10b5-1" };
            originalAward.CancelledShares = 0;
            originalAward.CompanyId = companyId;
            originalAward.EmployeeAwardAccountingMethod = EmployeeAwardAccountingMethod.Variable;
            originalAward.EquityHolder = new EquityHolder() { Id = equityHolderId };
            originalAward.ExpenseStartType = ExpenseStartType.VestingStartDate;
            originalAward.GrantActionDate = DateTime.Now.Date.AddDays(10);
            originalAward.GrantActionSetup = GrantActionSetup.AcceptanceRequested;
            originalAward.GrantPackageCode = "RDOM";
            originalAward.RetirementEligibilityDate = DateTime.Now.Date.AddYears(20);
            originalAward.SpecialInstructions = SpecialInstructions.NoReporting;
            originalAward.SystemEntryDate = originalAward.AccountingCreateDate;
            originalAward.VestingStartDate = DateTime.Now.Date.AddDays(1);
            originalAward.VestingStopDate = DateTime.Now.Date.AddYears(4);
            originalAward.PlanProvisionOverride = new PlanProvisionOverride() { AccelerateCalendarYears = 5, AccelerateVesting = true, AllowEarlyExercise = true, RequireExerciseApproval = true };
            originalAward.FairValueOverrides.Add(new AwardFairValueOverride()
            {
                AsOfDate = DateTime.Now.Date,
                FairMarketValue = 5,
                FairValue = 7,
                PurchasePrice = 11,
                TrancheDate = new DateTime(2011, 1, 1)
            });
            originalAward.ExpenseOverrides.Add(new ExpenseOverride()
            {
                AsOfDate = DateTime.Now.Date,
                CommonEquivalentExpenseToDate = 11,
                ExpenseToDate = 12,
                VestedExpense = 2
            });
            originalAward.ForfeitureRateOverrides.Add(new ForfeitureRateOverride()
            {
                AsOfDate = DateTime.Now.Date,
                AllExperienceGroups = true,
                AllVestingYears = true,
                BeginDate = DateTime.Now.Date.AddYears(1),
                ForfeiturePercentage = 11,
                VestingYears = 2
            });
            originalAward.ServicePeriodOverrides.Add(new ServicePeriodOverride()
            {
                AsOfDate = DateTime.Now.Date,
                RecognizeUnamortizedExpenseStraightline = true,
                ServicePeriodBeginDate = DateTime.Now.Date.AddMonths(1),
                ServicePeriodEndDate = DateTime.Now.Date.AddMonths(9).AddYears(4)
            });

            baseAward = new PIU();
            var updatedAward = gen.CreateDummyRestrictedAward(equityHolderId, companyId, uid, baseAward);
            updatedAward.GrantStatus = GrantStatus.Pending;
            updatedAward.AwardComment = "test comment2";
            updatedAward.AwardLabels = new List<string>() { "IFRS" };
            updatedAward.CancelledShares = 0;
            updatedAward.CompanyId = companyId;
            updatedAward.EmployeeAwardAccountingMethod = EmployeeAwardAccountingMethod.Fixed;
            updatedAward.EquityHolder = new EquityHolder() { Id = equityHolderId };
            updatedAward.ExpenseStartType = ExpenseStartType.GrantDate;
            updatedAward.GrantActionDate = DateTime.Now.Date.AddDays(4);
            updatedAward.GrantActionSetup = GrantActionSetup.Acknowledgement;
            updatedAward.GrantPackageCode = "RDOM";
            updatedAward.RetirementEligibilityDate = DateTime.Now.Date.AddYears(19);
            updatedAward.SpecialInstructions = SpecialInstructions.Bypass;
            updatedAward.SystemEntryDate = updatedAward.AccountingCreateDate;
            updatedAward.VestingStartDate = DateTime.Now.Date.AddDays(3);
            updatedAward.VestingStopDate = DateTime.Now.Date.AddYears(7);
            updatedAward.PlanProvisionOverride = new PlanProvisionOverride() { AccelerateCalendarYears = 3, AccelerateVesting = false, AllowEarlyExercise = false, RequireExerciseApproval = false };
            updatedAward.FairValueOverrides.Add(new AwardFairValueOverride()
            {
                AsOfDate = DateTime.Now.Date,
                FairMarketValue = 4,
                FairValue = 5,
                PurchasePrice = 10,
                TrancheDate = new DateTime(2011, 1, 1)
            });
            updatedAward.ExpenseOverrides.Add(new ExpenseOverride()
            {
                AsOfDate = DateTime.Now.Date,
                CommonEquivalentExpenseToDate = 12,
                ExpenseToDate = 13,
                VestedExpense = 3
            });
            updatedAward.ForfeitureRateOverrides.Add(new ForfeitureRateOverride()
            {
                AsOfDate = DateTime.Now.Date,
                AllExperienceGroups = false,
                AllVestingYears = false,
                BeginDate = DateTime.Now.Date.AddYears(2),
                ForfeiturePercentage = 12,
                VestingYears = 3
            });
            updatedAward.ServicePeriodOverrides.Add(new ServicePeriodOverride()
            {
                AsOfDate = DateTime.Now.Date,
                RecognizeUnamortizedExpenseStraightline = false,
                ServicePeriodBeginDate = DateTime.Now.Date.AddMonths(2),
                ServicePeriodEndDate = DateTime.Now.Date.AddMonths(10).AddYears(5)
            });

            try
            {
                var result = AwardRepository.CreateRestrictedAward(companyId, userId, originalAward);
                Assert.True(result.Successful);
                var id = result.CreatedIds.First();
                updatedAward.Id = id;
                result = AwardRepository.UpdateRestrictedAward(companyId, userId, updatedAward);
                Assert.True(result.Successful);

                // reload the originalAward and verify
                var reload = AwardRepository.GetRestrictedAward(companyId, result.CreatedIds.First());
                Assert.Equal(updatedAward.PlanProvisionOverride.AccelerateCalendarYears, reload.PlanProvisionOverride.AccelerateCalendarYears);
                Assert.Equal(updatedAward.PlanProvisionOverride.AccelerateVesting, reload.PlanProvisionOverride.AccelerateVesting);
                Assert.False(reload.PlanProvisionOverride.AllowEarlyExercise); // early exer unsupported for awards
                Assert.False(reload.PlanProvisionOverride.RequireExerciseApproval); // unsupported for awards
                Assert.Equal(updatedAward.GrantStatus, reload.GrantStatus);
                Assert.Equal(updatedAward.SharesGranted, reload.SharesGranted);
                Assert.Equal(updatedAward.AccountingCreateDate, reload.AccountingCreateDate);
                Assert.Equal(updatedAward.AwardComment, reload.AwardComment);
                Assert.Equal(updatedAward.AwardNumber, reload.AwardNumber);
                Assert.Equal(updatedAward.AwardLabels.Count, reload.AwardLabels.Count);
                Assert.Equal(updatedAward.AwardType, reload.AwardType);
                Assert.Equal(updatedAward.AwardSuspensionType, reload.AwardSuspensionType);
                Assert.Equal(updatedAward.CancelledShares, reload.CancelledShares);
                Assert.Equal(updatedAward.CompanyId, reload.CompanyId);
                Assert.Equal(updatedAward.EmployeeAwardAccountingMethod, reload.EmployeeAwardAccountingMethod);
                Assert.Equal(updatedAward.EquityHolder.Id, reload.EquityHolder.Id);
                Assert.Equal(updatedAward.ExpenseStartType, reload.ExpenseStartType);
                Assert.Equal(updatedAward.GrantActionDate, reload.GrantActionDate);
                Assert.Equal(updatedAward.GrantActionSetup, reload.GrantActionSetup);
                Assert.Equal(updatedAward.GrantActionStatus, reload.GrantActionStatus);
                Assert.Equal(updatedAward.GrantDate, reload.GrantDate);
                Assert.Equal(updatedAward.GrantPackageCode, reload.GrantPackageCode);
                Assert.Equal(updatedAward.LinkedCancelledGrantId, reload.LinkedCancelledGrantId);
                Assert.Equal(updatedAward.LinkedReGrantId, reload.LinkedReGrantId);
                Assert.Equal(updatedAward.PlanId, reload.PlanId);
                Assert.Equal(updatedAward.RetirementEligibilityDate, reload.RetirementEligibilityDate);
                Assert.Equal(0, reload.ShareBalance); // repo doesn't make vesting schedules
                Assert.Equal(updatedAward.SpecialInstructions, reload.SpecialInstructions);
                Assert.Equal(updatedAward.SuspenseEffectiveDate, reload.SuspenseEffectiveDate);
                Assert.Equal(updatedAward.SuspenseReleaseDate, reload.SuspenseReleaseDate);
                Assert.NotEqual(updatedAward.SystemEntryDate, reload.SystemEntryDate);
                Assert.Equal(updatedAward.VestingScheduleId, reload.VestingScheduleId);
                Assert.Equal(updatedAward.VestingStartDate, reload.VestingStartDate);
                Assert.Equal(updatedAward.VestingStopDate, reload.VestingStopDate);
                Assert.Equal(updatedAward.VestingTemplateId, reload.VestingTemplateId);
                Assert.Equal(updatedAward.FairValueOverrides.First().AsOfDate, reload.FairValueOverrides.First().AsOfDate);
                Assert.Equal(updatedAward.FairValueOverrides.First().FairMarketValue, reload.FairValueOverrides.First().FairMarketValue);
                Assert.Equal(updatedAward.FairValueOverrides.First().FairValue, reload.FairValueOverrides.First().FairValue);
                Assert.Equal(updatedAward.FairValueOverrides.First().PurchasePrice, reload.FairValueOverrides.First().PurchasePrice);
                Assert.Equal(updatedAward.FairValueOverrides.First().TrancheDate, reload.FairValueOverrides.First().TrancheDate);
                Assert.Equal(updatedAward.ExpenseOverrides.First().AsOfDate, reload.ExpenseOverrides.First().AsOfDate);
                Assert.Equal(updatedAward.ExpenseOverrides.First().CommonEquivalentExpenseToDate, reload.ExpenseOverrides.First().CommonEquivalentExpenseToDate);
                Assert.Equal(updatedAward.ExpenseOverrides.First().ExpenseToDate, reload.ExpenseOverrides.First().ExpenseToDate);
                Assert.Equal(updatedAward.ExpenseOverrides.First().VestedExpense, reload.ExpenseOverrides.First().VestedExpense);
                Assert.Equal(updatedAward.ForfeitureRateOverrides.First().AsOfDate, reload.ForfeitureRateOverrides.First().AsOfDate);
                Assert.Equal(updatedAward.ForfeitureRateOverrides.First().AllExperienceGroups, reload.ForfeitureRateOverrides.First().AllExperienceGroups);
                Assert.Equal(updatedAward.ForfeitureRateOverrides.First().AllVestingYears, reload.ForfeitureRateOverrides.First().AllVestingYears);
                Assert.Equal(updatedAward.ForfeitureRateOverrides.First().BeginDate, reload.ForfeitureRateOverrides.First().BeginDate);
                Assert.Equal(updatedAward.ForfeitureRateOverrides.First().ExperienceGroup, reload.ForfeitureRateOverrides.First().ExperienceGroup);
                Assert.Equal(updatedAward.ForfeitureRateOverrides.First().ForfeiturePercentage, reload.ForfeitureRateOverrides.First().ForfeiturePercentage);
                Assert.Equal(updatedAward.ForfeitureRateOverrides.First().StatisticalForfeiturePercentage, reload.ForfeitureRateOverrides.First().StatisticalForfeiturePercentage);
                Assert.Equal(updatedAward.ForfeitureRateOverrides.First().VestingYears, reload.ForfeitureRateOverrides.First().VestingYears);
                Assert.Equal(updatedAward.ServicePeriodOverrides.First().AsOfDate, reload.ServicePeriodOverrides.First().AsOfDate);
                Assert.Equal(updatedAward.ServicePeriodOverrides.First().RecognizeUnamortizedExpenseStraightline, reload.ServicePeriodOverrides.First().RecognizeUnamortizedExpenseStraightline);
                Assert.Equal(updatedAward.ServicePeriodOverrides.First().ServicePeriodBeginDate, reload.ServicePeriodOverrides.First().ServicePeriodBeginDate);
                Assert.Equal(updatedAward.ServicePeriodOverrides.First().ServicePeriodEndDate, reload.ServicePeriodOverrides.First().ServicePeriodEndDate);
            }
            finally
            {
                gen.CleanupCreatedAwards(companyId, equityHolderId, uid, Database);
            }
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GeneralCreatePerfRSTest()
        {
            // this is a general test of the repo. the repo will be exercised much more in the individual award type persistence operations

            var gen = new AwardDataGenerator();
            var uid = "#generalperfrsdummy#";
            int companyId = 153774; // QA-Diablo Unit Test Only
            int equityHolderId = 3765329; // Joe Shmoe
            int userId = SessionScaffolder.GetUserId("TAUTOMATION");

            var baseAward = new CPSUB();
            var award = (CPSUB)gen.CreateDummyPerformanceRestrictedAward(equityHolderId, companyId, uid, baseAward);
            award.GrantStatus = GrantStatus.Pending;
            award.AwardComment = "test comment";
            award.AwardLabels = new List<string>() { "Better", "Worse" };
            award.CancelledShares = 0;
            award.CompanyId = companyId;
            award.EmployeeAwardAccountingMethod = EmployeeAwardAccountingMethod.Variable;
            award.EquityHolder = new EquityHolder() { Id = equityHolderId };
            award.ExpenseStartType = ExpenseStartType.VestingStartDate;
            award.GrantActionDate = DateTime.Now.Date.AddDays(10);
            award.GrantActionSetup = GrantActionSetup.AcceptanceRequested;
            award.GrantPackageCode = "GPC";
            award.RetirementEligibilityDate = DateTime.Now.Date.AddYears(20);
            award.SpecialInstructions = SpecialInstructions.NoReporting;
            award.SystemEntryDate = award.AccountingCreateDate;
            award.VestingStartDate = award.GrantDate;
            award.VestingStopDate = award.GrantDate.Date.AddYears(4);
            award.PerformanceSchedule = "Conversion Schedule";
            award.MetricName =  "Conversion Schedule";
            award.PerformanceAwardType = PerformanceAwardType.Banking;
            award.MinimumPerformanceFactor = 2;
            award.MaximumPerformanceFactor = 125;
            award.TargetSharesGranted = award.SharesGranted;
            award.SharesScheduledToVest = 0;
            award.SharesWithheldForTaxes = 0;
            award.PerformanceAwardType = PerformanceAwardType.Banking;
            award.PerformanceTreatmentType = PerformanceTreatmentType.Market;

            award.PlanProvisionOverride = new PlanProvisionOverride() { AccelerateCalendarYears = 5, AccelerateVesting = true, AllowEarlyExercise = true, RequireExerciseApproval = true };
            award.FairValueOverrides.Add(new AwardFairValueOverride()
            {
                AsOfDate = DateTime.Now.Date,
                FairMarketValue = 5,
                FairValue = 7,
                PurchasePrice = 11,
                TrancheDate = new DateTime(2011, 1, 1)
            });
            award.ExpenseOverrides.Add(new ExpenseOverride()
            {
                AsOfDate = DateTime.Now.Date,
                CommonEquivalentExpenseToDate = 11,
                ExpenseToDate = 12,
                VestedExpense = 2
            });
            award.ForfeitureRateOverrides.Add(new ForfeitureRateOverride()
            {
                AsOfDate = DateTime.Now.Date,
                AllExperienceGroups = true,
                AllVestingYears = true,
                BeginDate = DateTime.Now.Date.AddYears(1),
                ForfeiturePercentage = 11,
                VestingYears = 2
            });
            award.ServicePeriodOverrides.Add(new ServicePeriodOverride()
            {
                AsOfDate = DateTime.Now.Date,
                RecognizeUnamortizedExpenseStraightline = true,
                ServicePeriodEndDate = DateTime.Now.Date.AddMonths(9).AddYears(4)
            });

            int rsAwardId = 0;

            try
            {
                var result = AwardRepository.CreatePerformanceRestrictedAward(companyId, userId, award);
                Assert.True(result.Successful);

                rsAwardId = result.CreatedIds.First();

                // need vesting schedules to test perf segments
                AwardRepository.CreateVestingSchedules(rsAwardId, userId, "RS");


                if (!award.AwardType.IsBankingModel(award.PerformanceAwardType))
                {
                    AwardRepository.CreateRestrictedAwardPerformanceSchedules(rsAwardId, userId, award.MinimumPerformanceFactor.GetValueOrDefault(), award.MaximumPerformanceFactor.GetValueOrDefault(), award.MetricName);
                }
                
                AwardRepository.CreateRestrictedAwardBankingSchedule(rsAwardId, userId); // our generic save test is banking model, so do that
                
                // reload the award and verify
                var reload = (CPSUB)AwardRepository.GetPerformanceRestrictedAward(companyId, result.CreatedIds.First());
                Assert.Equal(award.PlanProvisionOverride.AccelerateCalendarYears, reload.PlanProvisionOverride.AccelerateCalendarYears);
                Assert.Equal(award.PlanProvisionOverride.AccelerateVesting, reload.PlanProvisionOverride.AccelerateVesting);
                Assert.False(reload.PlanProvisionOverride.AllowEarlyExercise); // early exer unsupported for awards
                Assert.False(reload.PlanProvisionOverride.RequireExerciseApproval); // unsupported for awards
                Assert.Equal(award.GrantStatus, reload.GrantStatus);
                Assert.Equal(award.SharesGranted, reload.SharesGranted);
                Assert.Equal(award.AccountingCreateDate, reload.AccountingCreateDate);
                Assert.Equal(award.AwardComment, reload.AwardComment);
                Assert.Equal(award.AwardNumber, reload.AwardNumber);
                Assert.Equal(award.AwardLabels.Count, reload.AwardLabels.Count);
                Assert.Equal(award.AwardType, reload.AwardType);
                Assert.Equal(award.AwardSuspensionType, reload.AwardSuspensionType);
                Assert.Equal(award.CancelledShares, reload.CancelledShares);
                Assert.Equal(award.CompanyId, reload.CompanyId);
                Assert.Equal(award.EmployeeAwardAccountingMethod, reload.EmployeeAwardAccountingMethod);
                Assert.Equal(award.EquityHolder.Id, reload.EquityHolder.Id);
                Assert.Equal(award.ExpenseStartType, reload.ExpenseStartType);
                Assert.Equal(award.GrantActionDate, reload.GrantActionDate);
                Assert.Equal(award.GrantActionSetup, reload.GrantActionSetup);
                Assert.Equal(award.GrantActionStatus, reload.GrantActionStatus);
                Assert.Equal(award.GrantDate, reload.GrantDate);
                Assert.Equal(award.GrantPackageCode, reload.GrantPackageCode);
                Assert.Equal(award.LinkedCancelledGrantId, reload.LinkedCancelledGrantId);
                Assert.Equal(award.LinkedReGrantId, reload.LinkedReGrantId);
                Assert.Equal(award.PlanId, reload.PlanId);
                Assert.Equal(award.RetirementEligibilityDate, reload.RetirementEligibilityDate);
                Assert.Equal(10, reload.ShareBalance); // normally 0 for a repo test, but we made vesting schedules
                Assert.Equal(award.SpecialInstructions, reload.SpecialInstructions);
                Assert.Equal(award.SuspenseEffectiveDate, reload.SuspenseEffectiveDate);
                Assert.Equal(award.SuspenseReleaseDate, reload.SuspenseReleaseDate);
                Assert.NotEqual(award.SystemEntryDate, reload.SystemEntryDate);
                Assert.NotEqual(award.VestingScheduleId, reload.VestingScheduleId); // means one got created
                Assert.Equal(award.VestingStartDate, reload.VestingStartDate);
                Assert.Equal(award.VestingStopDate, reload.VestingStopDate); // perf tacks on a day
                Assert.Equal(award.VestingTemplateId, reload.VestingTemplateId);
                Assert.Equal(award.PerformanceAwardType, reload.PerformanceAwardType);
                Assert.Equal(award.PerformanceTreatmentType, reload.PerformanceTreatmentType);
                Assert.Equal(award.FairValueOverrides.First().AsOfDate, reload.FairValueOverrides.First().AsOfDate);
                Assert.Equal(award.FairValueOverrides.First().FairMarketValue, reload.FairValueOverrides.First().FairMarketValue);
                Assert.Equal(award.FairValueOverrides.First().FairValue, reload.FairValueOverrides.First().FairValue);
                Assert.Equal(award.FairValueOverrides.First().PurchasePrice, reload.FairValueOverrides.First().PurchasePrice);
                Assert.Equal(award.FairValueOverrides.First().TrancheDate, reload.FairValueOverrides.First().TrancheDate);
                Assert.Equal(award.ExpenseOverrides.First().AsOfDate, reload.ExpenseOverrides.First().AsOfDate);
                Assert.Equal(award.ExpenseOverrides.First().CommonEquivalentExpenseToDate, reload.ExpenseOverrides.First().CommonEquivalentExpenseToDate);
                Assert.Equal(award.ExpenseOverrides.First().ExpenseToDate, reload.ExpenseOverrides.First().ExpenseToDate);
                Assert.Equal(award.ExpenseOverrides.First().VestedExpense, reload.ExpenseOverrides.First().VestedExpense);
                Assert.Equal(award.ForfeitureRateOverrides.First().AsOfDate, reload.ForfeitureRateOverrides.First().AsOfDate);
                Assert.Equal(award.ForfeitureRateOverrides.First().AllExperienceGroups, reload.ForfeitureRateOverrides.First().AllExperienceGroups);
                Assert.Equal(award.ForfeitureRateOverrides.First().AllVestingYears, reload.ForfeitureRateOverrides.First().AllVestingYears);
                Assert.Equal(award.ForfeitureRateOverrides.First().BeginDate, reload.ForfeitureRateOverrides.First().BeginDate);
                Assert.Equal(award.ForfeitureRateOverrides.First().ExperienceGroup, reload.ForfeitureRateOverrides.First().ExperienceGroup);
                Assert.Equal(award.ForfeitureRateOverrides.First().ForfeiturePercentage, reload.ForfeitureRateOverrides.First().ForfeiturePercentage);
                Assert.Equal(award.ForfeitureRateOverrides.First().StatisticalForfeiturePercentage, reload.ForfeitureRateOverrides.First().StatisticalForfeiturePercentage);
                Assert.Equal(award.ForfeitureRateOverrides.First().VestingYears, reload.ForfeitureRateOverrides.First().VestingYears);
                Assert.Equal(award.ServicePeriodOverrides.First().AsOfDate, reload.ServicePeriodOverrides.First().AsOfDate);
                Assert.Equal(award.ServicePeriodOverrides.First().RecognizeUnamortizedExpenseStraightline, reload.ServicePeriodOverrides.First().RecognizeUnamortizedExpenseStraightline);
                Assert.Equal(award.ServicePeriodOverrides.First().AsOfDate, reload.ServicePeriodOverrides.First().ServicePeriodBeginDate);
                Assert.Equal(award.ServicePeriodOverrides.First().ServicePeriodEndDate, reload.ServicePeriodOverrides.First().ServicePeriodEndDate);
                //Assert.Equal(5, reload.MinimumPerformanceFactor); // since this is banking it's pulled from segments
                //Assert.Equal(125, reload.MaximumPerformanceFactor);// since this is banking it's pulled from segments
                Assert.Equal(award.PerformanceSchedule, reload.PerformanceSchedule);
                Assert.Equal(award.TargetSharesGranted, reload.TargetSharesGranted);
                Assert.Equal(0, reload.SharesScheduledToVest); // this is really vested shares, therefore 0 until vest date
                Assert.Equal(award.SharesCancelledDueToPerformance, reload.SharesCancelledDueToPerformance);
                Assert.Equal(award.IncrementalShares, reload.IncrementalShares);
                Assert.Equal(0, reload.ActualSharesEarned); // award has not vested
                Assert.Equal(award.SharesWithheldForTaxes, reload.SharesWithheldForTaxes);
                Assert.Equal(award.PerformanceCycleSegments.Count, reload.PerformanceCycleSegments.Count);
                Assert.Equal(award.PerformanceCycleSegments.First().BankedSharesForCycle, reload.PerformanceCycleSegments.First().BankedSharesForCycle);
                Assert.Equal(award.PerformanceCycleSegments.First().CycleBeginDate, reload.PerformanceCycleSegments.First().CycleBeginDate); // oracle increments the day
                Assert.Equal(award.PerformanceCycleSegments.First().CycleEndDate, reload.PerformanceCycleSegments.First().CycleEndDate);
                Assert.Equal(award.PerformanceCycleSegments.First().CycleIncrementalShares, reload.PerformanceCycleSegments.First().CycleIncrementalShares);
                Assert.Equal(award.PerformanceCycleSegments.First().CycleLength, reload.PerformanceCycleSegments.First().CycleLength);
                Assert.Equal(award.PerformanceCycleSegments.First().CycleNumber, reload.PerformanceCycleSegments.First().CycleNumber);
                Assert.Equal(award.PerformanceCycleSegments.First().CycleSharesCancelled, reload.PerformanceCycleSegments.First().CycleSharesCancelled);
                Assert.Equal(award.PerformanceCycleSegments.First().CycleTargetShares, reload.PerformanceCycleSegments.First().CycleTargetShares);
                Assert.Equal(award.PerformanceCycleSegments.First().PercentSharesGranted, reload.PerformanceCycleSegments.First().PercentSharesGranted);
                Assert.Equal(award.PerformanceCycleSegments.First().PerformanceMetricSegments.Count, reload.PerformanceCycleSegments.First().PerformanceMetricSegments.Count);
                Assert.Equal(award.PerformanceCycleSegments.First().PerformanceMetricSegments.First().MetricName, reload.PerformanceCycleSegments.First().PerformanceMetricSegments.First().MetricName);
                Assert.Equal(award.PerformanceCycleSegments.First().PerformanceMetricSegments.First().ActualPerformanceFactor, reload.PerformanceCycleSegments.First().PerformanceMetricSegments.First().ActualPerformanceFactor);
                Assert.Equal(award.PerformanceCycleSegments.First().PerformanceMetricSegments.First().MaximumPerformanceFactor, reload.PerformanceCycleSegments.First().PerformanceMetricSegments.First().MaximumPerformanceFactor);
                Assert.Equal(award.PerformanceCycleSegments.First().PerformanceMetricSegments.First().MinimumPerformanceFactor, reload.PerformanceCycleSegments.First().PerformanceMetricSegments.First().MinimumPerformanceFactor);
                Assert.Equal(award.PerformanceCycleSegments.First().PerformanceMetricSegments.First().MetricCancelledShares, reload.PerformanceCycleSegments.First().PerformanceMetricSegments.First().MetricCancelledShares);
                Assert.Equal(award.PerformanceCycleSegments.First().PerformanceMetricSegments.First().MetricIncrementalShares, reload.PerformanceCycleSegments.First().PerformanceMetricSegments.First().MetricIncrementalShares);
                Assert.Equal(award.PerformanceCycleSegments.First().PerformanceMetricSegments.First().MetricNumber, reload.PerformanceCycleSegments.First().PerformanceMetricSegments.First().MetricNumber);
                Assert.Equal(award.PerformanceCycleSegments.First().PerformanceMetricSegments.First().MetricTargetShares, reload.PerformanceCycleSegments.First().PerformanceMetricSegments.First().MetricTargetShares);
                Assert.Equal(award.PerformanceCycleSegments.First().PerformanceMetricSegments.First().PercentOfCycleSegmentShares, reload.PerformanceCycleSegments.First().PerformanceMetricSegments.First().PercentOfCycleSegmentShares);
                Assert.Equal(award.PerformanceCycleSegments.First().PerformanceMetricSegments.First().ProcessedDate, reload.PerformanceCycleSegments.First().PerformanceMetricSegments.First().ProcessedDate);
            }
            finally
            {
                gen.CleanupCreatedAwards(companyId, equityHolderId, rsAwardId, Database);
            }
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GeneralUpdatePerfRSTest()
        {
            // this is a general test of the repo. the repo will be exercised much more in the individual award type persistence operations

            var gen = new AwardDataGenerator();
            var uid = "#generalperfrsdummy#";
            int companyId = 153774; // QA-Diablo Unit Test Only
            int equityHolderId = 3765329; // Joe Shmoe
            int userId = SessionScaffolder.GetUserId("TAUTOMATION");

            var baseAward = new CPSUB();
            var originalAward = (CPSUB)gen.CreateDummyPerformanceRestrictedAward(equityHolderId, companyId, uid, baseAward);
            originalAward.GrantStatus = GrantStatus.Pending;
            originalAward.AwardComment = "test comment";
            originalAward.AwardLabels = new List<string>() { "Better", "Worse" };
            originalAward.CancelledShares = 0;
            originalAward.CompanyId = companyId;
            originalAward.EmployeeAwardAccountingMethod = EmployeeAwardAccountingMethod.Variable;
            originalAward.EquityHolder = new EquityHolder() { Id = equityHolderId };
            originalAward.ExpenseStartType = ExpenseStartType.VestingStartDate;
            originalAward.GrantActionDate = DateTime.Now.Date.AddDays(10);
            originalAward.GrantActionSetup = GrantActionSetup.AcceptanceRequested;
            originalAward.GrantPackageCode = "GPC";
            originalAward.RetirementEligibilityDate = DateTime.Now.Date.AddYears(20);
            originalAward.SpecialInstructions = SpecialInstructions.NoReporting;
            originalAward.SystemEntryDate = originalAward.AccountingCreateDate;
            originalAward.VestingStartDate = originalAward.GrantDate.AddDays(1);
            originalAward.VestingStopDate = originalAward.GrantDate.AddYears(4);
            originalAward.PerformanceSchedule = "Conversion Schedule";
            originalAward.MinimumPerformanceFactor = 2;
            originalAward.MaximumPerformanceFactor = 125;
            originalAward.TargetSharesGranted = originalAward.SharesGranted;
            originalAward.SharesScheduledToVest = 0;
            originalAward.SharesWithheldForTaxes = 0;
            originalAward.PerformanceAwardType = PerformanceAwardType.Banking;
            originalAward.PerformanceTreatmentType = PerformanceTreatmentType.Market;

            originalAward.PlanProvisionOverride = new PlanProvisionOverride() { AccelerateCalendarYears = 5, AccelerateVesting = true, AllowEarlyExercise = true, RequireExerciseApproval = true };
            originalAward.FairValueOverrides.Add(new AwardFairValueOverride()
            {
                AsOfDate = DateTime.Now.Date,
                FairMarketValue = 5,
                FairValue = 7,
                PurchasePrice = 11,
                TrancheDate = new DateTime(2011, 1, 1)
            });
            originalAward.ExpenseOverrides.Add(new ExpenseOverride()
            {
                AsOfDate = DateTime.Now.Date,
                CommonEquivalentExpenseToDate = 11,
                ExpenseToDate = 12,
                VestedExpense = 2
            });
            originalAward.ForfeitureRateOverrides.Add(new ForfeitureRateOverride()
            {
                AsOfDate = DateTime.Now.Date,
                AllExperienceGroups = true,
                AllVestingYears = true,
                BeginDate = DateTime.Now.Date.AddYears(1),
                ForfeiturePercentage = 11,
                VestingYears = 2
            });
            originalAward.ServicePeriodOverrides.Add(new ServicePeriodOverride()
            {
                AsOfDate = DateTime.Now.Date,
                RecognizeUnamortizedExpenseStraightline = true,
                ServicePeriodEndDate = DateTime.Now.Date.AddMonths(9).AddYears(4)
            });


            baseAward = new CPSUB();
            var updatedAward = (CPSUB)gen.CreateDummyPerformanceRestrictedAward(equityHolderId, companyId, uid, baseAward);
            updatedAward.GrantStatus = GrantStatus.Active;
            updatedAward.AwardComment = "test comment2";
            updatedAward.AwardLabels = new List<string>() { "Worst" };
            updatedAward.CancelledShares = 0;
            updatedAward.CompanyId = companyId;
            updatedAward.EmployeeAwardAccountingMethod = EmployeeAwardAccountingMethod.Fixed;
            updatedAward.EquityHolder = new EquityHolder() { Id = equityHolderId };
            updatedAward.ExpenseStartType = ExpenseStartType.VestingStartDate;
            updatedAward.GrantActionDate = DateTime.Now.Date.AddDays(11);
            updatedAward.GrantActionSetup = GrantActionSetup.Acknowledgement;
            updatedAward.GrantPackageCode = "CODE";
            updatedAward.RetirementEligibilityDate = DateTime.Now.Date.AddYears(19);
            updatedAward.SpecialInstructions = SpecialInstructions.Bypass;
            updatedAward.SystemEntryDate = updatedAward.AccountingCreateDate;
            updatedAward.VestingStartDate = DateTime.Now.Date.AddDays(2);
            updatedAward.VestingStopDate = DateTime.Now.Date.AddDays(2).AddYears(4);
            updatedAward.PerformanceSchedule = "Conversion Schedule";
            updatedAward.MinimumPerformanceFactor = 2;
            updatedAward.MaximumPerformanceFactor = 125;
            updatedAward.TargetSharesGranted = updatedAward.SharesGranted;
            updatedAward.SharesScheduledToVest = 0;
            updatedAward.SharesWithheldForTaxes = 0;
            updatedAward.PerformanceAwardType = PerformanceAwardType.Banking;
            updatedAward.PerformanceTreatmentType = PerformanceTreatmentType.Market;

            updatedAward.PerformanceCycleSegments.First().CycleBeginDate = updatedAward.VestingStartDate.AddDays(1);
            updatedAward.PerformanceCycleSegments.First().CycleEndDate = updatedAward.VestingStopDate.GetValueOrDefault();

            updatedAward.PlanProvisionOverride = new PlanProvisionOverride() { AccelerateCalendarYears = 7, AccelerateVesting = false, AllowEarlyExercise = false, RequireExerciseApproval = false };
            updatedAward.FairValueOverrides.Add(new AwardFairValueOverride()
            {
                AsOfDate = DateTime.Now.Date,
                FairMarketValue = 4,
                FairValue = 8,
                PurchasePrice = 12,
                TrancheDate = new DateTime(2011, 1, 1)
            });
            updatedAward.ExpenseOverrides.Add(new ExpenseOverride()
            {
                AsOfDate = DateTime.Now.Date,
                CommonEquivalentExpenseToDate = 12,
                ExpenseToDate = 13,
                VestedExpense = 3
            });
            updatedAward.ForfeitureRateOverrides.Add(new ForfeitureRateOverride()
            {
                AsOfDate = DateTime.Now.Date,
                AllExperienceGroups = false,
                AllVestingYears = false,
                BeginDate = DateTime.Now.Date.AddYears(2),
                ForfeiturePercentage = 12,
                VestingYears = 3
            });
            updatedAward.ServicePeriodOverrides.Add(new ServicePeriodOverride()
            {
                AsOfDate = DateTime.Now.Date,
                RecognizeUnamortizedExpenseStraightline = false,
                ServicePeriodBeginDate = DateTime.Now.Date.AddMonths(2),
                ServicePeriodEndDate = DateTime.Now.Date.AddMonths(8).AddYears(3)
            });

            try
            {
                var result = AwardRepository.CreatePerformanceRestrictedAward(companyId, userId, originalAward);
                Assert.True(result.Successful);
                var id = result.CreatedIds.First();

                AwardRepository.CreateRestrictedAwardBankingSchedule(result.CreatedIds.First(), userId); // our generic save test is banking model, so do that
                // need vesting schedules to test perf segments
                AwardRepository.CreateVestingSchedules(result.CreatedIds.First(), userId, "RS");

                if (!originalAward.AwardType.IsBankingModel(originalAward.PerformanceAwardType))
                {
                    AwardRepository.CreateRestrictedAwardPerformanceSchedules(id, userId, originalAward.MinimumPerformanceFactor.GetValueOrDefault(), originalAward.MaximumPerformanceFactor.GetValueOrDefault(), originalAward.MetricName);
                }

                AwardRepository.CreateRestrictedAwardBankingSchedule(id, userId); // our generic save test is banking model, so do that
                
                updatedAward.Id = id;
                result = AwardRepository.UpdatePerformanceRestrictedAward(companyId, userId, updatedAward);
                Assert.True(result.Successful);

                AwardRepository.CreateVestingSchedules(id, userId, "RS");

                if (!originalAward.AwardType.IsBankingModel(originalAward.PerformanceAwardType))
                {
                    AwardRepository.CreateRestrictedAwardPerformanceSchedules(id, userId, updatedAward.MinimumPerformanceFactor.GetValueOrDefault(), updatedAward.MaximumPerformanceFactor.GetValueOrDefault(), updatedAward.MetricName);
                }

                AwardRepository.CreateRestrictedAwardBankingSchedule(id, userId); // our generic save test is banking model, so do that

                // reload the award and verify
                var reload = (CPSUB)AwardRepository.GetPerformanceRestrictedAward(companyId, result.CreatedIds.First());
                Assert.Equal(updatedAward.PlanProvisionOverride.AccelerateCalendarYears, reload.PlanProvisionOverride.AccelerateCalendarYears);
                Assert.Equal(updatedAward.PlanProvisionOverride.AccelerateVesting, reload.PlanProvisionOverride.AccelerateVesting);
                Assert.False(reload.PlanProvisionOverride.AllowEarlyExercise); // early exer unsupported for awards
                Assert.False(reload.PlanProvisionOverride.RequireExerciseApproval); // unsupported for awards
                Assert.Equal(updatedAward.GrantStatus, reload.GrantStatus);
                Assert.Equal(updatedAward.SharesGranted, reload.SharesGranted);
                Assert.Equal(updatedAward.AccountingCreateDate, reload.AccountingCreateDate);
                Assert.Equal(updatedAward.AwardComment, reload.AwardComment);
                Assert.Equal(updatedAward.AwardNumber, reload.AwardNumber);
                Assert.Equal(updatedAward.AwardLabels.Count, reload.AwardLabels.Count);
                Assert.Equal(updatedAward.AwardType, reload.AwardType);
                Assert.Equal(updatedAward.AwardSuspensionType, reload.AwardSuspensionType);
                Assert.Equal(updatedAward.CancelledShares, reload.CancelledShares);
                Assert.Equal(updatedAward.CompanyId, reload.CompanyId);
                Assert.Equal(updatedAward.EmployeeAwardAccountingMethod, reload.EmployeeAwardAccountingMethod);
                Assert.Equal(updatedAward.EquityHolder.Id, reload.EquityHolder.Id);
                Assert.Equal(updatedAward.ExpenseStartType, reload.ExpenseStartType);
                Assert.Equal(updatedAward.GrantActionDate, reload.GrantActionDate);
                Assert.Equal(updatedAward.GrantActionSetup, reload.GrantActionSetup);
                Assert.Equal(updatedAward.GrantActionStatus, reload.GrantActionStatus);
                Assert.Equal(updatedAward.GrantDate, reload.GrantDate);
                Assert.Equal(updatedAward.GrantPackageCode, reload.GrantPackageCode);
                Assert.Equal(updatedAward.LinkedCancelledGrantId, reload.LinkedCancelledGrantId);
                Assert.Equal(updatedAward.LinkedReGrantId, reload.LinkedReGrantId);
                Assert.Equal(updatedAward.PlanId, reload.PlanId);
                Assert.Equal(updatedAward.RetirementEligibilityDate, reload.RetirementEligibilityDate);
                Assert.Equal(10, reload.ShareBalance); // normally 0 for a repo test, but we made vesting schedules
                Assert.Equal(updatedAward.SpecialInstructions, reload.SpecialInstructions);
                Assert.Equal(updatedAward.SuspenseEffectiveDate, reload.SuspenseEffectiveDate);
                Assert.Equal(updatedAward.SuspenseReleaseDate, reload.SuspenseReleaseDate);
                Assert.NotEqual(updatedAward.SystemEntryDate, reload.SystemEntryDate);
                Assert.NotEqual(updatedAward.VestingScheduleId, reload.VestingScheduleId); // means one got created
                Assert.Equal(updatedAward.VestingStartDate, reload.VestingStartDate);
                Assert.Equal(updatedAward.VestingStopDate, reload.VestingStopDate); // perf tacks on a day
                Assert.Equal(updatedAward.VestingTemplateId, reload.VestingTemplateId);
                Assert.Equal(updatedAward.PerformanceAwardType, reload.PerformanceAwardType);
                Assert.Equal(updatedAward.PerformanceTreatmentType, reload.PerformanceTreatmentType);
                Assert.Equal(updatedAward.FairValueOverrides.First().AsOfDate, reload.FairValueOverrides.First().AsOfDate);
                Assert.Equal(updatedAward.FairValueOverrides.First().FairMarketValue, reload.FairValueOverrides.First().FairMarketValue);
                Assert.Equal(updatedAward.FairValueOverrides.First().FairValue, reload.FairValueOverrides.First().FairValue);
                Assert.Equal(updatedAward.FairValueOverrides.First().PurchasePrice, reload.FairValueOverrides.First().PurchasePrice);
                Assert.Equal(updatedAward.FairValueOverrides.First().TrancheDate, reload.FairValueOverrides.First().TrancheDate);
                Assert.Equal(updatedAward.ExpenseOverrides.First().AsOfDate, reload.ExpenseOverrides.First().AsOfDate);
                Assert.Equal(updatedAward.ExpenseOverrides.First().CommonEquivalentExpenseToDate, reload.ExpenseOverrides.First().CommonEquivalentExpenseToDate);
                Assert.Equal(updatedAward.ExpenseOverrides.First().ExpenseToDate, reload.ExpenseOverrides.First().ExpenseToDate);
                Assert.Equal(updatedAward.ExpenseOverrides.First().VestedExpense, reload.ExpenseOverrides.First().VestedExpense);
                Assert.Equal(updatedAward.ForfeitureRateOverrides.First().AsOfDate, reload.ForfeitureRateOverrides.First().AsOfDate);
                Assert.Equal(updatedAward.ForfeitureRateOverrides.First().AllExperienceGroups, reload.ForfeitureRateOverrides.First().AllExperienceGroups);
                Assert.Equal(updatedAward.ForfeitureRateOverrides.First().AllVestingYears, reload.ForfeitureRateOverrides.First().AllVestingYears);
                Assert.Equal(updatedAward.ForfeitureRateOverrides.First().BeginDate, reload.ForfeitureRateOverrides.First().BeginDate);
                Assert.Equal(updatedAward.ForfeitureRateOverrides.First().ExperienceGroup, reload.ForfeitureRateOverrides.First().ExperienceGroup);
                Assert.Equal(updatedAward.ForfeitureRateOverrides.First().ForfeiturePercentage, reload.ForfeitureRateOverrides.First().ForfeiturePercentage);
                Assert.Equal(updatedAward.ForfeitureRateOverrides.First().StatisticalForfeiturePercentage, reload.ForfeitureRateOverrides.First().StatisticalForfeiturePercentage);
                Assert.Equal(updatedAward.ForfeitureRateOverrides.First().VestingYears, reload.ForfeitureRateOverrides.First().VestingYears);
                Assert.Equal(updatedAward.ServicePeriodOverrides.First().AsOfDate, reload.ServicePeriodOverrides.First().AsOfDate);
                Assert.Equal(updatedAward.ServicePeriodOverrides.First().RecognizeUnamortizedExpenseStraightline, reload.ServicePeriodOverrides.First().RecognizeUnamortizedExpenseStraightline);
                Assert.Equal(updatedAward.ServicePeriodOverrides.First().ServicePeriodBeginDate, reload.ServicePeriodOverrides.First().ServicePeriodBeginDate);
                Assert.Equal(updatedAward.ServicePeriodOverrides.First().ServicePeriodEndDate, reload.ServicePeriodOverrides.First().ServicePeriodEndDate);
                Assert.Equal(updatedAward.PerformanceSchedule, reload.PerformanceSchedule);
                Assert.Equal(updatedAward.TargetSharesGranted, reload.TargetSharesGranted);
                Assert.Equal(0, reload.SharesScheduledToVest); // this is really vested shares, therefore 0 until vest date
                Assert.Equal(updatedAward.SharesCancelledDueToPerformance, reload.SharesCancelledDueToPerformance);
                Assert.Equal(updatedAward.IncrementalShares, reload.IncrementalShares);
                Assert.Equal(0, reload.ActualSharesEarned); // updatedAward has not vested
                Assert.Equal(updatedAward.SharesWithheldForTaxes, reload.SharesWithheldForTaxes);
                Assert.Equal(updatedAward.PerformanceCycleSegments.Count, reload.PerformanceCycleSegments.Count);
                Assert.Equal(updatedAward.PerformanceCycleSegments.First().BankedSharesForCycle, reload.PerformanceCycleSegments.First().BankedSharesForCycle);
                Assert.Equal(updatedAward.PerformanceCycleSegments.First().CycleBeginDate, reload.PerformanceCycleSegments.First().CycleBeginDate); // oracle increments the day
                Assert.Equal(updatedAward.PerformanceCycleSegments.First().CycleEndDate, reload.PerformanceCycleSegments.First().CycleEndDate);
                Assert.Equal(updatedAward.PerformanceCycleSegments.First().CycleIncrementalShares, reload.PerformanceCycleSegments.First().CycleIncrementalShares);
                Assert.Equal(updatedAward.PerformanceCycleSegments.First().CycleLength, reload.PerformanceCycleSegments.First().CycleLength);
                Assert.Equal(updatedAward.PerformanceCycleSegments.First().CycleNumber, reload.PerformanceCycleSegments.First().CycleNumber);
                Assert.Equal(updatedAward.PerformanceCycleSegments.First().CycleSharesCancelled, reload.PerformanceCycleSegments.First().CycleSharesCancelled);
                Assert.Equal(updatedAward.PerformanceCycleSegments.First().CycleTargetShares, reload.PerformanceCycleSegments.First().CycleTargetShares);
                Assert.Equal(updatedAward.PerformanceCycleSegments.First().PercentSharesGranted, reload.PerformanceCycleSegments.First().PercentSharesGranted);
                Assert.Equal(updatedAward.PerformanceCycleSegments.First().PerformanceMetricSegments.Count, reload.PerformanceCycleSegments.First().PerformanceMetricSegments.Count);
                Assert.Equal(updatedAward.PerformanceCycleSegments.First().PerformanceMetricSegments.First().MetricName, reload.PerformanceCycleSegments.First().PerformanceMetricSegments.First().MetricName);
                Assert.Equal(updatedAward.PerformanceCycleSegments.First().PerformanceMetricSegments.First().ActualPerformanceFactor, reload.PerformanceCycleSegments.First().PerformanceMetricSegments.First().ActualPerformanceFactor);
                Assert.Equal(updatedAward.PerformanceCycleSegments.First().PerformanceMetricSegments.First().MaximumPerformanceFactor, reload.PerformanceCycleSegments.First().PerformanceMetricSegments.First().MaximumPerformanceFactor);
                Assert.Equal(updatedAward.PerformanceCycleSegments.First().PerformanceMetricSegments.First().MinimumPerformanceFactor, reload.PerformanceCycleSegments.First().PerformanceMetricSegments.First().MinimumPerformanceFactor);
                Assert.Equal(updatedAward.PerformanceCycleSegments.First().PerformanceMetricSegments.First().MetricCancelledShares, reload.PerformanceCycleSegments.First().PerformanceMetricSegments.First().MetricCancelledShares);
                Assert.Equal(updatedAward.PerformanceCycleSegments.First().PerformanceMetricSegments.First().MetricIncrementalShares, reload.PerformanceCycleSegments.First().PerformanceMetricSegments.First().MetricIncrementalShares);
                Assert.Equal(updatedAward.PerformanceCycleSegments.First().PerformanceMetricSegments.First().MetricNumber, reload.PerformanceCycleSegments.First().PerformanceMetricSegments.First().MetricNumber);
                Assert.Equal(updatedAward.PerformanceCycleSegments.First().PerformanceMetricSegments.First().MetricTargetShares, reload.PerformanceCycleSegments.First().PerformanceMetricSegments.First().MetricTargetShares);
                Assert.Equal(updatedAward.PerformanceCycleSegments.First().PerformanceMetricSegments.First().PercentOfCycleSegmentShares, reload.PerformanceCycleSegments.First().PerformanceMetricSegments.First().PercentOfCycleSegmentShares);
                Assert.Equal(updatedAward.PerformanceCycleSegments.First().PerformanceMetricSegments.First().ProcessedDate, reload.PerformanceCycleSegments.First().PerformanceMetricSegments.First().ProcessedDate);
            }
            finally
            {
                gen.CleanupCreatedAwards(companyId, equityHolderId, uid, Database);
            }
        }
        
        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GeneralCreatePerfPIUTest()
        {
            // this is a general test of the repo. the repo will be exercised much more in the individual award type persistence operations

            var gen = new AwardDataGenerator();
            var uid = "#generalperfpiudummy#";
            int companyId = 153774; // QA-Diablo Unit Test Only
            int equityHolderId = 3765329; // Joe Shmoe
            int userId = SessionScaffolder.GetUserId("TAUTOMATION");

            var baseAward = new PPIU();
            var award = (PPIU)gen.CreateDummyPerformanceRestrictedAward(equityHolderId, companyId, uid, baseAward);
            award.GrantStatus = GrantStatus.Pending;
            award.AwardComment = "test comment";
            award.AwardLabels = new List<string>() { "Better", "Worse" };
            award.CancelledShares = 0;
            award.CompanyId = companyId;
            award.EmployeeAwardAccountingMethod = EmployeeAwardAccountingMethod.Variable;
            award.EquityHolder = new EquityHolder() { Id = equityHolderId };
            award.ExpenseStartType = ExpenseStartType.VestingStartDate;
            award.GrantActionDate = DateTime.Now.Date.AddDays(10);
            award.GrantActionSetup = GrantActionSetup.AcceptanceRequested;
            award.GrantPackageCode = "GPC";
            award.RetirementEligibilityDate = DateTime.Now.Date.AddYears(20);
            award.SpecialInstructions = SpecialInstructions.NoReporting;
            award.SystemEntryDate = award.AccountingCreateDate;
            award.VestingStartDate = award.GrantDate;
            award.VestingStopDate = award.GrantDate.Date.AddYears(4);
            award.PerformanceSchedule = "Conversion Schedule";
            award.MetricName =  "Conversion Schedule";
            award.PerformanceAwardType = PerformanceAwardType.Banking;
            award.MinimumPerformanceFactor = 2;
            award.MaximumPerformanceFactor = 125;
            award.TargetSharesGranted = award.SharesGranted;
            award.SharesScheduledToVest = 0;
            award.SharesWithheldForTaxes = 0;
            award.PerformanceAwardType = PerformanceAwardType.Banking;
            award.PerformanceTreatmentType = PerformanceTreatmentType.Market;

            award.PlanProvisionOverride = new PlanProvisionOverride() { AccelerateCalendarYears = 5, AccelerateVesting = true, AllowEarlyExercise = true, RequireExerciseApproval = true };
            award.FairValueOverrides.Add(new AwardFairValueOverride()
            {
                AsOfDate = DateTime.Now.Date,
                FairMarketValue = 5,
                FairValue = 7,
                PurchasePrice = 11,
                TrancheDate = new DateTime(2011, 1, 1)
            });
            award.ExpenseOverrides.Add(new ExpenseOverride()
            {
                AsOfDate = DateTime.Now.Date,
                CommonEquivalentExpenseToDate = 11,
                ExpenseToDate = 12,
                VestedExpense = 2
            });
            award.ForfeitureRateOverrides.Add(new ForfeitureRateOverride()
            {
                AsOfDate = DateTime.Now.Date,
                AllExperienceGroups = true,
                AllVestingYears = true,
                BeginDate = DateTime.Now.Date.AddYears(1),
                ForfeiturePercentage = 11,
                VestingYears = 2
            });
            award.ServicePeriodOverrides.Add(new ServicePeriodOverride()
            {
                AsOfDate = DateTime.Now.Date,
                RecognizeUnamortizedExpenseStraightline = true,
                ServicePeriodEndDate = DateTime.Now.Date.AddMonths(9).AddYears(4)
            });

            int rsAwardId = 0;

            try
            {
                var result = AwardRepository.CreatePerformanceRestrictedAward(companyId, userId, award);
                Assert.True(result.Successful);

                rsAwardId = result.CreatedIds.First();

                // need vesting schedules to test perf segments
                AwardRepository.CreateVestingSchedules(rsAwardId, userId, "RS");


                if (!award.AwardType.IsBankingModel(award.PerformanceAwardType))
                {
                    AwardRepository.CreateRestrictedAwardPerformanceSchedules(rsAwardId, userId, award.MinimumPerformanceFactor.GetValueOrDefault(), award.MaximumPerformanceFactor.GetValueOrDefault(), award.MetricName);
                }
                
                AwardRepository.CreateRestrictedAwardBankingSchedule(rsAwardId, userId); // our generic save test is banking model, so do that
                
                // reload the award and verify
                var reload = (PPIU)AwardRepository.GetPerformanceRestrictedAward(companyId, result.CreatedIds.First());
                Assert.Equal(award.PlanProvisionOverride.AccelerateCalendarYears, reload.PlanProvisionOverride.AccelerateCalendarYears);
                Assert.Equal(award.PlanProvisionOverride.AccelerateVesting, reload.PlanProvisionOverride.AccelerateVesting);
                Assert.False(reload.PlanProvisionOverride.AllowEarlyExercise); // early exer unsupported for awards
                Assert.False(reload.PlanProvisionOverride.RequireExerciseApproval); // unsupported for awards
                Assert.Equal(award.GrantStatus, reload.GrantStatus);
                Assert.Equal(award.SharesGranted, reload.SharesGranted);
                Assert.Equal(award.AccountingCreateDate, reload.AccountingCreateDate);
                Assert.Equal(award.AwardComment, reload.AwardComment);
                Assert.Equal(award.AwardNumber, reload.AwardNumber);
                Assert.Equal(award.AwardLabels.Count, reload.AwardLabels.Count);
                Assert.Equal(award.AwardType, reload.AwardType);
                Assert.Equal(award.AwardSuspensionType, reload.AwardSuspensionType);
                Assert.Equal(award.CancelledShares, reload.CancelledShares);
                Assert.Equal(award.CompanyId, reload.CompanyId);
                Assert.Equal(award.EmployeeAwardAccountingMethod, reload.EmployeeAwardAccountingMethod);
                Assert.Equal(award.EquityHolder.Id, reload.EquityHolder.Id);
                Assert.Equal(award.ExpenseStartType, reload.ExpenseStartType);
                Assert.Equal(award.GrantActionDate, reload.GrantActionDate);
                Assert.Equal(award.GrantActionSetup, reload.GrantActionSetup);
                Assert.Equal(award.GrantActionStatus, reload.GrantActionStatus);
                Assert.Equal(award.GrantDate, reload.GrantDate);
                Assert.Equal(award.GrantPackageCode, reload.GrantPackageCode);
                Assert.Equal(award.LinkedCancelledGrantId, reload.LinkedCancelledGrantId);
                Assert.Equal(award.LinkedReGrantId, reload.LinkedReGrantId);
                Assert.Equal(award.PlanId, reload.PlanId);
                Assert.Equal(award.RetirementEligibilityDate, reload.RetirementEligibilityDate);
                Assert.Equal(10, reload.ShareBalance); // normally 0 for a repo test, but we made vesting schedules
                Assert.Equal(award.SpecialInstructions, reload.SpecialInstructions);
                Assert.Equal(award.SuspenseEffectiveDate, reload.SuspenseEffectiveDate);
                Assert.Equal(award.SuspenseReleaseDate, reload.SuspenseReleaseDate);
                Assert.NotEqual(award.SystemEntryDate, reload.SystemEntryDate);
                Assert.NotEqual(award.VestingScheduleId, reload.VestingScheduleId); // means one got created
                Assert.Equal(award.VestingStartDate, reload.VestingStartDate);
                Assert.Equal(award.VestingStopDate, reload.VestingStopDate); // perf tacks on a day
                Assert.Equal(award.VestingTemplateId, reload.VestingTemplateId);
                Assert.Equal(award.PerformanceAwardType, reload.PerformanceAwardType);
                Assert.Equal(award.PerformanceTreatmentType, reload.PerformanceTreatmentType);
                Assert.Equal(award.FairValueOverrides.First().AsOfDate, reload.FairValueOverrides.First().AsOfDate);
                Assert.Equal(award.FairValueOverrides.First().FairMarketValue, reload.FairValueOverrides.First().FairMarketValue);
                Assert.Equal(award.FairValueOverrides.First().FairValue, reload.FairValueOverrides.First().FairValue);
                Assert.Equal(award.FairValueOverrides.First().PurchasePrice, reload.FairValueOverrides.First().PurchasePrice);
                Assert.Equal(award.FairValueOverrides.First().TrancheDate, reload.FairValueOverrides.First().TrancheDate);
                Assert.Equal(award.ExpenseOverrides.First().AsOfDate, reload.ExpenseOverrides.First().AsOfDate);
                Assert.Equal(award.ExpenseOverrides.First().CommonEquivalentExpenseToDate, reload.ExpenseOverrides.First().CommonEquivalentExpenseToDate);
                Assert.Equal(award.ExpenseOverrides.First().ExpenseToDate, reload.ExpenseOverrides.First().ExpenseToDate);
                Assert.Equal(award.ExpenseOverrides.First().VestedExpense, reload.ExpenseOverrides.First().VestedExpense);
                Assert.Equal(award.ForfeitureRateOverrides.First().AsOfDate, reload.ForfeitureRateOverrides.First().AsOfDate);
                Assert.Equal(award.ForfeitureRateOverrides.First().AllExperienceGroups, reload.ForfeitureRateOverrides.First().AllExperienceGroups);
                Assert.Equal(award.ForfeitureRateOverrides.First().AllVestingYears, reload.ForfeitureRateOverrides.First().AllVestingYears);
                Assert.Equal(award.ForfeitureRateOverrides.First().BeginDate, reload.ForfeitureRateOverrides.First().BeginDate);
                Assert.Equal(award.ForfeitureRateOverrides.First().ExperienceGroup, reload.ForfeitureRateOverrides.First().ExperienceGroup);
                Assert.Equal(award.ForfeitureRateOverrides.First().ForfeiturePercentage, reload.ForfeitureRateOverrides.First().ForfeiturePercentage);
                Assert.Equal(award.ForfeitureRateOverrides.First().StatisticalForfeiturePercentage, reload.ForfeitureRateOverrides.First().StatisticalForfeiturePercentage);
                Assert.Equal(award.ForfeitureRateOverrides.First().VestingYears, reload.ForfeitureRateOverrides.First().VestingYears);
                Assert.Equal(award.ServicePeriodOverrides.First().AsOfDate, reload.ServicePeriodOverrides.First().AsOfDate);
                Assert.Equal(award.ServicePeriodOverrides.First().RecognizeUnamortizedExpenseStraightline, reload.ServicePeriodOverrides.First().RecognizeUnamortizedExpenseStraightline);
                Assert.Equal(award.ServicePeriodOverrides.First().AsOfDate, reload.ServicePeriodOverrides.First().ServicePeriodBeginDate);
                Assert.Equal(award.ServicePeriodOverrides.First().ServicePeriodEndDate, reload.ServicePeriodOverrides.First().ServicePeriodEndDate);
                //Assert.Equal(5, reload.MinimumPerformanceFactor); // since this is banking it's pulled from segments
                //Assert.Equal(125, reload.MaximumPerformanceFactor);// since this is banking it's pulled from segments
                Assert.Equal(award.PerformanceSchedule, reload.PerformanceSchedule);
                Assert.Equal(award.TargetSharesGranted, reload.TargetSharesGranted);
                Assert.Equal(0, reload.SharesScheduledToVest); // this is really vested shares, therefore 0 until vest date
                Assert.Equal(award.SharesCancelledDueToPerformance, reload.SharesCancelledDueToPerformance);
                Assert.Equal(award.IncrementalShares, reload.IncrementalShares);
                Assert.Equal(0, reload.ActualSharesEarned); // award has not vested
                Assert.Equal(award.SharesWithheldForTaxes, reload.SharesWithheldForTaxes);
                Assert.Equal(award.PerformanceCycleSegments.Count, reload.PerformanceCycleSegments.Count);
                Assert.Equal(award.PerformanceCycleSegments.First().BankedSharesForCycle, reload.PerformanceCycleSegments.First().BankedSharesForCycle);
                Assert.Equal(award.PerformanceCycleSegments.First().CycleBeginDate, reload.PerformanceCycleSegments.First().CycleBeginDate); // oracle increments the day
                Assert.Equal(award.PerformanceCycleSegments.First().CycleEndDate, reload.PerformanceCycleSegments.First().CycleEndDate);
                Assert.Equal(award.PerformanceCycleSegments.First().CycleIncrementalShares, reload.PerformanceCycleSegments.First().CycleIncrementalShares);
                Assert.Equal(award.PerformanceCycleSegments.First().CycleLength, reload.PerformanceCycleSegments.First().CycleLength);
                Assert.Equal(award.PerformanceCycleSegments.First().CycleNumber, reload.PerformanceCycleSegments.First().CycleNumber);
                Assert.Equal(award.PerformanceCycleSegments.First().CycleSharesCancelled, reload.PerformanceCycleSegments.First().CycleSharesCancelled);
                Assert.Equal(award.PerformanceCycleSegments.First().CycleTargetShares, reload.PerformanceCycleSegments.First().CycleTargetShares);
                Assert.Equal(award.PerformanceCycleSegments.First().PercentSharesGranted, reload.PerformanceCycleSegments.First().PercentSharesGranted);
                Assert.Equal(award.PerformanceCycleSegments.First().PerformanceMetricSegments.Count, reload.PerformanceCycleSegments.First().PerformanceMetricSegments.Count);
                Assert.Equal(award.PerformanceCycleSegments.First().PerformanceMetricSegments.First().MetricName, reload.PerformanceCycleSegments.First().PerformanceMetricSegments.First().MetricName);
                Assert.Equal(award.PerformanceCycleSegments.First().PerformanceMetricSegments.First().ActualPerformanceFactor, reload.PerformanceCycleSegments.First().PerformanceMetricSegments.First().ActualPerformanceFactor);
                Assert.Equal(award.PerformanceCycleSegments.First().PerformanceMetricSegments.First().MaximumPerformanceFactor, reload.PerformanceCycleSegments.First().PerformanceMetricSegments.First().MaximumPerformanceFactor);
                Assert.Equal(award.PerformanceCycleSegments.First().PerformanceMetricSegments.First().MinimumPerformanceFactor, reload.PerformanceCycleSegments.First().PerformanceMetricSegments.First().MinimumPerformanceFactor);
                Assert.Equal(award.PerformanceCycleSegments.First().PerformanceMetricSegments.First().MetricCancelledShares, reload.PerformanceCycleSegments.First().PerformanceMetricSegments.First().MetricCancelledShares);
                Assert.Equal(award.PerformanceCycleSegments.First().PerformanceMetricSegments.First().MetricIncrementalShares, reload.PerformanceCycleSegments.First().PerformanceMetricSegments.First().MetricIncrementalShares);
                Assert.Equal(award.PerformanceCycleSegments.First().PerformanceMetricSegments.First().MetricNumber, reload.PerformanceCycleSegments.First().PerformanceMetricSegments.First().MetricNumber);
                Assert.Equal(award.PerformanceCycleSegments.First().PerformanceMetricSegments.First().MetricTargetShares, reload.PerformanceCycleSegments.First().PerformanceMetricSegments.First().MetricTargetShares);
                Assert.Equal(award.PerformanceCycleSegments.First().PerformanceMetricSegments.First().PercentOfCycleSegmentShares, reload.PerformanceCycleSegments.First().PerformanceMetricSegments.First().PercentOfCycleSegmentShares);
                Assert.Equal(award.PerformanceCycleSegments.First().PerformanceMetricSegments.First().ProcessedDate, reload.PerformanceCycleSegments.First().PerformanceMetricSegments.First().ProcessedDate);
            }
            finally
            {
                gen.CleanupCreatedAwards(companyId, equityHolderId, rsAwardId, Database);
            }
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GeneralUpdatePerfPIUTest()
        {
            // this is a general test of the repo. the repo will be exercised much more in the individual award type persistence operations

            var gen = new AwardDataGenerator();
            var uid = "#generalperfpiudummy#";
            int companyId = 153774; // QA-Diablo Unit Test Only
            int equityHolderId = 3765329; // Joe Shmoe
            int userId = SessionScaffolder.GetUserId("TAUTOMATION");

            var baseAward = new PPIU();
            var originalAward = (PPIU)gen.CreateDummyPerformanceRestrictedAward(equityHolderId, companyId, uid, baseAward);
            originalAward.GrantStatus = GrantStatus.Pending;
            originalAward.AwardComment = "test comment";
            originalAward.AwardLabels = new List<string>() { "Better", "Worse" };
            originalAward.CancelledShares = 0;
            originalAward.CompanyId = companyId;
            originalAward.EmployeeAwardAccountingMethod = EmployeeAwardAccountingMethod.Variable;
            originalAward.EquityHolder = new EquityHolder() { Id = equityHolderId };
            originalAward.ExpenseStartType = ExpenseStartType.VestingStartDate;
            originalAward.GrantActionDate = DateTime.Now.Date.AddDays(10);
            originalAward.GrantActionSetup = GrantActionSetup.AcceptanceRequested;
            originalAward.GrantPackageCode = "GPC";
            originalAward.RetirementEligibilityDate = DateTime.Now.Date.AddYears(20);
            originalAward.SpecialInstructions = SpecialInstructions.NoReporting;
            originalAward.SystemEntryDate = originalAward.AccountingCreateDate;
            originalAward.VestingStartDate = originalAward.GrantDate.AddDays(1);
            originalAward.VestingStopDate = originalAward.GrantDate.AddYears(4);
            originalAward.PerformanceSchedule = "Conversion Schedule";
            originalAward.MinimumPerformanceFactor = 2;
            originalAward.MaximumPerformanceFactor = 125;
            originalAward.TargetSharesGranted = originalAward.SharesGranted;
            originalAward.SharesScheduledToVest = 0;
            originalAward.SharesWithheldForTaxes = 0;
            originalAward.PerformanceAwardType = PerformanceAwardType.Banking;
            originalAward.PerformanceTreatmentType = PerformanceTreatmentType.Market;

            originalAward.PlanProvisionOverride = new PlanProvisionOverride() { AccelerateCalendarYears = 5, AccelerateVesting = true, AllowEarlyExercise = true, RequireExerciseApproval = true };
            originalAward.FairValueOverrides.Add(new AwardFairValueOverride()
            {
                AsOfDate = DateTime.Now.Date,
                FairMarketValue = 5,
                FairValue = 7,
                PurchasePrice = 11,
                TrancheDate = new DateTime(2011, 1, 1)
            });
            originalAward.ExpenseOverrides.Add(new ExpenseOverride()
            {
                AsOfDate = DateTime.Now.Date,
                CommonEquivalentExpenseToDate = 11,
                ExpenseToDate = 12,
                VestedExpense = 2
            });
            originalAward.ForfeitureRateOverrides.Add(new ForfeitureRateOverride()
            {
                AsOfDate = DateTime.Now.Date,
                AllExperienceGroups = true,
                AllVestingYears = true,
                BeginDate = DateTime.Now.Date.AddYears(1),
                ForfeiturePercentage = 11,
                VestingYears = 2
            });
            originalAward.ServicePeriodOverrides.Add(new ServicePeriodOverride()
            {
                AsOfDate = DateTime.Now.Date,
                RecognizeUnamortizedExpenseStraightline = true,
                ServicePeriodEndDate = DateTime.Now.Date.AddMonths(9).AddYears(4)
            });


            baseAward = new PPIU();
            var updatedAward = (PPIU)gen.CreateDummyPerformanceRestrictedAward(equityHolderId, companyId, uid, baseAward);
            updatedAward.GrantStatus = GrantStatus.Active;
            updatedAward.AwardComment = "test comment2";
            updatedAward.AwardLabels = new List<string>() { "Worst" };
            updatedAward.CancelledShares = 0;
            updatedAward.CompanyId = companyId;
            updatedAward.EmployeeAwardAccountingMethod = EmployeeAwardAccountingMethod.Fixed;
            updatedAward.EquityHolder = new EquityHolder() { Id = equityHolderId };
            updatedAward.ExpenseStartType = ExpenseStartType.VestingStartDate;
            updatedAward.GrantActionDate = DateTime.Now.Date.AddDays(11);
            updatedAward.GrantActionSetup = GrantActionSetup.Acknowledgement;
            updatedAward.GrantPackageCode = "CODE";
            updatedAward.RetirementEligibilityDate = DateTime.Now.Date.AddYears(19);
            updatedAward.SpecialInstructions = SpecialInstructions.Bypass;
            updatedAward.SystemEntryDate = updatedAward.AccountingCreateDate;
            updatedAward.VestingStartDate = DateTime.Now.Date.AddDays(2);
            updatedAward.VestingStopDate = DateTime.Now.Date.AddDays(2).AddYears(4);
            updatedAward.PerformanceSchedule = "Conversion Schedule";
            updatedAward.MinimumPerformanceFactor = 2;
            updatedAward.MaximumPerformanceFactor = 125;
            updatedAward.TargetSharesGranted = updatedAward.SharesGranted;
            updatedAward.SharesScheduledToVest = 0;
            updatedAward.SharesWithheldForTaxes = 0;
            updatedAward.PerformanceAwardType = PerformanceAwardType.Banking;
            updatedAward.PerformanceTreatmentType = PerformanceTreatmentType.Market;

            updatedAward.PerformanceCycleSegments.First().CycleBeginDate = updatedAward.VestingStartDate.AddDays(1);
            updatedAward.PerformanceCycleSegments.First().CycleEndDate = updatedAward.VestingStopDate.GetValueOrDefault();

            updatedAward.PlanProvisionOverride = new PlanProvisionOverride() { AccelerateCalendarYears = 7, AccelerateVesting = false, AllowEarlyExercise = false, RequireExerciseApproval = false };
            updatedAward.FairValueOverrides.Add(new AwardFairValueOverride()
            {
                AsOfDate = DateTime.Now.Date,
                FairMarketValue = 4,
                FairValue = 8,
                PurchasePrice = 12,
                TrancheDate = new DateTime(2011, 1, 1)
            });
            updatedAward.ExpenseOverrides.Add(new ExpenseOverride()
            {
                AsOfDate = DateTime.Now.Date,
                CommonEquivalentExpenseToDate = 12,
                ExpenseToDate = 13,
                VestedExpense = 3
            });
            updatedAward.ForfeitureRateOverrides.Add(new ForfeitureRateOverride()
            {
                AsOfDate = DateTime.Now.Date,
                AllExperienceGroups = false,
                AllVestingYears = false,
                BeginDate = DateTime.Now.Date.AddYears(2),
                ForfeiturePercentage = 12,
                VestingYears = 3
            });
            updatedAward.ServicePeriodOverrides.Add(new ServicePeriodOverride()
            {
                AsOfDate = DateTime.Now.Date,
                RecognizeUnamortizedExpenseStraightline = false,
                ServicePeriodBeginDate = DateTime.Now.Date.AddMonths(2),
                ServicePeriodEndDate = DateTime.Now.Date.AddMonths(8).AddYears(3)
            });

            try
            {
                var result = AwardRepository.CreatePerformanceRestrictedAward(companyId, userId, originalAward);
                Assert.True(result.Successful);
                var id = result.CreatedIds.First();

                AwardRepository.CreateRestrictedAwardBankingSchedule(result.CreatedIds.First(), userId); // our generic save test is banking model, so do that
                // need vesting schedules to test perf segments
                AwardRepository.CreateVestingSchedules(result.CreatedIds.First(), userId, "RS");

                if (!originalAward.AwardType.IsBankingModel(originalAward.PerformanceAwardType))
                {
                    AwardRepository.CreateRestrictedAwardPerformanceSchedules(id, userId, originalAward.MinimumPerformanceFactor.GetValueOrDefault(), originalAward.MaximumPerformanceFactor.GetValueOrDefault(), originalAward.MetricName);
                }

                AwardRepository.CreateRestrictedAwardBankingSchedule(id, userId); // our generic save test is banking model, so do that
                
                updatedAward.Id = id;
                result = AwardRepository.UpdatePerformanceRestrictedAward(companyId, userId, updatedAward);
                Assert.True(result.Successful);

                AwardRepository.CreateVestingSchedules(id, userId, "RS");

                if (!originalAward.AwardType.IsBankingModel(originalAward.PerformanceAwardType))
                {
                    AwardRepository.CreateRestrictedAwardPerformanceSchedules(id, userId, updatedAward.MinimumPerformanceFactor.GetValueOrDefault(), updatedAward.MaximumPerformanceFactor.GetValueOrDefault(), updatedAward.MetricName);
                }

                AwardRepository.CreateRestrictedAwardBankingSchedule(id, userId); // our generic save test is banking model, so do that

                // reload the award and verify
                var reload = (PPIU)AwardRepository.GetPerformanceRestrictedAward(companyId, result.CreatedIds.First());
                Assert.Equal(updatedAward.PlanProvisionOverride.AccelerateCalendarYears, reload.PlanProvisionOverride.AccelerateCalendarYears);
                Assert.Equal(updatedAward.PlanProvisionOverride.AccelerateVesting, reload.PlanProvisionOverride.AccelerateVesting);
                Assert.False(reload.PlanProvisionOverride.AllowEarlyExercise); // early exer unsupported for awards
                Assert.False(reload.PlanProvisionOverride.RequireExerciseApproval); // unsupported for awards
                Assert.Equal(updatedAward.GrantStatus, reload.GrantStatus);
                Assert.Equal(updatedAward.SharesGranted, reload.SharesGranted);
                Assert.Equal(updatedAward.AccountingCreateDate, reload.AccountingCreateDate);
                Assert.Equal(updatedAward.AwardComment, reload.AwardComment);
                Assert.Equal(updatedAward.AwardNumber, reload.AwardNumber);
                Assert.Equal(updatedAward.AwardLabels.Count, reload.AwardLabels.Count);
                Assert.Equal(updatedAward.AwardType, reload.AwardType);
                Assert.Equal(updatedAward.AwardSuspensionType, reload.AwardSuspensionType);
                Assert.Equal(updatedAward.CancelledShares, reload.CancelledShares);
                Assert.Equal(updatedAward.CompanyId, reload.CompanyId);
                Assert.Equal(updatedAward.EmployeeAwardAccountingMethod, reload.EmployeeAwardAccountingMethod);
                Assert.Equal(updatedAward.EquityHolder.Id, reload.EquityHolder.Id);
                Assert.Equal(updatedAward.ExpenseStartType, reload.ExpenseStartType);
                Assert.Equal(updatedAward.GrantActionDate, reload.GrantActionDate);
                Assert.Equal(updatedAward.GrantActionSetup, reload.GrantActionSetup);
                Assert.Equal(updatedAward.GrantActionStatus, reload.GrantActionStatus);
                Assert.Equal(updatedAward.GrantDate, reload.GrantDate);
                Assert.Equal(updatedAward.GrantPackageCode, reload.GrantPackageCode);
                Assert.Equal(updatedAward.LinkedCancelledGrantId, reload.LinkedCancelledGrantId);
                Assert.Equal(updatedAward.LinkedReGrantId, reload.LinkedReGrantId);
                Assert.Equal(updatedAward.PlanId, reload.PlanId);
                Assert.Equal(updatedAward.RetirementEligibilityDate, reload.RetirementEligibilityDate);
                Assert.Equal(10, reload.ShareBalance); // normally 0 for a repo test, but we made vesting schedules
                Assert.Equal(updatedAward.SpecialInstructions, reload.SpecialInstructions);
                Assert.Equal(updatedAward.SuspenseEffectiveDate, reload.SuspenseEffectiveDate);
                Assert.Equal(updatedAward.SuspenseReleaseDate, reload.SuspenseReleaseDate);
                Assert.NotEqual(updatedAward.SystemEntryDate, reload.SystemEntryDate);
                Assert.NotEqual(updatedAward.VestingScheduleId, reload.VestingScheduleId); // means one got created
                Assert.Equal(updatedAward.VestingStartDate, reload.VestingStartDate);
                Assert.Equal(updatedAward.VestingStopDate, reload.VestingStopDate); // perf tacks on a day
                Assert.Equal(updatedAward.VestingTemplateId, reload.VestingTemplateId);
                Assert.Equal(updatedAward.PerformanceAwardType, reload.PerformanceAwardType);
                Assert.Equal(updatedAward.PerformanceTreatmentType, reload.PerformanceTreatmentType);
                Assert.Equal(updatedAward.FairValueOverrides.First().AsOfDate, reload.FairValueOverrides.First().AsOfDate);
                Assert.Equal(updatedAward.FairValueOverrides.First().FairMarketValue, reload.FairValueOverrides.First().FairMarketValue);
                Assert.Equal(updatedAward.FairValueOverrides.First().FairValue, reload.FairValueOverrides.First().FairValue);
                Assert.Equal(updatedAward.FairValueOverrides.First().PurchasePrice, reload.FairValueOverrides.First().PurchasePrice);
                Assert.Equal(updatedAward.FairValueOverrides.First().TrancheDate, reload.FairValueOverrides.First().TrancheDate);
                Assert.Equal(updatedAward.ExpenseOverrides.First().AsOfDate, reload.ExpenseOverrides.First().AsOfDate);
                Assert.Equal(updatedAward.ExpenseOverrides.First().CommonEquivalentExpenseToDate, reload.ExpenseOverrides.First().CommonEquivalentExpenseToDate);
                Assert.Equal(updatedAward.ExpenseOverrides.First().ExpenseToDate, reload.ExpenseOverrides.First().ExpenseToDate);
                Assert.Equal(updatedAward.ExpenseOverrides.First().VestedExpense, reload.ExpenseOverrides.First().VestedExpense);
                Assert.Equal(updatedAward.ForfeitureRateOverrides.First().AsOfDate, reload.ForfeitureRateOverrides.First().AsOfDate);
                Assert.Equal(updatedAward.ForfeitureRateOverrides.First().AllExperienceGroups, reload.ForfeitureRateOverrides.First().AllExperienceGroups);
                Assert.Equal(updatedAward.ForfeitureRateOverrides.First().AllVestingYears, reload.ForfeitureRateOverrides.First().AllVestingYears);
                Assert.Equal(updatedAward.ForfeitureRateOverrides.First().BeginDate, reload.ForfeitureRateOverrides.First().BeginDate);
                Assert.Equal(updatedAward.ForfeitureRateOverrides.First().ExperienceGroup, reload.ForfeitureRateOverrides.First().ExperienceGroup);
                Assert.Equal(updatedAward.ForfeitureRateOverrides.First().ForfeiturePercentage, reload.ForfeitureRateOverrides.First().ForfeiturePercentage);
                Assert.Equal(updatedAward.ForfeitureRateOverrides.First().StatisticalForfeiturePercentage, reload.ForfeitureRateOverrides.First().StatisticalForfeiturePercentage);
                Assert.Equal(updatedAward.ForfeitureRateOverrides.First().VestingYears, reload.ForfeitureRateOverrides.First().VestingYears);
                Assert.Equal(updatedAward.ServicePeriodOverrides.First().AsOfDate, reload.ServicePeriodOverrides.First().AsOfDate);
                Assert.Equal(updatedAward.ServicePeriodOverrides.First().RecognizeUnamortizedExpenseStraightline, reload.ServicePeriodOverrides.First().RecognizeUnamortizedExpenseStraightline);
                Assert.Equal(updatedAward.ServicePeriodOverrides.First().ServicePeriodBeginDate, reload.ServicePeriodOverrides.First().ServicePeriodBeginDate);
                Assert.Equal(updatedAward.ServicePeriodOverrides.First().ServicePeriodEndDate, reload.ServicePeriodOverrides.First().ServicePeriodEndDate);
                Assert.Equal(updatedAward.PerformanceSchedule, reload.PerformanceSchedule);
                Assert.Equal(updatedAward.TargetSharesGranted, reload.TargetSharesGranted);
                Assert.Equal(0, reload.SharesScheduledToVest); // this is really vested shares, therefore 0 until vest date
                Assert.Equal(updatedAward.SharesCancelledDueToPerformance, reload.SharesCancelledDueToPerformance);
                Assert.Equal(updatedAward.IncrementalShares, reload.IncrementalShares);
                Assert.Equal(0, reload.ActualSharesEarned); // updatedAward has not vested
                Assert.Equal(updatedAward.SharesWithheldForTaxes, reload.SharesWithheldForTaxes);
                Assert.Equal(updatedAward.PerformanceCycleSegments.Count, reload.PerformanceCycleSegments.Count);
                Assert.Equal(updatedAward.PerformanceCycleSegments.First().BankedSharesForCycle, reload.PerformanceCycleSegments.First().BankedSharesForCycle);
                Assert.Equal(updatedAward.PerformanceCycleSegments.First().CycleBeginDate, reload.PerformanceCycleSegments.First().CycleBeginDate); // oracle increments the day
                Assert.Equal(updatedAward.PerformanceCycleSegments.First().CycleEndDate, reload.PerformanceCycleSegments.First().CycleEndDate);
                Assert.Equal(updatedAward.PerformanceCycleSegments.First().CycleIncrementalShares, reload.PerformanceCycleSegments.First().CycleIncrementalShares);
                Assert.Equal(updatedAward.PerformanceCycleSegments.First().CycleLength, reload.PerformanceCycleSegments.First().CycleLength);
                Assert.Equal(updatedAward.PerformanceCycleSegments.First().CycleNumber, reload.PerformanceCycleSegments.First().CycleNumber);
                Assert.Equal(updatedAward.PerformanceCycleSegments.First().CycleSharesCancelled, reload.PerformanceCycleSegments.First().CycleSharesCancelled);
                Assert.Equal(updatedAward.PerformanceCycleSegments.First().CycleTargetShares, reload.PerformanceCycleSegments.First().CycleTargetShares);
                Assert.Equal(updatedAward.PerformanceCycleSegments.First().PercentSharesGranted, reload.PerformanceCycleSegments.First().PercentSharesGranted);
                Assert.Equal(updatedAward.PerformanceCycleSegments.First().PerformanceMetricSegments.Count, reload.PerformanceCycleSegments.First().PerformanceMetricSegments.Count);
                Assert.Equal(updatedAward.PerformanceCycleSegments.First().PerformanceMetricSegments.First().MetricName, reload.PerformanceCycleSegments.First().PerformanceMetricSegments.First().MetricName);
                Assert.Equal(updatedAward.PerformanceCycleSegments.First().PerformanceMetricSegments.First().ActualPerformanceFactor, reload.PerformanceCycleSegments.First().PerformanceMetricSegments.First().ActualPerformanceFactor);
                Assert.Equal(updatedAward.PerformanceCycleSegments.First().PerformanceMetricSegments.First().MaximumPerformanceFactor, reload.PerformanceCycleSegments.First().PerformanceMetricSegments.First().MaximumPerformanceFactor);
                Assert.Equal(updatedAward.PerformanceCycleSegments.First().PerformanceMetricSegments.First().MinimumPerformanceFactor, reload.PerformanceCycleSegments.First().PerformanceMetricSegments.First().MinimumPerformanceFactor);
                Assert.Equal(updatedAward.PerformanceCycleSegments.First().PerformanceMetricSegments.First().MetricCancelledShares, reload.PerformanceCycleSegments.First().PerformanceMetricSegments.First().MetricCancelledShares);
                Assert.Equal(updatedAward.PerformanceCycleSegments.First().PerformanceMetricSegments.First().MetricIncrementalShares, reload.PerformanceCycleSegments.First().PerformanceMetricSegments.First().MetricIncrementalShares);
                Assert.Equal(updatedAward.PerformanceCycleSegments.First().PerformanceMetricSegments.First().MetricNumber, reload.PerformanceCycleSegments.First().PerformanceMetricSegments.First().MetricNumber);
                Assert.Equal(updatedAward.PerformanceCycleSegments.First().PerformanceMetricSegments.First().MetricTargetShares, reload.PerformanceCycleSegments.First().PerformanceMetricSegments.First().MetricTargetShares);
                Assert.Equal(updatedAward.PerformanceCycleSegments.First().PerformanceMetricSegments.First().PercentOfCycleSegmentShares, reload.PerformanceCycleSegments.First().PerformanceMetricSegments.First().PercentOfCycleSegmentShares);
                Assert.Equal(updatedAward.PerformanceCycleSegments.First().PerformanceMetricSegments.First().ProcessedDate, reload.PerformanceCycleSegments.First().PerformanceMetricSegments.First().ProcessedDate);
            }
            finally
            {
                gen.CleanupCreatedAwards(companyId, equityHolderId, uid, Database);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void CancelStockOptionTest()
        {
            var gen = new AwardDataGenerator();
            var uid = "#nqsodummy#";
            int companyId = 106371; // ABCC
            int equityHolderId = 2485865; // hank aaron
            int userId = SessionScaffolder.GetUserId("ENGR");
            DateTime cancelDate = DateTime.Now.Date;

            var baseAward = new NQSO();
            var award = gen.CreateDummyOption(equityHolderId, companyId, uid, baseAward);


            try
            {
                var result = award.Save(AwardRepository, AwardValidationRepository, PlanRepository, userId, companyId);
                Assert.Equal(true, result.Successful);
                int id = result.CreatedIds.First();
                var reload = AwardRepository.GetStockOption(companyId, id);

                result = AwardRepository.CancelStockOption(companyId, id, userId, cancelDate, reload.ShareBalance);
                Assert.Equal(true, result.Successful);

                reload = AwardRepository.GetStockOption(companyId, id);
                Assert.Equal(GrantStatus.Cancelled, reload.GrantStatus);
                Assert.Equal(award.SharesGranted, reload.CancelledShares);

            }
            finally
            {
                gen.CleanupCreatedAwards(companyId, equityHolderId, uid, Database);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void CancelRestrictedAwardSuccessTest()
        {
            var gen = new AwardDataGenerator();
            var uid = "#generalrsdummy#";
            int companyId = 106371; // ABCC
            int equityHolderId = 2485865; // hank aaron
            int userId = SessionScaffolder.GetUserId("ENGR");
            int roleId = 22; // soa
            decimal sharesToCancel = 0;
            DateTime cancelDate = DateTime.Now.Date;

            var baseAward = new RSA();
            var award = gen.CreateDummyRestrictedAward(equityHolderId, companyId, uid, baseAward);

            try
            {
                var result = award.Save(AwardRepository, AwardValidationRepository, PlanRepository, userId, companyId);
                Assert.Equal(true, result.Successful);
                int id = result.CreatedIds.First();
                var reload = AwardRepository.GetRestrictedAward(companyId, id);
                sharesToCancel = reload.ShareBalance;

                result = AwardRepository.CancelRestrictedAward(companyId, id, roleId, userId, cancelDate, sharesToCancel, reload.ShareBalance);
                Assert.Equal(true, result.Successful);

                reload = AwardRepository.GetRestrictedAward(companyId, id);
                Assert.Equal(GrantStatus.Cancelled, reload.GrantStatus);
                Assert.Equal(award.SharesGranted, reload.CancelledShares);
            }
            finally
            {
                gen.CleanupCreatedAwards(companyId, equityHolderId, uid, Database);
            }
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void CancelRestrictedAwardTooManySharesTest()
        {
            var gen = new AwardDataGenerator();
            var uid = "#generalrsdummy#";
            int companyId = 106371; // ABCC
            int equityHolderId = 2485865; // hank aaron
            int userId = SessionScaffolder.GetUserId("ENGR");
            int roleId = 22; // soa
            decimal sharesToCancel = 0;
            DateTime cancelDate = DateTime.Now.Date;

            var baseAward = new RSA();
            var award = gen.CreateDummyRestrictedAward(equityHolderId, companyId, uid, baseAward);

            try
            {
                var result = award.Save(AwardRepository, AwardValidationRepository, PlanRepository, userId, companyId);
                Assert.Equal(true, result.Successful);
                int id = result.CreatedIds.First();
                var reload = AwardRepository.GetRestrictedAward(companyId, id);
                sharesToCancel = reload.ShareBalance + 10000;

                result = reload.Cancel(AwardRepository, companyId, userId, roleId, cancelDate, sharesToCancel);
                Assert.Equal(false, result.Successful);
                Assert.Equal(true, result.Errors.Any(x => x == "Cannot cancel more shares than originally awarded."));

                reload = AwardRepository.GetRestrictedAward(companyId, id);
                Assert.Equal(GrantStatus.Pending, reload.GrantStatus);
                Assert.Equal(0, reload.CancelledShares);
            }
            finally
            {
                gen.CleanupCreatedAwards(companyId, equityHolderId, uid, Database);
            }
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void CancelRestrictedAwardAlreadyCancelledTest()
        {
            var gen = new AwardDataGenerator();
            var uid = "#generalrsdummy#";
            int companyId = 106371; // ABCC
            int equityHolderId = 2485865; // hank aaron
            int userId = SessionScaffolder.GetUserId("ENGR");
            int roleId = 22; // soa
            decimal sharesToCancel = 0;
            DateTime cancelDate = DateTime.Now.Date;

            var baseAward = new RSA();
            var award = gen.CreateDummyRestrictedAward(equityHolderId, companyId, uid, baseAward);

            try
            {
                var result = award.Save(AwardRepository, AwardValidationRepository, PlanRepository, userId, companyId);
                Assert.Equal(true, result.Successful);
                int id = result.CreatedIds.First();
                var reload = AwardRepository.GetRestrictedAward(companyId, id);
                reload.CancelledShares = reload.ShareBalance;
                sharesToCancel = reload.ShareBalance;

                result = reload.Cancel(AwardRepository, companyId, userId, roleId, cancelDate, sharesToCancel);
                Assert.Equal(false, result.Successful);
                Assert.Equal(true, result.Errors.Any(x => x == "All shares have already been cancelled."));

                reload = AwardRepository.GetRestrictedAward(companyId, id);
                Assert.Equal(GrantStatus.Pending, reload.GrantStatus);
                Assert.Equal(0, reload.CancelledShares);
            }
            finally
            {
                gen.CleanupCreatedAwards(companyId, equityHolderId, uid, Database);
            }
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetStockOptionCancellationDetailsTest()
        {
            var gen = new AwardDataGenerator();
            var uid = "#cancnqdummy#";
            int companyId = 106371; // ABCC
            int equityHolderId = 2485865; // hank aaron
            int userId = SessionScaffolder.GetUserId("ENGR");
            DateTime cancelDate = DateTime.Now.Date;

            var baseAward = new NQSO();
            var award = gen.CreateDummyOption(equityHolderId, companyId, uid, baseAward);

            try
            {
                var result = award.Save(AwardRepository, AwardValidationRepository, PlanRepository, userId, companyId);
                Assert.Equal(true, result.Successful);
                int id = result.CreatedIds.First();
                var reload = AwardRepository.GetStockOption(companyId, id);
                var sharesToCancel = reload.ShareBalance;

                result = AwardRepository.CancelStockOption(companyId, id, userId, cancelDate, reload.ShareBalance);
                Assert.Equal(true, result.Successful);

                var details = AwardRepository.GetStockOptionCancellationDetails(companyId, id);
                Assert.NotEmpty(details);
                var detail = details.First();
                Assert.Equal(sharesToCancel, detail.SharesCancelled);
                Assert.Equal(true, detail.TransanctionNumber > 0);
                Assert.Equal(CancellationReason.Termination, detail.CancellationReason);
                Assert.Equal("", detail.Comment);
                Assert.Equal(cancelDate, detail.EffectiveDate);

            }
            finally
            {
                gen.CleanupCreatedAwards(companyId, equityHolderId, uid, Database);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetRestrictedAwardCancellationDetailsTest()
        {
            var gen = new AwardDataGenerator();
            var uid = "#cancrsdummy#";
            int companyId = 153774; // ABCC
            int equityHolderId = 3766178; // hank aaron
            int userId = SessionScaffolder.GetUserId("ENGR");
            int roleId = 22; // soa
            DateTime cancelDate = DateTime.Now.Date;

            var baseAward = new RSA();
            var award = gen.CreateDummyRestrictedAward(equityHolderId, companyId, uid, baseAward);

            try
            {
                var result = award.Save(AwardRepository, AwardValidationRepository, PlanRepository, userId, companyId);
                Assert.Equal(true, result.Successful);
                int id = result.CreatedIds.First();
                var reload = AwardRepository.GetRestrictedAward(companyId, id);
                var sharesToCancel = reload.ShareBalance;

                result = AwardRepository.CancelRestrictedAward(companyId, id, roleId, userId, cancelDate, sharesToCancel, reload.ShareBalance);
                Assert.Equal(true, result.Successful);

                var details = AwardRepository.GetRestrictedAwardCancellationDetails(companyId, id);
                Assert.NotEmpty(details);
                var detail = details.First();
                Assert.Equal(0, detail.DEUsCancelled);
                Assert.Equal(sharesToCancel, detail.SharesCancelled);
                Assert.Equal(true, detail.TransanctionNumber > 0);
                Assert.Equal("", detail.Comment);
                Assert.Equal(cancelDate, detail.EffectiveDate);

            }
            finally
            {
                gen.CleanupCreatedAwards(companyId, equityHolderId, uid, Database);
            }
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void ManualISO422AdjustmentNoSplitTest()
        {
            var gen = new AwardDataGenerator();
            var uid = "#isoadjdummy#";
            int companyId = 153774; // unit test 
            int equityHolderId = 3765329; 
            int userId = SessionScaffolder.GetUserId("ENGR");

            var baseAward = new ISO();
            var award = gen.CreateDummyOption(equityHolderId, companyId, uid, baseAward);
            award.SharesGranted = 10;
            award.GrantPrice = 10;
            try
            {
                var result = award.Save(AwardRepository, AwardValidationRepository, PlanRepository, userId, companyId);
                Assert.Equal(true, result.Successful);
                int id = result.CreatedIds.First();

                var msg = AwardRepository.ManualISO422Adjustment(id, companyId, userId);
                Assert.Equal("This award does not need to be split at this time.", msg);
            }
            finally
            {
                gen.CleanupCreatedAwards(companyId, equityHolderId, uid, Database);
            }

        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void LinkModifiedStockOptionTest()
        {
            var gen = new AwardDataGenerator();
            var uidOne = "#linkgrant1#";
            var uidTwo = "#linkgrant2#";
            int companyId = 106371; // ABCC
            int equityHolderId = 2485865; // hank aaron
            int userId = SessionScaffolder.GetUserId("ENGR");

            var baseAward = new NQSO();
            var awardOne = gen.CreateDummyOption(equityHolderId, companyId, uidOne, baseAward);
            baseAward = new NQSO();
            var awardTwo = gen.CreateDummyOption(equityHolderId, companyId, uidTwo, baseAward);

            try
            {
                var result = awardOne.Save(AwardRepository, AwardValidationRepository, PlanRepository, userId, companyId);
                Assert.Equal(true, result.Successful);
                int awardOneId = result.CreatedIds.First();

                result = awardTwo.Save(AwardRepository, AwardValidationRepository, PlanRepository, userId, companyId);
                Assert.Equal(true, result.Successful);
                int awardTwoId = result.CreatedIds.First();

                // do the link
                AwardRepository.LinkModifiedStockOption(awardOneId, "O", awardTwoId, DateTime.Now.Date);

                var reloadOne = AwardRepository.GetStockOption(companyId, awardOneId);
                var reloadTwo = AwardRepository.GetStockOption(companyId, awardTwoId);

                Assert.Equal(reloadOne.LinkedReGrantId, reloadTwo.Id);
                Assert.Equal(reloadTwo.LinkedCancelledGrantId, reloadOne.Id);

            }
            finally
            {
                gen.CleanupCreatedAwards(companyId, equityHolderId, uidOne, Database);
                gen.CleanupCreatedAwards(companyId, equityHolderId, uidTwo, Database);
            }
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void LinkModifiedRestrictedAwardTest()
        {
            var gen = new AwardDataGenerator();
            var uidOne = "#linkrs1#";
            var uidTwo = "#linkrs2#";
            int companyId = 106371; // ABCC
            int equityHolderId = 2485865; // hank aaron
            int userId = SessionScaffolder.GetUserId("ENGR");

            var baseAward = new RSA();
            var awardOne = gen.CreateDummyRestrictedAward(equityHolderId, companyId, uidOne, baseAward);
            baseAward = new RSA();
            var awardTwo = gen.CreateDummyRestrictedAward(equityHolderId, companyId, uidTwo, baseAward);

            try
            {
                var result = awardOne.Save(AwardRepository, AwardValidationRepository, PlanRepository, userId, companyId);
                Assert.Equal(true, result.Successful);
                int awardOneId = result.CreatedIds.First();

                result = awardTwo.Save(AwardRepository, AwardValidationRepository, PlanRepository, userId, companyId);
                Assert.Equal(true, result.Successful);
                int awardTwoId = result.CreatedIds.First();

                // do the link
                AwardRepository.LinkModifiedRestrictedAward(awardOneId, "R", awardTwoId, DateTime.Now.Date);

                var reloadOne = AwardRepository.GetRestrictedAward(companyId, awardOneId);
                var reloadTwo = AwardRepository.GetRestrictedAward(companyId, awardTwoId);

                Assert.Equal(reloadOne.LinkedReGrantId, reloadTwo.Id);
                Assert.Equal(reloadTwo.LinkedCancelledGrantId, reloadOne.Id);

            }
            finally
            {
                gen.CleanupCreatedAwards(companyId, equityHolderId, uidOne, Database);
                gen.CleanupCreatedAwards(companyId, equityHolderId, uidTwo, Database);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void UpdateOptionCancellationTest()
        {
            var gen = new AwardDataGenerator();
            var uid = "#cancnqdummy#";
            int companyId = 106371; // ABCC
            int equityHolderId = 2485865; // hank aaron
            int userId = SessionScaffolder.GetUserId("ENGR");
            DateTime cancelDate = DateTime.Now.Date;

            var baseAward = new NQSO();
            var award = gen.CreateDummyOption(equityHolderId, companyId, uid, baseAward);

            try
            {
                var result = award.Save(AwardRepository, AwardValidationRepository, PlanRepository, userId, companyId);
                Assert.Equal(true, result.Successful);
                int id = result.CreatedIds.First();
                var reload = AwardRepository.GetStockOption(companyId, id);

                result = AwardRepository.CancelStockOption(companyId, id, userId, cancelDate, reload.ShareBalance);
                Assert.Equal(true, result.Successful);

                reload = AwardRepository.GetStockOption(companyId, id);

                reload.Cancellations.First().Comment = "foo1";
                reload.Cancellations.First().ClientSequenceNumber = "foo1";
                reload.Cancellations.First().EffectiveDate = cancelDate.AddDays(2);

                reload.Save(AwardRepository, AwardValidationRepository, PlanRepository, userId, companyId);

                var rereload = AwardRepository.GetStockOption(companyId, id);

                Assert.Equal("foo1", rereload.Cancellations.First().Comment);
                Assert.Equal("foo1", rereload.Cancellations.First().ClientSequenceNumber);
                Assert.Equal(cancelDate.AddDays(2), rereload.Cancellations.First().EffectiveDate);

            }
            finally
            {
                gen.CleanupCreatedAwards(companyId, equityHolderId, uid, Database);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void UpdateRSCancellationTest()
        {
            var gen = new AwardDataGenerator();
            var uid = "#cancrsdummy#";
            int companyId = 106371; // ABCC
            int equityHolderId = 2485865; // hank aaron
            int userId = SessionScaffolder.GetUserId("ENGR");
            int roleId = 22;
            DateTime cancelDate = DateTime.Now.Date;

            var baseAward = new RSA();
            var award = gen.CreateDummyRestrictedAward(equityHolderId, companyId, uid, baseAward);

            try
            {
                var result = award.Save(AwardRepository, AwardValidationRepository, PlanRepository, userId, companyId);
                Assert.Equal(true, result.Successful);
                int id = result.CreatedIds.First();
                var reload = AwardRepository.GetRestrictedAward(companyId, id);
                decimal sharesToCancel = reload.ShareBalance;

                result = AwardRepository.CancelRestrictedAward(companyId, id, roleId, userId, cancelDate, sharesToCancel, reload.ShareBalance);
                Assert.Equal(true, result.Successful);

                reload = AwardRepository.GetRestrictedAward(companyId, id);

                reload.Cancellations.First().Comment = "foo1";
                reload.Cancellations.First().ClientSequenceNumber = "foo1";
                reload.Cancellations.First().EffectiveDate = cancelDate.AddDays(2);

                reload.Save(AwardRepository, AwardValidationRepository, PlanRepository, userId, companyId);

                var rereload = AwardRepository.GetRestrictedAward(companyId, id);

                Assert.Equal("foo1", rereload.Cancellations.First().Comment);
                Assert.Equal("foo1", rereload.Cancellations.First().ClientSequenceNumber);
                Assert.Equal(cancelDate.AddDays(2), rereload.Cancellations.First().EffectiveDate);

            }
            finally
            {
                gen.CleanupCreatedAwards(companyId, equityHolderId, uid, Database);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetPerformanceCycleParametersTest()
        {
            int scheduleId = 109126; // doNotDeleteMe
            int companyId = 153774; // ABCC
            var perfcycles = AwardRepository.GetPerformanceCycleParameters(companyId);

            Assert.True(perfcycles.Count == 2);
            Assert.True(perfcycles.Any(x => x.CycleScheduleName == "Single Tranche Thingy"));
            Assert.True(perfcycles.Any(x => x.PerformanceAwardType == PerformanceAwardType.Banking));

            var doNotDeleteMe = AwardRepository.GetPerformanceCycleParameter(companyId, scheduleId);
            Assert.True(doNotDeleteMe.CycleScheduleName == "Single Tranche Thingy");
            Assert.True(doNotDeleteMe.PerformanceCycleSegments.Count == 1);
            Assert.True(doNotDeleteMe.ScheduleNumber == 6);
            Assert.True(doNotDeleteMe.UseGrantDateForCycleStartFlag == "Y");
            Assert.True(doNotDeleteMe.PerformanceCycleSegments[0].PerformanceMetricSegments.Count == 1);
            Assert.Equal(true, doNotDeleteMe.IsAssignedToGrant);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void CreatePerformanceCycleParameterTest()
        {
            int companyId = 106371; // ABCC
            int userId = SessionScaffolder.GetUserId("ENGR");
            int planId = 72665;
            var planName = "RSA - Exp. at Vest";

            var newPerfcycle = new PerformanceCycleParameter();
            newPerfcycle.CycleScheduleName = "TEST CREATE";
            newPerfcycle.StockOptionPlans.Add(planId, planName);
            newPerfcycle.UseGrantDateForCycleStartFlag = "Y";
            newPerfcycle.PerformanceCycleSegments.Add(new PerformanceCycleSegment()
            {
                CycleNumber = 1,
                PercentSharesGranted = 100,
                Time = 30,
                Unit = "Day(s)"
            });
            newPerfcycle.PerformanceCycleSegments[0].PerformanceMetricSegments.Add(new PerformanceMetricSegment()
            {
                MetricNumber = 1,
                MetricName = "TEST Metric 1",
                PercentOfCycleSegmentShares = 20,
                MinimumPerformanceFactor = 10,
                MaximumPerformanceFactor = 100
            });
            newPerfcycle.PerformanceCycleSegments[0].PerformanceMetricSegments.Add(new PerformanceMetricSegment()
            {
                MetricNumber = 2,
                MetricName = "TEST Metric 2",
                PercentOfCycleSegmentShares = 80,
                MinimumPerformanceFactor = 10,
                MaximumPerformanceFactor = 100
            });

            int resultId = 0;
            try
            {
                var result = AwardRepository.SavePerformanceCycleParameter(newPerfcycle, companyId, userId, true);
                resultId = result.CreatedIds.First();
                Assert.Equal(true, result.Successful);

                // get back created performance cycle parameter
                var perfcycle = AwardRepository.GetPerformanceCycleParameter(companyId, result.CreatedIds.First());
                Assert.True(perfcycle.CycleScheduleName == "TEST CREATE");
                Assert.True(perfcycle.UseGrantDateForCycleStartFlag == "Y");
                Assert.True(perfcycle.PerformanceCycleSegments[0].CycleNumber == 1);
                Assert.True(perfcycle.PerformanceCycleSegments[0].PercentSharesGranted == 100);
                Assert.True(perfcycle.PerformanceCycleSegments[0].Time == 30);
                Assert.True(perfcycle.PerformanceCycleSegments[0].Unit == "Day(s)");
                Assert.True(perfcycle.PerformanceCycleSegments[0].PerformanceMetricSegments[0].MetricNumber == 1);
                Assert.True(perfcycle.PerformanceCycleSegments[0].PerformanceMetricSegments[0].MetricName == "TEST Metric 1");
                Assert.True(perfcycle.PerformanceCycleSegments[0].PerformanceMetricSegments[0].PercentOfCycleSegmentShares == 20);
                Assert.True(perfcycle.PerformanceCycleSegments[0].PerformanceMetricSegments[0].MinimumPerformanceFactor == 10);
                Assert.True(perfcycle.PerformanceCycleSegments[0].PerformanceMetricSegments[0].MaximumPerformanceFactor == 100);
                Assert.True(perfcycle.PerformanceCycleSegments[0].PerformanceMetricSegments[1].MetricNumber == 2);
                Assert.True(perfcycle.PerformanceCycleSegments[0].PerformanceMetricSegments[1].MetricName == "TEST Metric 2");
                Assert.True(perfcycle.PerformanceCycleSegments[0].PerformanceMetricSegments[1].PercentOfCycleSegmentShares == 80);
                Assert.True(perfcycle.PerformanceCycleSegments[0].PerformanceMetricSegments[1].MinimumPerformanceFactor == 10);
                Assert.True(perfcycle.PerformanceCycleSegments[0].PerformanceMetricSegments[1].MaximumPerformanceFactor == 100);

            }
            finally
            {
                AwardRepository.DeletePerformanceCycleParameter(companyId, resultId);
            }
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void DeletePerformanceCycleParameterTest()
        {
            int companyId = 106371; // ABCC
            int userId = SessionScaffolder.GetUserId("ENGR");
            int planId = 72665;
            var planName = "RSA - Exp. at Vest";

            var newPerfcycle = new PerformanceCycleParameter();
            newPerfcycle.CycleScheduleName = "TEST CREATE";
            newPerfcycle.StockOptionPlans.Add(planId, planName);
            newPerfcycle.UseGrantDateForCycleStartFlag = "Y";
            newPerfcycle.PerformanceCycleSegments.Add(new PerformanceCycleSegment()
            {
                CycleNumber = 1,
                PercentSharesGranted = 100,
                Time = 30,
                Unit = "Day(s)"
            });
            newPerfcycle.PerformanceCycleSegments[0].PerformanceMetricSegments.Add(new PerformanceMetricSegment()
            {
                MetricNumber = 1,
                MetricName = "TEST Metric 1",
                PercentOfCycleSegmentShares = 20,
                MinimumPerformanceFactor = 10,
                MaximumPerformanceFactor = 100
            });
            newPerfcycle.PerformanceCycleSegments[0].PerformanceMetricSegments.Add(new PerformanceMetricSegment()
            {
                MetricNumber = 2,
                MetricName = "TEST Metric 2",
                PercentOfCycleSegmentShares = 80,
                MinimumPerformanceFactor = 10,
                MaximumPerformanceFactor = 100
            });

            int resultId = 0;
            try
            {
                var result = AwardRepository.SavePerformanceCycleParameter(newPerfcycle, companyId, userId, true);
                resultId = result.CreatedIds.First();
                Assert.Equal(true, result.Successful);

                //delete what is just created
                var deleteResult = AwardRepository.DeletePerformanceCycleParameter(companyId, resultId);
                Assert.Equal(true, deleteResult.Successful);
            }
            finally
            {
                // nothing needed to be deleted
            }
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void UpdatePerformanceCycleParameterTest()
        {
            int companyId = 153774; // ABCC
            int scheduleId = 109126; // doNotDeleteMe
            int userId = SessionScaffolder.GetUserId("ENGR");
            var perfcycle = AwardRepository.GetPerformanceCycleParameter(companyId, scheduleId);

            Assert.True(perfcycle.PerformanceCycleSegments.Count == 1);
            Assert.True(perfcycle.PerformanceCycleSegments[0].PerformanceMetricSegments.Count == 1);

            //editing
            perfcycle.PerformanceCycleSegments[0].PerformanceMetricSegments[0].MinimumPerformanceFactor = 20;
            perfcycle.PerformanceCycleSegments[0].PerformanceMetricSegments[0].MaximumPerformanceFactor = 90;
            try
            {
                var result = AwardRepository.SavePerformanceCycleParameter(perfcycle, companyId, userId, false);
                Assert.Equal(true, result.Successful);
                var updatedPerfcycle = AwardRepository.GetPerformanceCycleParameter(companyId, scheduleId);

                Assert.True(updatedPerfcycle.CycleScheduleName == "Single Tranche Thingy");
                Assert.True(updatedPerfcycle.PerformanceCycleSegments[0].PerformanceMetricSegments[0].MinimumPerformanceFactor == 20);
                Assert.True(updatedPerfcycle.PerformanceCycleSegments[0].PerformanceMetricSegments[0].MaximumPerformanceFactor == 90);

            }
            finally
            {

                perfcycle.PerformanceCycleSegments[0].PerformanceMetricSegments[0].MinimumPerformanceFactor = 0;
                perfcycle.PerformanceCycleSegments[0].PerformanceMetricSegments[0].MaximumPerformanceFactor = 140;
                AwardRepository.SavePerformanceCycleParameter(perfcycle, companyId, userId, false);

            }
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void ActivatePendingGrantTest()
        {
            var gen = new AwardDataGenerator();
            var uid = "#generaloptiondummy#";
            int companyId = 106371; // ABCC
            int equityHolderId = 2485865; // hank aaron
            int userId = SessionScaffolder.GetUserId("ENGR");

            var baseAward = new NQSO();
            var award = gen.CreateDummyOption(equityHolderId, companyId, uid, baseAward);
            try
            {
                var saveResult = award.Save(AwardRepository, AwardValidationRepository, PlanRepository, userId, companyId);
                Assert.Equal(true, saveResult.Successful);
                Assert.Equal(GrantStatus.Pending, award.GrantStatus);
                var awardId = saveResult.CreatedIds.First();

                var result = AwardRepository.ActivatePendingGrant(awardId, companyId, userId);
                Assert.True(result.Successful);

                var reload = AwardRepository.GetStockOption(companyId, awardId);
                Assert.Equal(GrantStatus.Active, reload.GrantStatus);
            }
            finally
            {
                gen.CleanupCreatedAwards(companyId, equityHolderId, uid, Database);
            }

        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void ActivateAllPendingGrantTest()
        {
            var gen = new AwardDataGenerator();
            var uid = "#generaloptiondummy#";
            int companyId = 106371; // ABCC
            int equityHolderId = 2485865; // hank aaron
            int userId = SessionScaffolder.GetUserId("ENGR");

            var baseAward = new NQSO();
            var award = gen.CreateDummyOption(equityHolderId, companyId, uid, baseAward);
            try
            {
                var saveResult = award.Save(AwardRepository, AwardValidationRepository, PlanRepository, userId, companyId);
                Assert.Equal(true, saveResult.Successful);
                Assert.Equal(GrantStatus.Pending, award.GrantStatus);
                var awardId = saveResult.CreatedIds.First();

                var result = AwardRepository.ActivateAllPendingGrant(companyId, userId);
                Assert.True(result.Successful);

                var reload = AwardRepository.GetStockOption(companyId, awardId);
                Assert.Equal(GrantStatus.Active, reload.GrantStatus);
            }
            finally
            {
                gen.CleanupCreatedAwards(companyId, equityHolderId, uid, Database);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void ActivatePendingRSTest()
        {
            var gen = new AwardDataGenerator();
            var uid = "#generalrsdummy#";
            int companyId = 106371; // ABCC
            int equityHolderId = 2485865; // hank aaron
            int userId = SessionScaffolder.GetUserId("ENGR");

            var baseAward = new RSU();
            var award = gen.CreateDummyRestrictedAward(equityHolderId, companyId, uid, baseAward);
            try
            {
                var saveResult = award.Save(AwardRepository, AwardValidationRepository,PlanRepository, userId, companyId);
                Assert.Equal(true, saveResult.Successful);
                Assert.Equal(GrantStatus.Pending, award.GrantStatus);
                var awardId = saveResult.CreatedIds.First();

                var result = AwardRepository.ActivatePendingRS(awardId, companyId, userId);
                Assert.True(result.Successful);

                var reload = AwardRepository.GetRestrictedAward(companyId, awardId);
                Assert.Equal(GrantStatus.Active, reload.GrantStatus);
            }
            finally
            {
                gen.CleanupCreatedAwards(companyId, equityHolderId, uid, Database);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void ActivateAllPendingRSTest()
        {
            var gen = new AwardDataGenerator();
            var uid = "#generalrsdummy#";
            int companyId = 106371; // ABCC
            int equityHolderId = 2485865; // hank aaron
            int userId = SessionScaffolder.GetUserId("ENGR");

            var baseAward = new RSU();
            var award = gen.CreateDummyRestrictedAward(equityHolderId, companyId, uid, baseAward);
            try
            {
                var saveResult = award.Save(AwardRepository, AwardValidationRepository, PlanRepository, userId, companyId);
                Assert.Equal(true, saveResult.Successful);
                Assert.Equal(GrantStatus.Pending, award.GrantStatus);
                var awardId = saveResult.CreatedIds.First();

                var result = AwardRepository.ActivateAllPendingRS(companyId, userId);
                Assert.True(result.Successful);

                var reload = AwardRepository.GetRestrictedAward(companyId, awardId);
                Assert.Equal(GrantStatus.Active, reload.GrantStatus);
            }
            finally
            {
                gen.CleanupCreatedAwards(companyId, equityHolderId, uid, Database);
            }
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetVestingScheduleTest()
        {
            var result =
                Database.EMS_RS_AWARDS.Where(a => a.RESTRICTEDSTOCKTYPECODE == "A")
                    .Select(rsAward => new { CompanyId = (int)rsAward.COMPANYID, RsAwardId = (int)rsAward.RSAWARDID })
                    .FirstOrDefault();

            if (result == null) return;

            var companyId = result.CompanyId;
            var awardId = result.RsAwardId;

            var award = AwardRepository.GetRestrictedAward(companyId, awardId);
            Assert.NotNull(award);
            Assert.NotNull(award.VestingSchedules);
            Assert.True(award.VestingSchedules.Any());
            award.VestingSchedules.ForEach(schedule =>
            {
                Assert.NotNull(schedule.Id);
                Assert.NotNull(schedule.AwardId);
                Assert.Equal(awardId, schedule.AwardId);
                Assert.Equal(VestGrantType.RestrictedAwards, schedule.GrantType);
                Assert.NotNull(schedule.VestingStart);
                Assert.NotNull(schedule.VestingSegments);
                Assert.True(schedule.VestingSegments.Any());
                Assert.True(schedule.Shares > 0);
                Assert.Equal(schedule.Shares, schedule.VestingSegments.Sum(a => a.Shares));
            });
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetVestingScheduleWithIsAwardLockedTrueTest()
        {
            var result =
                Database.EMS_RS_AWARDS.Where(a => a.RESTRICTEDSTOCKTYPECODE == "PSU").Join(Database.EMS_PERF_SCHEDULES.Where(a => a.AUTOGENERATED == "N"),
                        rsAward => rsAward.PERFSCHEDULEID, perfSchedule => perfSchedule.PERFSCHEDULEID,
                        (rsAward, perfSchedule) => new { CompanyId = (int)rsAward.COMPANYID, RsAwardId = (int)rsAward.RSAWARDID })
                    .FirstOrDefault();

            if (result == null) return;

            var companyId = result.CompanyId;
            var awardId = result.RsAwardId;

            var award = AwardRepository.GetPerformanceRestrictedAward(companyId, awardId);
            Assert.NotNull(award);
            Assert.NotNull(award.VestingSchedules);
            Assert.True(award.VestingSchedules.Any());
            award.VestingSchedules.ForEach(schedule =>
            {
                Assert.NotNull(schedule.Id);
                Assert.NotNull(schedule.AwardId);
                Assert.Equal(awardId, schedule.AwardId);
                Assert.Equal(VestGrantType.PerformanceRestrictedAwards, schedule.GrantType);
                Assert.NotNull(schedule.VestingStart);
                Assert.NotNull(schedule.VestingSegments);
                Assert.True(schedule.VestingSegments.Any());
                Assert.True(schedule.Shares > 0);
                Assert.Equal(schedule.Shares, schedule.VestingSegments.Sum(a => a.Shares));
                Assert.True(schedule.IsAwardLocked);
                Assert.True(schedule.LockAll);
            });
        }

        //[Fact]
        //public void GetVestingScheduleWithProcessTrueTest()
        //{
        //    int companyId = 106371; // ABCC
        //    int awardId = 4757608; // RSA with award num of "874"

        //    var award = AwardRepository.GetPerformanceRestrictedAward(companyId, awardId);
        //    Assert.NotNull(award);
        //    Assert.NotNull(award.VestingSchedules);
        //    Assert.True(award.VestingSchedules.Any());
        //    award.VestingSchedules.ForEach(schedule =>
        //    {
        //        Assert.NotNull(schedule.Id);
        //        Assert.NotNull(schedule.AwardId);
        //        Assert.Equal(awardId, schedule.AwardId);
        //        Assert.Equal(VestGrantType.PerformanceRestrictedAwards, schedule.GrantType);
        //        Assert.NotNull(schedule.VestingStart);
        //        Assert.NotNull(schedule.VestingSegments);
        //        Assert.True(schedule.VestingSegments.Any());
        //        Assert.True(schedule.Shares > 0);
        //        Assert.Equal(schedule.Shares, schedule.VestingSegments.Sum(a => a.Shares));

        //        schedule.VestingSegments.ForEach(segment =>
        //        {
        //            if (segment.VestDate == new DateTime(2015, 05, 01))
        //            {
        //                Assert.True(segment.Processed);
        //            }
        //            else
        //            {
        //                Assert.True(!segment.Processed);
        //            }
        //        });

        //    });
        //}

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetVestingScheduleWithisIsoNonComplicanceTrueTest()
        {
            var result =
                Database.BS__EMS_OPTION_GRANTS.Where(
                        a =>
                            (a.OPTIONTYPECODE.Equals("N") || a.OPTIONTYPECODE.Equals("I")) && a.ISO422ID != null &&
                            a.ISO422ID > 0 && a.VESTINGSCHEDULEID != 10983976)
                    .Select(
                        optionGrant =>
                                new {CompanyId = (int) optionGrant.COMPANYID, GrantId = (int) optionGrant.GRANTID})
                    .FirstOrDefault();

            if (result == null) return;

            var companyId = result.CompanyId;
            var awardId = result.GrantId;

            var award = AwardRepository.GetStockOption(companyId, awardId);
            Assert.NotNull(award);
            Assert.NotNull(award.VestingSchedules);
            Assert.True(award.VestingSchedules.Any());
            award.VestingSchedules.ForEach(schedule =>
            {
                Assert.NotNull(schedule.Id);
                Assert.NotNull(schedule.AwardId);
                Assert.Equal(awardId, schedule.AwardId);
                Assert.Equal(VestGrantType.StockOptions, schedule.GrantType);
                Assert.NotNull(schedule.VestingStart);
                Assert.NotNull(schedule.VestingSegments);
                Assert.True(schedule.VestingSegments.Any());
                Assert.Equal(schedule.Shares, schedule.VestingSegments.Sum(a => a.Shares));
                Assert.True(schedule.IsISONonComplicance);
                Assert.True(schedule.LockAll);
            });
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetVestingScheduleWithIsPerformanceStockOptionsLockedTrueTest()
        {
            var result =
               Database.BS__EMS_OPTION_GRANTS.Where(a => a.OPTIONTYPECODE == "PNQ").Join(Database.EMS_PERF_SCHEDULES.Where(a => a.AUTOGENERATED == "Y"),
                       optionGrant => optionGrant.PERFSCHEDULEID, perfSchedule => perfSchedule.PERFSCHEDULEID,
                       (optionGrant, perfSchedule) => new { CompanyId = (int)optionGrant.COMPANYID, GrantId = (int)optionGrant.GRANTID })
                   .FirstOrDefault();

            

            if (result == null) return;

            var companyId = result.CompanyId;
            var awardId = result.GrantId;

            var award = AwardRepository.GetPerformanceStockOption(companyId, awardId);
            Assert.NotNull(award);
            Assert.NotNull(award.VestingSchedules);
            Assert.True(award.VestingSchedules.Any());
            award.VestingSchedules.ForEach(schedule =>
            {
                Assert.NotNull(schedule.Id);
                Assert.NotNull(schedule.AwardId);
                Assert.Equal(awardId, schedule.AwardId);
                Assert.Equal(VestGrantType.PerformanceStockOptions, schedule.GrantType);
                Assert.NotNull(schedule.VestingStart);
                Assert.NotNull(schedule.VestingSegments);
                Assert.True(schedule.VestingSegments.Any());
                Assert.True(schedule.Shares > 0);
                Assert.Equal(schedule.Shares, schedule.VestingSegments.Sum(a => a.Shares));
                Assert.True(schedule.IsPerformanceStockOptionsLocked);
                Assert.True(schedule.LockAll);
            });
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void ModifyVestingScheduleTest()
        {
            // this is a general test of the repo. the repo will be exercised much more in the individual award type persistence operations

            var gen = new AwardDataGenerator();
            var uid = "#generalrsdummy#";
            var companyId = 106371; // ABCC
            var equityHolderId = 2485865; // hank aaron
            var userId = SessionScaffolder.GetUserId("ENGR");

            var baseAward = new RSA();
            var award = gen.CreateDummyRestrictedAward(equityHolderId, companyId, uid, baseAward);
            award.GrantStatus = GrantStatus.Pending;
            award.AwardComment = "test comment";
            award.AwardLabels = new List<string>() { "SG", "10b5-1" };
            award.SharesGranted = 1000;
            award.CancelledShares = 0;
            award.CompanyId = companyId;
            award.EmployeeAwardAccountingMethod = EmployeeAwardAccountingMethod.Variable;
            award.EquityHolder = new EquityHolder() { Id = equityHolderId };
            award.ExpenseStartType = ExpenseStartType.VestingStartDate;
            award.GrantActionDate = DateTime.Now.Date.AddDays(10);
            award.GrantActionSetup = GrantActionSetup.AcceptanceRequested;
            award.GrantPackageCode = "RDOM";
            award.RetirementEligibilityDate = DateTime.Now.Date.AddYears(20);
            award.SpecialInstructions = SpecialInstructions.NoReporting;
            award.SystemEntryDate = award.AccountingCreateDate;
            award.VestingStartDate = DateTime.Now.Date.AddDays(1).Date;
            award.VestingStopDate = DateTime.Now.Date.AddYears(4).AddDays(1).Date;
            award.PlanProvisionOverride = new PlanProvisionOverride() { AccelerateCalendarYears = 5, AccelerateVesting = true, AllowEarlyExercise = true, RequireExerciseApproval = true };
            award.FairValueOverrides.Add(new AwardFairValueOverride()
            {
                AsOfDate = DateTime.Now.Date,
                FairMarketValue = 5,
                FairValue = 7,
                PurchasePrice = 11,
                TrancheDate = new DateTime(2011, 1, 1)
            });
            award.ExpenseOverrides.Add(new ExpenseOverride()
            {
                AsOfDate = DateTime.Now.Date,
                CommonEquivalentExpenseToDate = 11,
                ExpenseToDate = 12,
                VestedExpense = 2
            });
            award.ForfeitureRateOverrides.Add(new ForfeitureRateOverride()
            {
                AsOfDate = DateTime.Now.Date,
                AllExperienceGroups = true,
                AllVestingYears = true,
                BeginDate = DateTime.Now.Date.AddYears(1),
                ForfeiturePercentage = 11,
                VestingYears = 2
            });
            award.ServicePeriodOverrides.Add(new ServicePeriodOverride()
            {
                AsOfDate = DateTime.Now.Date,
                RecognizeUnamortizedExpenseStraightline = true,
                ServicePeriodBeginDate = DateTime.Now.Date.AddMonths(1),
                ServicePeriodEndDate = DateTime.Now.Date.AddMonths(9).AddYears(4)
            });

            try
            {

                var result = AwardRepository.CreateRestrictedAward(companyId, userId, award);
                Assert.Equal(true, result.Successful);
                // create vesting scheudles
                AwardRepository.CreateVestingSchedules(result.CreatedIds.First(), userId, "RS");

                // reload the award and verify
                var reload = AwardRepository.GetRestrictedAward(companyId, result.CreatedIds.First());

                Assert.NotNull(reload.VestingSchedules);
                Assert.True(reload.VestingSchedules.Any());
                reload.VestingSchedules.ForEach(schedule =>
                {
                    Assert.NotNull(schedule.Id);
                    Assert.NotNull(schedule.AwardId);
                    Assert.Equal(reload.Id, schedule.AwardId);
                    Assert.Equal(VestGrantType.RestrictedAwards, schedule.GrantType);
                    Assert.NotNull(schedule.VestingStart);
                    Assert.NotNull(schedule.VestingSegments);
                    Assert.True(schedule.VestingSegments.Any());
                    Assert.True(schedule.Shares > 0);
                    Assert.Equal(schedule.Shares, schedule.VestingSegments.Sum(a => a.Shares));
                    Assert.True(schedule.VestingSegments.Count == 1);


                    //modify
                    var segment = schedule.VestingSegments[0];
                    segment.Shares = 850;

                    //add new rows to vesting segments
                    var segment1 = new VestingScheduleSegment
                    {
                        DatePerformanceFactorApplied = null,
                        IsValid = true,
                        Processed = false,
                        SegmentNumber = schedule.VestingSegments.Count + 1,
                        Shares = 50,
                        VestFrequency = VestFrequency.OnceAtEnd,
                        VestDate = segment.VestDate.AddDays(1),
                    };
                    //add new rows to vesting segments
                    var segment2 = new VestingScheduleSegment
                    {
                        DatePerformanceFactorApplied = null,
                        IsValid = true,
                        Processed = false,
                        SegmentNumber = schedule.VestingSegments.Count + 2,
                        Shares = 100,
                        VestFrequency = VestFrequency.OnceAtEnd,
                        VestDate = segment.VestDate.AddDays(2)
                    };

                    schedule.VestingSegments.Add(segment1);
                    schedule.VestingSegments.Add(segment2);

                    //save changes
                    schedule.ModifyVestingSchedule(AwardRepository, companyId, userId);
                });

                reload = AwardRepository.GetRestrictedAward(companyId, result.CreatedIds.First());
                Assert.Equal(0, reload.VestingTemplateId);
                reload.VestingSchedules.ForEach(schedule =>
                {
                    Assert.NotNull(schedule.Id);
                    Assert.NotNull(schedule.AwardId);
                    Assert.Equal(reload.Id, schedule.AwardId);
                    Assert.Equal(VestGrantType.RestrictedAwards, schedule.GrantType);
                    Assert.NotNull(schedule.VestingStart);
                    Assert.NotNull(schedule.VestingSegments);
                    Assert.True(schedule.VestingSegments.Any());
                    Assert.True(schedule.Shares > 0);
                    Assert.Equal(schedule.Shares, schedule.VestingSegments.Sum(a => a.Shares));
                    Assert.Equal(3, schedule.VestingSegments.Count);
                    Assert.Equal(850, schedule.VestingSegments[0].Shares);
                    Assert.Equal(1, schedule.VestingSegments[0].SegmentNumber);
                    Assert.Equal(50, schedule.VestingSegments[1].Shares);
                    Assert.Equal(2, schedule.VestingSegments[1].SegmentNumber);
                    Assert.Equal(100, schedule.VestingSegments[2].Shares);
                    Assert.Equal(3, schedule.VestingSegments[2].SegmentNumber);
                });

            }
            finally
            {
                gen.CleanupCreatedAwards(companyId, equityHolderId, uid, Database);
            }
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void CreateNewVestingScheduleTest()
        {
            // this is a general test of the repo. the repo will be exercised much more in the individual award type persistence operations

            var gen = new AwardDataGenerator();
            var uid = "#generalrsdummy#";
            var companyId = 106371; // ABCC
            var equityHolderId = 2485865; // hank aaron
            var userId = SessionScaffolder.GetUserId("ENGR");

            var baseAward = new RSA();
            var award = gen.CreateDummyRestrictedAward(equityHolderId, companyId, uid, baseAward);
            award.GrantStatus = GrantStatus.Pending;
            award.AwardComment = "test comment";
            award.AwardLabels = new List<string>() { "SG", "10b5-1" };
            award.SharesGranted = 1000;
            award.CancelledShares = 0;
            award.CompanyId = companyId;
            award.EmployeeAwardAccountingMethod = EmployeeAwardAccountingMethod.Variable;
            award.EquityHolder = new EquityHolder() { Id = equityHolderId };
            award.ExpenseStartType = ExpenseStartType.VestingStartDate;
            award.GrantActionDate = DateTime.Now.Date.AddDays(10);
            award.GrantActionSetup = GrantActionSetup.AcceptanceRequested;
            award.GrantPackageCode = "RDOM";
            award.RetirementEligibilityDate = DateTime.Now.Date.AddYears(20);
            award.SpecialInstructions = SpecialInstructions.NoReporting;
            award.SystemEntryDate = award.AccountingCreateDate;
            award.VestingStartDate = DateTime.Now.Date.AddDays(1).Date;
            award.VestingStopDate = DateTime.Now.Date.AddYears(4).AddDays(1).Date;
            award.PlanProvisionOverride = new PlanProvisionOverride() { AccelerateCalendarYears = 5, AccelerateVesting = true, AllowEarlyExercise = true, RequireExerciseApproval = true };
            award.FairValueOverrides.Add(new AwardFairValueOverride()
            {
                AsOfDate = DateTime.Now.Date,
                FairMarketValue = 5,
                FairValue = 7,
                PurchasePrice = 11,
                TrancheDate = new DateTime(2011, 1, 1)
            });
            award.ExpenseOverrides.Add(new ExpenseOverride()
            {
                AsOfDate = DateTime.Now.Date,
                CommonEquivalentExpenseToDate = 11,
                ExpenseToDate = 12,
                VestedExpense = 2
            });
            award.ForfeitureRateOverrides.Add(new ForfeitureRateOverride()
            {
                AsOfDate = DateTime.Now.Date,
                AllExperienceGroups = true,
                AllVestingYears = true,
                BeginDate = DateTime.Now.Date.AddYears(1),
                ForfeiturePercentage = 11,
                VestingYears = 2
            });
            award.ServicePeriodOverrides.Add(new ServicePeriodOverride()
            {
                AsOfDate = DateTime.Now.Date,
                RecognizeUnamortizedExpenseStraightline = true,
                ServicePeriodBeginDate = DateTime.Now.Date.AddMonths(1),
                ServicePeriodEndDate = DateTime.Now.Date.AddMonths(9).AddYears(4)
            });

            try
            {

                var result = AwardRepository.CreateRestrictedAward(companyId, userId, award);
                Assert.Equal(true, result.Successful);
                // create vesting scheudles
                AwardRepository.CreateVestingSchedules(result.CreatedIds.First(), userId, "RS");

                // reload the award and verify
                var reload = AwardRepository.GetRestrictedAward(companyId, result.CreatedIds.First());

                Assert.NotNull(reload.VestingSchedules);
                Assert.True(reload.VestingSchedules.Any());

                var maxDate = reload.VestingSchedules.Max(a => a.VestingStart);
                var schedule = reload.VestingSchedules.FirstOrDefault(a => a.VestingStart == maxDate);

                Assert.NotNull(schedule);

                schedule.VestingStart = new DateTime(2013, 10, 10).Date;
                var newResult = schedule.CreateNewVestingSchedule(AwardRepository, AwardValidationRepository, companyId, userId, 22);
                Assert.False(newResult.Successful);
                Assert.True(newResult.Errors.Any());
                Assert.Equal("New As Of date 10/10/2013 must be on or after Award Date.", newResult.Errors[0]);


                //reload = AwardRepository.GetRestrictedAward(companyId, result.CreatedIds.First());
                //maxDate = reload.VestingSchedules.Max(a => a.VestingStart);

                schedule.VestingStart = maxDate.Date;

                Assert.NotNull(schedule);

                var newDate = DateTime.Now.AddDays(10).Date;
                schedule.VestingStart = newDate;
                newResult = schedule.CreateNewVestingSchedule(AwardRepository, AwardValidationRepository, companyId, userId, 22);
                Assert.True(newResult.Successful);
                Assert.False(newResult.Errors.Any());

                reload = AwardRepository.GetRestrictedAward(companyId, result.CreatedIds.First());
                Assert.NotNull(reload.VestingSchedules);
                Assert.True(reload.VestingSchedules.Any());
                Assert.Equal(2, reload.VestingSchedules.Count);
                Assert.Equal(newDate, reload.VestingSchedules[1].VestingStart);
                Assert.Equal(reload.VestingSchedules[0].VestingSegments.Count, reload.VestingSchedules[1].VestingSegments.Count);
                Assert.Equal(reload.VestingSchedules[0].VestingSegments[0].Shares, reload.VestingSchedules[1].VestingSegments[0].Shares);
                Assert.Equal(reload.VestingSchedules[0].VestingSegments[0].VestDate, reload.VestingSchedules[1].VestingSegments[0].VestDate);
                Assert.Equal(reload.VestingSchedules[0].VestingSegments[0].VestFrequency, reload.VestingSchedules[1].VestingSegments[0].VestFrequency);
                Assert.Equal(reload.VestingSchedules[0].VestingSegments[0].Processed, reload.VestingSchedules[1].VestingSegments[0].Processed);

            }
            finally
            {
                gen.CleanupCreatedAwards(companyId, equityHolderId, uid, Database);
            }
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void DeleteVestingScheduleTest()
        {
            // this is a general test of the repo. the repo will be exercised much more in the individual award type persistence operations

            var gen = new AwardDataGenerator();
            var uid = "#generalrsdummy#";
            var companyId = 106371; // ABCC
            var equityHolderId = 2485865; // hank aaron
            var userId = SessionScaffolder.GetUserId("ENGR");

            var baseAward = new RSA();
            var award = gen.CreateDummyRestrictedAward(equityHolderId, companyId, uid, baseAward);
            award.GrantStatus = GrantStatus.Pending;
            award.AwardComment = "test comment";
            award.AwardLabels = new List<string>() { "SG", "10b5-1" };
            award.SharesGranted = 1000;
            award.CancelledShares = 0;
            award.CompanyId = companyId;
            award.EmployeeAwardAccountingMethod = EmployeeAwardAccountingMethod.Variable;
            award.EquityHolder = new EquityHolder() { Id = equityHolderId };
            award.ExpenseStartType = ExpenseStartType.VestingStartDate;
            award.GrantActionDate = DateTime.Now.Date.AddDays(10);
            award.GrantActionSetup = GrantActionSetup.AcceptanceRequested;
            award.GrantPackageCode = "RDOM";
            award.RetirementEligibilityDate = DateTime.Now.Date.AddYears(20);
            award.SpecialInstructions = SpecialInstructions.NoReporting;
            award.SystemEntryDate = award.AccountingCreateDate;
            award.VestingStartDate = DateTime.Now.Date.AddDays(1).Date;
            award.VestingStopDate = DateTime.Now.Date.AddYears(4).AddDays(1).Date;
            award.PlanProvisionOverride = new PlanProvisionOverride() { AccelerateCalendarYears = 5, AccelerateVesting = true, AllowEarlyExercise = true, RequireExerciseApproval = true };
            award.FairValueOverrides.Add(new AwardFairValueOverride()
            {
                AsOfDate = DateTime.Now.Date,
                FairMarketValue = 5,
                FairValue = 7,
                PurchasePrice = 11,
                TrancheDate = new DateTime(2011, 1, 1)
            });
            award.ExpenseOverrides.Add(new ExpenseOverride()
            {
                AsOfDate = DateTime.Now.Date,
                CommonEquivalentExpenseToDate = 11,
                ExpenseToDate = 12,
                VestedExpense = 2
            });
            award.ForfeitureRateOverrides.Add(new ForfeitureRateOverride()
            {
                AsOfDate = DateTime.Now.Date,
                AllExperienceGroups = true,
                AllVestingYears = true,
                BeginDate = DateTime.Now.Date.AddYears(1),
                ForfeiturePercentage = 11,
                VestingYears = 2
            });
            award.ServicePeriodOverrides.Add(new ServicePeriodOverride()
            {
                AsOfDate = DateTime.Now.Date,
                RecognizeUnamortizedExpenseStraightline = true,
                ServicePeriodBeginDate = DateTime.Now.Date.AddMonths(1),
                ServicePeriodEndDate = DateTime.Now.Date.AddMonths(9).AddYears(4)
            });

            try
            {

                var result = AwardRepository.CreateRestrictedAward(companyId, userId, award);
                Assert.Equal(true, result.Successful);
                // create vesting scheudles
                AwardRepository.CreateVestingSchedules(result.CreatedIds.First(), userId, "RS");

                // reload the award and verify
                var reload = AwardRepository.GetRestrictedAward(companyId, result.CreatedIds.First());

                var maxDate = reload.VestingSchedules.Max(a => a.VestingStart);
                var schedule = reload.VestingSchedules.FirstOrDefault(a => a.VestingStart == maxDate);
                Assert.NotNull(schedule);
                var newDate = DateTime.Now.AddDays(10).Date;
                schedule.VestingStart = newDate;
                schedule.CreateNewVestingSchedule(AwardRepository, AwardValidationRepository, companyId, userId, 22);

                reload = AwardRepository.GetRestrictedAward(companyId, result.CreatedIds.First());

                Assert.NotNull(reload.VestingSchedules);
                Assert.True(reload.VestingSchedules.Any());
                Assert.Equal(2, reload.VestingSchedules.Count);
                Assert.Equal(newDate, reload.VestingSchedules[1].VestingStart);
                Assert.Equal(reload.VestingSchedules[0].VestingSegments.Count, reload.VestingSchedules[1].VestingSegments.Count);
                Assert.Equal(reload.VestingSchedules[0].VestingSegments[0].Shares, reload.VestingSchedules[1].VestingSegments[0].Shares);
                Assert.Equal(reload.VestingSchedules[0].VestingSegments[0].VestDate, reload.VestingSchedules[1].VestingSegments[0].VestDate);
                Assert.Equal(reload.VestingSchedules[0].VestingSegments[0].VestFrequency, reload.VestingSchedules[1].VestingSegments[0].VestFrequency);
                Assert.Equal(reload.VestingSchedules[0].VestingSegments[0].Processed, reload.VestingSchedules[1].VestingSegments[0].Processed);

                var newResult = AwardRepository.DeleteVestingSchedule(reload.VestingScheduleId, newDate, userId);
                Assert.True(newResult.Successful);
                Assert.False(newResult.Errors.Any());

                reload = AwardRepository.GetRestrictedAward(companyId, result.CreatedIds.First());
                Assert.NotNull(reload.VestingSchedules);
                Assert.True(reload.VestingSchedules.Any());
                Assert.Equal(1, reload.VestingSchedules.Count);
                Assert.True(reload.VestingSchedules[0].VestingSegments.Any());
                Assert.Equal(1, reload.VestingSchedules[0].VestingSegments.Count);
                Assert.Equal(1000, reload.VestingSchedules[0].VestingSegments[0].Shares);


            }
            finally
            {
                gen.CleanupCreatedAwards(companyId, equityHolderId, uid, Database);
            }
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetVestingTemplateOptionsTest()
        {
            var options = AwardRepository.GetVestingTemplateOptions();
            Assert.NotNull(options);
            Assert.NotNull(options.Units);
            Assert.True(options.Units.Any());
            Assert.NotNull(options.Frequencies);
            Assert.True(options.Frequencies.Any());
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetProcessedBankingCyclesTest()
        {
            var companyId = 106371;
            var result = AwardRepository.GetProcessedBankingCycles(companyId);
            Assert.NotNull(result);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GeneralCancelReplaceOptionTest()
        {
            // this is a general test of the repo. the repo will be exercised much more in the individual award type persistence operations

            var gen = new AwardDataGenerator();
            var uid = "#generaloptiondummy#";
            int companyId = 106371; // ABCC
            int equityHolderId = 2485865; // hank aaron
            int userId = SessionScaffolder.GetUserId("ENGR");

            var baseAward = new NQSO();
            var originalAward = gen.CreateDummyOption(equityHolderId, companyId, uid, baseAward);
            originalAward.CompanyId = companyId;
            originalAward.EmployeeAwardAccountingMethod = EmployeeAwardAccountingMethod.Variable;
            originalAward.EquityHolder = new EquityHolder() { Id = equityHolderId };
            originalAward.SystemEntryDate = originalAward.AccountingCreateDate;
           
            var ISObaseAward = new ISO();
            var regrantAward = gen.CreateDummyOption(equityHolderId, companyId, uid, ISObaseAward);
            regrantAward.GrantStatus = GrantStatus.Active;
            regrantAward.CompanyId = companyId;
            regrantAward.EquityHolder = new EquityHolder() { Id = equityHolderId };
            regrantAward.SystemEntryDate = regrantAward.AccountingCreateDate;
            regrantAward.GrantTypeModified = "O";


            try
            {
                var result = AwardRepository.CreateStockOption(companyId, userId, originalAward);
                Assert.Equal(true, result.Successful);
                var originalAwardId = result.CreatedIds.First();
                regrantAward.GrantIdModified = originalAwardId; // get the original award id
                regrantAward.Id = 0; // set this id to 0 to treat it as a new grant
                result = AwardRepository.CreateStockOption(companyId, userId, regrantAward);
                Assert.Equal(true, result.Successful);
                var originalAwardModel = AwardRepository.GetStockOption(companyId, originalAwardId);
                var updatedAwardModel = AwardRepository.GetStockOption(companyId, result.CreatedIds.First());

                Assert.Equal(originalAwardModel.AwardType, AwardType.NQSO);
                Assert.Equal(updatedAwardModel.AwardType, AwardType.ISO);
                Assert.Equal(updatedAwardModel.LinkedCancelledGrantId, originalAwardModel.Id);
                Assert.Equal(originalAwardModel.LinkedReGrantId, updatedAwardModel.Id);;

            }
            finally
            {
                gen.CleanupCreatedAwards(companyId, equityHolderId, uid, Database);
            }
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GeneralCancelReplaceRSAwardTest()
        {
            // this is a general test of the repo. the repo will be exercised much more in the individual award type persistence operations
            // this is a general test of the repo. the repo will be exercised much more in the individual award type persistence operations

            var gen = new AwardDataGenerator();
            var uid = "#gnrlupdrsdummy#";
            int companyId = 106371; // ABCC
            int equityHolderId = 2485865; // hank aaron
            int userId = SessionScaffolder.GetUserId("ENGR");

            var baseAward = new RSA();
            var originalAward = gen.CreateDummyRestrictedAward(equityHolderId, companyId, uid, baseAward);
            originalAward.GrantStatus = GrantStatus.Pending;
            originalAward.CompanyId = companyId;
            originalAward.EquityHolder = new EquityHolder() { Id = equityHolderId };

            var rsuBaseAward = new RSU();
            var regrantAward = gen.CreateDummyRestrictedAward(equityHolderId, companyId, uid, rsuBaseAward);
            regrantAward.GrantStatus = GrantStatus.Active;
            regrantAward.CompanyId = companyId;
            regrantAward.EquityHolder = new EquityHolder() { Id = equityHolderId };
            regrantAward.ReleaseDateAfterDeferral = new DateTime();
            regrantAward.ReleaseAtTermination = false;
            regrantAward.GrantTypeModified = "R";

            try
            {
                var result = AwardRepository.CreateRestrictedAward(companyId, userId, originalAward);
                Assert.Equal(true, result.Successful);
                var originalAwardId = result.CreatedIds.First();
                regrantAward.GrantIdModified = originalAwardId; // get the original award id
                regrantAward.Id = 0; // set this id to 0 to treat it as a new grant
                result = AwardRepository.CreateRestrictedAward(companyId, userId, regrantAward);
                Assert.Equal(true, result.Successful);
                var originalAwardModel = AwardRepository.GetRestrictedAward(companyId, originalAwardId);
                var updatedAwardModel = AwardRepository.GetRestrictedAward(companyId, result.CreatedIds.First());

                Assert.Equal(originalAwardModel.AwardType, AwardType.RSA);
                Assert.Equal(updatedAwardModel.AwardType, AwardType.RSU);
                Assert.Equal(updatedAwardModel.LinkedCancelledGrantId, originalAwardModel.Id);
                Assert.Equal(originalAwardModel.LinkedReGrantId, updatedAwardModel.Id); ;

            }
            finally
            {
                gen.CleanupCreatedAwards(companyId, equityHolderId, uid, Database);
            }
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GeneralCancelReplacePerformanceRSAwardTest()
        {

            var gen = new AwardDataGenerator();
            var uid = "#gnrlupdrsdummy#";
            int companyId = 106371; // ABCC
            int equityHolderId = 2485865; // hank aaron
            int userId = SessionScaffolder.GetUserId("ENGR");

            var baseAward = new ISO();
            var originalAward = gen.CreateDummyOption(equityHolderId, companyId, uid, baseAward);
            originalAward.GrantStatus = GrantStatus.Pending;
            originalAward.CompanyId = companyId;
            originalAward.EquityHolder = new EquityHolder() { Id = equityHolderId };

            var rsuBaseAward = new PSSM();
            var regrantAward = gen.CreateDummyPerformanceRestrictedAward(equityHolderId, companyId, uid, rsuBaseAward);
            regrantAward.GrantStatus = GrantStatus.Active;
            regrantAward.CompanyId = companyId;
            regrantAward.EquityHolder = new EquityHolder() { Id = equityHolderId };
            regrantAward.ReleaseDateAfterDeferral = new DateTime();
            regrantAward.ReleaseAtTermination = false;
            regrantAward.GrantTypeModified = "O";

            try
            {
                var result = AwardRepository.CreateStockOption(companyId, userId, originalAward);
                Assert.Equal(true, result.Successful);
                var originalAwardId = result.CreatedIds.First();
                regrantAward.GrantIdModified = originalAwardId; // get the original award id
                regrantAward.Id = 0; // set this id to 0 to treat it as a new grant
                result = AwardRepository.CreatePerformanceRestrictedAward(companyId, userId, regrantAward);
                Assert.Equal(true, result.Successful);
                var originalAwardModel = AwardRepository.GetStockOption(companyId, originalAwardId);
                var updatedAwardModel = AwardRepository.GetPerformanceRestrictedAward(companyId, result.CreatedIds.First());

                Assert.Equal(originalAwardModel.AwardType, AwardType.ISO);
                Assert.Equal(updatedAwardModel.AwardType, AwardType.PSSM);
                Assert.Equal(updatedAwardModel.LinkedCancelledGrantId, originalAwardModel.Id);
                Assert.Equal(originalAwardModel.LinkedReGrantId, updatedAwardModel.Id); ;

            }
            finally
            {
                gen.CleanupCreatedAwards(companyId, equityHolderId, uid, Database);
            }
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetPerformanceStockOptionVestedEvents()
        {
            var uid = "#generalperfrsdummy#";
            int companyId = 107092; // QA-Diablo Unit Test Only

            var options = AwardRepository.GetPerformanceStockOptionVestedEvents(companyId, 5, 1);
            Assert.NotNull(options);
            Assert.True(options.Any());

        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetPerformanceStockOptionVestedEventsWithFilters()
        {
            var uid = "#generalperfrsdummy#";
            int companyId = 107092; // QA-Diablo Unit Test Only

            var filters = new Dictionary<string, List<string>> {{"awardNumber", new List<string> {"02032015 0021 PNQ"}}};

            var options = AwardRepository.GetPerformanceStockOptionVestedEvents(companyId, 5, 1, filters);
            Assert.NotNull(options);
            Assert.True(options.Any());
            Assert.True(options.Count == 1);

        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void SaveVestingTemplateTest()
        {
            int companyId = 107092; // QA-Diablo Unit Test Only
            
            var template = new VestingTemplate
            {
                ScheduleName = "UnitTest " + Randomizer.RandomString(8),
                Description = "UnitTest",
                IsDefault = true,
                VestingTemplateSegments=new List<VestingTemplateSegment>
                {
                    new VestingTemplateSegment
                    {
                        SegmentNumber = 1,
                        VestFrequency = VestFrequency.OnceAtEnd,
                        PeriodicUnits = 1,
                        PeriodicUnitType = CommonDateType.Days,
                        VestingPercent = 100
                    }
                }
            };
            
            var result = template.Save(AwardRepository, AwardValidationRepository, companyId, 0, 22, 0, false);
            template.Id = result.CreatedIds.First();
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void VestingTemplateWithInvalidSegmentValidatorTest()
        {
            int companyId = 107092; // QA-Diablo Unit Test Only
            
            var template = new VestingTemplate
            {
                ScheduleName = "UnitTest " + Randomizer.RandomString(8),
                Description = "UnitTest",
                IsDefault = true,
                VestingTemplateSegments=new List<VestingTemplateSegment>
                {
                    new VestingTemplateSegment
                    {
                        SegmentNumber = 1,
                        VestFrequency = VestFrequency.OnceAtEnd,
                        PeriodicUnits = 1,
                        PeriodicUnitType = CommonDateType.Days,
                        VestingPercent = 100
                    }
                }
            };
            
            var result = template.Save(AwardRepository, AwardValidationRepository, companyId, 0, 22, 0, false);
            template.Id = result.CreatedIds.First();
        }
    }
}
