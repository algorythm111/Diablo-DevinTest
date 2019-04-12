using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Awards.Helpers;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Validation;
using EM.BusinessLogic.Plans;
using EM.BusinessLogic.Plans.Enums;

namespace EM.Tests.DataGeneration
{
    public class AwardGenerator
    {
        private readonly IAwardRepository _awardRepo;
        private readonly IAwardValidationRepository _valRepo;
        private readonly IPlanRepository _planRepo;

        public AwardGenerator(IAwardRepository awardRepo, IAwardValidationRepository valRepo, IPlanRepository planRepo)
        {
            _awardRepo = awardRepo;
            _valRepo = valRepo;
            _planRepo = planRepo;
        }

        public IStockOption GenerateNQSO(EquityHolder equityHolder, StockIncentivePlan plan, VestingTemplate template, decimal shares = 1000, decimal grantPrice = 4)
        {
            var baseModel = new NQSO();
            var model = CreateBaseOption(equityHolder, plan, baseModel, template, shares, grantPrice);
            
            var result = model.Save(_awardRepo, _valRepo, _planRepo, 0, equityHolder.CompanyId);
            model.Id = result.CreatedIds.First();
            _awardRepo.ActivatePendingGrant(model.Id, equityHolder.CompanyId, 0);
            return model;
        }

        public IStockOption GenerateISO(EquityHolder equityHolder, StockIncentivePlan plan, VestingTemplate template, decimal shares = 1000, decimal grantPrice = 4)
        {
            var baseModel = new ISO();
            var model = CreateBaseOption(equityHolder, plan, baseModel, template, shares, grantPrice);

            var result = model.Save(_awardRepo, _valRepo, _planRepo, 0, equityHolder.CompanyId);
            model.Id = result.CreatedIds.First();
            _awardRepo.ActivatePendingGrant(model.Id, equityHolder.CompanyId, 0);
            return model;
        }

        public IStockOption GenerateSSAR(EquityHolder equityHolder, StockIncentivePlan plan, VestingTemplate template, decimal shares = 1000, decimal grantPrice = 4)
        {
            var baseModel = new SSAR();
            var model = CreateBaseOption(equityHolder, plan, baseModel, template, shares, grantPrice);

            var result = model.Save(_awardRepo, _valRepo, _planRepo, 0, equityHolder.CompanyId);
            model.Id = result.CreatedIds.First();
            _awardRepo.ActivatePendingGrant(model.Id, equityHolder.CompanyId, 0);
            return model;
        }

        public IStockOption GenerateCSAR(EquityHolder equityHolder, StockIncentivePlan plan, VestingTemplate template, decimal shares = 1000, decimal grantPrice = 4)
        {
            var baseModel = new CSAR();
            var model = CreateBaseOption(equityHolder, plan, baseModel, template, shares, grantPrice);

            var result = model.Save(_awardRepo, _valRepo, _planRepo, 0, equityHolder.CompanyId);
            model.Id = result.CreatedIds.First();
            _awardRepo.ActivatePendingGrant(model.Id, equityHolder.CompanyId, 0);
            return model;
        }

        public IPerformanceStockOption GeneratePNQ(EquityHolder equityHolder, StockIncentivePlan plan, VestingTemplate template, PerformanceCycleParameter perfCycle, decimal shares = 1000, decimal grantPrice = 4)
        {
            var baseModel = new PNQ();
            var model = CreateBasePerformanceOption(equityHolder, plan, perfCycle,baseModel, template, shares, grantPrice);

            var result = model.Save(_awardRepo, _valRepo, _planRepo, 0, equityHolder.CompanyId);
            model.Id = result.CreatedIds.First();
            _awardRepo.ActivatePendingGrant(model.Id, equityHolder.CompanyId, 0);
            return model;
        }

        public IRestrictedAward GenerateRSU(EquityHolder equityHolder, StockIncentivePlan plan, VestingTemplate template, decimal shares = 1000, decimal marketPriceAtAward = 4)
        {
            var baseModel = new RSU();
            var model = CreateBaseRestrictedAward(equityHolder, plan, baseModel, template, shares, marketPriceAtAward);

            var result = model.Save(_awardRepo, _valRepo, _planRepo, 0, equityHolder.CompanyId);
            model.Id = result.CreatedIds.First();
            _awardRepo.ActivatePendingRS(model.Id, equityHolder.CompanyId, 0);
            return model;
        }

