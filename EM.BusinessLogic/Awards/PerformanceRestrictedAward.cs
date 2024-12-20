using System;
using System.Collections.Generic;
using System.Linq;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Awards.Helpers;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Validation;
using Datadog.Trace.Annotations;

namespace EM.BusinessLogic.Awards
{
    public abstract class PerformanceRestrictedAward : RestrictedAward, IPerformanceRestrictedAward
    {        
        public PerformanceAwardType PerformanceAwardType { get; set; }
        public PerformanceTreatmentType PerformanceTreatmentType { get; set; }
        public decimal? MinimumPerformanceFactor { get; set; }
        public decimal? MaximumPerformanceFactor { get; set; }
        public decimal MinimumPerformanceFactorForCreationOfPerformanceSchedule { get; set; }
        public decimal MaximumPerformanceFactorForCreationOfPerformanceSchedule { get; set; }
        public int PerformanceScheduleId { get; set; }
        public string PerformanceSchedule { get; set; }        
        public decimal TargetSharesGranted { get; set; } 
        public decimal SharesScheduledToVest { get; set; } 
        public decimal? FinalPerformanceFactor { get; set; }
        //public decimal SharesCancelledDueToPerformance { get; set; }
        public decimal SharesCancelledDueToPerformance
            =>
                //PerformanceCycleSegments.All(a => a.CycleSharesCancelled == 0)
                //    ? 0
                //    :
                    PerformanceCycleSegments.Sum(a => a.CycleSharesCancelled) + PerformanceCycleSegments.Sum(a => a.ManualCancelledShares);
        //public decimal IncrementalShares { get; set; } 
        public decimal IncrementalShares
            =>
                PerformanceCycleSegments.All(a => a.CycleIncrementalShares == 0)
                    ? 0
                    : PerformanceCycleSegments.Sum(a => a.CycleIncrementalShares);
        public decimal SharesWithheldForTaxes { get; set; }

        //public decimal ActualSharesEarned
        //    =>
        //        PerformanceCycleSegments.All(a => a.BankedSharesForCycle == 0)
        //            ? 0
        //            : PerformanceCycleSegments.Sum(a => a.BankedSharesForCycle);

        public decimal ActualSharesEarned =>
            (from cycleSegment in (from cycleSegment in PerformanceCycleSegments
                    group cycleSegment by new { cycleSegment.VestDate }
                    into grp
                    select new
                    {
                        grp.Key.VestDate,
                        BankedSharesForCycle = grp.Sum(a => a.BankedSharesForCycle),
                        //a.BankedSharesForCycle + (PerformanceAwardType == PerformanceAwardType.Multiplier
                        //    ? 0
                        //    : a.CycleSharesCancelled)),
                        TargetSharesForCycle = grp.Sum(a => a.CycleTargetShares),
                        IncrementalShares = grp.Sum(a => a.CycleIncrementalShares)
                    })
                where cycleSegment.BankedSharesForCycle > 0
                join cancellation in CombinedCancellations on new { A = cycleSegment.VestDate } equals new
                {
                    A = (DateTime?)cancellation.VestDate
                } into cancelJoin
                from c in cancelJoin.DefaultIfEmpty()
                select new
                {
                    //ActulSharesEarned =
                    //    Math.Max(
                    //        (PerformanceAwardType == PerformanceAwardType.Multiplier
                    //            ? cycleSegment.BankedSharesForCycle
                    //            : cycleSegment.TargetSharesForCycle - c?.CancelledShares ?? 0) + cycleSegment.IncrementalShares, 0)
                    ActulSharesEarned =
                        Math.Max(
                            cycleSegment.BankedSharesForCycle, 0)
                }).Sum(a => a.ActulSharesEarned);

        public decimal NetSharesIssued => Math.Max(ActualSharesEarned - SharesWithheldForTaxes, 0);
        public string MetricName { get; set; }
        public bool IsHybridModel { get; set; }
        public List<PerformanceCycleSegment> PerformanceCycleSegments { get; set; }

        public bool LockPerformanceSchedule => PerformanceCycleSegments.Any(a => a.PerformanceMetricSegments.Any(b => b.ProcessedDate.HasValue));

        protected PerformanceRestrictedAward()
        {
            PerformanceCycleSegments = new List<PerformanceCycleSegment>();
        }

