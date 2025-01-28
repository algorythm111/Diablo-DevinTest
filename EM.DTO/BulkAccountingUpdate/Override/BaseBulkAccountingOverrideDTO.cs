using System;

namespace EM.DTO.BulkAccountingUpdate.Override
{
    /// <summary>
    /// This class represent all data-points for base override.
    /// </summary>
    public class BaseBulkAccountingOverrideDTO
    {
        public long GrantNumber { get; set; }
        public DateTime? AsOfDate { get; set; }

        [MaskAttribute(PropertyName = MaskableProperty.ParticipantId)]
        public string EquityHolderCode { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.FirstName)]
        public string FirstName { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.MiddleName)]
        public string MiddleName { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.LastName)]
        public string LastName { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.OwnerName)]
        public string OwnerName { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.DisplayName)]
        public string DisplayName { get; set; }
    }
}
