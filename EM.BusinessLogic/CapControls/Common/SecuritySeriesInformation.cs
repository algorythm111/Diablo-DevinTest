using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web;
using EM.BusinessLogic.CapControls.Enum;
using EM.BusinessLogic.CapControls.Common.Auditing;
using EM.BusinessLogic.CapControls.ClientData;
using EM.BusinessLogic.CapControls.Schedules;
using NewRelic.Api.Agent;
using EM.BusinessLogic.CapControls.DataProcedures;

namespace EM.BusinessLogic.CapControls.Common
{
	public class CarveOutAllocation
	{
		public int AffiliateID { get; set; }
		public Guid AffiliateGUID { get; set; }
		public string InvestorName { get; set; }
		public string Title { get; set; }
		public decimal Allocation { get; set; }
		public int? AllocationID { get; set; }
		public bool Delete { get; set; }
		public Guid InternalID { get; set; }
		public CarveOutAllocation(int curAffiliateID, string curName, string curTitle, decimal curAllocation, int? curAllocationID, Guid curAffiliateGUID)
		{
			Delete = false;
			AffiliateID = curAffiliateID;
			AffiliateGUID = curAffiliateGUID;
			InvestorName = curName;
			Title = curTitle;
			Allocation = curAllocation;
			AllocationID = curAllocationID;
			InternalID = Guid.NewGuid();
		}
	}
	public class SecuritySeriesInformation
	{

		public const string NewSecuritySeriesId = "";

		[Transaction]
		public static string GetManagementCarveoutDistributionDetails(SecuritySeriesInformation series)
		{
			if (series == null)
				return string.Empty;

			string details = string.Empty;

			if (series.COType == CarveoutType.FixedAmount)
			{
				if (series.CarveOutFixed.HasValue)
					details = string.Format("Fixed Value : {0}", series.CarveOutFixed.Value.ToString("C"));
			}
			else if (series.COType == CarveoutType.FixedAmountAcross)
			{
				details = string.Format("Fixed Value Varies Across {0}", GetCarveoutVariesTypeDescription(series.COVType));
			}
			else if (series.COType == CarveoutType.PercentCustomValue)
			{
				if (series.CarveOutCustomPercent.HasValue && !string.IsNullOrEmpty(series.CarveOutCustomDesc))
					details = string.Format("{0} % of {1}", series.CarveOutCustomPercent.Value.ToString("###.######"), series.CarveOutCustomDesc);
			}
			else if (series.COType == CarveoutType.PercentEVDE)
			{
				if (series.CarveOutPercent.HasValue)
					details = string.Format("Percentage : {0} %", series.CarveOutPercent.Value.ToString("###.######"));
			}
			else if (series.COType == CarveoutType.PercentEVDEAcross)
			{
				details = string.Format("Percentage Varies Across {0}", GetCarveoutVariesTypeDescription(series.COVType));
			}

			return details;
		} //GetManagementCarveoutDistributionDetails

		[Transaction]
		public static string GetCarveoutTypeDescription(CarveoutType carveoutType, CarveoutVariesType? variesType)
		{
			string variesDesc = string.Empty;
			if (variesType.HasValue)
				variesDesc = GetCarveoutVariesTypeDescription(variesType.Value);

			switch (carveoutType)
			{
				case CarveoutType.FixedAmount:
					return "Fixed Amount";
				case CarveoutType.FixedAmountAcross:
					return "Fixed Amount";
				case CarveoutType.PercentCustomValue:
					return "Custom Amount";
				case CarveoutType.PercentEVDE:
					return "Percentage of " + variesDesc;
				case CarveoutType.PercentEVDEAcross:
					return "Percentage of " + variesDesc;
				default:
					return string.Empty;
			} //switch
		} //GetCarveoutTypeDescription

		[Transaction]
		public static string GetCarveoutVariesTypeDescription(CarveoutVariesType variesType)
		{
			switch (variesType)
			{
				case CarveoutVariesType.EnterpriseValue:
					return "Initial Enterprise Value";
				case CarveoutVariesType.DistributedEquity:
					return "Distributable Equity";
				default:
					return string.Empty;
			} //switch
		} //GetCarveoutVariesTypeDescription

		[Transaction]
		public static string GetPaymentTypeDescription(byte paymentType)
		{
			if (paymentType == 1)
				return "Interest Accrues";
			else if (paymentType == 2)
				return "Interest Paid";
			else
				return string.Empty;
		}

		[Transaction]
		public static string GetCalcTypeDescription(byte calcType)
		{
			if (calcType == 1)
				return "Non-Compounding";
			else if (calcType == 2)
				return "Compounding";
			else
				return string.Empty;
		}

		[Transaction]
		public static string GetSeriesIssueTypeDescription(SecurityIssueTypes issueType)
		{
			switch (issueType)
			{
				case SecurityIssueTypes.Common:
					return "Common Stock";
				case SecurityIssueTypes.PreferredStock:
					return "Preferred Stock";
				case SecurityIssueTypes.RestrictedStock:
					return "Restricted Stock";
				case SecurityIssueTypes.CommonUnits:
					return "Common Units";
				case SecurityIssueTypes.PreferredUnits:
					return "Preferred Units";
				case SecurityIssueTypes.RestrictedUnits:
					return "Restricted Units";
				case SecurityIssueTypes.OptionPlan:
					return "Option Plan";
				case SecurityIssueTypes.Warrant:
					return "Warrant";
				case SecurityIssueTypes.Debt:
					return "Non-Convertible Debt";
				case SecurityIssueTypes.CarveOut:
					return "Management Carve-Out";
				case SecurityIssueTypes.ConDebt:
					return "Convertible Debt";
				case SecurityIssueTypes.StockAppreciationRight:
					return "Stock Appreciation Rights";
				default:
					return "N/A";
			}
		}

		[Transaction]
		public static string GetSeriesMacTypeDescription(SecurityMacTypes macType)
		{
			switch (macType)
			{
				case SecurityMacTypes.Equity:
					return "Equity";
				case SecurityMacTypes.Option:
					return "Option Plans";
				case SecurityMacTypes.Warrant:
					return "Warrants";
				case SecurityMacTypes.Debt:
					return "Non-Convertible Debt";
				case SecurityMacTypes.CarveOut:
					return "Management Carve-Out";
				case SecurityMacTypes.ConDebt:
					return "Convertible Debt";
				case SecurityMacTypes.StockAppreciationRight:
					return "Stock Appreciation Rights";
				default:
					return "N/A";
			}
		}

		public int ClientID { get; set; }
		public string ClientName { get; set; }
		public string UserName { get; set; }
		public string SecuritySeriesID { get; set; }
		public Guid? SecuritySeriesGUID { get; set; }

		public bool LoadBaseSeriesInfoOnly { get; set; }

		// SeriesType / General Attributes
		public SecurityIssueTypes IssueTypeID { get; set; }
		public bool IsCommon { get; set; }
		public bool IsIssued { get; set; }
		public string ExternalKey { get; set; }

		public bool IsSeriesTypeConvertible { get; set; }
		public bool IsSeriesTypeRedeemable { get; set; }

		/// <summary>
		/// This property is for tracking the outstanding elements for each security series type for clients that
		/// are setup as either Series or Summary.
		/// </summary>
		public decimal? SeriesSummaryOriginalUnits { get; set; }
		public decimal? SeriesSummaryOutstandingUnits { get; set; }
		public InstallLevelTypes InstallLevel { get; set; }

		// Series Fundamentals
		public string SeriesName { get; set; }
		public string ActualSeriesName
		{
			get
			{
				if ((SecurityIssueTypes)IssueTypeID == SecurityIssueTypes.OptionPlan)
					return OptionPlanName;
				else if ((SecurityIssueTypes)IssueTypeID == SecurityIssueTypes.Warrant)
					return WarrantName;
				else if (((SecurityIssueTypes)IssueTypeID == SecurityIssueTypes.Debt) || ((SecurityIssueTypes)IssueTypeID == SecurityIssueTypes.ConDebt))
					return DebtName;
				else if ((SecurityIssueTypes)IssueTypeID == SecurityIssueTypes.StockAppreciationRight)
					return SARsName;
				else
					return SeriesName;
			}
		}
		public decimal UnitsAuthorized { get; set; }
		public DateTime ClosedDate { get; set; }
		public decimal ParValue { get; set; }
		public decimal PricePerUnit { get; set; }
		public decimal? UnitsIssued { get; set; }
		public bool VotingRights { get; set; }
		public decimal VotingMultiple { get; set; }
		public short Seniority { get; set; }
		public bool DownRound { get; set; }
		public decimal? PreMoneyValuation { get; set; }
		public decimal? PostMoneyValuation
		{
			get
			{
				decimal preMoney = PreMoneyValuation.GetValueOrDefault(0);
				decimal raisedMoney = MoneyRaised.GetValueOrDefault(0);
				return (preMoney + raisedMoney);
			}
		}
		public decimal? MoneyRaised { get; set; }
		public bool TrackMoneyOverTime { get; set; }

		// Anti-Dilution
		public bool IsAntiDilution { get; set; }
		public byte AntidilutionTypeID { get; set; }

		// Dividends
		public bool IsDividend { get; set; }
		public byte DividendPaymentTypeID { get; set; }
		public bool IsDividendPaidOnRedemption { get; set; }
		public bool IsDividendPaidOnLiquidation { get; set; }
		public bool IsDividendPaidOnConvert { get; set; }
		public byte DividendCalcTypeID { get; set; }
		public byte DividendFrequencyID { get; set; }
		public bool DividendOverTime { get; set; }
		public decimal DividendYieldPercent { get; set; }
		public short DividendYieldTime { get; set; }
		public DividendPaysInTypes DividendPaysInType { get; set; }
		public DividendPaysInStockTypes? DividendPaysInStockType { get; set; }
		public decimal? DividendFixedValuePaymentPrice { get; set; }
		public DebtDaysYears DivDayYears { get; set; }

		// Participation
		public bool IsParticipating { get; set; }
		public bool IsConvertible { get; set; }
		public string TargetSeriesID { get; set; }
		public decimal ConversionFactor { get; set; }
		public decimal? ConversionIssuePrice { get; set; }
		public decimal ConversionPrice { get; set; }
		public decimal? FixedCap { get; set; }
		public decimal? PercentCap { get; set; }
		public bool? IncludeDivCap { get; set; }

		// Stock Restrictions
		public bool IsStockRestrictions { get; set; }

		// Liquidation Preference
		public bool IsLiquidationPref { get; set; }
		public bool IsPrefLimit { get; set; }
		public decimal? PreferenceLimit { get; set; }
		public decimal? PreferencePrice { get; set; }
		public bool PreferenceOverTime { get; set; }

		// Redemption
		public decimal RedemptionPricePercent { get; set; }
		public bool IsRedemption { get; set; }
		public bool RedemptionVoluntary { get; set; }
		public bool RedemptionOverTime { get; set; }
		public string Redemption100Period { get; set; }
		public short Redemption100Time { get; set; }

		// Call Provisions
		public bool IsCallProvision { get; set; }
		public bool CallProvisionVoluntary { get; set; }
		public decimal CallProvisionPrice { get; set; }
		public bool CallProvisionOverTime { get; set; }

		// Option Plan Detail
		public string OptionPlanName { get; set; }
		public short OptionPlanExpireTime { get; set; }
		public bool OptionPlanExpireAsYears { get; set; }
		public string OptionPlanTargetSeriesID { get; set; }
		public bool OptionPlanAllowRestrict { get; set; }
		public bool OptionPlanCancelOutstanding { get; set; }
		public bool OptionPlanExercisedAfter { get; set; }
		public bool AllowExercisePriorVest { get; set; }
		public short OptionPlanDaysVest { get; set; }
		public DateTime OptionPlanTerminationDate { get; set; }
		public bool OptionPlanIsCurrentPlan { get; set; }
		public OptionGrantType? OptionPlanGrantType { get; set; }

		// Warrant
		public string WarrantName { get; set; }
		public string WarrantTargetSeriesID { get; set; }
		public decimal WarrantExPrice { get; set; }
		public short? WarrantExMonth { get; set; }

		// Certificate Information
		public bool DisplayJurisdiction { get; set; }
		public bool DisplayParValue { get; set; }
		public string FrontLegend { get; set; }
		public string RearLegend { get; set; }
		public string Restrictions { get; set; }

		// Debt
		public string DebtName { get; set; }
		public bool IsDebtAmortized { get; set; }
		public byte DebtPaymentTypeID { get; set; }
		public byte DebtCalcTypeID { get; set; }
		public byte DebtFrequencyID { get; set; }
		public decimal DebtPrincipal { get; set; }
		public DateTime DebtDefaultCommencementDate { get; set; }

		public bool DebtHasDateBasedSchedule { get; set; }
		public bool DebtUpdateOwnershipVestDate { get; set; }
		public DateTime? DebtScheduleStartDate { get; set; } // Only used when saving a security series

		public decimal TotalOPAuthShares { get; set; }
		public bool TrackAuthSharesOverTime { get; set; }
		public string DebtConvertSeriesID { get; set; }
		public decimal? DebtConvertPPS { get; set; }
		public decimal? DebtConvertDiscount { get; set; }
		public bool? DebtConvertAssumeInterest { get; set; }
		public bool VestsUponControlChange { get; set; }
		public bool VestsOverTime { get; set; }
		public bool VestAccelerationVaries { get; set; } // Vesting acceleration varies across ownership
		public decimal? VestAccelerationPercent { get; set; }
		public bool vestAccelerationValuesAtGrantLevel { get; set; }
		public DebtDaysYears DebtDayYears { get; set; }

		// Carve Out Information
		public CarveoutType COType { get; set; }
		public CarveoutVariesType COVType { get; set; }

		public decimal? CarveOutFixed { get; set; }
		public decimal? CarveOutPercent { get; set; }
		public decimal? CarveOutCustomPercent { get; set; }
		public string CarveOutCustomDesc { get; set; }
		public List<CarveOutAllocation> CarveOutAlloc { get; set; }
		public decimal CarveOutAllocationTotal = 0;

		public List<CarveoutRange> CarveOutRanges { get; set; }

		// Proposed / Override Attributes
		public bool Proposed { get; set; }
		public bool Ovrride { get; set; }
		public bool Existing { get; set; }
		public bool OvrrideCreate { get; set; }
		public string ovTargetSecID { get; set; }
		public DateTime? POVestStartDate { get; set; }
		public decimal? POExercisePrice { get; set; }
		public decimal? POUnitsIssued { get; set; }
		public decimal? PODebtIssued { get; set; }
		public decimal? PODebtConverted { get; set; }
		public string POOWScheduleID { get; set; }

		// Stock Appreciate Right
		public string SARsName { get; set; }
		public decimal SARsMaxRightsIssuable { get; set; }
		public DateTime SARsInceptionDate { get; set; }
		public DateTime SARsTerminationDate { get; set; }
		public short SARsExpireTime { get; set; }
		public SARsExpireTypes SARsExpireType { get; set; }
		public SARsExerciseTypes SARsExerciseType { get; set; }

		public SecuritySeriesInformation()
		{
			ConversionFactor = 1;
			Existing = false;
			Ovrride = false;
			Proposed = false;
			InstallLevel = InstallLevelTypes.Full;
		}

