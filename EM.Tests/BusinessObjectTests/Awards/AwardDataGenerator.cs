using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Plans;
using EM.BusinessLogic.Plans.Enums;
using EM.Entities;

namespace EM.Tests.BusinessObjectTests.Awards
{
    public class AwardDataGenerator 
    {
        public IStockOption CreateDummyOption(int equityHolderId, int companyId, string uniqueId, IStockOption award)
        {
            award.AwardNumber = uniqueId;
            award.CompanyId = companyId;
            award.AccountingCreateDate = new DateTime(2016, 1, 1);
            award.GrantDate = new DateTime(2016, 1, 1);
            award.GrantStatus = GrantStatus.Pending;
            award.SharesGranted = 10;
            award.PlanId = 72716; // rsa reg
            award.GrantPrice = 1;
            award.GrantPriceInput = new CurrencyInput { Currency= "USD" ,ExchangeRate = 1, Value = 1 };
            award.VestingTemplateId = 105117; // 4 year 1 yr cliff
            award.EquityHolder = new EquityHolder {Id = equityHolderId};
            award.EquityHolder.EquityHolderCompanyInfo.HireDate = new DateTime(1990,1,1);
            award.VestingStartDate = new DateTime(2016, 1, 1);
            award.VestingStopDate = new DateTime(2020, 1, 1);
            award.OptionExpirationDate = award.GrantDate.AddYears(10);
            award.PlanProvisionOverride.TerminationOverrides.Add(new TerminationConfiguration
            {
                TerminationAction = TerminationAction.Forfeit,
                TerminationExercisePeriod = TerminationExercisePeriod.Days,
                TerminationExercisePeriodUnits = 99,
                TerminationType = TerminationType.ForCause
            });
            award.PlanProvisionOverride.TerminationOverrides.Add(new TerminationConfiguration
            {
                TerminationAction = TerminationAction.Forfeit,
                TerminationExercisePeriod = TerminationExercisePeriod.Days,
                TerminationExercisePeriodUnits = 99,
                TerminationType = TerminationType.Voluntary
            });
            award.PlanProvisionOverride.TerminationOverrides.Add(new TerminationConfiguration
            {
                TerminationAction = TerminationAction.Forfeit,
                TerminationExercisePeriod = TerminationExercisePeriod.Days,
                TerminationExercisePeriodUnits = 99,
                TerminationType = TerminationType.Involuntary
            });
            award.PlanProvisionOverride.TerminationOverrides.Add(new TerminationConfiguration
            {
                TerminationAction = TerminationAction.Forfeit,
                TerminationExercisePeriod = TerminationExercisePeriod.Days,
                TerminationExercisePeriodUnits = 99,
                TerminationType = TerminationType.Death
            });
            award.PlanProvisionOverride.TerminationOverrides.Add(new TerminationConfiguration
            {
                TerminationAction = TerminationAction.Forfeit,
                TerminationExercisePeriod = TerminationExercisePeriod.Days,
                TerminationExercisePeriodUnits = 99,
                TerminationType = TerminationType.Disability
            });
            award.PlanProvisionOverride.TerminationOverrides.Add(new TerminationConfiguration
            {
                TerminationAction = TerminationAction.Forfeit,
                TerminationExercisePeriod = TerminationExercisePeriod.Days,
                TerminationExercisePeriodUnits = 99,
                TerminationType = TerminationType.Retirement
            });
            return award;
        }

        public IPerformanceStockOption CreateDummyPerfOption(int equityHolderId, int companyId, string uniqueId, IPerformanceStockOption award)
        {
            award.AwardNumber = uniqueId;
            award.CompanyId = companyId;
            award.AccountingCreateDate = new DateTime(2016, 1, 1);
            award.GrantDate = new DateTime(2016, 1, 1);
            award.GrantStatus = GrantStatus.Pending;
            award.SharesGranted = 10;
            award.PlanId = 72716; // rsa reg
            award.GrantPrice = 1;
            award.VestingTemplateId = 105117; // 4 year 1 yr cliff
            award.PerformanceScheduleId = 82143;
            award.PerformanceSchedule = "4 year cliff";
            award.EquityHolder = new EquityHolder { Id = equityHolderId };
            award.EquityHolder.EquityHolderCompanyInfo.HireDate = new DateTime(1990, 1, 1);
            award.VestingStartDate = new DateTime(2016, 1, 1);
            award.VestingStopDate = new DateTime(2020, 1, 1);
            award.OptionExpirationDate = award.GrantDate.AddYears(10);
            award.MinimumPerformanceFactor = 50;
            award.MaximumPerformanceFactor = 150;
            award.PlanProvisionOverride.TerminationOverrides.Add(new TerminationConfiguration
            {
                TerminationAction = TerminationAction.Forfeit,
                TerminationExercisePeriod = TerminationExercisePeriod.Days,
                TerminationExercisePeriodUnits = 99,
                TerminationType = TerminationType.ForCause
            });
            award.PlanProvisionOverride.TerminationOverrides.Add(new TerminationConfiguration
            {
                TerminationAction = TerminationAction.Forfeit,
                TerminationExercisePeriod = TerminationExercisePeriod.Days,
                TerminationExercisePeriodUnits = 99,
                TerminationType = TerminationType.Voluntary
            });
            award.PlanProvisionOverride.TerminationOverrides.Add(new TerminationConfiguration
            {
                TerminationAction = TerminationAction.Forfeit,
                TerminationExercisePeriod = TerminationExercisePeriod.Days,
                TerminationExercisePeriodUnits = 99,
                TerminationType = TerminationType.Involuntary
            });
            award.PlanProvisionOverride.TerminationOverrides.Add(new TerminationConfiguration
            {
                TerminationAction = TerminationAction.Forfeit,
                TerminationExercisePeriod = TerminationExercisePeriod.Days,
                TerminationExercisePeriodUnits = 99,
                TerminationType = TerminationType.Death
            });
            award.PlanProvisionOverride.TerminationOverrides.Add(new TerminationConfiguration
            {
                TerminationAction = TerminationAction.Forfeit,
                TerminationExercisePeriod = TerminationExercisePeriod.Days,
                TerminationExercisePeriodUnits = 99,
                TerminationType = TerminationType.Disability
            });
            award.PlanProvisionOverride.TerminationOverrides.Add(new TerminationConfiguration
            {
                TerminationAction = TerminationAction.Forfeit,
                TerminationExercisePeriod = TerminationExercisePeriod.Days,
                TerminationExercisePeriodUnits = 99,
                TerminationType = TerminationType.Retirement
            });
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
                 Unit = "D",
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
            return award;
        }

