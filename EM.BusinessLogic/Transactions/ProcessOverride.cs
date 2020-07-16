using System;
using EM.BusinessLogic.Interfaces;

namespace EM.BusinessLogic.Transactions
{
    public class ProcessOverride : BaseEntity
    {
        public DateTime? OverrideEventDate { get; set; }
        public decimal? OverrideTaxCompensationFmv { get; set; }
        public decimal? OverrideWhtcFmv { get; set; }
        public string OverrideAcctEffectiveDateType { get; set; }
        public DateTime? OverrideAcctEffectiveDate { get; set; }
        public decimal? OverrideRepurchasePrice { get; set; }
    }
}