		/*
		[Transaction]
		public void Save(Guid userId, int capTableVersionId, ScheduleList schedules = null)
		{
			bool createSecuritySeries = (SecuritySeriesID == 0);

			bool useProposedProcs = false;
			if (Proposed || Ovrride)
			{
				useProposedProcs = true;
			}

			// Get the original series and schedules from the database
			SecuritySeriesInformation originalSeries = null;
			ScheduleList originalSchedules = null;
			if (!createSecuritySeries && !useProposedProcs)
			{
				originalSeries = new SecuritySeriesInformation() { ClientID = ClientID, SecuritySeriesID = SecuritySeriesID };
				originalSeries.Load();

				originalSchedules = new ScheduleList();
				originalSchedules.Load(originalSeries.ClientID, originalSeries.SecuritySeriesID, capTableVersionId);
			}

			// The log ParentObjectId needs to be updated @ the end before we call the audit method.  This allows the save to happen so that the new ID for the
			// Security Series is retrieved.
			AuditLog log = new AuditLog(ClientID, userId, (createSecuritySeries ? AuditLogTypes.NewSecuritySeries : AuditLogTypes.ModifySecuritySeries), AuditLogParentTypes.SecuritySeries) { ParentObjectDescription = ActualSeriesName };

			AuditLogDetail detail = null;
			bool includeDetail = (!Proposed && !Ovrride);

			DataAccess dt = new DataAccess();
			Dictionary<string, object> paramList = new Dictionary<string, object>();

			paramList.Add("@nClientID", ClientID);
			paramList.Add("@nSecurityIssueTypeID", IssueTypeID);
			paramList.Add("@nSecuritySeriesID", SecuritySeriesID);
			paramList.Add("@sSecuritySeriesName", ActualSeriesName);

			if (includeDetail)
			{
				string oldType = string.Empty;
				string newType = GetSeriesIssueTypeDescription(IssueTypeID);

				if (originalSeries != null)
				{
					oldType = GetSeriesIssueTypeDescription(originalSeries.IssueTypeID);
					if (originalSeries.IssueTypeID == SecurityIssueTypes.PreferredStock || originalSeries.IssueTypeID == SecurityIssueTypes.PreferredUnits)
						oldType += " - " + (originalSeries.IsConvertible ? "Convertible Preferred" : "Redeemable Preferred");
				}

				if (IssueTypeID == SecurityIssueTypes.PreferredStock || IssueTypeID == SecurityIssueTypes.PreferredUnits)
					newType += " - " + (IsConvertible ? "Convertible Preferred" : "Redeemable Preferred");

				detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.SeriesIssueType };
				detail.SetValues(oldType, newType);
				log.AuditDetails.Add(detail);

				detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.SeriesName };
				detail.SetValues((originalSeries == null ? string.Empty : originalSeries.ActualSeriesName), ActualSeriesName);
				log.AuditDetails.Add(detail);
			}

			decimal? oldDecimal = null;

			if (((SecurityIssueTypes)IssueTypeID != SecurityIssueTypes.OptionPlan) &&
				((SecurityIssueTypes)IssueTypeID != SecurityIssueTypes.Warrant) &&
				((SecurityIssueTypes)IssueTypeID != SecurityIssueTypes.StockAppreciationRight))
			{
				paramList.Add("@nUnitsAuthorized", UnitsAuthorized);

				if (includeDetail)
				{
					oldDecimal = null;
					if (originalSeries != null)
						oldDecimal = originalSeries.UnitsAuthorized;
					detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.UnitsAuthorized };
					detail.SetValues(oldDecimal, UnitsAuthorized);
					log.AuditDetails.Add(detail);
				}
			}

			if (VestsOverTime)
				if (((SecurityIssueTypes)IssueTypeID != SecurityIssueTypes.Common) ||
					((SecurityIssueTypes)IssueTypeID != SecurityIssueTypes.RestrictedStock) ||
					((SecurityIssueTypes)IssueTypeID != SecurityIssueTypes.CommonUnits) ||
					((SecurityIssueTypes)IssueTypeID != SecurityIssueTypes.RestrictedUnits))
					paramList.Add("@bVestsUponControlChange", VestsUponControlChange);

			if ((SecurityIssueTypes)IssueTypeID == SecurityIssueTypes.Warrant)
				paramList.Add("@bVestsUponControlChange", VestsUponControlChange);

			paramList.Add("@bIsCommon", (((SecurityIssueTypes)IssueTypeID == SecurityIssueTypes.Common) || ((SecurityIssueTypes)IssueTypeID == SecurityIssueTypes.CommonUnits)));
			paramList.Add("@bProposed", Proposed);
			paramList.Add("@bOverride", Ovrride);
			paramList.Add("@bExisting", Existing);

			paramList.Add("@bVestAccelerationVaries", VestAccelerationVaries);

			if (ExternalKey != null)
				paramList.Add("@sExternalKey", ExternalKey);

			if (VestAccelerationPercent != null)
				paramList.Add("@nVestAccelerationPercent", VestAccelerationPercent);

			if (POExercisePrice != null)
				paramList.Add("@nPOExercisePrice", POExercisePrice);

			if (POUnitsIssued != null)
				paramList.Add("@nPOUnitsIssued", POUnitsIssued);

			if (POOWScheduleID != null)
				paramList.Add("@nPOOWScheduleID", POOWScheduleID);

			if (POVestStartDate != null)
				paramList.Add("@dtPOExerciseStartDate", POVestStartDate);

			if (PODebtIssued != null)
				paramList.Add("@nPODebtIssued", PODebtIssued);

			if (PODebtConverted != null)
				paramList.Add("@nPODebtConverted", PODebtConverted);

			if (SeriesSummaryOutstandingUnits.HasValue)
				paramList.Add("@nSeriesSummaryUnits", SeriesSummaryOutstandingUnits.Value);

			if (includeDetail && (SeriesSummaryOutstandingUnits.HasValue || (originalSeries != null && originalSeries.SeriesSummaryOutstandingUnits.HasValue)))
			{
				detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.OutstandingUnits };
				detail.SetValues((originalSeries == null ? null : originalSeries.SeriesSummaryOutstandingUnits), SeriesSummaryOutstandingUnits);
				log.AuditDetails.Add(detail);
			}

			if (useProposedProcs)
				SecuritySeriesID = dt.ExecuteQuery("spEditProposedSecuritySeries", paramList, true);
			else
			{
				paramList.Add("@capTableVersionId", capTableVersionId);
				SecuritySeriesID = dt.ExecuteQuery("spEditSecuritySeries", paramList, true);
			}

			// Set the parent object id on the audit log object
			if (includeDetail)
				log.ParentObjectId = SecuritySeriesID;

			if (createSecuritySeries)
			{
				EventLogItem eventItem = new EventLogItem("SECURITY_SERIES_ADD", ClientID, userId);
				eventItem.EventDetails.Add("SERIES_NAME", ActualSeriesName);
				EventLogs.LogEvent(eventItem);
			}

			// Optional Fundamentals
			if (((SecurityIssueTypes)IssueTypeID == SecurityIssueTypes.PreferredStock) ||
				((SecurityIssueTypes)IssueTypeID == SecurityIssueTypes.PreferredUnits))
			{
				paramList.Clear();
				paramList.Add("@nClientID", ClientID);
				paramList.Add("@nSecuritySeriesID", SecuritySeriesID);
				paramList.Add("@dtClosedDate", ClosedDate);
				paramList.Add("@nParValue", ParValue);
				paramList.Add("@nPricePerUnit", PricePerUnit);

				if (UnitsIssued != null)
					paramList.Add("@nUnitsIssued", UnitsIssued);

				paramList.Add("@bHasVotingRights", VotingRights);

				if (VotingRights)
					paramList.Add("@nVotingMultiple", VotingMultiple);

				paramList.Add("@nSeniority", Seniority);
				paramList.Add("@bIsDownRound", DownRound);

				paramList.Add("@bTrackMoney", TrackMoneyOverTime);
				if (TrackMoneyOverTime)
				{
					if (PreMoneyValuation.HasValue)
						paramList.Add("@nPreMoneyValuation", PreMoneyValuation.Value);

					if (MoneyRaised.HasValue)
						paramList.Add("@nMoneyRaised", MoneyRaised.Value);
				}

				paramList.Add("@bIsParticipating", IsParticipating);

				if (IsAntiDilution)
					paramList.Add("@nAntidilutionProtectionTypeID", AntidilutionTypeID);
				else
					paramList.Add("@nAntidilutionProtectionTypeID", 0);

				if (IsParticipating)
				{
					if (FixedCap != null)
						paramList.Add("@nFixedCap", FixedCap);

					if (PercentCap != null)
						paramList.Add("@nPercentCap", PercentCap);

					if (IsDividendPaidOnConvert)
					{
						paramList.Add("@bIncludeDivCap", IncludeDivCap);
					}
					else
					{
						paramList.Add("@bIncludeDivCap", false);
					}
				}
				if (useProposedProcs)
					dt.ExecuteQuery("spEditProposedSeriesPreferred", paramList, false);
				else
				{
					paramList.Add("@capTableVersionId", capTableVersionId);
					dt.ExecuteQuery("spEditSeriesPreferred", paramList, false);
				}

				if (includeDetail)
					AddPreferredAuditDetails(originalSeries, log);
			}
			else
			{
				paramList.Clear();
				paramList.Add("@nClientID", ClientID);
				paramList.Add("@nSecuritySeriesID", SecuritySeriesID);

				if (useProposedProcs)
					dt.ExecuteQuery("spDeleteProposedSeriesPreferred", paramList, false);
				else
				{
					paramList.Add("@capTableVersionId", capTableVersionId);
					dt.ExecuteQuery("spDeleteSeriesPreferred", paramList, false);
				}
			}

			if ((SecurityIssueTypes)IssueTypeID == SecurityIssueTypes.OptionPlan)
			{
				paramList.Clear();
				paramList.Add("@nClientID", ClientID);
				paramList.Add("@nSecuritySeriesID", SecuritySeriesID);
				paramList.Add("@nOptionConvertsIntoSeriesID", OptionPlanTargetSeriesID);
				paramList.Add("@nExerciseExpiration", OptionPlanExpireTime);
				paramList.Add("@bAllowRestricted", OptionPlanAllowRestrict);
				paramList.Add("@bAllowCancelWhenExpired", OptionPlanCancelOutstanding);
				paramList.Add("@bAllowExerciseBeforeVested", AllowExercisePriorVest);
				paramList.Add("@bAllowExercisePostExpiration", OptionPlanExercisedAfter);
				paramList.Add("@nDaysAfterTermination", OptionPlanDaysVest);
				paramList.Add("@dtPlanTerminationDate", OptionPlanTerminationDate);
				paramList.Add("@bIsCurrentPlan", OptionPlanIsCurrentPlan);
				paramList.Add("@bExpirationEnteredAsYears", OptionPlanExpireAsYears);
				paramList.Add("@nTotalOptionsAuthorized", TotalOPAuthShares);
				paramList.Add("@bTrackOptionsAuthorizedOverTime", TrackAuthSharesOverTime);

				if (OptionPlanGrantType != null)
					paramList.Add("@nOptionGrantTypeID", (int)OptionPlanGrantType);

				if (useProposedProcs)
					dt.ExecuteQuery("spEditProposedSeriesOptionPlan", paramList, false);
				else
				{
					paramList.Add("@capTableVersionId", capTableVersionId);
					dt.ExecuteQuery("spEditSeriesOptionPlan", paramList, false);
				}

				if (includeDetail)
					AddOptionPlanAuditDetails(originalSeries, log);
			}
			else
			{
				paramList.Clear();
				paramList.Add("@nClientID", ClientID);
				paramList.Add("@nSecuritySeriesID", SecuritySeriesID);

				if (useProposedProcs)
					dt.ExecuteQuery("spDeleteProposedSeriesOptionPlan", paramList, false);
				else
				{
					paramList.Add("@capTableVersionId", capTableVersionId);
					dt.ExecuteQuery("spDeleteSeriesOptionPlan", paramList, false);
				}
			}

			if ((SecurityIssueTypes)IssueTypeID == SecurityIssueTypes.Warrant)
			{
				paramList.Clear();
				paramList.Add("@nClientID", ClientID);
				paramList.Add("@nSecuritySeriesID", SecuritySeriesID);
				paramList.Add("@nConvertsIntoSeriesID", WarrantTargetSeriesID);
				if (WarrantExMonth != null)
					paramList.Add("@nExerciseExpiration", WarrantExMonth);
				paramList.Add("@nWarrantexercisePrice", WarrantExPrice);

				if (useProposedProcs)
					dt.ExecuteQuery("spEditProposedSeriesWarrant", paramList, false);
				else
				{
					paramList.Add("@capTableVersionId", capTableVersionId);
					dt.ExecuteQuery("spEditSeriesWarrant", paramList, false);
				}

				if (includeDetail)
					AddWarrantAuditDetails(originalSeries, log);
			}
			else
			{
				paramList.Clear();
				paramList.Add("@nClientID", ClientID);
				paramList.Add("@nSecuritySeriesID", SecuritySeriesID);

				if (useProposedProcs)
					dt.ExecuteQuery("spDeleteProposedSeriesWarrant", paramList, false);
				else
				{
					paramList.Add("@capTableVersionId", capTableVersionId);
					dt.ExecuteQuery("spDeleteSeriesWarrant", paramList, false);
				}
			}

			if (((SecurityIssueTypes)IssueTypeID == SecurityIssueTypes.Debt) ||
				((SecurityIssueTypes)IssueTypeID == SecurityIssueTypes.ConDebt))
			{
				paramList.Clear();
				paramList.Add("@nClientID", ClientID);
				paramList.Add("@nSecuritySeriesID", SecuritySeriesID);
				paramList.Add("@nPaymentTypeID", DebtPaymentTypeID);
				paramList.Add("@nCalcTypeID", DebtCalcTypeID);
				paramList.Add("@nPrincipal", DebtPrincipal);
				paramList.Add("@nFrequencyID", DebtFrequencyID);
				paramList.Add("@bIsAmortized", IsDebtAmortized);
				paramList.Add("@dtDefaultCommencementDate", DebtDefaultCommencementDate);

				if (DebtUpdateOwnershipVestDate)
					paramList.Add("@dtDebtOwnershipVestStartDate", DebtScheduleStartDate);

				if (DebtConvertSeriesID != null)
					paramList.Add("@nConvertSeriesID", DebtConvertSeriesID);

				if (DebtConvertPPS != null)
					paramList.Add("@nConvertPPS", DebtConvertPPS);

				if (DebtConvertDiscount != null)
					paramList.Add("@nConvertDiscount", DebtConvertDiscount);

				if (DebtConvertAssumeInterest != null)
					paramList.Add("@bConvertInterestCT", DebtConvertAssumeInterest);
				paramList.Add("@nDaysInYear", (DebtDayYears == DebtDaysYears.Y365) ? 1 : 2);

				if (includeDetail)
					AddDebtAuditDetails(originalSeries, log, schedules, originalSchedules);

				if (useProposedProcs)
					dt.ExecuteQuery("spEditProposedSeriesDebt", paramList, false);
				else
				{
					paramList.Add("@capTableVersionId", capTableVersionId);
					dt.ExecuteQuery("spEditSeriesDebt", paramList, false);
				}
			}
			else
			{
				paramList.Clear();
				paramList.Add("@nClientID", ClientID);
				paramList.Add("@nSecuritySeriesID", SecuritySeriesID);

				if (useProposedProcs)
					dt.ExecuteQuery("spDeleteProposedSeriesDebt", paramList, false);
				else
				{
					paramList.Add("@capTableVersionId", capTableVersionId);
					dt.ExecuteQuery("spDeleteSeriesDebt", paramList, false);
				}
			}

			if (IssueTypeID == SecurityIssueTypes.CarveOut)
			{
				paramList.Clear();
				paramList.Add("@nClientID", ClientID);
				paramList.Add("@nSecuritySeriesID", SecuritySeriesID);
				paramList.Add("@nCOType", (byte)COType);
				paramList.Add("@nVariesType", (byte)COVType);

				decimal? tCarveOutPercent = null;

				if (CarveOutPercent != null)
					tCarveOutPercent = CarveOutPercent / 100;

				decimal? tCarveOutCustomPercent = null;
				if (CarveOutCustomPercent != null)
					tCarveOutCustomPercent = CarveOutCustomPercent / 100;

				paramList.Add("@nFixedAmount", CarveOutFixed);
				paramList.Add("@nPercentEV", tCarveOutPercent);
				paramList.Add("@nPercentCustom", tCarveOutCustomPercent);
				paramList.Add("@sDescCustom", CarveOutCustomDesc);
				paramList.Add("@bIsOverride", Ovrride);
				paramList.Add("@bIsProposed", Proposed);

				if (useProposedProcs)
					dt.ExecuteQuery("spEditProposedCarveOut", paramList, false);
				else
				{
					paramList.Add("@capTableVersionId", capTableVersionId);
					dt.ExecuteQuery("spEditCarveOut", paramList, false);
				}

				if (includeDetail)
					AddCarveOutAuditDetails(originalSeries, log);

				// Save any carveout Allocations (NULL when Proposed)
				if (CarveOutAlloc != null)
				{
					foreach (CarveOutAllocation ca in CarveOutAlloc)
					{
						if ((ca.Delete) && (ca.AllocationID != null))
						{
							// Delete all carveout allocations
							paramList.Clear();
							paramList.Add("@nClientID", ClientID);
							paramList.Add("@nSecuritySeriesID", SecuritySeriesID);
							paramList.Add("@nAllocationID", ca.AllocationID);

							if (useProposedProcs)
								dt.ExecuteQuery("spDeleteProposedCarveOutAllocation", paramList, false);
							else
							{
								paramList.Add("@capTableVersionId", capTableVersionId);
								dt.ExecuteQuery("spDeleteCarveOutAllocation", paramList, false);
							}
						}
						if (!ca.Delete)
						{
							// Delete all carveout allocations
							paramList.Clear();
							paramList.Add("@nClientID", ClientID);
							paramList.Add("@nSecuritySeriesID", SecuritySeriesID);
							if (ca.AllocationID != null)
								paramList.Add("@nAllocationID", ca.AllocationID);

							paramList.Add("@nAffiliateID", ca.AffiliateID);
							paramList.Add("@nAllocation", ca.Allocation);
							if (useProposedProcs)
								dt.ExecuteQuery("spEditProposedCarveOutAllocation", paramList, false);
							else
							{
								paramList.Add("@capTableVersionId", capTableVersionId);
								dt.ExecuteQuery("spEditCarveOutAllocation", paramList, false);
							}
						}
					}
				}
				// Save the Carve Out Ranges
				short rangeOrdinal = 0;

				// Delete any existing range records. We can make this smarter in the future and only delete
				// the records that aren't going to be updated, but there is no need for that complexity at the moment.
				paramList.Clear();
				paramList.Add("@nClientID", ClientID);
				paramList.Add("@nSecuritySeriesID", SecuritySeriesID);
				if (useProposedProcs)
					dt.ExecuteQuery("spDeleteProposedCarveOutRange", paramList, false);
				else
				{
					paramList.Add("@capTableVersionId", capTableVersionId);
					dt.ExecuteQuery("spDeleteCarveOutRange", paramList, false);
				}

				if (CarveOutRanges != null)
				{
					foreach (CarveoutRange range in CarveOutRanges)
					{
						paramList.Clear();
						paramList.Add("@nClientID", ClientID);
						paramList.Add("@nSecuritySeriesID", SecuritySeriesID);
						paramList.Add("@nOrdinal", rangeOrdinal);
						paramList.Add("@nStartV", range.StartV);
						paramList.Add("@nEndV", range.EndV);
						paramList.Add("@nCOValue", range.COValue);

						if (useProposedProcs)
							dt.ExecuteQuery("spEditProposedCarveOutRange", paramList, false);
						else
						{
							paramList.Add("@capTableVersionId", capTableVersionId);
							dt.ExecuteQuery("spEditCarveOutRange", paramList, false);
						}

						rangeOrdinal++;
					}
				}
			}

			if (((SecurityIssueTypes)IssueTypeID != SecurityIssueTypes.OptionPlan) &&
				((SecurityIssueTypes)IssueTypeID != SecurityIssueTypes.Warrant) &&
				((SecurityIssueTypes)IssueTypeID != SecurityIssueTypes.StockAppreciationRight))
			{
				paramList.Clear();
				paramList.Add("@nClientID", ClientID);
				paramList.Add("@nSecuritySeriesID", SecuritySeriesID);
				paramList.Add("@bShowJurisdiction", DisplayJurisdiction);
				paramList.Add("@bShowParValue", DisplayParValue);

				if (FrontLegend != "")
					paramList.Add("@sFrontLegend", FrontLegend);
				if (RearLegend != "")
					paramList.Add("@sRearLegend", RearLegend);
				if (Restrictions != "")
					paramList.Add("@sRestrictions", Restrictions);

				if (useProposedProcs)
					dt.ExecuteQuery("spEditProposedSeriesCertificateInformation", paramList, false);
				else
				{
					paramList.Add("@capTableVersionId", capTableVersionId);
					dt.ExecuteQuery("spEditSeriesCertificateInformation", paramList, false);
				}

				if (includeDetail)
					AddCertificateAuditDetails(originalSeries, log);
			}
			else
			{
				paramList.Clear();
				paramList.Add("@nClientID", ClientID);
				paramList.Add("@nSecuritySeriesID", SecuritySeriesID);

				if (useProposedProcs)
					dt.ExecuteQuery("spDeleteProposedSeriesCertificateInformation", paramList, false);
				else
				{
					paramList.Add("@capTableVersionId", capTableVersionId);
					dt.ExecuteQuery("spDeleteSeriesCertificateInformation", paramList, false);
				}
			}

			// Dividend
			if (IsDividend)
			{
				paramList.Clear();
				paramList.Add("@nClientID", ClientID);
				paramList.Add("@nSecuritySeriesID", SecuritySeriesID);
				paramList.Add("@nDivCalcTypeID", DividendCalcTypeID);
				paramList.Add("@nDivPaymentTypeID", DividendPaymentTypeID);

				paramList.Add("@bPaysOnRedemption", IsDividendPaidOnRedemption);
				paramList.Add("@bPaysOnLiquidation", IsDividendPaidOnLiquidation);
				paramList.Add("@bPaysOnConvert", IsDividendPaidOnConvert);
				paramList.Add("@nPaysInID", (byte)DividendPaysInType);

				if (DividendPaysInStockType != null)
				{
					paramList.Add("@nStockPaymentTypeID", (byte)DividendPaysInStockType);
				}

				if (DividendFixedValuePaymentPrice != null)
				{
					paramList.Add("@nFixedValuePaymentPrice", DividendFixedValuePaymentPrice);
				}

				// Per danny, always save freq
				//      if (DividendCalcTypeID != 1)
				paramList.Add("@nDivFrequencyID", DividendFrequencyID);
				//                else
				//                    paramList.Add("@nDivFrequencyID", 0);

				paramList.Add("@nDaysInYear", (DivDayYears == DebtDaysYears.Y365) ? 1 : 2);

				if (useProposedProcs)
					dt.ExecuteQuery("spEditProposedSeriesDividend", paramList, false);
				else
				{
					paramList.Add("@capTableVersionId", capTableVersionId);
					dt.ExecuteQuery("spEditSeriesDividend", paramList, false);
				}
			}
			else
			{
				paramList.Clear();
				paramList.Add("@nClientID", ClientID);
				paramList.Add("@nSecuritySeriesID", SecuritySeriesID);

				if (useProposedProcs)
					dt.ExecuteQuery("spDeleteProposedSeriesDividend", paramList, false);
				else
				{
					paramList.Add("@capTableVersionId", capTableVersionId);
					dt.ExecuteQuery("spDeleteSeriesDividend", paramList, false);
				}
			}

			// Convertible
			if (IsConvertible)
			{
				paramList.Clear();
				paramList.Add("@nClientID", ClientID);
				paramList.Add("@nSecuritySeriesID", SecuritySeriesID);
				paramList.Add("@nTargetSeriesID", TargetSeriesID);
				paramList.Add("@nConversionFactor", ConversionFactor);
				paramList.Add("@nConversionPrice", ConversionPrice);

				if (ConversionIssuePrice != null)
				{
					paramList.Add("@nConversionIssuePrice", ConversionIssuePrice);
				}

				if (useProposedProcs)
					dt.ExecuteQuery("spEditProposedSeriesConvertible", paramList, false);
				else
				{
					paramList.Add("@capTableVersionId", capTableVersionId);
					dt.ExecuteQuery("spEditSeriesConvertible", paramList, false);
				}
			}
			else
			{
				paramList.Clear();
				paramList.Add("@nClientID", ClientID);
				paramList.Add("@nSecuritySeriesID", SecuritySeriesID);

				if (useProposedProcs)
					dt.ExecuteQuery("spDeleteProposedSeriesConvertible", paramList, false);
				else
				{
					paramList.Add("@capTableVersionId", capTableVersionId);
					dt.ExecuteQuery("spDeleteSeriesConvertible", paramList, false);
				}
			}

			// Redemption
			if (IsRedemption)
			{
				paramList.Clear();
				paramList.Add("@nClientID", ClientID);
				paramList.Add("@nSecuritySeriesID", SecuritySeriesID);
				paramList.Add("@bIsMandatoryRedemption", RedemptionVoluntary);
				paramList.Add("@nRedemptionPercentage", RedemptionPricePercent / 100);

				if (useProposedProcs)
					dt.ExecuteQuery("spEditProposedSeriesRedemption", paramList, false);
				else
				{
					paramList.Add("@capTableVersionId", capTableVersionId);
					dt.ExecuteQuery("spEditSeriesRedemption", paramList, false);
				}
			}
			else
			{
				paramList.Clear();
				paramList.Add("@nClientID", ClientID);
				paramList.Add("@nSecuritySeriesID", SecuritySeriesID);

				if (useProposedProcs)
					dt.ExecuteQuery("spDeleteProposedSeriesRedemption", paramList, false);
				else
				{
					paramList.Add("@capTableVersionId", capTableVersionId);
					dt.ExecuteQuery("spDeleteSeriesRedemption", paramList, false);
				}
			}

			if (IsLiquidationPref)
			{
				paramList.Clear();
				paramList.Add("@nClientID", ClientID);
				paramList.Add("@nSecuritySeriesID", SecuritySeriesID);

				if (PreferenceLimit != null)
					paramList.Add("@nPreferenceLimit", PreferenceLimit);

				if (PreferencePrice != null)
					paramList.Add("@nPreferencePrice", PreferencePrice);

				if (useProposedProcs)
					dt.ExecuteQuery("spEditProposedSeriesPreference", paramList, false);
				else
				{
					paramList.Add("@capTableVersionId", capTableVersionId);
					dt.ExecuteQuery("spEditSeriesPreference", paramList, false);
				}
			}
			else
			{
				paramList.Clear();
				paramList.Add("@nClientID", ClientID);
				paramList.Add("@nSecuritySeriesID", SecuritySeriesID);

				if (useProposedProcs)
					dt.ExecuteQuery("spDeleteProposedSeriesPreference", paramList, false);
				else
				{
					paramList.Add("@capTableVersionId", capTableVersionId);
					dt.ExecuteQuery("spDeleteSeriesPreference", paramList, false);
				}
			}

			if (IsCallProvision)
			{
				paramList.Clear();
				paramList.Add("@nClientID", ClientID);
				paramList.Add("@nSecuritySeriesID", SecuritySeriesID);
				paramList.Add("@bIsMandatoryCall", CallProvisionVoluntary);
				paramList.Add("@nCallPrice", CallProvisionPrice);

				if (useProposedProcs)
					dt.ExecuteQuery("spEditProposedSeriesCallProvision", paramList, false);
				else
				{
					paramList.Add("@capTableVersionId", capTableVersionId);
					dt.ExecuteQuery("spEditSeriesCallProvision", paramList, false);
				}
			}
			else
			{
				paramList.Clear();
				paramList.Add("@nClientID", ClientID);
				paramList.Add("@nSecuritySeriesID", SecuritySeriesID);

				if (useProposedProcs)
					dt.ExecuteQuery("spDeleteProposedSeriesCallProvision", paramList, false);
				else
				{
					paramList.Add("@capTableVersionId", capTableVersionId);
					dt.ExecuteQuery("spDeleteSeriesCallProvision", paramList, false);
				}
			}

			// SARs
			if ((SecurityIssueTypes)IssueTypeID == SecurityIssueTypes.StockAppreciationRight)
			{
				paramList.Clear();
				paramList.Add("@nClientID", ClientID);
				paramList.Add("@nSecuritySeriesID", SecuritySeriesID);
				paramList.Add("@nMaxRightsIssuable", SARsMaxRightsIssuable);
				paramList.Add("@dtInceptionDate", SARsInceptionDate);
				paramList.Add("@dtTermintationDate", SARsTerminationDate);
				paramList.Add("@nExpireTime", SARsExpireTime);
				paramList.Add("@nExpireType", (byte)SARsExpireType);
				paramList.Add("@nExerciseType", (byte)SARsExerciseType);

				if (useProposedProcs)
					dt.ExecuteQuery("spEditProposedSeriesStockAppreciationRight", paramList, false);
				else
				{
					paramList.Add("@capTableVersionId", capTableVersionId);
					dt.ExecuteQuery("spEditSeriesStockAppreciationRight", paramList, false);
				}

				if (includeDetail)
					AddSARSAuditDetails(originalSeries, log);
			}
			else
			{
				paramList.Clear();
				paramList.Add("@nClientID", ClientID);
				paramList.Add("@nSecuritySeriesID", SecuritySeriesID);

				if (useProposedProcs)
					dt.ExecuteQuery("spDeleteProposedSeriesStockAppreciationRight", paramList, false);
				else
				{
					paramList.Add("@capTableVersionId", capTableVersionId);
					dt.ExecuteQuery("spDeleteSeriesStockAppreciationRight", paramList, false);
				}
			}

			// If the install level is not full, and the series is not a proposed over override, then additional
			// work is required.  If we are creating the series, then we need to issue ownership for the new security series entry.
			// If it is an update and the current value of the series does not match the previous value, then the
			// ownership needs to be updated.
			if (InstallLevel != InstallLevelTypes.Full && !Proposed && !Ovrride)
			{
				int placeholderInvestorId = InvestorInformation.GetPlaceholderInvestorId(ClientID, capTableVersionId);
				if (placeholderInvestorId > 0)
				{
					if (createSecuritySeries)
					{
						IssueOwner owner = IssueOwner.BuildIssueOwnerFromSecuritySeries(ClientID, this, null, placeholderInvestorId);
						if (owner != null)
						{
							ClientUser user = (ClientUser)HttpContext.Current.Session["CurrentUserObject"];
							owner.Save(user.UserGUID, capTableVersionId);
						}
					}
					else
					{
						IssueOwner.UpdateSecuritySeriesPlaceholderOwnership(ClientID, SecuritySeriesID, SeriesSummaryOutstandingUnits, userId, capTableVersionId);
					}
				}
			}

			// Call the audit method to log everything
			if (includeDetail)
			{
				AddConvertibleAuditDetails(originalSeries, log);
				AddLiquidationPrefAuditDetails(originalSeries, log, originalSchedules, schedules);
				AddRedemptionAuditDetails(originalSeries, log, originalSchedules, schedules);
				AddDividendAuditDetails(originalSeries, log, originalSchedules, schedules);
				AddParticipationDetails(originalSeries, log);
				AddCallProvisionAuditDetails(originalSeries, log);
				AddVestingDetails(originalSeries, log, schedules, originalSchedules);
				log.CapTableVersionId = capTableVersionId;
				AuditLogHelper.AddAuditLog(log.ClientId, log.AuditUserId, log);
			}
		}
		*/

