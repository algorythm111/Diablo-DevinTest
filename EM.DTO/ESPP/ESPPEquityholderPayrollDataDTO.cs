using EM.DTO.Equityholders;
using System;

namespace EM.DTO.ESPP
{
    public class ESPPEquityholderPayrollDataDTO
    {
        public int Id { get; set; }
        public decimal EquityholderId { get; set; }
        public DateTime AsOfDate { get; set; }
        public decimal AnnualSalary { get; set; }
        public string PayPeriodFrequency { get; set; }
        public DateTime LastModDateTime { get; set; }
        public decimal LastModUserId { get; set; }
        public EquityHolderDTO EquityHolder { get; set; }

        [MaskAttribute(PropertyName = MaskableProperty.DisplayName)]
        public string Name { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.Department)]
        public string Department { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.ParticipantId)]
        public string EquityholderCode { get; set; }
        public decimal PayrollDataId { get; set; }
        public decimal HdnEquityholderId { get; set; }
        public DateTime HdnAsOfDate { get; set; }
        public string PayFrequency { get; set; }
        public string AnnualSalaryCurrency { get; set; }

    }
}