        public IRestrictedAward CreateDummyRestrictedAward(int equityHolderId, int companyId, string uniqueId, IRestrictedAward award)
        {
            award.AwardNumber = uniqueId;
            award.CompanyId = companyId;
            award.AccountingCreateDate = new DateTime(2016, 1, 1);
            award.GrantDate = new DateTime(2016, 1, 1);
            award.SharesGranted = 10;
            award.GrantStatus = GrantStatus.Pending;
            award.PlanId = 72716; // rsa reg
            award.MarketPriceAtAward = 1;
            award.VestingTemplateId = 105117; // 4 year 1 yr cliff
            award.EquityHolder = new EquityHolder { Id = equityHolderId };
            award.EquityHolder.EquityHolderCompanyInfo.HireDate = new DateTime(1990, 1, 1);
            award.VestingStartDate = new DateTime(2016, 1, 1);
            award.VestingStopDate = new DateTime(2020, 1, 1);
            award.PlanProvisionOverride.TerminationOverrides.Add(new TerminationConfiguration
            {
                TerminationAction = TerminationAction.Forfeit,
                TerminationExercisePeriod = TerminationExercisePeriod.Days,
                TerminationExercisePeriodUnits = 99,
                TerminationType = TerminationType.ForCause
            });
            award.PlanProvisionOverride.TerminationOverrides.Add(new TerminationConfiguration
            {
                TerminationAction = TerminationAction.Forfeit,
                TerminationExercisePeriod = TerminationExercisePeriod.Days,
                TerminationExercisePeriodUnits = 99,
                TerminationType = TerminationType.Voluntary
            });
            award.PlanProvisionOverride.TerminationOverrides.Add(new TerminationConfiguration
            {
                TerminationAction = TerminationAction.Forfeit,
                TerminationExercisePeriod = TerminationExercisePeriod.Days,
                TerminationExercisePeriodUnits = 99,
                TerminationType = TerminationType.Involuntary
            });
            award.PlanProvisionOverride.TerminationOverrides.Add(new TerminationConfiguration
            {
                TerminationAction = TerminationAction.Forfeit,
                TerminationExercisePeriod = TerminationExercisePeriod.Days,
                TerminationExercisePeriodUnits = 99,
                TerminationType = TerminationType.Death
            });
            award.PlanProvisionOverride.TerminationOverrides.Add(new TerminationConfiguration
            {
                TerminationAction = TerminationAction.Forfeit,
                TerminationExercisePeriod = TerminationExercisePeriod.Days,
                TerminationExercisePeriodUnits = 99,
                TerminationType = TerminationType.Disability
            });
            award.PlanProvisionOverride.TerminationOverrides.Add(new TerminationConfiguration
            {
                TerminationAction = TerminationAction.Forfeit,
                TerminationExercisePeriod = TerminationExercisePeriod.Days,
                TerminationExercisePeriodUnits = 99,
                TerminationType = TerminationType.Retirement
            });
            return award;
        }

