using EM.BusinessLogic.CapControls.Common.AnalyticsCalc;
using EM.BusinessLogic.CapControls.ClientData;
using System;
using System.Collections.Generic;
using System.Linq;
using EM.BusinessLogic.CapControls.Enum;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.CapControls.DataProcedures
{
	public class ScheduleProcData : DataProceduresBase
	{
		public ScheduleProcData(int clientId, int capTableVersionId) : this(clientId, null, capTableVersionId) { }
		public ScheduleProcData(int clientId, AllClientData clientData, int capTableVersionId) : base(clientId, clientData, capTableVersionId) { }

		[Transaction]
		public List<ScheduleInfo> spGetSchedule(string securitySeriesId = null)
		{
			ClientData.PullData(ProcedureNames.spGetSchedule);

			var data = ClientData.v_cc_ScheduleData
				.Where(s => s.IsPublic)
				.Join(
					ClientData.v_cc_SecuritySeriesScheduleWithProposedData
						.Where(sss => securitySeriesId == null || sss.SecuritySeriesID == securitySeriesId),
					s => s.ScheduleID,
					sss => sss.ScheduleID,
					(s, sss) => new ScheduleInfo()
					{
						ScheduleID = s.ScheduleID,
						ScheduleTypeID = s.ScheduleTypeID,
						ScheduleDesc = s.ScheduleDesc,
						IsPublic = s.IsPublic,
						UsedScheduleWizard = s.UsedScheduleWizard,
						IsAssigned =
							ClientData.v_cc_SeriesIssueScheduleData
								.Join(
									ClientData.v_cc_series_issueData,
									sis => sis.IssueID,
									ss => ss.IssueID,
									(sis, ss) => new { ss.SecuritySeriesID, sis.ScheduleID })
								.Any(sq => sq.SecuritySeriesID == sss.SecuritySeriesID && sq.ScheduleID == sss.ScheduleID),

						IsAssignedGrants = false //ClientData.OptionProposalGrantData.Any(opg => opg.ScheduleID == s.ScheduleID) TODO: Commenting this since there was no data for QA_ARRT7.  need to check if this is needed
					})
				.ToList();
			return data;
		}

		[Transaction]
		public List<ScheduleDetail> spGetScheduleDetail(string scheduleId = null, Guid? scheduleGuid = null)
		{
			ClientData.PullData(ProcedureNames.spGetScheduleDetail);

			var data = ClientData.v_cc_ScheduleData
				.Where(s => (scheduleId == null || s.ScheduleID == scheduleId) && (scheduleGuid == null || s.ScheduleGUID == scheduleGuid))
				.Join(
					ClientData.v_cc_securitySeriesScheduleData,
					s => s.ScheduleID,
					sss => sss.ScheduleID,
					(s, sss) => new ScheduleDetail()
					{
						ScheduleID = s.ScheduleID,
						ScheduleGUID = s.ScheduleGUID,
						ScheduleTypeID = s.ScheduleTypeID,
						ScheduleDesc = s.ScheduleDesc,
						IsPublic = s.IsPublic,
						UsedScheduleWizard = s.UsedScheduleWizard,
						IsAssigned = ClientData.v_cc_SeriesIssueScheduleData
							.Join(ClientData.v_cc_series_issueData,
								sis => sis.IssueID, ss => ss.IssueID, (sis, ss) => new { ss.SecuritySeriesID, sis.ScheduleID })
							.Any(sq => sq.SecuritySeriesID == sss.SecuritySeriesID && sq.ScheduleID == sss.ScheduleID),
						IsAssignedGrants = false //ClientData.OptionProposalGrantData.Any(opg => opg.ScheduleID == s.ScheduleID)
												 // TODO: Commenting this since there was no data for QA_ARRT7.  need to check if this is needed

					})
				.ToList();

			return data;
		}
	}

	public class ScheduleDetail
	{
		public string ScheduleID { get; set; } // 0
		public Guid ScheduleGUID { get; set; }  // 1
		public byte ScheduleTypeID { get; set; }    // 2
		public string ScheduleDesc { get; set; }    // 3
		public bool IsPublic { get; set; }  // 4
		public bool UsedScheduleWizard { get; set; }    // 5
		public bool IsAssigned { get; set; }    // 6
		public bool IsAssignedGrants { get; set; }  // 7

		[Transaction]
		public override string ToString()
		{
			//	Build format string
			string format = Utility.BuildFormatString(8);
			return string.Format(format,
				ScheduleID, ScheduleGUID, ScheduleTypeID, ScheduleDesc, IsPublic, UsedScheduleWizard, IsAssigned, IsAssignedGrants);
		}
	}

	public class ScheduleInfo
	{
		public string ScheduleID { get; set; } // 0
		public byte ScheduleTypeID { get; set; }    // 1
		public string ScheduleDesc { get; set; }    // 2
		public bool IsPublic { get; set; }  // 3
		public bool UsedScheduleWizard { get; set; }    // 4
		public bool IsAssigned { get; set; }    // 5
		public bool IsAssignedGrants { get; set; }  // 6

		[Transaction]
		public override string ToString()
		{
			//	Build format string
			string format = Utility.BuildFormatString(7);
			return string.Format(format,
				ScheduleID, ScheduleTypeID, ScheduleDesc, IsPublic, UsedScheduleWizard, IsAssigned, IsAssignedGrants);
		}

	}
}