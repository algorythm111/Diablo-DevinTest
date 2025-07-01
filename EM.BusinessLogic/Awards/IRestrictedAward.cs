using System;
using System.Collections.Generic;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Awards.Overrides;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Validation;
using EM.BusinessLogic.Plans.Enums;

namespace EM.BusinessLogic.Awards
{
    public interface IRestrictedAward : IAward
    {
        decimal SharesGranted { get; set; }
        decimal MarketPriceAtAward { get; set; }        
        List<AwardFairValueOverride> FairValueOverrides { get; set; } // WARNING! should not be able to change fair value stuff on awards. Ask Sam & JJ for details
        DateTime? ReleaseDate { get; set; }
        DateTime? ReleaseDateAfterDeferral { get; set; }
        RoundingRule DeferralRoundingRule { get; set; }
        decimal PercentToDefer { get; set; }
        bool ReleaseAtTermination { get; set; }
        List<AwardProcessingDefault> AwardProcessingDefaults { get; set; }
        bool Opted83bElection { get; set; }
        DateTime? FilingDate83b { get; set; }
        decimal SharesReleased { get; set; }
        decimal DeferredShares { get; set; }
        decimal VestedAndDeferredShares { get; }
        decimal VestedAndReleasedShares { get; }
        List<RestrictedAwardCancellation> Cancellations { get; set; }
        List<CancellationSegment> CombinedCancellations { get; }
        List<RestrictedAwardRepurchase> Repurchases { get; set; }
        decimal SharesRepurchased { get; }

        decimal? OriginalSharesAwarded { get; set; }
        decimal UnvestedShares { get; }
        decimal? GrantPrice { get; set; }
        bool IsHybridModel { get; set; }
        DateTime? AwardExpirationDate { get; set; }
        List<TerminationDetail> TerminationDetails { get; set; }

        ISaveResult Save(IAwardRepository repo, IAwardValidationRepository valRepo, IPlanRepository planRepo, int userId, int companyId);
        ISaveResult Cancel(IAwardRepository repo, int companyId, int userId, int roleId, DateTime cancelDate, decimal sharesToCancel);

        ISaveResult Cancel(IAwardRepository repo, int companyId, int userId, int roleId, Cancellation cancellation);
        void Release();
        void Replace();
    }
}
