using System.Collections.Generic;
using EM.DTO.Awards;

namespace EM.DTO.BulkAccountingUpdate
{
    /// <summary>
    /// DTO for Bulk Expense Override
    /// Includes masking of equityholder personal information
    /// </summary>
    public class BulkExpenseOverrideDTO : ExpenseOverrideDTO
    {
        [MaskAttribute(PropertyName = MaskableProperty.FirstName)]
        public string FirstName { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.MiddleName)]
        public string MiddleName { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.LastName)]
        public string LastName { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.DisplayName)]
        public string DisplayName { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.OwnerName)]
        public string OwnerName { get; set; }
        public string GrantNumber { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.ParticipantId)]
        public string EquityHolderCode { get; set; }
        public int GrantId { get; set; }
        public string GrantType { get; set; }
        public string Currency { get; set; }

    }

    public class OverrideRequest
    {
        public List<long> AwardIds { get; set; }
        public List<long> OptionIds { get; set; }
    }
}
