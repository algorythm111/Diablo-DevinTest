using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Dividends.Enums;
using EM.BusinessLogic.Interfaces;

namespace EM.BusinessLogic.Dividends
{
    public class DividendAndDeu : BaseEntity
    {
        public string Identifier { get; set; }
        public int StockOptionPlanId { get; set; }
        public string PlanName { get; set; }
        public AwardType? RestrictedStockTypeCode { get; set; }
        public DividendAppliesTo AppliesTo { get; set; }  //dividend only
        public string AwardOrSecurityType { get; set; }
        public DateTime RecordDate { get; set; }
        public DividendEquivalentType PaymentMethod { get; set; }
        public decimal? FmvForRecordDate { get; set; }
        public DateTime? PaymentDate { get; set; }
        public decimal? PaymentAmountPerUnit { get; set; }
        public decimal? TotalPayment { get; set; }
        public decimal? UnvestedShares { get; set; }
        public decimal? SharesPaid { get; set; }
        public bool IsProcessed { get; set; }
        public decimal? DividendRate { get; set; }  //dividend only
        public DividendOrDividendEquivalent DividendOrDividendEquivalent { get; set; }
        public string SecurityCurrency { get; set; }
    }
}