        public IRestrictedAward GenerateRSA(EquityHolder equityHolder, StockIncentivePlan plan, VestingTemplate template, decimal shares = 1000, decimal marketPriceAtAward = 4)
        {
            var baseModel = new RSA();
            var model = CreateBaseRestrictedAward(equityHolder, plan, baseModel, template, shares, marketPriceAtAward);

            var result = model.Save(_awardRepo, _valRepo, _planRepo, 0, equityHolder.CompanyId);
            model.Id = result.CreatedIds.First();
            _awardRepo.ActivatePendingRS(model.Id, equityHolder.CompanyId, 0);
            return model;
        }

        public IRestrictedAward GenerateRSP(EquityHolder equityHolder, StockIncentivePlan plan, VestingTemplate template, decimal shares = 1000, decimal marketPriceAtAward = 4)
        {
            var baseModel = new RSP();
            var model = CreateBaseRestrictedAward(equityHolder, plan, baseModel, template, shares, marketPriceAtAward);

            var result = model.Save(_awardRepo, _valRepo, _planRepo, 0, equityHolder.CompanyId);
            model.Id = result.CreatedIds.First();
            _awardRepo.ActivatePendingRS(model.Id, equityHolder.CompanyId, 0);
            return model;
        }

        public IRestrictedAward GenerateCRSU(EquityHolder equityHolder, StockIncentivePlan plan, VestingTemplate template, decimal shares = 1000, decimal marketPriceAtAward = 4)
        {
            var baseModel = new CRSU();
            var model = CreateBaseRestrictedAward(equityHolder, plan, baseModel, template, shares, marketPriceAtAward);

            var result = model.Save(_awardRepo, _valRepo, _planRepo, 0, equityHolder.CompanyId);
            model.Id = result.CreatedIds.First();
            _awardRepo.ActivatePendingRS(model.Id, equityHolder.CompanyId, 0);
            return model;
        }

        public IPerformanceRestrictedAward GenerateCPSUB(EquityHolder equityHolder, StockIncentivePlan plan, VestingTemplate template, PerformanceCycleParameter perfCycle, decimal shares = 1000, decimal marketPriceAtAward = 4)
        {
            var baseModel = new CPSUB();
            var model = CreateBasePerformanceRestrictedAward(equityHolder, plan, perfCycle, baseModel, template, shares, marketPriceAtAward);

            var result = model.Save(_awardRepo, _valRepo, _planRepo, 0, equityHolder.CompanyId);
            model.Id = result.CreatedIds.First();
            _awardRepo.ActivatePendingRS(model.Id, equityHolder.CompanyId, 0);
            return model;
        }

        public IPerformanceRestrictedAward GeneratePSUB(EquityHolder equityHolder, StockIncentivePlan plan, VestingTemplate template, PerformanceCycleParameter perfCycle, decimal shares = 1000, decimal marketPriceAtAward = 4)
        {
            var baseModel = new PSUB();
            var model = CreateBasePerformanceRestrictedAward(equityHolder, plan, perfCycle, baseModel, template, shares, marketPriceAtAward);

            var result = model.Save(_awardRepo, _valRepo, _planRepo, 0, equityHolder.CompanyId);
            model.Id = result.CreatedIds.First();
            _awardRepo.ActivatePendingRS(model.Id, equityHolder.CompanyId, 0);
            return model;
        }

        public IPerformanceRestrictedAward GeneratePSSB(EquityHolder equityHolder, StockIncentivePlan plan, VestingTemplate template, PerformanceCycleParameter perfCycle, decimal shares = 1000, decimal marketPriceAtAward = 4)
        {
            var baseModel = new PSSB();
            var model = CreateBasePerformanceRestrictedAward(equityHolder, plan, perfCycle, baseModel, template, shares, marketPriceAtAward);

            var result = model.Save(_awardRepo, _valRepo, _planRepo, 0, equityHolder.CompanyId);
            model.Id = result.CreatedIds.First();
            _awardRepo.ActivatePendingRS(model.Id, equityHolder.CompanyId, 0);
            return model;
        }

        public void CleanupGeneratedData(IAward award)
        {
            if (award.AwardType.IsPerformance())
            {
                if (award is IPerformanceStockOption)
                {
                    _awardRepo.DeletePerformanceStockOption(award.CompanyId, award.Id);
                }
                if (award is IPerformanceRestrictedAward)
                {
                    _awardRepo.DeletePerformanceRestrictedAward(award.CompanyId, award.Id);
                }
            }
            else
            {
                if (award is IStockOption)
                {
                    _awardRepo.DeleteStockOption(award.CompanyId, award.Id);
                }
                if (award is IRestrictedAward)
                {
                    _awardRepo.DeleteRestrictedAward(award.CompanyId, award.Id);
                }
            }
        }

