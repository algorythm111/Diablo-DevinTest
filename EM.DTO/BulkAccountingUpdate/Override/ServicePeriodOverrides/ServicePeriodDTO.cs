using System;

namespace EM.DTO.BulkAccountingUpdate.Override.ServicePeriodOverides
{
    /// <summary>
    /// This class represent all data-points for service-period override.
    /// </summary>
    public class ServicePeriodDTO : BaseBulkAccountingOverrideDTO
    {
        public DateTime? BeginDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool? UnamortizedExpense { get; set; }
        public short? MetricNumber { get; set; }
        public DateTime? VestingDate { get; set; }
    }
}
