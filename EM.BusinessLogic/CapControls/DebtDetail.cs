using System;
using Newtonsoft.Json;


namespace EM.BusinessLogic.CapControls
{
    public class DebtDetail
    {
		[JsonIgnore]
		public int SeriesID { get; set; }
		[JsonIgnore]
		public Guid SecuritySeriesGUID { get; set; }
		[JsonProperty(PropertyName = "Description")]
		public string DebtDesc { get; set; }
		[JsonProperty(PropertyName = "OutstandingDebtValue")]
		public decimal OustandingDebtValue { get; set; }
		[JsonIgnore]
		public byte SecIssueType { get; set; } //SecurityIssueTypes enum
		[JsonIgnore]
		public decimal Unconverted { get; set; }
		[JsonIgnore]
		public decimal Principal { get; set; }
		[JsonIgnore]
		public decimal PrincipalFromDebts { get; set; }
		[JsonIgnore]
		public decimal Converted { get; set; }
		[JsonIgnore]
		public decimal Interest { get; set; }
		[JsonIgnore]
		public DateTime MaturityDate { get; set; }
		[JsonIgnore]
		public DateTime StartDate { get; set; }
		[JsonIgnore]
		public byte CalcType { get; set; } //DebtCalcType enum
		[JsonIgnore]
		public byte PayType { get; set; } //DebtPaymentType enum
		[JsonIgnore]
		public decimal ConvertPPS { get; set; }
		[JsonIgnore]
		public decimal RemainShares { get; set; }
		[JsonIgnore]
		public bool HideInCaptable { get; set; }
		[JsonIgnore]
		public bool ConvertsInterestCT { get; set; }
		[JsonIgnore]
		public decimal TotalInterest { get; set; }
		[JsonIgnore]
		public int? AffiliateID { get; set; }
		[JsonIgnore]
		public string ID { get; set; }
		[JsonIgnore]
		public int ClientID { get; set; }
		[JsonIgnore]
		public string SeriesName { get; set; }
		[JsonIgnore]
		public DateTime IssueDate { get; set; }
		[JsonIgnore]
		public string IssueStatus { get; set; }
		[JsonIgnore]
		public int NonPlaceholderIssuanceCount { get; set; }
		[JsonIgnore]
		public decimal DebtIssued { get; set; }
	}
}
