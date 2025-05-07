using EM.Entities.Taxes;
using EM.Entities.Users;
using System;

namespace EM.Entities.Plans
{
    /// <summary>
    /// Defined POCO class for EMS_PLAN_RS_SHARE_TAX_ITEMS entity type.
    /// </summary>
    public class EMS_PLAN_RS_SHARE_TAX_ITEMS
    {
        public long PlanRsShareTaxItemId { get; set; }
        public decimal StockOptionPlanId { get; set; }
        public decimal TaxItemId { get; set; }
        public string RestrictedStockTypeCode { get; set; }
        public string TransactionTypeCode { get; set; }
        public DateTime LastModDateTime { get; set; }
        public decimal? LastModUserId { get; set; }

        public virtual BS__EMS_USER BS__EMS_USER { get; set; }
        public virtual BS__EMS_STOCK_OPTION_PLAN BS__EMS_STOCK_OPTION_PLAN { get; set; }
        public virtual EMS_TAX_ITEM EMS_TAX_ITEMS { get; set; }
    }
}