		[Transaction]
		public void ConvertProposed(int newSecuritySeriesID, int capTableVersionId)
		{
			DataAccess dt = new DataAccess();
			Dictionary<string, object> paramList = new Dictionary<string, object>();

			paramList.Add("@nClientID", ClientID);
			paramList.Add("@nOldSecuritySeriesID", SecuritySeriesID);
			paramList.Add("@nNewSecuritySeriesID", newSecuritySeriesID);
			paramList.Add("@capTableVersionId", capTableVersionId);
			dt.ExecuteQuery("spConvertSecuritySeriesSchedule", paramList, false);

			paramList.Clear();
			paramList.Add("@nClientID", ClientID);
			paramList.Add("@nSecuritySeriesID", SecuritySeriesID);
			dt.ExecuteQuery("spDeleteProposedSecuritySeries", paramList, false);
		}
		

		[Transaction]
		//public void Load(int curSecID, AllClientData clientData = null, int capTableVersionId = CapTableVersion.DefaultVersion)
		public void Load(string curSecID, AllClientData clientData = null, int capTableVersionId = 0)
		{
			SecuritySeriesID = curSecID;
			SecuritySeriesGUID = null;
			Load(clientData, capTableVersionId);
		}
		

		[Transaction]
		//public void Load(Guid curSecGUID, AllClientData clientData = null, int capTableVersionId = CapTableVersion.DefaultVersion)
		public void Load(Guid curSecGUID, AllClientData clientData = null, int capTableVersionId = 0)
		{
			SecuritySeriesID = "";
			SecuritySeriesGUID = curSecGUID;
			Load(clientData, capTableVersionId);
		}

