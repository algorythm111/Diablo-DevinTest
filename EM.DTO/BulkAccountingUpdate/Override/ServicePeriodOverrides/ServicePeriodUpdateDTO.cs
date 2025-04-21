using System;

namespace EM.DTO.BulkAccountingUpdate.Override.ServicePeriodOverides
{
    /// <summary>
    /// This class represent all data-points for updating service-period override.
    /// </summary>
    public class ServicePeriodUpdateDTO
    {
        public long? OverrideId { get; set; }
        public DateTime? BeginDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool? UnamortizedExpense { get; set; }
        public DateTime? VestingDate { get; set; }
        public DateTime? AsOfDate { get; set; }
        public bool IsPerformanceHybridModel { get; set; }
        public long? OptionId { get; set; }
        public long? AwardId { get; set; }
    }
}
