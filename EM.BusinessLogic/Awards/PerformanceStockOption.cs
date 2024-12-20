using System;
using System.Collections.Generic;
using System.Linq;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Validation;
using Datadog.Trace.Annotations;

namespace EM.BusinessLogic.Awards
{
    public abstract class PerformanceStockOption : StockOption, IPerformanceStockOption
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
        public decimal SharesScheduledToVest => Math.Max(SharesVested ?? 0 - SharesCancelledDueToPerformance,0);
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
        public decimal ExercisableSharesVested { get; set; }

        //public decimal ActualSharesEarned => Math.Max(0,SharesScheduledToVest + IncrementalShares - CancelledShares);
        public decimal ActualSharesEarned
            =>
                PerformanceCycleSegments.All(a => a.BankedSharesForCycle == 0)
                    ? 0
                    : PerformanceCycleSegments.Sum(a => a.BankedSharesForCycle);
        public decimal NetSharesIssued => Math.Max(ActualSharesEarned - SharesWithheldForTaxes,0);
        public List<PerformanceCycleSegment> PerformanceCycleSegments { get; set; }

        public bool LockPerformanceSchedule => PerformanceCycleSegments.Any(a => a.PerformanceMetricSegments.Any(b => b.ProcessedDate.HasValue));


        //these properties are only for pnq and is used only for pnq vesting tab under administration -> transaction -> pnq vesting events
        public DateTime? VestDate { get; set; }
        public decimal? PerformanceCancelledShares { get; set; }
        public decimal? PerformanceIncrementalShares { get; set; }
        public bool IsHybridModel { get; set; }

        protected PerformanceStockOption()
        {
            PerformanceCycleSegments = new List<PerformanceCycleSegment>();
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

                    // get the next grant number
                    AwardNumber = repo.GetNextGrantNumber(PlanId, AwardType, userId, companyId);

                    // load the default termination overrides from the plan for a new grant
                    LoadPlanTerminationSettings(planRepo);

                    // load the default early exercise and exercise approval from the plan
                    LoadPlanOverrides(planRepo);

                    var saveResult = repo.CreatePerformanceStockOption(companyId, userId, this);
                    if (!saveResult.Successful) return saveResult;
                    Id = saveResult.CreatedIds.First();

                    // create vesting scheudles
                    repo.CreateVestingSchedules(Id, userId, "GRT");

                    // create performance schedules
                    // metric name always appears blank in legacy
                    //repo.CreateOptionPerformanceSchedules(Id, userId, MinimumPerformanceFactor, MaximumPerformanceFactor, PerformanceScheduleId);

                    // create banking schedule
                    repo.CreateOptionBankingSchedule(Id, userId);

                    return saveResult;
                }

                //get original grant
                var original = repo.GetPerformanceStockOption(companyId, Id);

                // persist their updated data
                var updateResult = repo.UpdateStockOption(companyId, userId, this);
                if (!updateResult.Successful) return updateResult;

                var vestingScheduleUpdated = false;

                //create vesting schedule
                if (original.VestingTemplateId != VestingTemplateId ||
                    (original.SharesGranted != SharesGranted && GrantStatus == GrantStatus.Pending &&
                     VestingTemplateId > 0) || original.VestingStartDate != VestingStartDate ||
                    !original.VestingSchedules[original.VestingSchedules.Count - 1].VestingSegments.Any())
                {
                    repo.CreateVestingSchedules(Id, userId, "GRT");
                    vestingScheduleUpdated = true;
                }

                // update performance schedule
                if (original.PerformanceScheduleId != PerformanceScheduleId || vestingScheduleUpdated) repo.CreateOptionBankingSchedule(Id, userId);

                return updateResult;
            }

            if (Id == 0) CompanyId = companyId;
            var result = Validate(valRepo);
            if (result.IsValid)
            {
                var saveResult = Save(repo, valRepo,planRepo, userId, companyId);
                return saveResult;
            }
            var errFac = new ResultErrorFactory();
            return errFac.GetErrorResult(result);

        }

        /// <summary>
        /// Deletes this award and unwinds the modification link
        /// </summary>
        /// <param name="repo"></param>
        /// <param name="companyId"></param>
        /// <param name="userId"></param>
        /// <returns>Success/Fail</returns>
        [Trace]
        public override ISaveResult Delete(IAwardRepository repo, int companyId, int userId)
        {
            var result = repo.DeleteStockOption(companyId, Id, userId);
            return result;
        }
    }
}
