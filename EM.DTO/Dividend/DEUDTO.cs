using System;
using System.Collections.Generic;

namespace EM.DTO.Dividend
{
    public class DEUDTO
    {
        public int Id { get; set; }
        public string Identifier { get; set; }
        public DateTime RecordDate { get; set; }
        public DateTime? PaymentDate { get; set; }
        public int StockOptionPlanId { get; set; }
        public string PlanName { get; set; }
        public string GrantType { get; set; } //enum
        public int? AwardLabelsId { get; set; }
        public DateTime? GrantBeginDate { get; set; }
        public DateTime? GrantEndDate { get; set; }
        public bool CalculateCashDivEquivOnVestedOnly { get; set; }
        public bool CalculateBothUnvestedAndVested { get; set; }
        public string PaymentMethod { get; set; } //enum
        public decimal? PaymentAmountPerUnit { get; set; }
        public decimal? InterestRate { get; set; }
        public int? Frequency { get; set; }
        public int? AccrualDays { get; set; }
        public decimal? FmvForRecordDate { get; set; }
        public string DividendOrDividendEquivalent { get; set; } //enum
        public string AwardOrSecurityType { get; set; }
        public List<DividendTransactionDTO> Transactions;
        public decimal? SharesPaid { get; set; }
        public decimal? UnvestedShares { get; set; }
        public decimal? TotalPayment { get; set; }
        public bool IsProcessed { get; set; }
        public string SecurityCurrency { get; set; }
        public bool? IsSavePreview { get; set; }
        public bool? IsPreviewDetail { get; set; }
    }
}
