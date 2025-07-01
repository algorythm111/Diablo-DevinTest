using System;
using System.Collections.Generic;
using System.Linq;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Awards.Overrides;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Validation;
using EM.BusinessLogic.Plans.Enums;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.BusinessLogic.Awards
{
    public abstract class RestrictedAward : BaseAward, IRestrictedAward
    {
        public decimal SharesGranted { get; set; }
        public decimal MarketPriceAtAward { get; set; }
        public List<AwardFairValueOverride> FairValueOverrides { get; set; }
        public DateTime? ReleaseDate { get; set; }
        public DateTime? ReleaseDateAfterDeferral { get; set; }
        public RoundingRule DeferralRoundingRule { get; set; }
        public decimal PercentToDefer { get; set; }
        public bool ReleaseAtTermination { get; set; }
        public List<AwardProcessingDefault> AwardProcessingDefaults { get; set; }
        public bool Opted83bElection { get; set; }
        public DateTime? FilingDate83b { get; set; }
        public decimal SharesReleased { get; set; }
        public decimal DeferredShares { get; set; }
        public decimal? GrantPrice { get; set; }
        public DateTime? AwardExpirationDate { get; set; }
        public decimal VestedAndDeferredShares => SharesVested ?? 0 + DeferredShares;
        public decimal VestedAndReleasedShares => SharesVested ?? 0 + SharesReleased;
        public List<RestrictedAwardCancellation> Cancellations { get; set; }
        public List<RestrictedAwardRepurchase> Repurchases { get; set; }

        public List<CancellationSegment> CombinedCancellations
        {
            get
            {
                var combinedCancellations = new List<CancellationSegment>();
                if (VestingSchedules != null && VestingSchedules.Count > 0)
                {
                    var segments = VestingSchedules[VestingSchedules.Count - 1].VestingSegments;

                    segments.OrderBy(segment => segment.SegmentNumber).ForEach(segment =>
                    {
                        var seg = new CancellationSegment
                        {
                            SegmentNumber = segment.SegmentNumber,
                            Shares = segment.Shares,
                            VestDate = segment.VestDate
                        };
                        combinedCancellations.Add(seg);
                    });

                    if (Cancellations.Count > 0)
                    {
                        if (combinedCancellations.Count == 1)
                        {
                            combinedCancellations[0].CancelledShares = Cancellations.Sum(c => c.SharesCancelled);
                            combinedCancellations[0].DeuCancelledShares = Cancellations.Sum(c => c.DEUsCancelled);
                        }
                        else
                        {
                            for (int i = 0; i < combinedCancellations.Count; i++)
                            {
                                decimal cancelled;
                                decimal deuCancelled = 0;
                                if (i == 0 && i + 1 <= combinedCancellations.Count)
                                {
                                    cancelled = Cancellations
                                        .Where(c => c.VestDateForCancelledShares <
                                                    combinedCancellations[i + 1].VestDate).Sum(c => c.SharesCancelled);
                                    deuCancelled = Cancellations
                                        .Where(c => c.VestDateForCancelledShares <
                                                    combinedCancellations[i + 1].VestDate).Sum(c => c.DEUsCancelled);
                                }
                                else if (i > 0 && i + 1 < combinedCancellations.Count)
                                {
                                    cancelled = Cancellations
                                        .Where(c => combinedCancellations[i].VestDate <=
                                                    c.VestDateForCancelledShares &&
                                                    c.VestDateForCancelledShares <
                                                    combinedCancellations[i + 1].VestDate).Sum(c => c.SharesCancelled);
                                    deuCancelled = Cancellations
                                        .Where(c => combinedCancellations[i].VestDate <=
                                                    c.VestDateForCancelledShares &&
                                                    c.VestDateForCancelledShares <
                                                    combinedCancellations[i + 1].VestDate).Sum(c => c.DEUsCancelled);
                                }
                                else
                                {
                                    cancelled = Cancellations
                                        .Where(c => combinedCancellations[i].VestDate <=
                                                    c.VestDateForCancelledShares)
                                        .Sum(c => c.SharesCancelled);
                                    deuCancelled = Cancellations
                                        .Where(c => combinedCancellations[i].VestDate <=
                                                    c.VestDateForCancelledShares)
                                        .Sum(c => c.DEUsCancelled);
                                }

                                combinedCancellations[i].CancelledShares = cancelled;
                                combinedCancellations[i].DeuCancelledShares = deuCancelled;
                            }
                        }
                    }
                }
                return combinedCancellations;
            }
        }


        public decimal SharesRepurchased => Repurchases?.Sum(a=>a.SharesRepurchased) ?? 0;
        public decimal? OriginalSharesAwarded { get; set; }
        public decimal UnvestedShares => Math.Max(0, SharesGranted - CancelledShares - SharesVested.ToDecimal() - TransferOut.ToDecimal());

        public bool IsHybridModel { get; set; }
        public List<TerminationDetail> TerminationDetails { get; set; }

        public abstract void Release();
        public abstract void Replace();

        protected RestrictedAward()
        {
            FairValueOverrides = new List<AwardFairValueOverride>();
            AwardProcessingDefaults = new List<AwardProcessingDefault>();
            Cancellations = new List<RestrictedAwardCancellation>();
        }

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
                    {
                        // Get the next grant number and prefix it with "T"
                        AwardNumber = "T" + repo.GetTransferNextGrantNumber(PlanId, AwardType, userId, companyId);
                    }

                    // load the default termination overrides from the plan for a new grant
                    LoadPlanTerminationSettings(planRepo);
                    var saveResult = repo.CreateRestrictedAward(companyId, userId, this);
                    if (!saveResult.Successful) return saveResult;
                    Id = saveResult.CreatedIds.First();

                    // create vesting schedules
                    repo.CreateVestingSchedules(Id, userId, "RS");

                    return saveResult;
                }

                //get original award
                var original = repo.GetRestrictedAward(companyId, Id);

                // persist their updated data
                var updateResult = repo.UpdateRestrictedAward(companyId, userId, this);
                if(!updateResult.Successful) return updateResult;

                //create vesting schedule
                if (original.VestingTemplateId != VestingTemplateId ||
                    (original.SharesGranted != SharesGranted && GrantStatus == GrantStatus.Pending &&
                     VestingTemplateId > 0) || original.VestingStartDate != VestingStartDate ||
                    !original.VestingSchedules[original.VestingSchedules.Count - 1].VestingSegments.Any())
                    repo.CreateVestingSchedules(Id, userId, "RS");

                return updateResult;
            }
            if (Id == 0) CompanyId = companyId;

            var result = Validate(valRepo);
            if (result.IsValid)
            {
                var saveResult = Save(repo,valRepo,planRepo, userId, companyId);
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
            repo.UnwindModification(Id, "A");
            var result = repo.DeleteRestrictedAward(companyId, Id);
            return result;
        }

        /// <summary>
        /// Cancels this award and creates cancellation records
        /// </summary>
        /// <param name="repo"></param>
        /// <param name="companyId"></param>
        /// <param name="userId"></param>
        /// <param name="roleId"></param>
        /// <param name="cancelDate"></param>
        /// <param name="sharesToCancel"></param>
        /// <returns></returns>
        [Trace]
        public ISaveResult Cancel(IAwardRepository repo, int companyId, int userId, int roleId, DateTime cancelDate, decimal sharesToCancel)
        {
            var errors = new List<string>();

            if (sharesToCancel > SharesGranted)
            {
                errors.Add("Cannot cancel more shares than originally awarded.");
            }
            if (sharesToCancel > ShareBalance)
            {
                errors.Add("Cannot cancel more shares than remain outstanding.");
            }
            if (ShareBalance == CancelledShares)
            {
                errors.Add("All shares have already been cancelled.");
            }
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

            var result = repo.CancelRestrictedAward(companyId, Id, roleId,userId, cancelDate, sharesToCancel, ShareBalance);
            CancelledShares = result.CancelledShares;
            result.UpdatedAward = this;
            return result;
        }

        [Trace]
        public ISaveResult Cancel(IAwardRepository repo, int companyId, int userId, int roleId, Cancellation cancellation)
        {
            var result = cancellation.Validate();
            if (result.IsValid)
            {
                var saveResult =  repo.CancelRestrictedAward(companyId, Id, roleId, userId, cancellation);
                CancelledShares = saveResult.CancelledShares;
                saveResult.UpdatedAward = this;
                return saveResult;
            }
            var errFac = new ResultErrorFactory();
            return errFac.GetErrorResult(result);
        }

    }
}
