using EM.BusinessLogic.CapControls.Common.AnalyticsCalc;
using EM.BusinessLogic.CapControls.ClientData;
using System;
using System.Collections.Generic;
using System.Linq;
using EM.BusinessLogic.CapControls.Enum;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.CapControls.DataProcedures
{
	public class SeriesProcData : DataProceduresBase
	{
		public SeriesProcData(int clientId, int capTableVersionId) : this(clientId, null, capTableVersionId) { }
		public SeriesProcData(int clientId, AllClientData data, int capTableVersionId) : base(clientId, data, capTableVersionId) { }

		[Transaction]
		public List<SeriesDetail> spGetSeries(string securitySeriesId = null, Guid? securitySeriesGuid = null)
		{

			ClientData.PullData(ProcedureNames.spGetSeries);

			var siDict = ClientData.v_cc_series_issueData.Select(si => si.SecuritySeriesID).Distinct().ToDictionary(k => k);

			var data = ClientData.v_cc_security_series_with_proposedData.Where(ss =>
					(securitySeriesId == null || ss.SecuritySeriesID == securitySeriesId) /*&&
					(securitySeriesGuid == null || ss.SecuritySeriesGUID == securitySeriesGuid.Value)*/)
				.LeftJoin(
					ClientData.v_cc_ClientOutcomeScenarioOverrideData,
					ss => ss.SecuritySeriesID,
					coss => coss.OvrSecuritySeriesID,
					(ss, coss) => new { ss, coss })
				.LeftJoin(
					ClientData.v_cc_preferred_with_proposedData,
					j => j.ss.SecuritySeriesID,
					p => p.SecuritySeriesID,
					(j, p) => new { j.ss, j.coss, p })
				.LeftJoin(
					ClientData.v_cc_ConvertibleWithProposedData,
					j => j.ss.SecuritySeriesID,
					conv => conv.SecuritySeriesID,
					(j, conv) => new { j.ss, j.coss, j.p, conv })
				.LeftJoin(
					ClientData.v_cc_RedemptionWithProposedData,
					j => j.ss.SecuritySeriesID,
					red => red.SecuritySeriesID,
					(j, red) => new { j.ss, j.coss, j.p, j.conv, red })
				.Select(j =>
				{
					var vavagl = ClientData.v_cc_series_issueData
						.Any(si => si.SecuritySeriesID == j.ss.SecuritySeriesID && si.VestAccelerationPercent.HasValue);
					var isIssued = (
						(!j.ss.Override && siDict.ContainsKey(j.ss.SecuritySeriesID)) ||
						(j.ss.Override && j.coss != null && siDict.ContainsKey(j.coss.OrgSecuritySeriesID))
						);

					return new SeriesDetail()
					{
						SecuritySeriesID = j.ss.SecuritySeriesID,
						//SecuritySeriesGUID = j.ss.SecuritySeriesGUID,
						Name = j.ss.Name,
						UnitsAuthorized = j.ss.UnitsAuthorized,
						SecurityIssueTypeID = j.ss.SecurityIssueTypeID,
						IsCommon = j.ss.IsCommon,
						VestsUponControlChange = j.ss.VestsUponControlChange,
						Proposed = j.ss.Proposed,
						Override = j.ss.Override,
						PoUnitsIssued = j.ss.PoUnitsIssued,
						PoExercisePrice = j.ss.PoExercisePrice,
						PoExerciseStartDate = j.ss.PoExerciseStartDate,
						PoOWScheduleID = j.ss.PoOWScheduleID,
						Existing = j.ss.Existing,
						PoDebtIssued = j.ss.PoDebtIssued,
						PoDebtConverted = j.ss.PoDebtConverted,
						VestAccelerationVaries = j.ss.VestAccelerationVaries,
						VestAccelerationPercent = j.ss.VestAccelerationPercent,
						VestAccelerationValuesAtGrantLevel = vavagl,
						IsIssued = isIssued,
						IsSeriesConvertible = !(j.conv == null && j.p != null),
						IsSeriesRedeemable = !(j.red == null && j.p != null),
						SeriesSummaryUnits = j.ss.SeriesSummaryUnits,
						SeriesSummaryOriginalUnits = j.ss.SeriesSummaryOriginalUnits
					};
				})
				.ToList();
			return data;
		}

		[Transaction]
		public List<SeriesDebtInfo> spGetSeriesDebt(string securitySeriesId = null)
		{

			ClientData.PullData(ProcedureNames.spGetSeriesDebt);

			//	Determine what type of schedule a Debt series has (term or date based)
			var debtScheduleType = ClientData.v_cc_DebtWithProposedData
				.Join(
					ClientData.v_cc_SecuritySeriesScheduleWithProposedData,
					d => d.SecuritySeriesID,
					sss => sss.SecuritySeriesID,
					(d, sss) => new
					{
						d.SecuritySeriesID,
						IsScheduleDateBased = ClientData.v_cc_ScheduleDefinitionData
							.Any(sd => sd.ScheduleID == sss.ScheduleID && sd.StartDate.HasValue)
					});

			var data = ClientData.v_cc_DebtWithProposedData
				.Where(d => securitySeriesId == null || d.SecuritySeriesID == securitySeriesId)
				.Join(
					ClientData.v_cc_security_series_with_proposedData,
					d => d.SecuritySeriesID,
					ss => ss.SecuritySeriesID,
					(d, ss) => new { d, ss })
				.Join(
					debtScheduleType,
					j => j.d.SecuritySeriesID,
					dst => dst.SecuritySeriesID,
					(j, dst) => new SeriesDebtInfo()
					{
						SecuritySeriesID = j.d.SecuritySeriesID,
						PaymentTypeID = j.d.PaymentTypeID,
						CalcTypeID = j.d.IsAmortized ? 0 : j.d.CalcTypeID,
						Principal = j.d.Principal,
						FrequencyID = j.d.FrequencyID,
						IsAmortized = j.d.IsAmortized,
						DebtName = j.ss.Name,
						ConvertPPS = j.d.ConvertPPS,
						ConvertSeriesID = j.d.ConvertSeriesID,
						ConvertDiscount = j.d.ConvertDiscount,
						ConvertInterestCT = j.d.ConvertInterestCT,
						IsConvertible = 1,
						SecurityIssueTypeID = (SecurityIssueTypes)j.ss.SecurityIssueTypeID,
						DebtIntoCommon = ClientData.v_cc_security_series_with_proposedData
							.Any(ss => ss.SecuritySeriesID == j.d.ConvertSeriesID && ss.IsCommon),
						DefaultCommencementDate = j.d.DefaultCommencementDate,
						IsScheduleDateBased = dst.IsScheduleDateBased,
						DaysInYear = j.d.DaysInYear
					})
				.ToList();
			return data;
		}

		[Transaction]
		public List<SeriesCarveOutAllocation> spGetSeriesCarveOutAllocation(string securitySeriesId = null)
		{
			ClientData.PullData(ProcedureNames.spGetSeriesCarveOutAllocation);

			//var calcProcs = new AnalyticsCalculation.CalcProcedures(ClientId, ClientData, CapTableVersionId);
			var calcProcs = new AnalyticsCalculation.CalcProcedures(ClientId, ClientData, CapTableVersionId);
			var data = ClientData.v_cc_CarveOutAllocationWithProposedData
				.Where(co => securitySeriesId == null || co.SecuritySeriesID == securitySeriesId)
				.Join(
					ClientData.v_cc_client_affiliateData,
					co => co.AffiliateID,
					ca => ca.AffiliateID,
					(co, ca) => new { co, ca })
				.LeftJoin(
					ClientData.v_cc_employeeData,
					j => j.co.AffiliateID,
					e => e.AffiliateID,
					(j, e) => new SeriesCarveOutAllocation()
					{
						SecuritySeriesID = j.co.SecuritySeriesID,
						AllocationID = j.co.AllocationID,
						AffiliateID = j.co.AffiliateID,
						Allocation = j.co.Allocation,
						InvestorName = calcProcs.fnGetFullName(j.ca.EntityName, j.ca.FirstName, j.ca.MiddleName, j.ca.LastName, j.ca.Suffix),
						EmployeeTitle = e != null ? e.Title : null,
						AffiliateGUID = j.ca.AffiliateGUID
					})
				.OrderBy(j => j.SecuritySeriesID).ThenBy(j => j.AllocationID)
				.ToList();

			return data;
		}
	}

	public class SeriesDetail
	{
		public string SecuritySeriesID { get; set; }   // 0
		public Guid SecuritySeriesGUID { get; set; }    // 1
		public string Name { get; set; }    // 2
		public decimal? UnitsAuthorized { get; set; }   // 3
		public byte SecurityIssueTypeID { get; set; }   // 4
		public bool IsCommon { get; set; }  // 5
		public bool VestsUponControlChange { get; set; }    // 6
		public bool Proposed { get; set; }  // 7
		public bool Override { get; set; }  // 8
		public decimal? PoUnitsIssued { get; set; } // 9
		public decimal? PoExercisePrice { get; set; }   // 10
		public DateTime? PoExerciseStartDate { get; set; }  // 11
		public string PoOWScheduleID { get; set; }    // 12
		public bool Existing { get; set; }  // 13
		public decimal? PoDebtIssued { get; set; }  // 14
		public decimal? PoDebtConverted { get; set; }   // 15
		public bool VestAccelerationVaries { get; set; }    // 16
		public decimal? VestAccelerationPercent { get; set; }   // 17
		public bool? VestAccelerationValuesAtGrantLevel { get; set; }   // 18
		public bool? IsIssued { get; set; } // 19
		public bool IsSeriesConvertible { get; set; }   // 20
		public bool IsSeriesRedeemable { get; set; }    // 21
		public decimal? SeriesSummaryUnits { get; set; }    // 22
		public decimal? SeriesSummaryOriginalUnits { get; set; }    // 23

		[Transaction]
		public override string ToString()
		{
			//	Create decimal formats
			string d12 = Utility.DecimalFormat(12);

			//	0-based "id's" of properties that will need decimal format
			var d12List = new int[] { 3, 9, 10, 14, 15, 17, 22, 23 }.Select(id => new SpecialFormat(id, d12));

			//	Concatenate the format list
			var formatList = d12List.ToArray();

			//	Build format string
			string format = Utility.BuildFormatString(24, formatList);
			return string.Format(format,
				SecuritySeriesID, SecuritySeriesGUID, Name, UnitsAuthorized, SecurityIssueTypeID, IsCommon,
				VestsUponControlChange, Proposed, Override, PoUnitsIssued, PoExercisePrice, PoExerciseStartDate,
				PoOWScheduleID, Existing, PoDebtIssued, PoDebtConverted, VestAccelerationVaries, VestAccelerationPercent,
				VestAccelerationValuesAtGrantLevel, IsIssued, IsSeriesConvertible ? 1 : 0, IsSeriesRedeemable ? 1 : 0,
				SeriesSummaryUnits, SeriesSummaryOriginalUnits);
		}
	}
	public class SeriesDebtInfo
	{
		public string SecuritySeriesID { get; set; }   // 0
		public byte PaymentTypeID { get; set; } // 1
		public int CalcTypeID { get; set; } // 2
		public decimal Principal { get; set; }  // 3
		public byte? FrequencyID { get; set; }  // 4
		public bool IsAmortized { get; set; }   // 5
		public string DebtName { get; set; }    // 6
		public decimal? ConvertPPS { get; set; }    // 7
		public string ConvertSeriesID { get; set; }   // 8
		public decimal? ConvertDiscount { get; set; }   // 9
		public bool? ConvertInterestCT { get; set; }    // 10
		public int IsConvertible { get; set; }  // 11
		public SecurityIssueTypes SecurityIssueTypeID { get; set; } // 12
		public bool? DebtIntoCommon { get; set; }   // 13
		public DateTime DefaultCommencementDate { get; set; }   // 14
		public bool? IsScheduleDateBased { get; set; }  // 15
		public byte DaysInYear { get; set; }    // 16

		[Transaction]
		public override string ToString()
		{
			//	Create decimal formats
			string d12 = Utility.DecimalFormat(12);

			//	0-based "id's" of properties that will need decimal format
			var d12List = new int[] { 3, 7, 9 }.Select(id => new SpecialFormat(id, d12));

			//	Concatenate the format list
			var formatList = d12List.ToArray();

			//	Build format string
			string format = Utility.BuildFormatString(17, formatList);
			return string.Format(format,
				SecuritySeriesID, PaymentTypeID, CalcTypeID, Principal, FrequencyID, IsAmortized, DebtName,
				ConvertPPS, ConvertSeriesID, ConvertDiscount, ConvertInterestCT, IsConvertible,
				(byte)SecurityIssueTypeID, DebtIntoCommon, DefaultCommencementDate, IsScheduleDateBased, DaysInYear);
		}
	}
	public class SeriesCarveOutAllocation
	{
		public string SecuritySeriesID { get; set; }   // 0
		public int AllocationID { get; set; }   // 1
		public int AffiliateID { get; set; }    // 2
		public decimal Allocation { get; set; } // 3
		public string InvestorName { get; set; }    // 4
		public string EmployeeTitle { get; set; }   // 5
		public Guid AffiliateGUID { get; set; } // 6

		[Transaction]
		public override string ToString()
		{
			//	Create decimal formats
			string d12 = Utility.DecimalFormat(12);

			//	0-based "id's" of properties that will need decimal format
			var d12List = new int[] { 3 }.Select(id => new SpecialFormat(id, d12));

			//	Concatenate the format list
			var formatList = d12List.ToArray();

			//	Build format string
			string format = Utility.BuildFormatString(7, formatList);
			return string.Format(format,
				SecuritySeriesID, AllocationID, AffiliateID, Allocation, InvestorName, EmployeeTitle, AffiliateGUID);
		}
	}
}