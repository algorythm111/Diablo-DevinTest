using System;

namespace EM.BusinessLogic.BulkAccountingUpdate.Override
{
    /// <summary>
    /// This class represent all data-points for service-period override list page.
    /// </summary>
    public class ServicePeriodGet : BaseBulkAccountingOverride
    {
        public long? OverrideId { get; set; }
        public DateTime? BeginDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string UnamortizedExpense { get; set; }
        public DateTime? VestingDate { get; set; }
        public string PerformanceCycle { get; set; }
        public short? MetricNumber { get; set; }
        public string MetricName { get; set; }
    }
}
