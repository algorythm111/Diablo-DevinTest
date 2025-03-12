using System;
using System.Collections.Generic;
using System.Text;

namespace EM.DTO.BulkAccountingUpdate.Override.GrantInfoOverride
{
    /// <summary>
    /// Business Object for Bulk Grant Info
    /// </summary>
    public class BulkGrantInfoDTO
    {
        public string DisplayName { get; set; }
        public string GrantNumber { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.ParticipantId)]
        public string EquityHolderCode { get; set; }
        public string AccountingMethod { get; set; }
        public DateTime? ReEligibilityDate { get; set; }
        public DateTime? AccountingCreateDate { get; set; }
        public string ExpenseStartType { get; set; }
        public string AmortizationMethod { get; set; }
        public string ForfeitureMethod { get; set; }
        public long? OptionId { get; set; }
        public long? AwardId { get; set; }

    }
}