		[Trace]
		//private void Load(AllClientData clientData = null, int capTableVersionId = CapTableVersion.DefaultVersion)
		private void Load(AllClientData clientData = null, int capTableVersionId = 0)
		{
			if (clientData == null)
				clientData = new AllClientData(ClientID, capTableVersionId);

			clientData.PullData(this.GetType());

			var procs = new DataProcedures.SeriesProcData(ClientID, clientData, capTableVersionId);
			//var procs = new CapControls.DataProcedures.SeriesProcData(ClientID, clientData, capTableVersionId);

			string seriesId = !string.IsNullOrEmpty(SecuritySeriesID) ? SecuritySeriesID : null;
			var seriesItem = procs.spGetSeries(seriesId, SecuritySeriesGUID).FirstOrDefault();
			if (seriesItem != null)
			{
				SecuritySeriesID = seriesItem.SecuritySeriesID;
				SecuritySeriesGUID = seriesItem.SecuritySeriesGUID;
				SeriesName = seriesItem.Name ?? "";
				IssueTypeID = (SecurityIssueTypes)seriesItem.SecurityIssueTypeID;
				IsCommon = seriesItem.IsCommon;
				UnitsAuthorized = seriesItem.UnitsAuthorized ?? 0;
				VestsUponControlChange = seriesItem.VestsUponControlChange;
				Proposed = seriesItem.Proposed;
				Ovrride = seriesItem.Override;
				Existing = seriesItem.Existing;
				IsIssued = seriesItem.IsIssued ?? false;

				IsSeriesTypeConvertible = seriesItem.IsSeriesConvertible;
				IsSeriesTypeRedeemable = seriesItem.IsSeriesRedeemable;

				POUnitsIssued = seriesItem.PoUnitsIssued;
				POOWScheduleID = seriesItem.PoOWScheduleID;
				POExercisePrice = seriesItem.PoExercisePrice;
				PODebtIssued = seriesItem.PoDebtIssued;
				PODebtConverted = seriesItem.PoDebtConverted;
				POVestStartDate = seriesItem.PoExerciseStartDate;
				VestAccelerationVaries = seriesItem.VestAccelerationVaries;
				VestAccelerationPercent = seriesItem.VestAccelerationPercent;
				vestAccelerationValuesAtGrantLevel = Convert.ToBoolean(seriesItem.VestAccelerationValuesAtGrantLevel);

				SeriesSummaryOutstandingUnits = seriesItem.SeriesSummaryUnits;
				SeriesSummaryOriginalUnits = seriesItem.SeriesSummaryOriginalUnits;
			}

			// At times, it may be useful to only pull the data necessary for the base security series information.  If the
			// flag is true, then we exit the load to bypass all the subsequent calls.
			if (LoadBaseSeriesInfoOnly)
				return;

			var divData = clientData.v_cc_DividendWithProposedData.FirstOrDefault(r => r.SecuritySeriesID == SecuritySeriesID);
			IsDividend = (divData != null);

			if (divData != null)
			{
				DividendCalcTypeID = divData.DivCalcTypeID;
				DividendPaymentTypeID = divData.DivPaymentTypeID;
				IsDividendPaidOnRedemption = divData.PaysOnRedemption;
				IsDividendPaidOnLiquidation = divData.PaysOnLiquidation;
				IsDividendPaidOnConvert = divData.PaysOnConvert;
				DividendFrequencyID = divData.DivFrequencyID;
				DividendPaysInType = (DividendPaysInTypes)divData.PaysInID;
				DividendPaysInStockType = (DividendPaysInStockTypes?)divData.StockPaymentTypeID;
				DividendFixedValuePaymentPrice = divData.FixedValuePaymentPrice;
				DivDayYears = (DebtDaysYears)divData.DaysInYear;
			}


			if ((IssueTypeID == SecurityIssueTypes.PreferredStock) ||
				(IssueTypeID == SecurityIssueTypes.PreferredUnits))
			{
				var prefData = clientData.v_cc_preferred_with_proposedData.FirstOrDefault(d => d.SecuritySeriesID == SecuritySeriesID);
				if (prefData != null)
				{
					ClosedDate = prefData.ClosedDate;
					ParValue = prefData.ParValue ?? 0;
					PricePerUnit = prefData.PricePerUnit ?? 0;
					//UnitsIssued = prefData.UnitsOriginallyIssued;
					//AntidilutionTypeID = prefData.AntidilutionProtectionTypeID;
					IsAntiDilution = (AntidilutionTypeID != 0);
					VotingRights = prefData.HasVotingRights;
					//DownRound = prefData.IsDownRound;

					if (VotingRights)
						VotingMultiple = prefData.VotingMultiple ?? 0;

					Seniority = prefData.Seniority;
					IsParticipating = prefData.IsParticipating;
					//TrackMoneyOverTime = prefData.TrackMoneyOverTime ?? false;
					MoneyRaised = prefData.MoneyRaised;
					PreMoneyValuation = prefData.PreMoneyValuation;
					FixedCap = prefData.FixedCap;
					PercentCap = prefData.PercentCap;
					if (IsDividendPaidOnConvert)
						IncludeDivCap = prefData.IncludeDivCap;
				}
			}

			var convData = clientData.v_cc_ConvertibleWithProposedData.FirstOrDefault(d => d.SecuritySeriesID == SecuritySeriesID);
			IsConvertible = (convData != null);

			if (convData != null)
			{
				TargetSeriesID = convData.TargetSeriesID;
				ConversionFactor = convData.ConversionFactor;
				ConversionIssuePrice = convData.ConversionIssuePrice;
				if (convData.ConversionPrice.HasValue)
					ConversionPrice = convData.ConversionPrice.Value;
			}

			var preference = clientData.v_cc_PreferenceWithProposedData.FirstOrDefault(d => d.SecuritySeriesID == SecuritySeriesID);
			IsLiquidationPref = (preference != null);

			if (preference != null)
			{
				PreferenceLimit = preference.PreferenceLimit;
				PreferencePrice = preference.PreferencePrice;
				IsPrefLimit = (PreferenceLimit != null);
			}

			var redData = clientData.v_cc_RedemptionWithProposedData.FirstOrDefault(d => d.SecuritySeriesID == SecuritySeriesID);
			IsRedemption = (redData != null);
			if (redData != null)
			{
				RedemptionVoluntary = redData.IsMandatoryRedemption;
				RedemptionPricePercent = redData.RedemptionPercentage * 100;
			}

			//var callData = clientData.vCallProvisionWithProposedData.FirstOrDefault(d => d.SecuritySeriesID == SecuritySeriesID);
			//IsCallProvision = (callData != null);

			//if (callData != null)
			//{
			//	CallProvisionVoluntary = callData.IsMandatoryCall;
			//	CallProvisionPrice = callData.CallPrice;
			//}

			var certData = clientData.v_cc_SecuritySeriesCertificateInformationWithProposedData.FirstOrDefault(d => d.SecuritySeriesID == SecuritySeriesID);
			if (certData != null)
			{
				DisplayJurisdiction = certData.ShowJurisdiction;
				DisplayParValue = certData.ShowParValue;
				FrontLegend = certData.FrontLegend ?? "";
				RearLegend = certData.RearLegend ?? "";
				Restrictions = certData.Restrictions ?? "";
			}

			if (IssueTypeID == SecurityIssueTypes.Warrant)
			{
				var warData = clientData.v_cc_WarrantWithProposedData.FirstOrDefault(d => d.SecuritySeriesID == SecuritySeriesID);
				if (warData != null)
				{
					WarrantTargetSeriesID = warData.ConvertsIntoSeriesID;
					WarrantName = SeriesName;
					WarrantExMonth = warData.ExerciseExpiration;
					WarrantExPrice = warData.ExercisePrice;
				}
			}

			if ((IssueTypeID == SecurityIssueTypes.Debt) || (IssueTypeID == SecurityIssueTypes.ConDebt))
			{
				var debtData = procs.spGetSeriesDebt(SecuritySeriesID).FirstOrDefault();
				if (debtData != null)
				{
					DebtName = SeriesName;

					DebtPaymentTypeID = debtData.PaymentTypeID;
					DebtCalcTypeID = (byte)debtData.CalcTypeID;
					DebtPrincipal = debtData.Principal;
					DebtFrequencyID = debtData.FrequencyID ?? 0;
					IsDebtAmortized = debtData.IsAmortized;
					DebtHasDateBasedSchedule = debtData.IsScheduleDateBased ?? false;
					DebtDefaultCommencementDate = debtData.DefaultCommencementDate;

					DebtConvertPPS = debtData.ConvertPPS;
					DebtConvertSeriesID = debtData.ConvertSeriesID;
					DebtConvertDiscount = debtData.ConvertDiscount;
					DebtConvertAssumeInterest = debtData.ConvertInterestCT;

					DebtDayYears = (DebtDaysYears)debtData.DaysInYear;
				}
			}
			if (IssueTypeID == SecurityIssueTypes.OptionPlan)
			{
				//var optData = new CapControls.DataProcedures.WfaProcData(ClientID, clientData, capTableVersionId)
				var optData = new DataProcedures.WfaProcData(ClientID, clientData, capTableVersionId)
					.spGetSeriesOptionPlan(SecuritySeriesID).FirstOrDefault();

				if (optData != null)
				{
					OptionPlanTargetSeriesID = optData.ConvertsIntoSeriesID;
					OptionPlanDaysVest = optData.DaysAfterTermination;
					OptionPlanAllowRestrict = optData.AllowRestricted;
					OptionPlanCancelOutstanding = optData.AllowCancelWhenExpired;
					AllowExercisePriorVest = optData.AllowExerciseBeforeVested;
					OptionPlanExercisedAfter = optData.AllowExercisePostExpiration;
					OptionPlanExpireTime = optData.ExerciseExpiration;
					OptionPlanTerminationDate = optData.PlanTerminationDate;
					OptionPlanIsCurrentPlan = optData.IsCurrentPlan;
					OptionPlanExpireAsYears = optData.ExpirationEnteredAsYears;
					TotalOPAuthShares = optData.TotalOptionsAuthorized ?? 0;
					TrackAuthSharesOverTime = optData.TrackAuthorizedOverTime;
					OptionPlanName = SeriesName;
					OptionPlanGrantType = optData.OptionGrantTypeID;
				}
			}
			if (IssueTypeID == SecurityIssueTypes.CarveOut)
			{
				var dataCo = clientData.v_cc_carve_out_with_proposedData.FirstOrDefault(d => d.SecuritySeriesID == SecuritySeriesID);
				if (dataCo != null)
				{
					COType = (CarveoutType)dataCo.COType;
					COVType = (CarveoutVariesType)dataCo.VariesType;

					CarveOutCustomDesc = dataCo.DescCustom ?? "";
					CarveOutCustomPercent = dataCo.PercentCustom * 100;
					CarveOutFixed = dataCo.FixedAmount;
					CarveOutPercent = dataCo.PercentEV * 100;
				}

				// Load allocation
				var dataCoa = procs.spGetSeriesCarveOutAllocation(SecuritySeriesID);
				dataCoa.ForEach(coa =>
				{
					if (CarveOutAlloc == null)
						CarveOutAlloc = new List<CarveOutAllocation>();

					CarveOutAlloc.Add(new CarveOutAllocation(coa.AffiliateID,
															coa.InvestorName ?? "",
															coa.EmployeeTitle ?? "",
															coa.Allocation,
															coa.AllocationID,
															coa.AffiliateGUID));

					CarveOutAllocationTotal += coa.Allocation;
				});

				// Load ranges
				CarveOutRanges = new List<CarveoutRange>();
				clientData.v_cc_carve_out_ranges_with_proposedData.Where(d => d.SecuritySeriesID == SecuritySeriesID)/*.OrderBy(d => d.Ordinal)*/
					.ToList().ForEach(cor => CarveOutRanges.Add(new CarveoutRange(cor.StartV, cor.EndV, cor.COValue)));
			}
			if (IssueTypeID == SecurityIssueTypes.StockAppreciationRight)
			{
				var dataSSAR = clientData.v_cc_StockAppreciationRightWithProposedData.FirstOrDefault(d => d.SecuritySeriesID == SecuritySeriesID);
				if (dataSSAR != null)
				{
					SARsName = SeriesName;
					SARsMaxRightsIssuable = dataSSAR.MaxRightsIssuable;
					SARsInceptionDate = dataSSAR.InceptionDate;
					SARsTerminationDate = dataSSAR.TerminationDate;
					SARsExpireType = (SARsExpireTypes)dataSSAR.ExpireType;
					SARsExpireTime = dataSSAR.ExpireTime;
					SARsExerciseType = (SARsExerciseTypes)dataSSAR.ExerciseType;
				}
			}
		} //Load

		[Transaction]
		public void AddCarveoutAllocation(int curAffiliateID, decimal curAlloc, int? curAllocationID, int capTableVersionId)
		{
			InvestorInformation inv = new InvestorInformation();

			// Get title and name from investor
			inv.ClientID = ClientID;
			inv.AffiliateID = curAffiliateID;
			inv.Load(curAffiliateID, null, capTableVersionId);

			if (CarveOutAlloc == null)
				CarveOutAlloc = new List<CarveOutAllocation>();

			CarveOutAlloc.Add(new CarveOutAllocation(curAffiliateID, inv.InvestorName, inv.EmployeeTitle, curAlloc, curAllocationID, inv.AffiliateGUID));
			CarveOutAllocationTotal += curAlloc;
		}

		[Transaction]
		public void DeleteCarveoutAllocation(Guid curInternalID)
		{
			foreach (CarveOutAllocation ca in CarveOutAlloc)
			{
				if (ca.InternalID == curInternalID)
				{
					CarveOutAllocationTotal -= ca.Allocation;
					ca.Delete = true;
					break;
				}
			}
		}

		[Transaction]
		public List<CarveOutAllocation> GetCarveoutAllocations()
		{
			List<CarveOutAllocation> tList = new List<CarveOutAllocation>();

			if (CarveOutAlloc != null)
				foreach (CarveOutAllocation ca in CarveOutAlloc)
				{
					if (!ca.Delete)
						tList.Add(ca);
				}
			return tList;
		}

		[Transaction]
		public static void DeleteSecuritySeries(int curClientID, int curSecID, int capTableVersionId)
		{
			DataAccess dt = new DataAccess();
			Dictionary<string, object> paramList = new Dictionary<string, object>();
			paramList.Add("@nClientID", curClientID);
			paramList.Add("@nSecuritySeriesID", curSecID);
			paramList.Add("@capTableVersionId", capTableVersionId);
			paramList.Add("@gUserID", (Guid)CapControlsState.CurrentUser.UserGUID);
			dt.ExecuteQuery("spDeleteSecuritySeriesAll", paramList, false);
		}

