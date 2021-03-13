using System;
using Newtonsoft.Json;
using EM.BusinessLogic.CapControls.Enum;

namespace EM.BusinessLogic.CapControls.Common
{
	[Serializable]
	public class DebtDetail
    {
		[JsonIgnore]
		public string SeriesID { get; set; }
		[JsonIgnore]
		public Guid SecuritySeriesGUID { get; set; }
		[JsonProperty(PropertyName = "Description")]
		public string DebtDesc { get; set; }
		[JsonProperty(PropertyName = "OutstandingDebtValue")]
		public decimal OustandingDebtValue { get; set; }
		[JsonIgnore]
		public SecurityIssueTypes SecIssueType { get; set; } //SecurityIssueTypes enum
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
		public DebtCalcType CalcType { get; set; } //DebtCalcType enum
		[JsonIgnore]
		public DebtPaymentType PayType { get; set; } //DebtPaymentType enum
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

		public DebtDetail() { }

		public DebtDetail(string curDebtDesc, decimal curDebtVal, SecurityIssueTypes secIssueType, decimal unconverted, decimal principal, decimal converted, decimal interest, int? affiliateID, string seriesID, DateTime startDate, DateTime matDate, DebtCalcType ct, DebtPaymentType pt, decimal convertPPS, decimal remainShares, bool converts, decimal prinFromDebts, decimal totInterest, string id, string seriesName, DateTime issueDate, string status, Guid securitySeriesGUID)
		{
			DebtDesc = curDebtDesc;
			OustandingDebtValue = curDebtVal;
			SecIssueType = secIssueType;
			Unconverted = unconverted;
			Principal = principal;
			Converted = converted;
			Interest = interest;
			AffiliateID = affiliateID;
			SeriesID = seriesID;
			SecuritySeriesGUID = securitySeriesGUID;
			StartDate = startDate;
			MaturityDate = matDate;
			TotalInterest = totInterest;

			CalcType = ct;
			PayType = pt;

			ConvertPPS = convertPPS;
			RemainShares = remainShares;
			ConvertsInterestCT = converts;
			PrincipalFromDebts = prinFromDebts;

			SeriesName = seriesName;
			ID = id;

			IssueDate = issueDate;
			IssueStatus = status;
		}
		public DebtDetail(string curDebtDesc, decimal curDebtVal)
		{
			DebtDesc = curDebtDesc;
			OustandingDebtValue = curDebtVal;
		}
	}
}
