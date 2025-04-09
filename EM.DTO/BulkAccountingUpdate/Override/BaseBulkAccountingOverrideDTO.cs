using System;

namespace EM.DTO.BulkAccountingUpdate.Override
{
    /// <summary>
    /// This class represent all data-points for base override.
    /// </summary>
    public abstract class BaseBulkAccountingOverrideDTO
    {
        public string GrantNumber { get; set; }
        public DateTime? AsOfDate { get; set; }

        [Mask(PropertyName = MaskableProperty.ParticipantId)]
        public string EquityHolderCode { get; set; }

        [Mask(PropertyName = MaskableProperty.DisplayName)]
        public string DisplayName { get; set; }
        public long? OptionId { get; set; }
        public long? AwardId { get; set; }
        public string AwardType { get; set; }
        public string PerformanceCycle { get; set; }
        public string Metric { get; set; }
    }
}
