using System;
using System.Collections.Generic;

namespace EM.DTO.Awards
{
    public class RestrictedAwardDTO : BaseAwardDTO
    {
        public decimal SharesGranted { get; set; }
        public decimal MarketPriceAtAward { get; set; }
        public List<AwardFairValueOverrideDTO> FairValueOverrides { get; set; }
        public DateTime? ReleaseDate { get; set; }
        public DateTime? ReleaseDateAfterDeferral { get; set; }
        public string DeferralRoundingRule { get; set; } // enum
        public decimal PercentToDefer { get; set; }
        public bool ReleaseAtTermination { get; set; }
        public List<AwardProcessingDefaultDTO> AwardProcessingDefaults { get; set; }
        public bool Opted83bElection { get; set; }
        public DateTime? FilingDate83b { get; set; }
        public decimal SharesReleased { get; set; }
        public decimal DeferredShares { get; set; }
        public decimal VestedAndDeferredShares { get; set; }
        public decimal VestedAndReleasedShares { get; set; }
        public decimal? VestedUnreleased { get; set; }
        public List<RestrictedAwardCancellationDTO> Cancellations { get; set; }
        public List<RestrictedAwardRepurchaseDTO> Repurchases { get; set; }
        public decimal? OriginalSharesAwarded { get; set; }
        public decimal UnvestedShares { get; set; }
        public decimal? GrantPrice { get; set; }

        public decimal SharesRepurchased { get; set; }
        public bool IsHybridModel { get; set; }
        public DateTime? AwardExpirationDate { get; set; }
        public List<TerminationDetailDTO> TerminationDetails { get; set; }
        public RestrictedAwardDTO()
        {
            FairValueOverrides = new List<AwardFairValueOverrideDTO>();
            AwardProcessingDefaults = new List<AwardProcessingDefaultDTO>();
            TerminationDetails = new List<TerminationDetailDTO>();
        }
    }
}