        public IPerformanceRestrictedAward CreateDummyPerformanceRestrictedAward(int equityHolderId, int companyId, string uniqueId, IPerformanceRestrictedAward award)
        {
            award.AwardNumber = uniqueId;
            award.CompanyId = companyId;
            award.AccountingCreateDate = DateTime.Now.Date;
            award.GrantDate = DateTime.Now.Date;
            award.SharesGranted = 10;
            award.GrantStatus = GrantStatus.Pending;
            award.PlanId = 75252; // rsa reg
            award.MarketPriceAtAward = 1;
            award.VestingTemplateId = 123793; // 4 year 1 yr cliff
            award.EquityHolder = new EquityHolder { Id = equityHolderId };
            award.EquityHolder.EquityHolderCompanyInfo.HireDate = new DateTime(1990, 1, 1);
            award.VestingStartDate = DateTime.Now.Date;
            award.VestingStopDate = DateTime.Now.Date.AddYears(4);
            award.AwardComment = "test";
            award.PerformanceScheduleId = 255833;
            award.PerformanceSchedule = "Conversion Schedule";
            award.MinimumPerformanceFactor = 2;
            award.MaximumPerformanceFactor = 125;
            award.PlanProvisionOverride.TerminationOverrides.Add(new TerminationConfiguration
            {
                TerminationAction = TerminationAction.Forfeit,
                TerminationExercisePeriod = TerminationExercisePeriod.Days,
                TerminationExercisePeriodUnits = 99,
                TerminationType = TerminationType.ForCause
            });
            award.PlanProvisionOverride.TerminationOverrides.Add(new TerminationConfiguration
            {
                TerminationAction = TerminationAction.Forfeit,
                TerminationExercisePeriod = TerminationExercisePeriod.Days,
                TerminationExercisePeriodUnits = 99,
                TerminationType = TerminationType.Voluntary
            });
            award.PlanProvisionOverride.TerminationOverrides.Add(new TerminationConfiguration
            {
                TerminationAction = TerminationAction.Forfeit,
                TerminationExercisePeriod = TerminationExercisePeriod.Days,
                TerminationExercisePeriodUnits = 99,
                TerminationType = TerminationType.Involuntary
            });
            award.PlanProvisionOverride.TerminationOverrides.Add(new TerminationConfiguration
            {
                TerminationAction = TerminationAction.Forfeit,
                TerminationExercisePeriod = TerminationExercisePeriod.Days,
                TerminationExercisePeriodUnits = 99,
                TerminationType = TerminationType.Death
            });
            award.PlanProvisionOverride.TerminationOverrides.Add(new TerminationConfiguration
            {
                TerminationAction = TerminationAction.Forfeit,
                TerminationExercisePeriod = TerminationExercisePeriod.Days,
                TerminationExercisePeriodUnits = 99,
                TerminationType = TerminationType.Disability
            });
            award.PlanProvisionOverride.TerminationOverrides.Add(new TerminationConfiguration
            {
                TerminationAction = TerminationAction.Forfeit,
                TerminationExercisePeriod = TerminationExercisePeriod.Days,
                TerminationExercisePeriodUnits = 99,
                TerminationType = TerminationType.Retirement
            });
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
                Time = 4,
                Unit = "Y",                
                PerformanceMetricSegments = new List<PerformanceMetricSegment>()
                {
                    new PerformanceMetricSegment()
                    {
                        ActualPerformanceFactor= 0,
                        MaximumPerformanceFactor = 125,
                        MinimumPerformanceFactor = 2,
                        MetricName = award.PerformanceSchedule,
                        MetricIncrementalShares = 0,
                        MetricCancelledShares = 0,
                        MetricTargetShares = award.SharesGranted,
                        MetricNumber = 1,
                        PercentOfCycleSegmentShares = 100
                    }
                }
            });
            return award;
        }

        public void CleanupCreatedAwards(int companyId, int equityHolderId, string uniqueId, IOracleContext context)
        {
            var awardIds = context.BS__EMS_OPTION_GRANTS.Where(x => x.GRANTNUMBER == uniqueId).Select(x => x.GRANTID).ToList();
            var existingEntities = context.BS__EMS_OPTION_GRANTS.Where(x => awardIds.Contains(x.GRANTID) && x.COMPANYID == companyId && x.EQUITYHOLDERID == equityHolderId);
            context.BS__EMS_OPTION_GRANTS.RemoveRange(existingEntities);
            awardIds = context.EMS_RS_AWARDS.Where(x => x.AWARDNUMBER == uniqueId).Select(x => x.RSAWARDID).ToList();
            var existingEntities2 = context.EMS_RS_AWARDS.Where(x => awardIds.Contains(x.RSAWARDID) && x.COMPANYID == companyId && x.EQUITYHOLDERID == equityHolderId);
            context.EMS_RS_AWARDS.RemoveRange(existingEntities2);
            context.SaveChanges();
        }

        public void CleanupCreatedAwards(int companyId, int equityHolderId, int awardId, IOracleContext context)
        {
            var existingEntities = context.BS__EMS_OPTION_GRANTS.Where(x => x.GRANTID == awardId && x.COMPANYID == companyId && x.EQUITYHOLDERID == equityHolderId);
            context.BS__EMS_OPTION_GRANTS.RemoveRange(existingEntities);
            var existingEntities2 = context.EMS_RS_AWARDS.Where(x => x.RSAWARDID == awardId && x.COMPANYID == companyId && x.EQUITYHOLDERID == equityHolderId);
            context.EMS_RS_AWARDS.RemoveRange(existingEntities2);
            context.SaveChanges();
        }

    }
}
