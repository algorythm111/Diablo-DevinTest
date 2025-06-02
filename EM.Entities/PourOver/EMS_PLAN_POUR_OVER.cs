using EM.Entities.Companies;
using EM.Entities.Plans;
using EM.Entities.Users;
using System;

namespace EM.Entities.PourOver
{
    /// <summary>
    /// Defined POCO class for EMS_PLAN_POUR_OVER entity type.
    /// </summary>
    public class EMS_PLAN_POUR_OVER
    {
        public int Id { get; set; }
        public DateTime EffectiveDate { get; set; }
        public string PourOverTreatment { get; set; }
        public int ActivityTypeId { get; set; }
        public decimal SourcePlanId { get; set; }
        public decimal TargetPlanId { get; set; }
        public decimal SharesTransfered { get; set; }
        public decimal CompanyId { get; set; }
        public DateTime LastModDateTime { get; set; }
        public decimal LastModUserId { get; set; }
        public string TriggerSource { get; set; }
        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }
        public virtual EMS_PLAN_POUR_OVER_ACTIVITY_TYPE EMS_PLAN_POUR_OVER_ACTIVITY_TYPE { get; set; }
        public virtual BS__EMS_USER BS__EMS_USER { get; set; }
        public virtual BS__EMS_STOCK_OPTION_PLAN BS__EMS_STOCK_OPTION_PLAN_SOURCE { get; set; }
        public virtual BS__EMS_STOCK_OPTION_PLAN BS__EMS_STOCK_OPTION_PLAN_TARGET { get; set; }

    }
}
