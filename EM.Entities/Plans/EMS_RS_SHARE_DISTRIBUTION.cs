using EM.Entities.Users;
using System;

namespace EM.Entities.Plans
{
    /// <summary>
    /// Defined POCO class for EMS_RS_SHARE_DISTRIBUTION entity type.
    /// </summary>
    public class EMS_RS_SHARE_DISTRIBUTION
    {
        public long ShareDistributionId { get; set; }
        public decimal StockOptionPlanId { get; set; }
        public long ShareDistributionTypeId { get; set; }
        public string RestrictedStockTypeCode { get; set; }
        public string TransactionTypeCode { get; set; }
        public DateTime LastModDateTime { get; set; }
        public decimal LastModUserId { get; set; }

        public virtual BS__EMS_USER BS__EMS_USER { get; set; }
        public virtual BS__EMS_STOCK_OPTION_PLAN BS__EMS_STOCK_OPTION_PLAN { get; set; }
        //public virtual EMS_SHARE_DISTRIBUTION_TYPE EMS_SHARE_DISTRIBUTION_TYPE { get; set; }
    }
}
