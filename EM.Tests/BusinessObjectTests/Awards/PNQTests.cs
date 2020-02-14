using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Awards.Overrides;
using EM.BusinessLogic.Awards.Validation;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Plans.Enums;
using Xunit;

namespace EM.Tests.BusinessObjectTests.Awards 
{
    public class PNQTests : BaseTest
    {
        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void CreatePNQTest()
        {
            var gen = new AwardDataGenerator();
            var uid = "#pnqdummy#";
            int companyId = 106371; // ABCC
            int equityHolderId = 2485865; // hank aaron
            int userId = SessionScaffolder.GetUserId("ENGR");

            var baseAward = new PNQ();
            var award = gen.CreateDummyPerfOption(equityHolderId, companyId,uid, baseAward);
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
            award.GrantActionStatus = GrantActionStatus.Acknowledged;
            award.GrantPackageCode = "RDOM";
            award.RetirementEligibilityDate = DateTime.Now.Date.AddYears(20);
            award.SpecialInstructions = SpecialInstructions.NoReporting;
            award.SystemEntryDate = award.AccountingCreateDate;
            award.VestingStartDate = DateTime.Now.Date.AddDays(1);
            award.VestingStopDate = DateTime.Now.Date.AddYears(4);
            award.PerformanceScheduleId = 82143;
            award.PerformanceSchedule = "4 year cliff";
            award.MinimumPerformanceFactor = 5;
            award.MaximumPerformanceFactor = 125;
            award.TargetSharesGranted = award.SharesGranted;
            //award.SharesCancelledDueToPerformance = 0;
            //award.IncrementalShares = 0;
            award.SharesWithheldForTaxes = 0;
            award.ExercisableSharesVested = 0;
            award.PerformanceCycleSegments.Clear();
            award.PerformanceCycleSegments.Add(new PerformanceCycleSegment()
            {
                BankedSharesForCycle = 0,
                CycleBeginDate = award.GrantDate.AddDays(1),
                CycleEndDate = award.GrantDate.AddYears(4),
                CycleIncrementalShares = 0,
                CycleNumber = 1,
                CycleSharesCancelled = 0,
                CycleTargetShares = award.SharesGranted,
                PercentSharesGranted = 100,
                Time = 5,
                Unit = "M",
                PerformanceMetricSegments = new List<PerformanceMetricSegment>()
                {
                    new PerformanceMetricSegment()
                    {
                        ActualPerformanceFactor= 0,
                        MaximumPerformanceFactor = 125,
                        MinimumPerformanceFactor = 5,
                        MetricName = award.PerformanceSchedule,
                        MetricIncrementalShares = 0,
                        MetricCancelledShares = 0,
                        MetricTargetShares = award.SharesGranted,
                        MetricNumber = 1,
                        PercentOfCycleSegmentShares = 100
                    }
                }
            });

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
                var result = award.Save(AwardRepository, AwardValidationRepository, PlanRepository, userId, companyId);
                Assert.Equal(true, result.Successful);

                var reload = (PNQ)AwardRepository.GetPerformanceStockOption(companyId, result.CreatedIds.First());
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
                Assert.NotEqual(award.VestingScheduleId, reload.VestingScheduleId);
                Assert.Equal(award.VestingStartDate, reload.VestingStartDate);
                Assert.Equal(award.VestingStopDate.Value.AddDays(1), reload.VestingStopDate); // oracle increments the day
                Assert.Equal(award.VestingTemplateId, reload.VestingTemplateId);
                Assert.Equal(award.PlanProvisionOverride.AccelerateCalendarYears, reload.PlanProvisionOverride.AccelerateCalendarYears);
                Assert.Equal(award.PlanProvisionOverride.AccelerateVesting, reload.PlanProvisionOverride.AccelerateVesting);
                Assert.Equal(award.PlanProvisionOverride.AllowEarlyExercise, reload.PlanProvisionOverride.AllowEarlyExercise);
                Assert.Equal(award.PlanProvisionOverride.RequireExerciseApproval, reload.PlanProvisionOverride.RequireExerciseApproval);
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
                Assert.Equal(award.MinimumPerformanceFactor, reload.MinimumPerformanceFactor);
                Assert.Equal(award.MaximumPerformanceFactor, reload.MaximumPerformanceFactor);
                Assert.Equal(award.PerformanceSchedule, reload.PerformanceSchedule);
                Assert.Equal(award.TargetSharesGranted, reload.TargetSharesGranted);
                Assert.Equal(award.TargetSharesGranted, reload.SharesScheduledToVest);
                Assert.Equal(award.SharesCancelledDueToPerformance, reload.SharesCancelledDueToPerformance);
                Assert.Equal(award.IncrementalShares, reload.IncrementalShares);
                Assert.Equal(award.TargetSharesGranted, reload.ActualSharesEarned);
                Assert.Equal(award.SharesWithheldForTaxes, reload.SharesWithheldForTaxes);
                Assert.Equal(award.ExercisableSharesVested, reload.ExercisableSharesVested);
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
                gen.CleanupCreatedAwards(companyId, equityHolderId, uid, Database);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void UpdatePNQTest()
        {
            var gen = new AwardDataGenerator();
            var uid = "#pnqupdate#";
            int companyId = 106371; // ABCC
            int equityHolderId = 2485865; // hank aaron
            int userId = SessionScaffolder.GetUserId("ENGR");

            var baseAward = new PNQ();
            var originalAward = gen.CreateDummyPerfOption(equityHolderId, companyId,uid, baseAward);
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
            originalAward.GrantActionStatus = GrantActionStatus.Acknowledged;
            originalAward.GrantPackageCode = "RDOM";
            originalAward.RetirementEligibilityDate = DateTime.Now.Date.AddYears(20);
            originalAward.SpecialInstructions = SpecialInstructions.NoReporting;
            originalAward.SystemEntryDate = originalAward.AccountingCreateDate;
            originalAward.VestingStartDate = DateTime.Now.Date.AddDays(1);
            originalAward.VestingStopDate = DateTime.Now.Date.AddYears(4);
            originalAward.PerformanceSchedule = "4 year cliff";
            originalAward.PerformanceScheduleId = 82143;
            originalAward.MinimumPerformanceFactor = 5;
            originalAward.MaximumPerformanceFactor = 125;
            originalAward.TargetSharesGranted = originalAward.SharesGranted;
            //originalAward.SharesCancelledDueToPerformance = 0;
            //originalAward.IncrementalShares = 0;
            originalAward.SharesWithheldForTaxes = 0;
            originalAward.ExercisableSharesVested = 0;
            originalAward.PerformanceCycleSegments.Clear();
            originalAward.PerformanceCycleSegments.Add(new PerformanceCycleSegment()
            {
                BankedSharesForCycle = 0,
                CycleBeginDate = originalAward.GrantDate.AddDays(1),
                CycleEndDate = originalAward.GrantDate.AddYears(4),
                CycleIncrementalShares = 0,
                CycleNumber = 1,
                CycleSharesCancelled = 0,
                CycleTargetShares = originalAward.SharesGranted,
                PercentSharesGranted = 100,
                Time = 5,
                Unit = "D",
                PerformanceMetricSegments = new List<PerformanceMetricSegment>()
                {
                    new PerformanceMetricSegment()
                    {
                        ActualPerformanceFactor= 0,
                        MaximumPerformanceFactor = 125,
                        MinimumPerformanceFactor = 5,
                        MetricName = originalAward.PerformanceSchedule,
                        MetricIncrementalShares = 0,
                        MetricCancelledShares = 0,
                        MetricTargetShares = originalAward.SharesGranted,
                        MetricNumber = 1,
                        PercentOfCycleSegmentShares = 100
                    }
                }
            });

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

            baseAward = new PNQ();
            var updatedAward = gen.CreateDummyPerfOption(equityHolderId, companyId,uid, baseAward);
            updatedAward.GrantStatus = GrantStatus.Repriced;
            updatedAward.AwardComment = "test comment 2";
            updatedAward.AwardLabels = new List<string>() { "SG", "10b5-1" };
            updatedAward.CancelledShares = 0;
            updatedAward.CompanyId = companyId;
            updatedAward.EmployeeAwardAccountingMethod = EmployeeAwardAccountingMethod.Fixed;
            updatedAward.EquityHolder = new EquityHolder() { Id = equityHolderId };
            updatedAward.ExpenseStartType = ExpenseStartType.VestingStartDate;
            updatedAward.GrantActionDate = DateTime.Now.Date.AddDays(10);
            updatedAward.GrantActionSetup = GrantActionSetup.AcceptanceRequired;
            updatedAward.GrantActionStatus = GrantActionStatus.Declined;
            updatedAward.GrantPackageCode = "RDOM";
            updatedAward.RetirementEligibilityDate = DateTime.Now.Date.AddYears(20);
            updatedAward.SpecialInstructions = SpecialInstructions.SpecialProcess;
            updatedAward.SystemEntryDate = updatedAward.AccountingCreateDate;
            updatedAward.VestingStartDate = DateTime.Now.Date.AddDays(1);
            updatedAward.VestingStopDate = DateTime.Now.Date.AddYears(4);
            updatedAward.PerformanceSchedule = "4 year cliff";
            updatedAward.PerformanceScheduleId = 82143;
            updatedAward.MinimumPerformanceFactor = 9;
            updatedAward.MaximumPerformanceFactor = 131;
            updatedAward.TargetSharesGranted = updatedAward.SharesGranted;
            //updatedAward.SharesCancelledDueToPerformance = 0;
            //updatedAward.IncrementalShares = 0;
            updatedAward.SharesWithheldForTaxes = 0;
            updatedAward.ExercisableSharesVested = 0;
            updatedAward.PerformanceCycleSegments.Clear();
            updatedAward.PerformanceCycleSegments.Add(new PerformanceCycleSegment()
            {
                BankedSharesForCycle = 0,
                CycleBeginDate = updatedAward.GrantDate.AddDays(1),
                CycleEndDate = updatedAward.GrantDate.AddYears(4),
                CycleIncrementalShares = 0,
                CycleNumber = 1,
                CycleSharesCancelled = 0,
                CycleTargetShares = updatedAward.SharesGranted,
                PercentSharesGranted = 100,
                Time = 5,
                Unit = "D",
                PerformanceMetricSegments = new List<PerformanceMetricSegment>()
                {
                    new PerformanceMetricSegment()
                    {
                        ActualPerformanceFactor= 0,
                        MaximumPerformanceFactor = 125,
                        MinimumPerformanceFactor = 5,
                        MetricName = updatedAward.PerformanceSchedule,
                        MetricIncrementalShares = 0,
                        MetricCancelledShares = 0,
                        MetricTargetShares = updatedAward.SharesGranted,
                        MetricNumber = 1,
                        PercentOfCycleSegmentShares = 100
                    }
                }
            });

            updatedAward.PlanProvisionOverride.AccelerateCalendarYears = 3;
            updatedAward.PlanProvisionOverride.AccelerateVesting = false;
            updatedAward.PlanProvisionOverride.RequireExerciseApproval = false;
            updatedAward.FairValueOverrides.Add(new OptionFairValueOverride()
            {
                AsOfDate = DateTime.Now.Date,
                DividendRate = 4,
                FairValue = 4,
                MarketPriceAtGrant = 4,
                PricingTerm = 4,
                RiskFreeInterestRate = 4,
                VolatilityRate = 4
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
                ServicePeriodEndDate = DateTime.Now.Date.AddMonths(3).AddYears(7)
            });

            try
            {
                var result = originalAward.Save(AwardRepository, AwardValidationRepository, PlanRepository, userId, companyId);
                Assert.Equal(true, result.Successful);
                var id = result.CreatedIds.First();
                updatedAward.Id = id;

                result = updatedAward.Save(AwardRepository, AwardValidationRepository, PlanRepository, userId, companyId);
                Assert.Equal(true, result.Successful);

                var reload = (PNQ)AwardRepository.GetPerformanceStockOption(companyId, id);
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
                Assert.NotEqual(updatedAward.VestingScheduleId, reload.VestingScheduleId);
                Assert.Equal(updatedAward.VestingStartDate, reload.VestingStartDate);
                Assert.Equal(updatedAward.VestingStopDate.Value.AddDays(1), reload.VestingStopDate); // oracle increments the day
                Assert.Equal(updatedAward.VestingTemplateId, reload.VestingTemplateId);
                Assert.Equal(updatedAward.PlanProvisionOverride.AccelerateCalendarYears, reload.PlanProvisionOverride.AccelerateCalendarYears);
                Assert.Equal(updatedAward.PlanProvisionOverride.AccelerateVesting, reload.PlanProvisionOverride.AccelerateVesting);
                Assert.Equal(updatedAward.PlanProvisionOverride.AllowEarlyExercise, reload.PlanProvisionOverride.AllowEarlyExercise);
                Assert.Equal(updatedAward.PlanProvisionOverride.RequireExerciseApproval, reload.PlanProvisionOverride.RequireExerciseApproval);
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
                Assert.NotEqual(updatedAward.MinimumPerformanceFactor, reload.MinimumPerformanceFactor); // updating perf factor for pnq currently unsupported
                Assert.NotEqual(updatedAward.MaximumPerformanceFactor, reload.MaximumPerformanceFactor); // updating perf factor for pnq currently unsupported
                Assert.Equal(updatedAward.PerformanceSchedule, reload.PerformanceSchedule);
                Assert.Equal(updatedAward.TargetSharesGranted, reload.TargetSharesGranted);
                Assert.Equal(updatedAward.TargetSharesGranted, reload.SharesScheduledToVest);
                Assert.Equal(updatedAward.SharesCancelledDueToPerformance, reload.SharesCancelledDueToPerformance);
                Assert.Equal(updatedAward.IncrementalShares, reload.IncrementalShares);
                Assert.Equal(updatedAward.TargetSharesGranted, reload.ActualSharesEarned);
                Assert.Equal(updatedAward.SharesWithheldForTaxes, reload.SharesWithheldForTaxes);
                Assert.Equal(updatedAward.ExercisableSharesVested, reload.ExercisableSharesVested);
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
        public void PNQValidationTest()
        {
            var gen = new AwardDataGenerator();
            var uid = "#valdummy#";
            int equityHolderId = 2485865; // hank aaron
            int companyId = 106371; // abcc
            int userId = SessionScaffolder.GetUserId("ENGR");

            var baseAward = new PNQ();
            var award = (PNQ)gen.CreateDummyPerfOption(equityHolderId, companyId,uid, baseAward);
            var validator = new PNQValidator(AwardValidationRepository);

            try
            {
                // validate pre-save
                var result = validator.Validate(award);
                Assert.Equal(true, result.IsValid);

                // validate post-save
                var save = award.Save(AwardRepository, AwardValidationRepository, PlanRepository, userId, companyId);
                Assert.Equal(true, save.Successful);
                var id = save.CreatedIds.First();

                var reload = (PNQ)AwardRepository.GetPerformanceStockOption(companyId, id);
                result = validator.Validate(reload);
                Assert.Equal(true, result.IsValid);
            }
            finally
            {
                gen.CleanupCreatedAwards(companyId, equityHolderId, uid, Database);
            }
        }



    }
}