        private IStockOption CreateBaseOption(EquityHolder equityHolder, StockIncentivePlan plan, IStockOption award, VestingTemplate template, decimal shares, decimal grantPrice)
        {
            award.AwardNumber = Randomizer.RandomString(10);
            award.CompanyId = equityHolder.CompanyId;
            award.AccountingCreateDate = DateTime.Now.Date.AddYears(-1);
            award.GrantDate = DateTime.Now.Date.AddYears(-1);
            award.GrantStatus = GrantStatus.Pending;
            award.SharesGranted = shares;
            award.PlanId = plan.Id; 
            award.GrantPrice = grantPrice;
            award.VestingTemplateId = template.Id;
            award.EquityHolder = equityHolder;            
            award.VestingStartDate = DateTime.Now.Date.AddYears(-1);
            award.VestingStopDate = DateTime.Now.Date.AddYears(10);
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

        private IPerformanceStockOption CreateBasePerformanceOption(EquityHolder equityHolder, StockIncentivePlan plan,PerformanceCycleParameter perfCycle, IPerformanceStockOption award, VestingTemplate template, decimal shares, decimal grantPrice)
        {
            award.AwardNumber = Randomizer.RandomString(10);
            award.CompanyId = equityHolder.CompanyId;
            award.AccountingCreateDate = new DateTime(2016, 1, 1);
            award.GrantDate = DateTime.Now.Date.AddYears(-1);
            award.GrantStatus = GrantStatus.Pending;
            award.SharesGranted = shares;
            award.PlanId = plan.Id;
            award.GrantPrice = grantPrice;
            award.VestingTemplateId = template.Id;
            award.PerformanceScheduleId = perfCycle.Id;
            award.PerformanceSchedule = perfCycle.CycleScheduleName;
            award.EquityHolder = equityHolder;
            award.VestingStartDate = DateTime.Now.Date.AddYears(-1);
            award.VestingStopDate = DateTime.Now.Date.AddYears(10);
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
            return award;
        }

        private IRestrictedAward CreateBaseRestrictedAward(EquityHolder equityHolder, StockIncentivePlan plan, IRestrictedAward award, VestingTemplate template, decimal shares, decimal marketPriceAtAward)
        {
            award.AwardNumber = Randomizer.RandomString(10);
            award.CompanyId = equityHolder.CompanyId;
            award.AccountingCreateDate = DateTime.Now.Date.AddYears(-1);
            award.GrantDate = DateTime.Now.Date.AddYears(-1);
            award.SharesGranted = shares;
            award.GrantStatus = GrantStatus.Pending;
            award.PlanId = plan.Id; 
            award.MarketPriceAtAward = marketPriceAtAward;
            award.VestingTemplateId = template.Id;
            award.EquityHolder = equityHolder;
            award.VestingStartDate = DateTime.Now.Date.AddYears(-1);
            award.VestingStopDate = DateTime.Now.Date.AddYears(10);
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

        private IPerformanceRestrictedAward CreateBasePerformanceRestrictedAward(EquityHolder equityHolder, StockIncentivePlan plan, PerformanceCycleParameter perfCycle, IPerformanceRestrictedAward award, VestingTemplate template, decimal shares, decimal marketPriceAtAward)
        {
            award.AwardNumber = Randomizer.RandomString(10);
            award.CompanyId = equityHolder.CompanyId;
            award.AccountingCreateDate = DateTime.Now.Date.AddYears(-1);
            award.GrantDate = DateTime.Now.Date.AddYears(-1);
            award.SharesGranted = shares;
            award.GrantStatus = GrantStatus.Pending;
            award.PlanId = plan.Id;
            award.MarketPriceAtAward = marketPriceAtAward;
            award.VestingTemplateId = template.Id;
            award.EquityHolder = equityHolder;
            award.VestingStartDate = DateTime.Now.Date.AddYears(-1);
            award.VestingStopDate = DateTime.Now.Date.AddYears(10);
            award.PerformanceScheduleId = perfCycle.Id;
            award.PerformanceSchedule = perfCycle.CycleScheduleName;
            award.MinimumPerformanceFactor = 5;
            award.MaximumPerformanceFactor = 400;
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

    }
}