        [Trace]
        public override ISaveResult Delete(IAwardRepository repo, int companyId, int userId)
        {
            // unwind modification if this is a re-grant
            repo.UnwindModification(Id, "A");
            repo.DeleteDivPayment(companyId, Id);
            var result = repo.DeletePerformanceRestrictedAward(companyId, Id);
            return result;
        }

        [Trace]
        public override ISaveResult Save(IAwardRepository repo, IAwardValidationRepository valRepo, IPlanRepository planRepo, int userId, int companyId)
        {
            if (IsValid)
            {
                if (Id == 0)
                {
                    if (this.TransferData == null)
                    {
                        // Get the next grant number
                        AwardNumber = repo.GetNextGrantNumber(PlanId, AwardType, userId, companyId);
                    }
                    else
                    {
                        // Get the next grant number and prefix it with "T-"
                        AwardNumber = "T-" + repo.GetNextGrantNumber(PlanId, AwardType, userId, companyId);
                    }
                    if (IsHybridModel)
                    {
                        var performanceCycleParameter = new PerformanceCycleParameter();
                        performanceCycleParameter.PerformanceCycleSegments = PerformanceCycleSegments;
                        performanceCycleParameter.CycleScheduleName = "Hybrid Cycle";
                        performanceCycleParameter.PerformanceAwardType = this.PerformanceAwardType;
                        performanceCycleParameter.UseGrantDateForCycleStartFlag = "Y";
                        performanceCycleParameter.IsHybridModel = true;
                        var resultPSP = repo.SavePerformanceCycleParameter(performanceCycleParameter, companyId, userId, true);
                        PerformanceScheduleId = resultPSP.CreatedIds.FirstOrDefault();
                    }
                    // get the next grant number
                    AwardNumber = repo.GetNextGrantNumber(PlanId, AwardType, userId, companyId);

                    // load the default termination overrides from the plan for a new grant
                    LoadPlanTerminationSettings(planRepo);

                    var saveResult = repo.CreateRestrictedAward(companyId, userId, this);
                    if (saveResult.Successful)
                    {
                        Id = saveResult.CreatedIds.First();
                    }

                    // create vesting schedules
                    repo.CreateVestingSchedules(Id, userId, "RS");

                    if (!AwardType.IsBankingModel(PerformanceAwardType))
                    {
                        repo.CreateRestrictedAwardPerformanceSchedules(Id, userId, MinimumPerformanceFactor.GetValueOrDefault(), MaximumPerformanceFactor.GetValueOrDefault(), MetricName);
                    }

                    repo.CreateRestrictedAwardBankingSchedule(Id, userId);

                    //if (AwardType.IsBankingModel())
                    //{
                    //    repo.CreateRestrictedAwardBankingSchedule(Id, userId);
                    //}
                    //else
                    //{
                    //    // create performance schedules  
                    //    repo.CreateRestrictedAwardPerformanceSchedules(Id, userId, MinimumPerformanceFactor, MaximumPerformanceFactor, MetricName);
                    //}

                    return saveResult;
                }

                //get original award
                var original = repo.GetPerformanceRestrictedAward(companyId, Id);

                if (IsHybridModel)
                {
                    //delete prev PerformanceSchedule and EMS_RS_PERFHYBRID_SCHEDULE
                    var originalVestingSchedule = original.VestingSchedules[original.VestingSchedules.Count - 1];
                    var currentVestingSchedule = VestingSchedules[VestingSchedules.Count - 1];
                    var deletedVestingSchedules = original.VestingSchedules.Where(o => !VestingSchedules.Any(v=>v.VestingStart == o.VestingStart));
                    foreach(var deletedVestingSchedule in deletedVestingSchedules){
                        repo.DeleteVestingSchedule(deletedVestingSchedule.Id, deletedVestingSchedule.VestingStart, userId);
                    }
                    var isModifiedVestingSchedule = originalVestingSchedule.IsGAAPModified != currentVestingSchedule.IsGAAPModified;
                    var isModifiedPerformanceCycle = PerformanceCycleSegments.Count != original.PerformanceCycleSegments.Count;
                    if (originalVestingSchedule.VestingSegments.Count != currentVestingSchedule.VestingSegments.Count ||
                        originalVestingSchedule.VestingStart != currentVestingSchedule.VestingStart)
                    {
                        isModifiedVestingSchedule = true;
                        isModifiedPerformanceCycle = true;
                    }
                    for (var i = 0; i < originalVestingSchedule.VestingSegments.Count && !isModifiedVestingSchedule; i++)
                    {
                        if (originalVestingSchedule.VestingSegments[i].Shares != currentVestingSchedule.VestingSegments[i].Shares ||
                        originalVestingSchedule.VestingSegments[i].VestDate != currentVestingSchedule.VestingSegments[i].VestDate)
                        {
                            isModifiedVestingSchedule = true;
                            isModifiedPerformanceCycle = true;
                        }
                    }
                    for (var i = 0; i < PerformanceCycleSegments.Count && !isModifiedPerformanceCycle; i++)
                    {
                        if (PerformanceCycleSegments[i].PerformanceScheduleId != original.PerformanceCycleSegments[i].PerformanceScheduleId)
                        {
                            isModifiedPerformanceCycle = true;
                        }
                    }
                    if (isModifiedVestingSchedule)
                    {
                        currentVestingSchedule.ModifyVestingSchedule(repo, companyId, userId);
                    }
                    if (isModifiedPerformanceCycle)
                    {
                        var performanceCycleParameter = new PerformanceCycleParameter();
                        performanceCycleParameter.PerformanceCycleSegments = PerformanceCycleSegments;
                        performanceCycleParameter.CycleScheduleName = "Hybrid Cycle";
                        performanceCycleParameter.PerformanceAwardType = this.PerformanceAwardType;
                        performanceCycleParameter.UseGrantDateForCycleStartFlag = "Y";
                        performanceCycleParameter.IsHybridModel = true;
                        var resultPSP = repo.SavePerformanceCycleParameter(performanceCycleParameter, companyId, userId, true);
                        PerformanceScheduleId = resultPSP.CreatedIds.FirstOrDefault();
                    }
                }

                // persist their updated data
                var updateResult = repo.UpdatePerformanceRestrictedAward(companyId, userId, this);

                if (!updateResult.Successful) return updateResult;

                var vestingScheduleUpdated = false;

                //create vesting schedule
                if (!IsHybridModel && (original.VestingTemplateId != VestingTemplateId ||
                    (original.SharesGranted != SharesGranted && GrantStatus == GrantStatus.Pending &&
                     VestingTemplateId > 0) || original.VestingStartDate != VestingStartDate ||
                    !original.VestingSchedules[original.VestingSchedules.Count - 1].VestingSegments.Any()))
                {
                    repo.CreateVestingSchedules(Id, userId, "RS");
                    vestingScheduleUpdated = true;
                }

                // update performance schedule
                if (original.PerformanceScheduleId != PerformanceScheduleId)
                {
                    if (IsHybridModel){
                        repo.UpdateHybridAwardBankingSchedule(Id, userId);
                    }
                    else{
                        repo.CreateRestrictedAwardBankingSchedule(Id, userId);
                    }
                }

                if (vestingScheduleUpdated)
                {
                    if (!AwardType.IsBankingModel(PerformanceAwardType))
                    {
                        var metricName = PerformanceCycleSegments.Any() ? (PerformanceCycleSegments[0].PerformanceMetricSegments.Any() ? PerformanceCycleSegments[0].PerformanceMetricSegments[0].MetricName : null) : null;
                        repo.CreateRestrictedAwardPerformanceSchedules(Id, userId, MinimumPerformanceFactorForCreationOfPerformanceSchedule, MaximumPerformanceFactorForCreationOfPerformanceSchedule, metricName);
                    }

                    repo.CreateRestrictedAwardBankingSchedule(Id, userId);
                }

                if (MinimumPerformanceFactor.HasValue && MaximumPerformanceFactor.HasValue)
                {
                    updateResult = repo.UpdatePerformanceFactor(Id, MinimumPerformanceFactor, MaximumPerformanceFactor, userId);
                }

                //if (original.MinimumPerformanceFactor != MinimumPerformanceFactor ||
                //    original.MaximumPerformanceFactor != MaximumPerformanceFactor)
                //    updateResult = repo.UpdatePerformanceFactor(Id, MinimumPerformanceFactor, MaximumPerformanceFactor, userId);

                return updateResult;
            }

            if (Id == 0) CompanyId = companyId;
            var result = Validate(valRepo);
            if (result.IsValid)
            {
                var saveResult = Save(repo, valRepo, planRepo, userId, companyId);
                return saveResult;
            }
            var errFac = new ResultErrorFactory();
            return errFac.GetErrorResult(result);

        }
    }
}
