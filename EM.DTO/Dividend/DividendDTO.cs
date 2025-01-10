using System;
using System.Collections.Generic;

namespace EM.DTO.Dividend
{
    public class DividendDTO : BaseDto
    {
        public int Id { get; set; }
        public int StockOptionPlanId { get; set; }
        public string PlanName { get; set; }
        public string RestrictedStockTypeCode { get; set; } //enum
        public DateTime RecordDate { get; set; }
        public string Identifier { get; set; }
        public decimal? FmvForRecordDate { get; set; }
        public DateTime? PaymentDate { get; set; }
        public decimal? PaymentAmountPerUnit { get; set; }
        public decimal? TotalPayment { get; set; }
        public decimal? UnvestedShares { get; set; }
        public decimal? SharePaid { get; set; }
        public int SecurityId { get; set; }
        public string SecurityName { get; set; }
        public string AwardOrSecurityType { get; set; }
        public string AppliesTo { get; set; } //enum
        public string CalculationMethod { get; set; } //enum
        public string CalculationPrice { get; set; } //enum
        public DateTime DeclarationDate { get; set; }
        public string DividendRoundingRule { get; set; } //enum
        public decimal? TaxableCompFMV { get; set; }
        public string PaymentMethod { get; set; } //enum
        public decimal? DividendRate { get; set; }
        public List<DividendTransactionDTO> Transactions;
        public string DividendOrDividendEquivalent { get; set; } //enum
        public bool IsProcessed { get; set; }
        public string SecurityCurrency { get; set; }
        public bool? IsSavePreview { get; set; }
        public string GrantType { get; set; } //enum,
        public bool? IsPreviewDetail { get; set; }
    }
}
