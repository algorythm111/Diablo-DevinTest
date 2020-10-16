using System;


namespace EM.BusinessLogic.CapControls
{
    public class Outcome
    {
        public int ClientID { get; set; }
        public int IssueID { get; set; }
        public int InvestorID { get; set; }
        public int SeriesID { get; set; }
        public string IssueName { get; set; }
        public string InvestorName { get; set; }
        public string SeriesName { get; set; }
        public string SeriesDisplayName { get; }
        public string SeriesRangeName { get; }
        public decimal LpDividends { get; set; }
        public decimal LpBasePreference { get; set; }
        public decimal LpTotal { get; set; }
        public decimal CcpCommonShares { get; set; }
        public decimal RedeemableShares { get; set; }
        public decimal Common { get; set; }
        public decimal Restricted { get; set; }
        public decimal CcpCommonProrata { get; set; }
        public decimal CcpDividends { get; set; }
        public decimal CcpBasePreference { get; set; }
        public decimal CcpTotal { get; set; }
        public decimal RedemptionDividend { get; set; }
        public decimal RedemptionBasePreference { get; set; }
        public decimal RedemptionTotal { get; set; }
        public decimal OptCommonShares { get; set; }
        public decimal OptDividendPreference { get; set; }
        public decimal OptDividend { get; set; }
        public decimal OptProrata { get; set; }
        public decimal OptBasePreference { get; set; }
        public decimal OptTotal { get; set; }
        public decimal PriceCommonShare { get; set; }
        public byte CalcChoice { get; set; } //CalcChoice enum
        public bool IsPrefered { get; set; }
        public decimal PoPreference { get; set; }
        public decimal PoDividend { get; set; }
        public decimal PoTotal { get; set; }
        public decimal PoPercentage { get; set; }
        public short Seniority { get; set; }
        public string SeniorityDesc { get; set; }
        public byte LiquidationDecision { get; set; } //OptDecision enum
        public bool IsParticipating { get; set; }
        public decimal? PercentCap { get; set; }
        public decimal? FixedCap { get; set; }
        public decimal? SeriesCap { get; set; }
        public bool? IncludeDivCap { get; set; }
        public byte SeriesCapChoice { get; set; } //CapChoice enum
        public string CalcChoiceText { get; }
        public string Color { get; set; }
        public decimal orgCcpBasePref { get; set; }
        public decimal orgLpDividend { get; set; }
        public decimal orgCcpDividend { get; set; }
        public decimal orgCcpShares { get; set; }
        public decimal orgCcpProRata { get; set; }
        public int? FromID { get; set; }
        public decimal? FromPrice { get; set; }
        public byte? FromType { get; set; } //SecurityIssueTypes enum
        public bool? StockDivPaysIn { get; set; }
        public decimal? StockDivPaymentType { get; set; }
        public decimal StockDivPIK { get; set; }
        public decimal? Delta { get; set; }
        public bool IncludeInLiq { get; set; }
        public decimal? BasePrefPrice { get; set; }
        public Guid UniqueID { get; set; }
        public DateTime IssueDate { get; set; }
        public int IssueCnt { get; set; }
        public byte IssueType { get; set; } //SecurityIssueTypes enum
        public decimal CostBasis { get; set; }
        public string ID { get; set; }
        public bool IsRedeemable { get; set; }
        public decimal PricePerUnit { get; set; }
        public decimal ConvFactor { get; set; }
        public int OrgSeriesID { get; set; }
        public decimal OutcomeAmount { get; set; }
        public decimal ConverteCommonAmount { get; set; }

        #region Outcome Analysis Reporting Variables
        public bool HasCap { get; set; }
        public bool LastRow { get; set; }
        #endregion
    }
}