		[Transaction]
		public static DataTable AdjustSeriesDT(DataTable dt, bool handleOwnership, DateTime? endDate, DataTable debtDT, int clientID, bool excludePastMat, int capTableVersionId)
		{
			// Handle con debt
			decimal totalOwnership = 0;

			// Build the aggregate
			Dictionary<string, DebtDetail> debtDetail = new Dictionary<string, DebtDetail>();
			Dictionary<string, DebtDetail> debtDetailPref = new Dictionary<string, DebtDetail>();

			decimal totalDebtValue = 0;
			DebtsDividends.CalculateDebtsOverTime(debtDT, ((endDate != null) ? (DateTime)endDate : DateTime.Now), clientID, capTableVersionId, out debtDetail, out debtDetailPref, out totalDebtValue);

			int totalCon = 0;
			int totalNonCon = 0;

			Dictionary<string, DebtDetail> debtAgg = DebtsDividends.AggDebtsBySeries(debtDetail, out totalCon, out totalNonCon);
			Dictionary<string, DebtDetail> debtAggPref = DebtsDividends.AggDebtsBySeries(debtDetailPref, out totalCon, out totalNonCon);

			foreach (DataRow row in dt.Rows)
			{
				SecurityIssueTypes sit = (SecurityIssueTypes)Convert.ToByte(row["securityIssueTypeID"]);
				// Handle the con/non-con debt

				if (sit == SecurityIssueTypes.ConDebt)
				{
					string secID = row["securitySeriesID"].ToString();
					DebtDetail dd = null;

					if (debtAgg.ContainsKey(secID))
						dd = debtAgg[secID];
					else if (debtAggPref.ContainsKey(secID))
						dd = debtAggPref[secID];

					if (dd != null)
					{
						row.BeginEdit();
						row["unitsIssued"] = dd.RemainShares;
						row["debtConverted"] = dd.Converted;
						row["debtUnconverted"] = dd.Unconverted;

						if (dt.Columns.Contains("interest"))
							row["interest"] = dd.TotalInterest;
						row.EndEdit();

						totalOwnership += dd.RemainShares;
					}
					else
					{
						// Remove if past maturity date
						if (excludePastMat)
						{
							row.Delete();
							continue;
						}
					}
				}
				else
				{
					if (sit == SecurityIssueTypes.Debt)
					{
						string secID = row["securitySeriesID"].ToString();
						DebtDetail dd = null;

						if (debtAgg.ContainsKey(secID))
							dd = debtAgg[secID];
						else if (debtAggPref.ContainsKey(secID))
							dd = debtAggPref[secID];

						if (dd != null)
						{
							row.BeginEdit();
							if (dt.Columns.Contains("interest"))
								row["interest"] = dd.TotalInterest;

							if (dt.Columns.Contains("principal"))
								row["principal"] = dd.Principal;
							row.EndEdit();
						}
						else
						{
							// Remove if past maturity date
							if (excludePastMat)
							{
								row.Delete();
								continue;
							}
						}
					}

					if (row["unitsIssued"] != DBNull.Value)
						totalOwnership += Convert.ToDecimal(row["unitsIssued"]);
				}

				bool isConvert = Convert.ToBoolean(row["isConvertible"]);
				if (!isConvert)
				{
					if (row["unitsIssued"] != DBNull.Value)
					{
						decimal units = Convert.ToDecimal(row["unitsIssued"]);
						totalOwnership -= units;
					}
				}
			}

			/*
			foreach (DataRow row in dt.Rows)
			{
				SecurityIssueTypes issueType = (SecurityIssueTypes)Convert.ToByte(row["securityIssueTypeID"]);
				if (issueType == SecurityIssueTypes.ConDebt)
				{
					decimal debtConverted = 0;
					decimal debtUnconverted = 0;

					DebtScheduleList dsl = new DebtScheduleList();

					if (row["debtConverted"] != DBNull.Value)
						debtConverted = Convert.ToDecimal(row["debtConverted"]);

					Debts debts;

					dsl.LoadSchedule(Convert.ToInt32(row["clientID"]), Convert.ToInt32(row["securitySeriesID"]));

					if (row["debtUnconverted"] != DBNull.Value)
					{
						debtUnconverted = Convert.ToDecimal(row["debtUnconverted"]);
						debts = new Debts(debtUnconverted, Convert.ToDateTime(row["startDate"]), (DebtFreqency)Convert.ToByte(row["frequencyID"]), Convert.ToDecimal(row["interestRate"]), (endDate == null) ? DateTime.Now : (DateTime)endDate, (DebtCalcType)Convert.ToByte(row["calcTypeID"]), Convert.ToBoolean(row["ConvertInterestCT"]), (DebtPaymentType)Convert.ToByte(row["paymentTypeID"]), dsl);
					}
					else
					{
						debts = new Debts(Convert.ToDecimal(row["principal"]), Convert.ToDateTime(row["startDate"]), (DebtFreqency)Convert.ToByte(row["frequencyID"]), Convert.ToDecimal(row["interestRate"]), (endDate == null) ? DateTime.Now : (DateTime)endDate, (DebtCalcType)Convert.ToByte(row["calcTypeID"]), Convert.ToBoolean(row["ConvertInterestCT"]), (DebtPaymentType)Convert.ToByte(row["paymentTypeID"]), dsl);
					}

					debts.ConvertPPS = Convert.ToDecimal(row["ConvertPPS"]);
					debts.ConvertDiscount = Convert.ToDecimal(row["ConvertDiscount"]);
					debts.CreateDebtSchedule();
					debtUnconverted = debts.GetDebtValue(debts.CalcType, debts.PaymentTypeID, debts.Principal, (endDate == null) ? DateTime.Now : (DateTime)endDate);

					decimal prin = (debts.ConvertInterestCT) ? debtUnconverted : debts.Principal;

					decimal remainShares = 0;

					if ((prin) > 0)
					{
						decimal pps = debts.ConvertPPS;

						if ((pps - (pps * debts.ConvertDiscount)) > 0)
							remainShares = (prin) / (pps - (pps * debts.ConvertDiscount));
						else
							remainShares = 0;

						remainShares = decimal.Truncate(remainShares);
						row["unitsIssued"] = remainShares;
					}
					else
						row["unitsIssued"] = DBNull.Value;

					totalOwnership += remainShares;
				}
				else
				{
					if (row["unitsIssued"] != DBNull.Value)
						totalOwnership += Convert.ToDecimal(row["unitsIssued"]);
				}

				bool isConvert = Convert.ToBoolean (row["isConvertible"]);
				if (!isConvert)
				{
					if (row["unitsIssued"] != DBNull.Value)
					{
						decimal units = Convert.ToDecimal(row["unitsIssued"]);
						totalOwnership -= units;
					}
				}
			}*/

			if (handleOwnership)
				foreach (DataRow row in dt.Rows)
				{
					if (row.RowState == DataRowState.Deleted)
						continue;

					bool isConvert = Convert.ToBoolean(row["IsConvertible"]);
					decimal? units = null;
					decimal? conUnits = null;

					if (row["UnitsIssued"] != DBNull.Value)
						units = Convert.ToDecimal(row["UnitsIssued"]);

					if (row["ConvertibleUnitsIssued"] != DBNull.Value)
						conUnits = Convert.ToDecimal(row["ConvertibleUnitsIssued"]);

					if ((units != null) || (conUnits != null))
					{
						if (!isConvert)
							units = 0;

						if (totalOwnership > 0)
						{
							decimal? dis = (units / totalOwnership) * 100;
							decimal? per = (units / totalOwnership);
							if (dis > 0)
								row["OwnershipPercentageDisplay"] = String.Format("{0:P4}", per);
							else
								row["OwnershipPercentageDisplay"] = DBNull.Value;

							if (per > 0)
								row["OwnershipPercentage"] = per;
							else
								row["OwnershipPercentage"] = DBNull.Value;
						}
					}
					else
					{
						row["OwnershipPercentageDisplay"] = DBNull.Value;
						row["OwnershipPercentage"] = DBNull.Value;
					}
				}
			return dt;
		}

		[Transaction]
		public static string[] GetWarrantDefaultValues(int clientId, Guid securitySeriesGuid, int capTableVersionId)
		{
			string[] values = new string[] { "", "" };

			Dictionary<string, object> paramList = new Dictionary<string, object>();
			paramList.Add("@nClientID", clientId);
			paramList.Add("@gSecuritySeriesGuid", securitySeriesGuid);
			paramList.Add("@capTableVersionId", capTableVersionId);
			using (DataTable table = (new DataAccess()).ReturnRecordset("spGetSecuritySeriesEquityList", paramList))
			{
				if (table != null && table.Rows.Count > 0)
				{
					DataRow row = table.Rows[0];
					SecurityIssueTypes issueType = (SecurityIssueTypes)Convert.ToInt32(row["SecurityIssueTypeID"], CultureInfo.InvariantCulture);
					if (issueType == SecurityIssueTypes.Common || issueType == SecurityIssueTypes.CommonUnits)
					{
						values[0] = "Common Warrants";
						values[1] = ".01";
					}
					else
					{
						if (!row.IsNull("name"))
							values[0] = row["name"].ToString() + " Warrants";
						if (!row.IsNull("pricePerUnit"))
							values[1] = row["pricePerUnit"].ToString();
					}
				}
			} //using DataTable
			return values;
		} //GetWarrantDefaultValues

		[Transaction]
		public static int GetSecuritySeriesIDByName(int clientID, string name, int securityIssueTypeID)
		{
			DataAccess dt = new DataAccess();
			Dictionary<string, object> paramList = new Dictionary<string, object>();
			paramList.Add("@nClientID", clientID);
			paramList.Add("@sSecuritySeriesName", name);
			paramList.Add("@nSecurityIssueTypeID", securityIssueTypeID);
			return dt.ExecuteQuery("spGetSecuritySeriesIDByName", paramList, true);
		}

		[Transaction]
		public static int UpdateAuthorizedShares(int clientID, decimal totalAuthorizedShares)
		{
			DataAccess dt = new DataAccess();
			Dictionary<string, object> paramList = new Dictionary<string, object>();
			paramList.Add("@nClientID", clientID);
			paramList.Add("@dAuthorizedShares", totalAuthorizedShares);
			return dt.ExecuteQuery("spEditSecuritySeriesAuthorizedShares", paramList, true);
		}

		/// <summary>
		/// This returns the total amount issued against the Security Series.  The return
		/// value is used to set the minimum value for the outstanding shares text box
		/// in the security series wizard.
		/// </summary>
		/// <param name="clientId"></param>
		/// <param name="securitySeriesId"></param>
		/// <returns></returns>
		[Transaction]
		public static decimal GetTotalIssuedForSecuritySeries(int clientId, int securitySeriesId)
		{
			Dictionary<string, object> paramList = new Dictionary<string, object>();
			paramList.Add("@nClientID", clientId);
			paramList.Add("@nSecuritySeriesID", securitySeriesId);
			using (DataTable table = (new DataAccess()).ReturnRecordset("spGetSecuritySeriesTotalIssued", paramList))
			{
				if (table != null && table.Rows.Count > 0 && !table.Rows[0].IsNull("totalIssued"))
					return Convert.ToDecimal(table.Rows[0]["totalIssued"], CultureInfo.InvariantCulture);
				else
					return 0;
			} //using DataTable
		} //GetTotalIssuedForSecuritySeries

		/// <summary>
		/// 
		/// </summary>
		/// <param name="SecuritySeriesGUID"></param>
		/// <returns></returns>
		[Transaction]
		public static int GetSecuritySeriesId(Guid securitySeriesGUID)
		{
			Dictionary<string, object> paramList = new Dictionary<string, object>();
			paramList.Add("@gSecuritySeriesGUID", securitySeriesGUID);
			using (DataTable results = (new DataAccess()).ReturnRecordset("spGetSecuritySeriesFromUniqueIdentifier", paramList))
			{
				if (results != null && results.Rows.Count > 0 && !results.Rows[0].IsNull("securitySeriesId"))
					return (int)results.Rows[0]["securitySeriesId"];
				else
					return 0;
			}
		}

		[Transaction]
		public static string GetSecuritySeriesName(int clientId, string securitySeriesId, Guid securitySeriesGuid)
		{
			if (string.IsNullOrEmpty(securitySeriesId) && securitySeriesGuid.Equals(Guid.Empty))
				return string.Empty;

			Dictionary<string, object> paramList = new Dictionary<string, object>();
			paramList.Add("@nClientID", clientId);
			if (!string.IsNullOrEmpty(securitySeriesId))
				paramList.Add("@nSecuritySeriesID", securitySeriesId);
			else
				paramList.Add("@gSecuritySeriesGUID", securitySeriesGuid);
			using (DataTable table = (new DataAccess()).ReturnRecordset("spGetSecuritySeriesName", paramList))
			{
				if (table != null && table.Rows.Count > 0 && !table.Rows[0].IsNull("SecuritySeriesName"))
					return table.Rows[0]["SecuritySeriesName"].ToString();
				else
					return string.Empty;
			} //using DataTable
		} //GetSecuritySeriesName

		[Transaction]
		public static List<SecuritySeriesInformation> GetAllSecuritySeries(int clientID, int capTableVersionId)
		{
			List<SecuritySeriesInformation> lstSS = new List<SecuritySeriesInformation>();
			Dictionary<string, object> paramList = new Dictionary<string, object>();
			paramList.Add("@nParentClientID", clientID);
			paramList.Add("@capTableVersionId", capTableVersionId);
			DataTable dt = new DataAccess().ReturnRecordset("spGetSecuritySeriesByVC", paramList);
			foreach (DataRow dr in dt.Rows)
			{
				SecuritySeriesInformation ssi = new SecuritySeriesInformation();
				ssi.ClientID = Convert.ToInt32(dr["clientID"]);
				ssi.SeriesName = dr["name"].ToString();
                ssi.SecuritySeriesID = dr["securitySeriesID"].ToString(); //   Convert.ToInt32(dr["securitySeriesID"]);
				ssi.SecuritySeriesGUID = new Guid(dr["securitySeriesGUID"].ToString());
				ssi.IssueTypeID = (SecurityIssueTypes)Convert.ToInt32(dr["securityIssueTypeID"]);
				if (DataAccess.IsColumnAvailable(dr, "isCommon", true))
					ssi.IsCommon = (bool)dr["isCommon"];
				if (DataAccess.IsColumnAvailable(dr, "closedDate", true))
					ssi.ClosedDate = Convert.ToDateTime(dr["closedDate"]);

				lstSS.Add(ssi);
			}
			return lstSS;
		}

		#region AuditDetailMethods
		[Trace]
		private void AddPreferredAuditDetails(SecuritySeriesInformation originalSeries, AuditLog log)
		{
			try
			{
				bool? oldBoolean;
				decimal? oldDecimal;

				AuditLogDetail detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.CloseDate };
				detail.SetValues((originalSeries == null ? string.Empty : originalSeries.ClosedDate.ToShortDateString()), ClosedDate.ToShortDateString());
				log.AuditDetails.Add(detail);

				oldDecimal = null;
				if (originalSeries != null)
					oldDecimal = originalSeries.ParValue;
				detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.ParValue };
				detail.SetCurrencyValues(oldDecimal, ParValue);
				log.AuditDetails.Add(detail);

				oldDecimal = null;
				if (originalSeries != null)
					oldDecimal = originalSeries.PricePerUnit;
				detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.PricePerUnit };
				detail.SetCurrencyValues(oldDecimal, PricePerUnit);
				log.AuditDetails.Add(detail);

				detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.UnitsIssued };
				detail.SetValues((originalSeries == null ? null : originalSeries.UnitsIssued), UnitsIssued);
				log.AuditDetails.Add(detail);

				oldBoolean = null;
				if (originalSeries != null)
					oldBoolean = originalSeries.VotingRights;
				detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.VotingRights };
				detail.SetBooleanValues(oldBoolean, VotingRights);
				log.AuditDetails.Add(detail);

				if (VotingRights)
				{
					oldDecimal = null;
					if (originalSeries != null)
						oldDecimal = originalSeries.VotingMultiple;
					detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.VotingMultiple };
					detail.SetValues(oldDecimal, VotingMultiple);
					log.AuditDetails.Add(detail);
				}

				detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.Seniority };
				detail.SetValues((originalSeries != null ? originalSeries.Seniority.ToString() : string.Empty), Seniority.ToString());
				log.AuditDetails.Add(detail);

				oldBoolean = null;
				if (originalSeries != null)
					oldBoolean = originalSeries.DownRound;
				detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.DownRound, IsVisibleOnUI = false };
				detail.SetBooleanValues(oldBoolean, DownRound);
				log.AuditDetails.Add(detail);

				oldBoolean = null;
				if (originalSeries != null)
					oldBoolean = originalSeries.TrackMoneyOverTime;
				detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.TrackMoney };
				detail.SetBooleanValues(oldBoolean, TrackMoneyOverTime);
				log.AuditDetails.Add(detail);

				if (TrackMoneyOverTime)
				{
					detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.PreMoneyValuation };
					detail.SetCurrencyValues((originalSeries != null ? originalSeries.PreMoneyValuation : null), PreMoneyValuation);
					log.AuditDetails.Add(detail);

					detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.MoneyRaised };
					detail.SetCurrencyValues((originalSeries != null ? originalSeries.MoneyRaised : null), MoneyRaised);
					log.AuditDetails.Add(detail);
				}

				detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.AntiDilution, IsVisibleOnUI = false };
				detail.SetValues((originalSeries == null ? string.Empty : AntidilutionTypeID.ToString()), (IsAntiDilution ? AntidilutionTypeID.ToString() : "0"));
				log.AuditDetails.Add(detail);
			}
			catch (Exception ex)
			{
				CapWebHelper.SendExceptionEmail(ex);
			}
		} //AddPreferredAuditDetails

		[Trace]
		private void AddOptionPlanAuditDetails(SecuritySeriesInformation originalSeries, AuditLog log)
		{
			try
			{
				bool? oldBoolean = null;
				decimal? oldDecimal = null;

				AuditLogDetail detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.TargetSeriesId, IsVisibleOnUI = false };
				detail.SetValues((originalSeries == null ? string.Empty : originalSeries.OptionPlanTargetSeriesID.ToString()), OptionPlanTargetSeriesID.ToString());
				log.AuditDetails.Add(detail);

				string originalTargetName = string.Empty;
				string newTargetName = string.Empty;
				if (originalSeries != null && !string.IsNullOrEmpty(OptionPlanTargetSeriesID))
					originalTargetName = SecuritySeriesInformation.GetSecuritySeriesName(log.ClientId, originalSeries.OptionPlanTargetSeriesID, Guid.Empty);
				if (!string.IsNullOrEmpty(OptionPlanTargetSeriesID))
					newTargetName = SecuritySeriesInformation.GetSecuritySeriesName(log.ClientId, OptionPlanTargetSeriesID, Guid.Empty);

				detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.ConvertSeriesName };
				detail.SetValues(originalTargetName, newTargetName);
				log.AuditDetails.Add(detail);

				oldBoolean = null;
				if (originalSeries != null)
					oldBoolean = originalSeries.TrackAuthSharesOverTime;
				detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.OptionPlanTrackSharesOverTime };
				detail.SetBooleanValues(oldBoolean, TrackAuthSharesOverTime);
				log.AuditDetails.Add(detail);

				oldDecimal = null;
				if (originalSeries != null)
					oldDecimal = originalSeries.TotalOPAuthShares;
				detail = new AuditLogDetail() { DetailTypeMnemonic = (TrackAuthSharesOverTime ? AuditDetailTypes.OptionPlanCurrentTotalAuthorized : AuditDetailTypes.OptionPlanTotalAuthorized) };
				detail.SetValues(oldDecimal, TotalOPAuthShares);
				log.AuditDetails.Add(detail);

				detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.OptionPlanExpireTime };
				detail.SetValues((originalSeries == null ? string.Empty : GetOptionPlanExpireTime(originalSeries.OptionPlanExpireAsYears, originalSeries.OptionPlanExpireTime)),
											GetOptionPlanExpireTime(OptionPlanExpireAsYears, OptionPlanExpireTime));
				log.AuditDetails.Add(detail);

				detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.OptionPlanExpireYears };
				detail.SetValues((originalSeries == null ? string.Empty : (originalSeries.OptionPlanExpireAsYears ? "Years" : "Months")), (OptionPlanExpireAsYears ? "Years" : "Months"));
				log.AuditDetails.Add(detail);

				detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.OptionPlanTermDate };
				detail.SetValues((originalSeries == null ? string.Empty : originalSeries.OptionPlanTerminationDate.ToShortDateString()), OptionPlanTerminationDate.ToShortDateString());
				log.AuditDetails.Add(detail);

				oldBoolean = null;
				if (originalSeries != null)
					oldBoolean = originalSeries.OptionPlanExercisedAfter;
				detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.OptionPlanExercisedExpireDate };
				detail.SetBooleanValues(oldBoolean, OptionPlanExercisedAfter);
				log.AuditDetails.Add(detail);

				oldBoolean = null;
				if (originalSeries != null)
					oldBoolean = originalSeries.AllowExercisePriorVest;
				detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.OptionPlanExercisedVesting };
				detail.SetBooleanValues(oldBoolean, AllowExercisePriorVest);
				log.AuditDetails.Add(detail);

				oldBoolean = null;
				if (originalSeries != null)
					oldBoolean = originalSeries.OptionPlanAllowRestrict;
				detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.AllowRestricted, IsVisibleOnUI = false };
				detail.SetBooleanValues(oldBoolean, OptionPlanAllowRestrict);
				log.AuditDetails.Add(detail);

				oldBoolean = null;
				if (originalSeries != null)
					oldBoolean = originalSeries.OptionPlanCancelOutstanding;
				detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.AllowCancelExpired, IsVisibleOnUI = false };
				detail.SetBooleanValues(oldBoolean, OptionPlanCancelOutstanding);
				log.AuditDetails.Add(detail);

				detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.OptionPlanDaysVestAfterTerm };
				detail.SetValues((originalSeries == null ? string.Empty : originalSeries.OptionPlanDaysVest.ToString()), OptionPlanDaysVest.ToString());
				log.AuditDetails.Add(detail);

				oldBoolean = null;
				if (originalSeries != null)
					oldBoolean = originalSeries.OptionPlanIsCurrentPlan;
				detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.OptionPlanIsCurrent, IsVisibleOnUI = false };
				detail.SetBooleanValues(oldBoolean, OptionPlanIsCurrentPlan);
				log.AuditDetails.Add(detail);

				detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.OptionPlanGrantType };
				detail.SetValues((originalSeries == null || !originalSeries.OptionPlanGrantType.HasValue ? string.Empty : CapEnumHelper.ToDisplayText(originalSeries.OptionPlanGrantType.Value)),
								((!OptionPlanGrantType.HasValue ? string.Empty : CapEnumHelper.ToDisplayText(OptionPlanGrantType.Value))));
				log.AuditDetails.Add(detail);
			}
			catch (Exception ex)
			{
				CapWebHelper.SendExceptionEmail(ex);
			}
		} //AddOptionPlanAuditDetails

		[Trace]
		private string GetOptionPlanExpireTime(bool expireAsYears, short expireTime)
		{
			if (expireAsYears)
				return (expireTime / 12).ToString();
			else
				return expireTime.ToString();
		}

		[Trace]
		private void AddWarrantAuditDetails(SecuritySeriesInformation originalSeries, AuditLog log)
		{
			try
			{
				AuditLogDetail detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.TargetSeriesId, IsVisibleOnUI = false };
				detail.SetValues((originalSeries == null ? string.Empty : originalSeries.WarrantTargetSeriesID.ToString()), WarrantTargetSeriesID.ToString());
				log.AuditDetails.Add(detail);

				string originalTargetName = string.Empty;
				string newTargetName = string.Empty;
				if (originalSeries != null && !string.IsNullOrEmpty(originalSeries.WarrantTargetSeriesID))
					originalTargetName = SecuritySeriesInformation.GetSecuritySeriesName(log.ClientId, originalSeries.WarrantTargetSeriesID, Guid.Empty);
				if (string.IsNullOrEmpty(WarrantTargetSeriesID))
					newTargetName = SecuritySeriesInformation.GetSecuritySeriesName(log.ClientId, WarrantTargetSeriesID, Guid.Empty);

				detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.ConvertSeriesName };
				detail.SetValues(originalTargetName, newTargetName);
				log.AuditDetails.Add(detail);

				decimal? oldDecimal = null;
				if (originalSeries != null)
					oldDecimal = originalSeries.WarrantExPrice;
				detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.WarrantExercisePrice };
				detail.SetCurrencyValues(oldDecimal, WarrantExPrice);
				log.AuditDetails.Add(detail);

				detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.WarrantExerciseExpiration };
				detail.SetValues((originalSeries == null ? string.Empty : originalSeries.WarrantExMonth.ToString()), WarrantExMonth.ToString());
				log.AuditDetails.Add(detail);
			}
			catch (Exception ex)
			{
				CapWebHelper.SendExceptionEmail(ex);
			}
		} //AddWarrantAuditDetails

		[Trace]
		private void AddDebtAuditDetails(SecuritySeriesInformation originalSeries, AuditLog log, ScheduleList currentSchedules, ScheduleList originalSchedules)
		{
			try
			{
				bool? oldBoolean = null;
				decimal? oldDecimal = null;
				AuditLogDetail detail = null;

				if (IssueTypeID == SecurityIssueTypes.Debt)
				{
					oldBoolean = null;
					if (originalSeries != null)
						oldBoolean = originalSeries.IsDebtAmortized;
					detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.DebtIsAmortized };
					detail.SetBooleanValues(oldBoolean, IsDebtAmortized);
					log.AuditDetails.Add(detail);
				}

				if (!IsDebtAmortized)
				{
					detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.DebtPaymentType };
					detail.SetValues((originalSeries == null ? string.Empty : GetPaymentTypeDescription(originalSeries.DebtPaymentTypeID)), GetPaymentTypeDescription(DebtPaymentTypeID));
					log.AuditDetails.Add(detail);

					detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.DebtCalcType };
					detail.SetValues((originalSeries == null ? string.Empty : GetCalcTypeDescription(originalSeries.DebtCalcTypeID)), GetCalcTypeDescription(DebtCalcTypeID));
					log.AuditDetails.Add(detail);

					detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.DebtFrequency };
					detail.SetValues((originalSeries == null ? string.Empty : CapEnumHelper.GetFrequencyDescription(originalSeries.DebtFrequencyID)), CapEnumHelper.GetFrequencyDescription(DebtFrequencyID));
					log.AuditDetails.Add(detail);

					string oldValue = (originalSeries == null ? string.Empty : (originalSeries.DebtDayYears == DebtDaysYears.Y360 ? "360" : "365"));
					detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.DaysInYear };
					detail.SetValues(oldValue, (DebtDayYears == DebtDaysYears.Y360 ? "360" : "365"));
					log.AuditDetails.Add(detail);
				}

				if (IssueTypeID == SecurityIssueTypes.ConDebt)
				{
					detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.TargetSeriesId, IsVisibleOnUI = false };
					detail.SetValues((originalSeries == null ? null : originalSeries.DebtConvertSeriesID), DebtConvertSeriesID);
					log.AuditDetails.Add(detail);

					string originalTargetName = string.Empty;
					string newTargetName = string.Empty;
					if (originalSeries != null && originalSeries.DebtConvertSeriesID != null)
						originalTargetName = SecuritySeriesInformation.GetSecuritySeriesName(log.ClientId, originalSeries.DebtConvertSeriesID, Guid.Empty);
					if (DebtConvertSeriesID != null)
						newTargetName = SecuritySeriesInformation.GetSecuritySeriesName(log.ClientId, DebtConvertSeriesID, Guid.Empty);

					detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.ConvertSeriesName };
					detail.SetValues(originalTargetName, newTargetName);
					log.AuditDetails.Add(detail);

					detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.DebtConvertPricePerShare };
					detail.SetCurrencyValues((originalSeries == null ? null : originalSeries.DebtConvertPPS), DebtConvertPPS);
					log.AuditDetails.Add(detail);

					detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.DebtConvertAssumentInterest };
					detail.SetBooleanValues((originalSeries == null ? null : originalSeries.DebtConvertAssumeInterest), DebtConvertAssumeInterest);
					log.AuditDetails.Add(detail);
				}

				//TODO:  handle interest over time here
				Schedule originalSchedule = (originalSchedules == null ? null : originalSchedules.FindScheduleByScheduleType(ScheduleTypes.Debt));
				Schedule currentSchedule = (currentSchedules == null ? null : currentSchedules.FindScheduleByScheduleType(ScheduleTypes.Debt));
				ScheduleDefinition originalDef = (originalSchedule != null && originalSchedule.CurSchedule.Count > 0 ? originalSchedule.CurSchedule[0] : null);
				ScheduleDefinition currentDef = (currentSchedule != null && currentSchedule.CurSchedule.Count > 0 ? currentSchedule.CurSchedule[0] : null);

				if (originalSeries != null)
					oldDecimal = originalSeries.DebtPrincipal;
				detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.DebtPrincipal };
				detail.SetCurrencyValues(oldDecimal, DebtPrincipal);
				log.AuditDetails.Add(detail);

				bool? originalVariesOverTime = null;
				bool? currentVariesOverTime = null;
				decimal? originalDecimal = null;
				decimal? currentDecimal = null;

				if (originalSchedule != null)
					originalVariesOverTime = !originalSchedule.UsedWiz;
				if (currentSchedule != null)
					currentVariesOverTime = !currentSchedule.UsedWiz;

				// Interest varies over time
				if (IssueTypeID == SecurityIssueTypes.ConDebt || !IsDebtAmortized)
				{
					detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.DebtVariesOverTime };
					detail.SetBooleanValues(originalVariesOverTime, currentVariesOverTime);
					log.AuditDetails.Add(detail);
				}

				//Interest rate
				if (currentVariesOverTime.HasValue && !currentVariesOverTime.Value)
				{
					originalDecimal = null;
					if (originalDef != null)
						originalDecimal = originalDef.InputVar * 100;
					currentDecimal = null;
					if (currentDef != null)
						currentDecimal = currentDef.InputVar * 100;

					// Interest rate here (inputVar from schedule)
					detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.DebtInterestRate };
					detail.SetPercentValues(originalDecimal, currentDecimal, false, 4);
					log.AuditDetails.Add(detail);

					bool? originalDateBased = null;
					bool currentDateBased = currentSchedule.IsDateBased();
					if (originalVariesOverTime.HasValue && !originalVariesOverTime.Value)
						originalDateBased = originalSchedule.IsDateBased();

					string oldMethod = (!originalDateBased.HasValue ? string.Empty : (originalDateBased.Value ? "Date Based" : "Term Based"));
					detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.DebtTermDateBased };
					detail.SetValues(oldMethod, (currentDateBased ? "Date Based" : "Term Based"));
					log.AuditDetails.Add(detail);

					DateTime? originalDate = null;
					DateTime? currentDate = null;
					if (currentDateBased)
					{
						originalDate = null;
						currentDate = null;
						if (originalDateBased.HasValue && originalDateBased.Value && originalDef != null)
							originalDate = originalDef.StartDate;
						if (currentDef != null)
							currentDate = currentDef.StartDate;
						detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.DebtCommencementDate };
						detail.SetValues(originalDate, currentDate);
						log.AuditDetails.Add(detail);

						originalDate = null;
						currentDate = null;
						if (originalDateBased.HasValue && originalDateBased.Value && originalDef != null)
							originalDate = originalDef.EndDate;
						if (currentDef != null)
							currentDate = currentDef.EndDate;
						detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.DebtMaturityDate };
						detail.SetValues(originalDate, currentDate);
						log.AuditDetails.Add(detail);
					}
					else
					{
						originalDate = null;
						if (originalDateBased.HasValue && !originalDateBased.Value && originalSeries != null)
							originalDate = originalSeries.DebtDefaultCommencementDate;
						detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.DebtDefaultCommencementDate };
						detail.SetValues(originalDate, DebtDefaultCommencementDate);
						log.AuditDetails.Add(detail);

						string originalTerm = string.Empty;
						string currentTerm = string.Empty;

						if (originalDateBased.HasValue && !originalDateBased.Value)
							originalTerm = string.Format("{0} {1}", (originalDef.IsEnteredAsYears ? originalDef.TotalMonths / 12 : originalDef.TotalMonths), (originalDef.IsEnteredAsYears ? "Years" : "Months"));
						currentTerm = string.Format("{0} {1}", (currentDef.IsEnteredAsYears ? currentDef.TotalMonths / 12 : currentDef.TotalMonths), (currentDef.IsEnteredAsYears ? "Years" : "Months"));

						detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.DebtTerm };
						detail.SetValues(originalTerm, currentTerm);
						log.AuditDetails.Add(detail);
					}

					// Add the frequency when amortized
					if (IsDebtAmortized)
					{
						string originalFrequency = string.Empty;
						if (originalSeries != null && originalSeries.IsDebtAmortized)
							originalFrequency = CapEnumHelper.GetFrequencyDescription((byte)(originalSeries.DebtFrequencyID));
						detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.Frequency };
						detail.SetValues(originalFrequency, CapEnumHelper.GetFrequencyDescription((byte)(DebtFrequencyID)));
						log.AuditDetails.Add(detail);
					}

				}
				else if (currentVariesOverTime.HasValue && currentVariesOverTime.Value)
				{
					string oldSchedules = string.Empty;
					if (originalVariesOverTime.HasValue && originalVariesOverTime.Value)
						oldSchedules = CapWebHelper.BuildDelimitedList(BuildScheduleList(originalSchedules, ScheduleTypes.Debt));
					string newSchedules = CapWebHelper.BuildDelimitedList(BuildScheduleList(currentSchedules, ScheduleTypes.Debt));

					detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.DividendSchedule };
					detail.SetValues(oldSchedules, newSchedules);
					log.AuditDetails.Add(detail);
				}
			}
			catch (Exception ex)
			{
				CapWebHelper.SendExceptionEmail(ex);
			}
		} //AddDebtAuditDetails

		[Trace]
		private void AddCarveOutAuditDetails(SecuritySeriesInformation originalSeries, AuditLog log)
		{
			try
			{
				AuditLogDetail detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.CarveoutType, IsVisibleOnUI = false };
				detail.SetValues((originalSeries == null ? string.Empty : originalSeries.COType.ToString()), COType.ToString());
				log.AuditDetails.Add(detail);

				detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.CarveoutVariesType, IsVisibleOnUI = false };
				detail.SetValues((originalSeries == null ? string.Empty : originalSeries.COVType.ToString()), COVType.ToString());
				log.AuditDetails.Add(detail);

				detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.CarveoutFixed, IsVisibleOnUI = false };
				detail.SetCurrencyValues((originalSeries == null ? null : originalSeries.CarveOutFixed), CarveOutFixed);
				log.AuditDetails.Add(detail);

				string origBasedOn = string.Empty;
				string currentBasedOn = GetCarveoutTypeDescription(COType, COVType);

				if (originalSeries != null)
					origBasedOn = GetCarveoutTypeDescription(originalSeries.COType, originalSeries.COVType);

				detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.CarveoutBasedOn };
				detail.SetValues(origBasedOn, currentBasedOn);
				log.AuditDetails.Add(detail);

				detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.CarveoutDistribution };
				detail.SetValues(GetManagementCarveoutDistributionDetails(originalSeries), GetManagementCarveoutDistributionDetails(this));
				log.AuditDetails.Add(detail);

				// Schedule (Ranges) for those that are across values
				if (COType == CarveoutType.FixedAmountAcross || COType == CarveoutType.PercentEVDEAcross)
				{
					detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.CarveoutSchedules };
					detail.SetValues(BuildCarveoutScheduleString(originalSeries), BuildCarveoutScheduleString(this));
					log.AuditDetails.Add(detail);
				}

				// Allocations
				detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.CarveoutAllocations };
				detail.SetValues(BuildCarveoutAllocationString(originalSeries), BuildCarveoutAllocationString(this));
				log.AuditDetails.Add(detail);
			}
			catch (Exception ex)
			{
				CapWebHelper.SendExceptionEmail(ex);
			}
		} //AddCarveOutAuditDetails

		[Trace]
		private void AddCertificateAuditDetails(SecuritySeriesInformation originalSeries, AuditLog log)
		{
			try
			{
				bool? oldBoolean = null;

				if (originalSeries != null)
					oldBoolean = originalSeries.DisplayJurisdiction;
				AuditLogDetail detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.ShowJurisdiction, IsVisibleOnUI = false };
				detail.SetBooleanValues(oldBoolean, DisplayJurisdiction);
				log.AuditDetails.Add(detail);

				oldBoolean = null;
				if (originalSeries != null)
					oldBoolean = originalSeries.DisplayParValue;
				detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.ShowParValue, IsVisibleOnUI = false };
				detail.SetBooleanValues(oldBoolean, DisplayParValue);
				log.AuditDetails.Add(detail);

				detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.FrontLegend };
				detail.SetValues((originalSeries == null ? string.Empty : originalSeries.FrontLegend), FrontLegend);
				log.AuditDetails.Add(detail);

				detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.RearLegend };
				detail.SetValues((originalSeries == null ? string.Empty : originalSeries.RearLegend), RearLegend);
				log.AuditDetails.Add(detail);

				detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.Restrictions };
				detail.SetValues((originalSeries == null ? string.Empty : originalSeries.Restrictions), Restrictions);
				log.AuditDetails.Add(detail);
			}
			catch (Exception ex)
			{
				CapWebHelper.SendExceptionEmail(ex);
			}
		} //AddCertificateAuditDetails

		[Trace]
		private void AddDividendAuditDetails(SecuritySeriesInformation originalSeries, AuditLog log, ScheduleList originalSchedules, ScheduleList currentSchedules)
		{
			try
			{
				if (IssueTypeID == SecurityIssueTypes.PreferredStock || IssueTypeID == SecurityIssueTypes.PreferredUnits)
				{
					bool? oldIsDividend = null;
					if (originalSeries != null)
						oldIsDividend = originalSeries.IsDividend;

					AuditLogDetail detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.DividendHasDividends };
					detail.SetBooleanValues(oldIsDividend, IsDividend);
					log.AuditDetails.Add(detail);

					if (IsDividend)
					{
						detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.DividendPaymentType };
						detail.SetValues((!oldIsDividend.GetValueOrDefault(false) ? string.Empty : GetPaymentTypeDescription(originalSeries.DividendPaymentTypeID)),
							(!IsDividend ? string.Empty : GetPaymentTypeDescription(DividendPaymentTypeID)));
						log.AuditDetails.Add(detail);

						detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.DividendCalcType };
						detail.SetValues((!oldIsDividend.GetValueOrDefault(false) ? string.Empty : GetCalcTypeDescription(originalSeries.DividendCalcTypeID)),
							(!IsDividend ? string.Empty : GetCalcTypeDescription(DividendCalcTypeID)));
						log.AuditDetails.Add(detail);

						detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.DividendFrequency };
						detail.SetValues((!oldIsDividend.GetValueOrDefault(false) ? string.Empty : CapEnumHelper.GetFrequencyDescription(originalSeries.DividendFrequencyID)),
										((!IsDividend ? string.Empty : CapEnumHelper.GetFrequencyDescription(DividendFrequencyID))));
						log.AuditDetails.Add(detail);

						string oldValue = (!oldIsDividend.GetValueOrDefault(false) ? string.Empty : (originalSeries.DivDayYears == DebtDaysYears.Y360 ? "360" : "365"));
						detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.DaysInYear };
						detail.SetValues(oldValue, (DivDayYears == DebtDaysYears.Y360 ? "360" : "365"));
						log.AuditDetails.Add(detail);

						bool? oldBoolean = null;

						if (oldIsDividend.GetValueOrDefault(false))
							oldBoolean = originalSeries.IsDividendPaidOnRedemption;
						detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.DividendPaidOnRedemption };
						detail.SetBooleanValues(oldBoolean, IsDividendPaidOnRedemption);
						log.AuditDetails.Add(detail);

						if (IsConvertible)
						{
							oldBoolean = null;
							if (oldIsDividend.GetValueOrDefault(false))
								oldBoolean = originalSeries.IsDividendPaidOnLiquidation;
							detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.DividendPaidOnLiquidation };
							detail.SetBooleanValues(oldBoolean, IsDividendPaidOnLiquidation);
							log.AuditDetails.Add(detail);

							oldBoolean = null;
							if (oldIsDividend.GetValueOrDefault(false))
								oldBoolean = originalSeries.IsDividendPaidOnConvert;
							detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.DividendPaidOnConvert };
							detail.SetBooleanValues(oldBoolean, IsDividendPaidOnConvert);
							log.AuditDetails.Add(detail);
						}

						detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.DividendPaysType };
						detail.SetValues((!oldIsDividend.GetValueOrDefault(false) ? string.Empty : CapEnumHelper.ToDisplayText(originalSeries.DividendPaysInType)),
							(!IsDividend ? string.Empty : CapEnumHelper.ToDisplayText(DividendPaysInType)));
						log.AuditDetails.Add(detail);

						if (DividendPaysInType == DividendPaysInTypes.CommonStock)
						{
							detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.DividendPaysStockType };
							detail.SetValues((!oldIsDividend.GetValueOrDefault(false) || !originalSeries.DividendPaysInStockType.HasValue ? string.Empty : CapEnumHelper.ToDisplayText(originalSeries.DividendPaysInStockType.Value)),
											((!IsDividend || !DividendPaysInStockType.HasValue ? string.Empty : CapEnumHelper.ToDisplayText(DividendPaysInStockType.Value))));
							log.AuditDetails.Add(detail);

							if (DividendPaysInStockType.HasValue && DividendPaysInStockType.Value == DividendPaysInStockTypes.FixedValue)
							{
								detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.DividendFixedPaymentPrice };
								detail.SetCurrencyValues((!oldIsDividend.GetValueOrDefault(false) ? null : originalSeries.DividendFixedValuePaymentPrice),
									((!IsDividend ? null : DividendFixedValuePaymentPrice)));
								log.AuditDetails.Add(detail);
							}
						}

						bool? oldDividendOverTime = null;
						if (oldIsDividend.GetValueOrDefault(false) && originalSchedules != null)
							oldDividendOverTime = IsScheduleOverTime(originalSchedules, ScheduleTypes.Dividend);

						string notOverTimeMethod = "Dividend is {0} % and does not vary over time";
						string overTimeMethod = "Dividend varies over time";
						string oldMethod = string.Empty;
						string newMethod = overTimeMethod;
						decimal inputVar = 0;

						if (oldDividendOverTime.HasValue)
						{
							oldMethod = overTimeMethod;
							if (!oldDividendOverTime.Value)
							{
								inputVar = GetScheduleInputVar(originalSchedules, ScheduleTypes.Dividend);
								oldMethod = string.Format(notOverTimeMethod, (inputVar * 100).ToString("###.####"));
							}
						}

						if (!DividendOverTime)
						{
							inputVar = GetScheduleInputVar(currentSchedules, ScheduleTypes.Dividend);
							newMethod = string.Format(notOverTimeMethod, (inputVar * 100).ToString("###.####"));
						}

						detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.DividendMethod };
						detail.SetValues(oldMethod, newMethod);
						log.AuditDetails.Add(detail);

						if (DividendOverTime)
						{
							string oldSchedules = CapWebHelper.BuildDelimitedList(BuildScheduleList(originalSchedules, ScheduleTypes.Dividend));
							string newSchedules = CapWebHelper.BuildDelimitedList(BuildScheduleList(currentSchedules, ScheduleTypes.Dividend));

							detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.DividendSchedule };
							detail.SetValues(oldSchedules, newSchedules);
							log.AuditDetails.Add(detail);
						}
					}
				}
			}
			catch (Exception ex)
			{
				CapWebHelper.SendExceptionEmail(ex);
			}
		} //AddDividendAuditDetails

		[Trace]
		private void AddConvertibleAuditDetails(SecuritySeriesInformation originalSeries, AuditLog log)
		{
			try
			{
				if (IsConvertible)
				{
					decimal? oldDecimal = null;

					AuditLogDetail detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.TargetSeriesId, IsVisibleOnUI = false };
					detail.SetValues((originalSeries == null ? string.Empty : originalSeries.TargetSeriesID.ToString()), TargetSeriesID.ToString());
					log.AuditDetails.Add(detail);

					string originalTargetName = string.Empty;
					string newTargetName = string.Empty;
					if (originalSeries != null && !string.IsNullOrEmpty(originalSeries.TargetSeriesID))
						originalTargetName = SecuritySeriesInformation.GetSecuritySeriesName(log.ClientId, originalSeries.TargetSeriesID, Guid.Empty);
					if (!string.IsNullOrEmpty(TargetSeriesID))
						newTargetName = SecuritySeriesInformation.GetSecuritySeriesName(log.ClientId, TargetSeriesID, Guid.Empty);

					detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.ConvertSeriesName };
					detail.SetValues(originalTargetName, newTargetName);
					log.AuditDetails.Add(detail);

					if (originalSeries != null && originalSeries.IsConvertible)
						oldDecimal = originalSeries.ConversionPrice;
					detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.ConvertibleConversionPrice };
					detail.SetCurrencyValues(oldDecimal, ConversionPrice);
					log.AuditDetails.Add(detail);

					string oldValue = string.Empty;
					string newValue = (ConversionIssuePrice.HasValue ? ConversionIssuePrice.Value.ToString("C") : "Original Issue Price");
					if (originalSeries != null && originalSeries.IsConvertible)
						oldValue = (originalSeries.ConversionIssuePrice.HasValue ? originalSeries.ConversionIssuePrice.Value.ToString("C") : "Original Issue Price");

					detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.ConvertibleConversionIssuePrice };
					detail.SetValues(oldValue, newValue);
					log.AuditDetails.Add(detail);
				}
			}
			catch (Exception ex)
			{
				CapWebHelper.SendExceptionEmail(ex);
			}
		} //AddConvertibleAuditDetails

		private void AddRedemptionAuditDetails(SecuritySeriesInformation originalSeries, AuditLog log, ScheduleList originalSchedules, ScheduleList currentSchedules)
		{
			try
			{
				if (IssueTypeID == SecurityIssueTypes.PreferredStock || IssueTypeID == SecurityIssueTypes.PreferredUnits)
				{
					bool? oldIsRedemption = null;
					if (originalSeries != null)
						oldIsRedemption = originalSeries.IsRedemption;

					AuditLogDetail detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.RedemptionHasRights };
					detail.SetBooleanValues(oldIsRedemption, IsRedemption);
					log.AuditDetails.Add(detail);

					if (IsRedemption)
					{
						bool? oldBoolean = null;

						if (oldIsRedemption.GetValueOrDefault(false))
							oldBoolean = originalSeries.RedemptionVoluntary;
						detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.RedemptionVoluntary, IsVisibleOnUI = false };
						detail.SetBooleanValues(oldBoolean, RedemptionVoluntary);
						log.AuditDetails.Add(detail);

						decimal? oldDecimal = null;
						if (oldIsRedemption.GetValueOrDefault(false))
							oldDecimal = originalSeries.RedemptionPricePercent;
						detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.RedemptionPricePercent };
						detail.SetPercentValues(oldDecimal, RedemptionPricePercent, false);
						log.AuditDetails.Add(detail);

						string notOverTimeMethod = "Redemption % is 100% of shares and does not vary over time";
						string overTimeMethod = "Redemption % varies over time";

						Schedule oldSchedule = (originalSchedules == null ? null : originalSchedules.FindScheduleByScheduleType(ScheduleTypes.Redemption));

						string oldMethod = string.Empty;
						if (oldIsRedemption.GetValueOrDefault(true) && oldSchedule != null)
							oldMethod = (!oldSchedule.UsedWiz ? overTimeMethod : notOverTimeMethod);

						detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.RedemptionMethod };
						detail.SetValues(oldMethod, (RedemptionOverTime ? overTimeMethod : notOverTimeMethod));
						log.AuditDetails.Add(detail);

						if (RedemptionOverTime)
						{
							string oldSchedules = CapWebHelper.BuildDelimitedList(BuildScheduleList(originalSchedules, ScheduleTypes.Redemption));
							string newSchedules = CapWebHelper.BuildDelimitedList(BuildScheduleList(currentSchedules, ScheduleTypes.Redemption));

							detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.RedemptionSchedules };
							detail.SetValues(oldSchedules, newSchedules);
							log.AuditDetails.Add(detail);
						}
					}
				}
			}
			catch (Exception ex)
			{
				CapWebHelper.SendExceptionEmail(ex);
			}
		} //AddRedemptionAuditDetails

		[Trace]
		private void AddLiquidationPrefAuditDetails(SecuritySeriesInformation originalSeries, AuditLog log, ScheduleList originalSchedules, ScheduleList currentSchedules)
		{
			try
			{
				if ((IssueTypeID == SecurityIssueTypes.PreferredStock || IssueTypeID == SecurityIssueTypes.PreferredUnits) && IsConvertible)
				{
					bool? oldIsLiq = null;
					if (originalSeries != null)
						oldIsLiq = originalSeries.IsLiquidationPref;

					AuditLogDetail detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.LiquidationHasLiqPref };
					detail.SetBooleanValues(oldIsLiq, IsLiquidationPref);
					log.AuditDetails.Add(detail);

					if (IsLiquidationPref)
					{
						string notOverTime = "Preference is {0} % of original issue price and does not vary over time";
						string overTime = "Preference varies over time";
						string pricePerShare = "Preference price per share {0}";
						string oldMethod = string.Empty;
						string newMethod = string.Empty;
						Decimal inputVar = 0;

						if (oldIsLiq.GetValueOrDefault(false))
						{
							if (originalSeries.PreferencePrice.HasValue)
							{
								oldMethod = string.Format(pricePerShare, originalSeries.PreferencePrice.Value.ToString("C"));
							}
							else
							{
								if (IsScheduleOverTime(originalSchedules, ScheduleTypes.Preference))
								{
									oldMethod = overTime;
								}
								else
								{
									inputVar = GetScheduleInputVar(originalSchedules, ScheduleTypes.Preference);
									oldMethod = string.Format(notOverTime, (inputVar * 100).ToString("###.####"));
								}
							}
						}

						if (PreferencePrice.HasValue)
						{
							newMethod = string.Format(pricePerShare, PreferencePrice.Value.ToString("C"));
						}
						else
						{
							if (IsScheduleOverTime(currentSchedules, ScheduleTypes.Preference))
							{
								newMethod = overTime;
							}
							else
							{
								inputVar = GetScheduleInputVar(currentSchedules, ScheduleTypes.Preference);
								newMethod = string.Format(notOverTime, (inputVar * 100).ToString("###.####"));
							}
						}

						detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.LiquidationPrefMethod };
						detail.SetValues(oldMethod, newMethod);
						log.AuditDetails.Add(detail);

						if (PreferenceOverTime)
						{
							string oldSchedules = CapWebHelper.BuildDelimitedList(BuildScheduleList(originalSchedules, ScheduleTypes.Preference));
							string newSchedules = CapWebHelper.BuildDelimitedList(BuildScheduleList(currentSchedules, ScheduleTypes.Preference));

							detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.LiquidationPrefSchedule };
							detail.SetValues(oldSchedules, newSchedules);
							log.AuditDetails.Add(detail);
						}
					}
				}
			}
			catch (Exception ex)
			{
				CapWebHelper.SendExceptionEmail(ex);
			}
		} //AddLiquidationPrefAuditDetails

		[Trace]
		private void AddCallProvisionAuditDetails(SecuritySeriesInformation originalSeries, AuditLog log)
		{
			try
			{
				if ((originalSeries != null && originalSeries.IsCallProvision) || IsCallProvision)
				{
					bool? oldBoolean = null;

					if (originalSeries != null)
						oldBoolean = originalSeries.CallProvisionVoluntary;
					AuditLogDetail detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.CallProvisionVoluntary };
					detail.SetBooleanValues(oldBoolean, CallProvisionVoluntary);
					log.AuditDetails.Add(detail);

					decimal? oldDecimal = null;
					if (originalSeries != null)
						oldDecimal = originalSeries.CallProvisionPrice;
					detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.CallProvisionPrice };
					detail.SetCurrencyValues(oldDecimal, CallProvisionPrice);
					log.AuditDetails.Add(detail);
				}
			}
			catch (Exception ex)
			{
				CapWebHelper.SendExceptionEmail(ex);
			}
		} //AddCallProvisionAuditDetails

		[Trace]
		private void AddSARSAuditDetails(SecuritySeriesInformation originalSeries, AuditLog log)
		{
			try
			{
				decimal? oldDecimal = null;

				if (originalSeries != null)
					oldDecimal = originalSeries.SARsMaxRightsIssuable;
				AuditLogDetail detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.SarsMaxIssuable };
				detail.SetValues(oldDecimal, SARsMaxRightsIssuable);
				log.AuditDetails.Add(detail);

				detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.SarsInceptionDate };
				detail.SetValues((originalSeries == null ? string.Empty : originalSeries.SARsInceptionDate.ToShortDateString()), SARsInceptionDate.ToShortDateString());
				log.AuditDetails.Add(detail);

				detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.SarsTerminationDate };
				detail.SetValues((originalSeries == null ? string.Empty : originalSeries.SARsTerminationDate.ToShortDateString()), SARsTerminationDate.ToShortDateString());
				log.AuditDetails.Add(detail);

				detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.SarsExpireTime };
				detail.SetValues((originalSeries == null ? string.Empty : originalSeries.SARsExpireTime.ToString()), SARsExpireTime.ToString());
				log.AuditDetails.Add(detail);

				detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.SarsExpireType };
				detail.SetValues((originalSeries == null ? string.Empty : originalSeries.SARsExpireType.ToString()), SARsExpireType.ToString());
				log.AuditDetails.Add(detail);

				detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.SarsExerciseType };
				detail.SetValues((originalSeries == null ? string.Empty : originalSeries.SARsExerciseType.ToString()), SARsExerciseType.ToString());
				log.AuditDetails.Add(detail);
			}
			catch (Exception ex)
			{
				CapWebHelper.SendExceptionEmail(ex);
			}
		} //AddSARSAuditDetails

		[Trace]
		private void AddVestingDetails(SecuritySeriesInformation originalSeries, AuditLog log, ScheduleList currentSchedules, ScheduleList originalSchedules)
		{
			try
			{
				// The following issue types do not have vesting and can be excluded
				if (IssueTypeID == SecurityIssueTypes.CarveOut || IssueTypeID == SecurityIssueTypes.ConDebt || IssueTypeID == SecurityIssueTypes.Debt ||
					IssueTypeID == SecurityIssueTypes.PreferredStock || IssueTypeID == SecurityIssueTypes.PreferredUnits)
				{
					return;
				}

				bool newVestsOverTime = false;
				bool? oldVests = null;
				ScheduleTypes scheduleType = ScheduleList.GetScheduleType(IssueTypeID);
				Schedule s = null;

				if (originalSeries != null && originalSchedules != null)
				{
					if (originalSeries.IssueTypeID == SecurityIssueTypes.OptionPlan)
						oldVests = true;
					else
					{
						s = originalSchedules.FindScheduleByScheduleType(scheduleType);
						oldVests = (s != null);
					}
				}

				if (currentSchedules != null)
				{
					s = currentSchedules.FindScheduleByScheduleType(scheduleType);
					newVestsOverTime = (VestsOverTime || s != null);
				}

				AuditLogDetail detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.VestsOverTime };
				detail.SetBooleanValues(oldVests, newVestsOverTime);
				log.AuditDetails.Add(detail);

				if (newVestsOverTime)
				{
					bool? oldBoolean = null;

					detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.VestsOnChange };
					oldBoolean = null;
					if (oldVests.GetValueOrDefault(false))
						oldBoolean = originalSeries.VestsUponControlChange;
					detail.SetBooleanValues(oldBoolean, VestsUponControlChange);
					log.AuditDetails.Add(detail);

					oldBoolean = null;
					if (originalSeries != null && originalSeries.VestsUponControlChange)
						oldBoolean = originalSeries.VestAccelerationVaries;
					detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.VestAccelerationVaries };
					detail.SetBooleanValues(oldBoolean, VestAccelerationVaries);
					log.AuditDetails.Add(detail);

					detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.VestingAccelPercent };
					detail.SetPercentValues((originalSeries == null || !originalSeries.VestsUponControlChange ? null : originalSeries.VestAccelerationPercent),
											VestAccelerationPercent, true, 4);
					log.AuditDetails.Add(detail);

					string newSchedules = CapWebHelper.BuildDelimitedList(BuildScheduleList(currentSchedules, scheduleType));
					string oldSchedules = CapWebHelper.BuildDelimitedList(BuildScheduleList(originalSchedules, scheduleType));
					detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.VestingSchedules };
					detail.SetValues(oldSchedules, newSchedules);
					log.AuditDetails.Add(detail);
				}
			}
			catch (Exception ex)
			{
				CapWebHelper.SendExceptionEmail(ex);
			}
		} //AddVestingDetails

		[Trace]
		private void AddParticipationDetails(SecuritySeriesInformation originalSeries, AuditLog log)
		{
			try
			{
				if ((IssueTypeID == SecurityIssueTypes.PreferredStock || IssueTypeID == SecurityIssueTypes.PreferredUnits) && IsConvertible)
				{

					bool? oldBoolean = null;
					if (originalSeries != null && originalSeries.IsConvertible)
						oldBoolean = originalSeries.IsParticipating;
					AuditLogDetail detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.IsParticipating };
					detail.SetBooleanValues(oldBoolean, IsParticipating);
					log.AuditDetails.Add(detail);

					if (IsParticipating)
					{
						bool hasParticipationCap = (FixedCap.HasValue || PercentCap.HasValue);
						oldBoolean = null;
						if (originalSeries != null && originalSeries.IsParticipating && originalSeries.IsConvertible)
							oldBoolean = (originalSeries.FixedCap.HasValue || originalSeries.PercentCap.HasValue);

						detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.IsParticipationCap };
						detail.SetBooleanValues(oldBoolean, hasParticipationCap);
						log.AuditDetails.Add(detail);

						if (hasParticipationCap)
						{
							string fixedCapMethod = "Fixed Price Per Share {0}";
							string percentCapMethod = "Percentage of Original Issue Price {0} %";
							string newMethod = string.Empty;
							string oldMethod = string.Empty;

							if (originalSeries != null && oldBoolean.GetValueOrDefault(false))
							{
								if (originalSeries.FixedCap.HasValue)
									oldMethod = string.Format(fixedCapMethod, originalSeries.FixedCap.Value.ToString("C"));
								else if (originalSeries.PercentCap.HasValue)
									oldMethod = string.Format(percentCapMethod, (originalSeries.PercentCap.Value * 100).ToString("###.####"));
							}

							if (FixedCap.HasValue)
								newMethod = string.Format(fixedCapMethod, FixedCap.Value.ToString("C"));
							else if (PercentCap.HasValue)
								newMethod = string.Format(percentCapMethod, (PercentCap.Value * 100).ToString("###.####"));

							detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.ParticipationCapMethod };
							detail.SetValues(oldMethod, newMethod);
							log.AuditDetails.Add(detail);
						}

						if (IsDividend)
						{
							detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.IncludeDivCap };
							detail.SetBooleanValues((originalSeries != null && originalSeries.IsDividend && originalSeries.IsParticipating ? originalSeries.IncludeDivCap : null), IncludeDivCap);
							log.AuditDetails.Add(detail);
						}

					}
				}
			}
			catch (Exception ex)
			{
				CapWebHelper.SendExceptionEmail(ex);
			}
		} //AddParticipationDetails

		[Trace]
		private static List<string> BuildScheduleList(ScheduleList list, ScheduleTypes scheduleType)
		{
			List<string> stringList = new List<string>();
			if (list != null)
			{
				foreach (Schedule sched in list.Schedules)
				{
					if (!sched.MarkForDelete && sched.ScheduleTypeID == scheduleType && !stringList.Contains(sched.ScheduleName))
						stringList.Add(sched.ScheduleName);
				} //foreach Schedule
			}
			stringList.Sort();
			return stringList;
		} //BuildScheduleList

		[Trace]
		private static decimal GetScheduleInputVar(ScheduleList list, ScheduleTypes scheduleType)
		{
			decimal inputVar = 0;

			if (list != null)
			{
				Schedule sched = list.FindScheduleByScheduleType(scheduleType);
				if (sched != null && sched.CurSchedule.Count > 0)
					inputVar = sched.CurSchedule[0].InputVar;
			}
			return inputVar;
		} //GetScheduleInputVar

		[Trace]
		private static bool IsScheduleOverTime(ScheduleList list, ScheduleTypes scheduleType)
		{
			bool overTime = false;

			if (list != null)
			{
				Schedule sched = list.FindScheduleByScheduleType(scheduleType);
				if (sched != null)
					overTime = !sched.UsedWiz;
			}
			return overTime;
		} //IsScheduleOverTime

		[Transaction]
		public static string BuildCarveoutScheduleString(SecuritySeriesInformation series)
		{
			StringBuilder ranges = new StringBuilder();
			string format = "Start {0} End {1} Fixed {2}; ";
			if (series != null && series.CarveOutRanges != null && series.CarveOutRanges.Count > 0)
			{
				string endValue = string.Empty;
				string fixedAmount = string.Empty;
				foreach (CarveoutRange range in series.CarveOutRanges)
				{
					endValue = (range.EndV.HasValue ? range.EndV.Value.ToString("C") : "Thereafter");
					fixedAmount = (series.COType == CarveoutType.FixedAmountAcross ? range.COValue.ToString("C") : (range.COValue * 100).ToString("###.#####") + " %");
					ranges.AppendFormat(format, range.StartV.ToString("C"), endValue, fixedAmount);
				} //foreach CarveoutRange
			}
			return ranges.ToString().TrimEnd(new char[] { ';', ' ' });
		} //BuildCarveoutScheduleString

		[Transaction]
		public static string BuildCarveoutAllocationString(SecuritySeriesInformation series)
		{
			StringBuilder allocations = new StringBuilder();
			string format = "{0} {1}%; ";
			if (series != null && series.CarveOutAlloc != null && series.CarveOutAlloc.Count > 0)
			{
				List<CarveOutAllocation> sorted = series.CarveOutAlloc.OrderBy(c => c.InvestorName).ToList();
				foreach (CarveOutAllocation alloc in sorted)
					allocations.AppendFormat(format, alloc.InvestorName, alloc.Allocation.ToString("###.######"));
			}
			return allocations.ToString().TrimEnd(new char[] { ';', ' ' });
		} //BuildCarveoutAllocationString

		#endregion //AuditDetailMethods
	}
}
