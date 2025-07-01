using System;
using System.Collections.Generic;
using System.Linq;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Awards.Overrides;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Validation;
using Datadog.Trace.Annotations;
using EM.Utilities.Extensions;

namespace EM.BusinessLogic.Awards
{
    public abstract class StockOption : BaseAward, IStockOption
    {       
        public DateTime OptionExpirationDate { get; set; }
        public DateTime? ExerciseExpirationDate { get; set; }

        public DateTime? ExpirationDate => !ExerciseExpirationDate.HasValue
            ? OptionExpirationDate
            : new DateTime(Math.Min(OptionExpirationDate.Ticks, ExerciseExpirationDate.Value.Ticks));

        public decimal SharesGranted { get; set; }
        public decimal GrantPrice { get; set; }
        public CurrencyInput GrantPriceInput { get; set; }
        public decimal ExercisableShares { get; set; }
        public decimal SharesPendingExercise { get; set; }
        public decimal ExercisedShares { get; set; }
        public decimal UnvestedShares => Math.Max(0, SharesGranted - ExercisedShares - ExercisableShares - SharesPendingExercise - CancelledShares - TransferOut.ToDecimal());
        public decimal VestedAndExercisedShares => PlanProvisionOverride.AllowEarlyExercise ? Math.Min(ExercisedShares, SharesVested ?? 0) : ExercisedShares;
        public decimal UnvestedAndExercisedShares => PlanProvisionOverride.AllowEarlyExercise ? Math.Max(0, ExercisedShares - SharesVested ?? 0) : 0;
        public List<OptionFairValueOverride> FairValueOverrides { get; set; }
        public List<StockOptionCancellation> Cancellations { get; set; }
        public bool ReturnExerciseToBroker { get; set; }
        public bool ShowReturnExerciseToBroker { get; set; }
        public decimal? OriginalSharesGranted { get; set; }
        public decimal? MarketPriceAtAward { get; set; }
        public decimal? ISO422ID { get; set; }
        public List<TerminationDetail> TerminationDetails { get; set; }

        public abstract void Exercise();
        public abstract void Reprice();

        protected StockOption()
        {
            FairValueOverrides = new List<OptionFairValueOverride>();
            Cancellations = new List<StockOptionCancellation>();
        }

        /// <summary>
        /// Performs validation and saves this award. 
        /// </summary>
        /// <param name="repo"></param>
        /// <param name="valRepo"></param>
        /// <param name="planRepo"></param>
        /// <param name="userId"></param>
        /// <param name="companyId"></param>
        /// <returns>Success result, or a list of validation errors</returns>
        [Trace]
        public virtual ISaveResult Save(IAwardRepository repo, IAwardValidationRepository valRepo, IPlanRepository planRepo, int userId, int companyId)
        {
            if (IsValid)
            {

                if (Id == 0)
                {
                    // get the next grant number
                    if (this.TransferData == null)
                    {
                        // Get the next grant number
                        AwardNumber = repo.GetNextGrantNumber(PlanId, AwardType, userId, companyId);
                    }
                    else
                    {  // Get the next grant number and prefix it with "T"
                        AwardNumber = "T" + repo.GetTransferNextGrantNumber(PlanId, AwardType, userId, companyId);                        
                    }

                    // load the default termination overrides from the plan for a new grant
                    LoadPlanTerminationSettings(planRepo);

                    // load the default early exercise and exercise approval from the plan
                    LoadPlanOverrides(planRepo);

                    var saveResult = repo.CreateStockOption(companyId, userId, this);
                    if (!saveResult.Successful) return saveResult;

                    Id = saveResult.CreatedIds.First();

                    // create vesting scheudles
                    repo.CreateVestingSchedules(Id, userId, "GRT");

                    return saveResult;
                }

                //get original grant
                var original = repo.GetStockOption(companyId, Id);

                // persist their updated data
                var updateResult = repo.UpdateStockOption(companyId, userId, this);
                if (!updateResult.Successful) return updateResult;

                //create vesting schedule
                if (original.VestingTemplateId != VestingTemplateId ||
                    (original.SharesGranted != SharesGranted && GrantStatus == GrantStatus.Pending &&
                     VestingTemplateId > 0) || original.VestingStartDate != VestingStartDate ||
                    !original.VestingSchedules[original.VestingSchedules.Count - 1].VestingSegments.Any())
                    repo.CreateVestingSchedules(Id, userId, "GRT");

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
            // unwind modification if this is a re-grant
            repo.UnwindModification(Id, "O");

            // delete the record
            var result = repo.DeleteStockOption(companyId, Id, userId);

            return result;
        }



        /// <summary>
        /// Cancels this stock option and creates cancellation records
        /// </summary>
        /// <param name="repo"></param>
        /// <param name="companyId"></param>
        /// <param name="userId"></param>
        /// <param name="cancelDate"></param>
        /// <returns></returns>
        [Trace]
        public ISaveResult Cancel(IAwardRepository repo, int companyId, int userId, DateTime cancelDate)
        {
            var errors = new List<string>();

            if (cancelDate.Date < GrantDate)
            {
                errors.Add("Cannot cancel before grant date.");
            }

            if (errors.Any())
            {
                var errFac = new ResultErrorFactory();
                var err = errFac.GetErrorResult(errors);
                return err;
            }

            var result = repo.CancelStockOption(companyId, Id, userId, cancelDate, ShareBalance);
            CancelledShares = result.CancelledShares;
            result.UpdatedAward = this;
            return result;
        }



        /// <summary>
        /// Cancels this stock option and creates cancellation records
        /// </summary>
        /// <param name="repo"></param>
        /// <param name="companyId"></param>
        /// <param name="userId"></param>
        /// <param name="cancellation"></param>
        /// <returns></returns>
        [Trace]
        public ISaveResult Cancel(IAwardRepository repo, int companyId, int userId, Cancellation cancellation)
        {
            var result = cancellation.Validate();
            if (result.IsValid)
            {
                var saveResult = repo.CancelStockOption(companyId, Id, userId, cancellation);
                CancelledShares = saveResult.CancelledShares;
                saveResult.UpdatedAward = this;
                return saveResult;
            }
            var errFac = new ResultErrorFactory();
            return errFac.GetErrorResult(result);
        }


        [Trace]
        protected void LoadPlanOverrides(IPlanRepository planRepo)
        {
            var provs = planRepo.GetPlanProvisions(PlanId, CompanyId);
            var prov = provs.FirstOrDefault(x => x.AwardType == AwardType);
            if (prov != null)
            {
                PlanProvisionOverride.AllowEarlyExercise = prov.AllowEarlyExercise;
                PlanProvisionOverride.RequireExerciseApproval = prov.RequireExerciseApproval;
            }

        }
    }
}
