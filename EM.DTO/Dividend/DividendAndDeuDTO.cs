using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.DTO.Dividend
{
    public class DividendAndDeuDTO
    {
        public int Id { get; set; }
        public string Identifier { get; set; }
        public int StockOptionPlanId { get; set; }
        public string PlanName { get; set; }
        public string RestrictedStockTypeCode { get; set; }
        public string AppliesTo { get; set; }  //dividend only
        public string AwardOrSecurityType { get; set; }
        public DateTime RecordDate { get; set; }
        public string PaymentMethod { get; set; }
        public decimal? FmvForRecordDate { get; set; }
        public DateTime? PaymentDate { get; set; }
        public decimal? PaymentAmountPerUnit { get; set; }
        public decimal? TotalPayment { get; set; }
        public decimal? UnvestedShares { get; set; }
        public decimal? SharesPaid { get; set; }
        public bool IsProcessed { get; set; }
        public decimal? DividendRate { get; set; }  //dividend only
        public string DividendOrDividendEquivalent { get; set; } //enum
        public string SecurityCurrency { get; set; }    
    }
}
