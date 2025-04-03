using System;

namespace EM.DTO.BulkAccountingUpdate.Override.ServicePeriodOverides
{
    /// <summary>
    /// This class represent all data-points for service-period override list page.
    /// </summary>
    public class ServicePeriodGetDTO : BaseBulkAccountingOverrideDTO
    {
        public long? OverrideId { get; set; }
        public DateTime? BeginDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool? UnamortizedExpense { get; set; }
        public DateTime? VestingDate { get; set; }
        public string PerformanceCycle { get; set; }
        public string Metric {  get; set; }
    }
}
