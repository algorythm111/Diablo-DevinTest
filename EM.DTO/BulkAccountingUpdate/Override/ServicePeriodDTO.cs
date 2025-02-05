using System;

namespace EM.DTO.BulkAccountingUpdate.Override
{
    /// <summary>
    /// This class represent all data-points for service-period override.
    /// </summary>
    public class ServicePeriodDTO : BaseBulkAccountingOverrideDTO
    {
        public long? OptionId { get; set; }
        public long? AwardId { get; set; }
        public long? OverrideId { get; set; }
        public DateTime? BeginDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool? UnamortizedExpense { get; set; }
    }
}
