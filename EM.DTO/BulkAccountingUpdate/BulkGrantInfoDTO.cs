using System;
using System.Collections.Generic;
using System.Text;

namespace EM.DTO.BulkAccountingUpdate
{
    public class BulkGrantInfoDTO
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
        public string AccountingMethodCode { get; set; }
        public DateTime? RetEligibilityDate { get; set; }
        public DateTime? AccountingCreateDate { get; set; }
        public string ExpenseStartTypeCode { get; set; }
        public string ExpenseStartType { get; set; }

        public string AccountingMethod { get; set; }
        public string AmortizationMethod { get; set; }
        public string AmortizationMethodCode { get; set; }

    }
}
