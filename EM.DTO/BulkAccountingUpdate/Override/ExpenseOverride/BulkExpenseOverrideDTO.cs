using System.Collections.Generic;
using EM.DTO.Awards;

namespace EM.DTO.BulkAccountingUpdate.Override.ExpenseOverride
{
    /// <summary>
    /// DTO for Bulk Expense Override
    /// Includes masking of equityholder personal information
    /// </summary>
    public class BulkExpenseOverrideDTO : ExpenseOverrideDTO
    {
        [Mask(PropertyName = MaskableProperty.FirstName)]
        public string FirstName { get; set; }
        [Mask(PropertyName = MaskableProperty.MiddleName)]
        public string MiddleName { get; set; }
        [Mask(PropertyName = MaskableProperty.LastName)]
        public string LastName { get; set; }
        [Mask(PropertyName = MaskableProperty.DisplayName)]
        public string DisplayName { get; set; }
        [Mask(PropertyName = MaskableProperty.OwnerName)]
        public string OwnerName { get; set; }
        public string GrantNumber { get; set; }
        [Mask(PropertyName = MaskableProperty.ParticipantId)]
        public string EquityHolderCode { get; set; }
        public int GrantId { get; set; }
        public string GrantType { get; set; }
        public string Currency { get; set; }

    }

}
