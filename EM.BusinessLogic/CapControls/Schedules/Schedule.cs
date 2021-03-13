using System;
using System.Linq;
using System.Collections.Generic;
using System.Data;
using EM.BusinessLogic.CapControls.ClientData;
using System.Collections.ObjectModel;
using EM.BusinessLogic.CapControls.Enum;
using NewRelic.Api.Agent;
using EM.BusinessLogic.CapControls.DataProcedures;

namespace EM.BusinessLogic.CapControls.Schedules
{
	[Serializable]
	public class Schedule
	{
		#region Properties
		private bool vestsEqual;

		public bool VestsEqual
		{
			get { return vestsEqual; }
			set { vestsEqual = value; }
		}

		private bool markForDelete;

		public bool MarkForDelete
		{
			get { return markForDelete; }
			set { markForDelete = value; }
		}

		private decimal totalInputVar;

		public decimal TotalInputVar
		{
			get { return totalInputVar; }
			set { totalInputVar = value; }
		}

		private string scheduleID;

		public string ScheduleID
		{
			get { return scheduleID; }
			set { scheduleID = value; }
		}

		public Guid? ScheduleGUID { get; set; }

		private int internalID;

		public int InternalID
		{
			get { return internalID; }
			set { internalID = value; }
		}

		private ScheduleTypes scheduleTypeID;

		public ScheduleTypes ScheduleTypeID
		{
			get { return scheduleTypeID; }
			set { scheduleTypeID = value; }
		}
		private string scheduleName;

		public string ScheduleName
		{
			get { return scheduleName; }
			set { scheduleName = value; }
		}

		public string ExternalKey { get; set; }

		List<ScheduleDefinition> schedule;
		public ReadOnlyCollection<ScheduleDefinition> Schedules { get { return new ReadOnlyCollection<ScheduleDefinition>(schedule); } }

		public List<ScheduleDefinition> CurSchedule
		{
			get { return schedule; }
			set { schedule = value; }
		}
		private bool usedWiz;

		public bool UsedWiz
		{
			get { return usedWiz; }
			set { usedWiz = value; }
		}
		private bool isPublic;

		public bool IsPublic
		{
			get { return isPublic; }
			set { isPublic = value; }
		}
		private bool isAssigned;
		public bool isAssignedGrants { get; set; }

		public bool IsAssigned
		{
			get { return isAssigned; }
			set { isAssigned = value; }
		}

		public bool DateBased
		{
			get { return IsDateBased(); }
		}

		// This property stores the ID of the schedule which this schedule was inherited
		// from. For example, an overwritten series would have this property set to
		// the ID of the schedule which this schedule object was inherited from.
		// This property isn't read from or written to the database by the Schedule class. It's set
		// by the ScheduleOverrideMap object. That object is responsible for writting this property
		// to the database when the object is saved.
		public string OrgScheduleID { get; set; }

		// This property isn't read from or written to the database by the Schedule class. It's set
		// by the ScheduleOverrideMap object. That object is responsible for writting this property
		// to the database when the object is saved.
		public bool MarkOverrideAsIgnore { get; set; }

		#endregion

		public Schedule()
		{
			schedule = new List<ScheduleDefinition>();
			isPublic = true;
		}

		[Transaction]
		public void Clear()
		{
			schedule.Clear();
		}

		[Transaction]
		public void AddRow(short startMonth, short endMonth, decimal inputVar, short totalMonths, byte freqValue, string freqName, bool instantVest, bool onGoing, bool expires, bool asYears, DateTime? curStartDate, DateTime? curEndDate)
		{
			ScheduleDefinition row = new ScheduleDefinition();

			row.StartMonth = startMonth;
			row.EndMonth = endMonth;
			row.InputVar = inputVar;
			row.TotalMonths = totalMonths;
			row.FreqValue = freqValue;
			row.FreqName = freqName;
			row.InstantVest = instantVest;
			row.OnGoing = onGoing;
			row.Expires = expires;
			row.IsEnteredAsYears = asYears;
			if (curStartDate != null)
				row.StartDate = Convert.ToDateTime(curStartDate);
			if (curEndDate != null)
				row.EndDate = Convert.ToDateTime(curEndDate);

			if (instantVest)
			{
				if ((schedule.Count > 0) && (schedule[0].InstantVest))
					schedule.RemoveAt(0);

				schedule.Insert(0, row);
			}
			else
			{
				if ((onGoing) || (expires))
				{
					if (schedule.Count > 0)
						if ((schedule[schedule.Count - 1].OnGoing) || (schedule[schedule.Count - 1].Expires))
							schedule.RemoveAt(schedule.Count - 1);

					schedule.Add(row);
				}
				else
				{
					if (schedule.Count > 0)
						if ((schedule[schedule.Count - 1].OnGoing) || (schedule[schedule.Count - 1].Expires))
							schedule.Insert(schedule.Count - 1, row);
						else
							schedule.Add(row);
					else
						schedule.Add(row);
				}
			}


			CalculateDays();
			CalculateMonths();
		}

		[Transaction]
		public void CalculateDays()
		{
			// The first record starts vesting on the start of the second day of the month
			short currentDayOfMonth = 1;

			for (int i = 0; i < schedule.Count; i++)
			{
				// We only set DayOfMonth for Daily records
				if (schedule[i].IsDaily)
				{
					schedule[i].DayOfMonth = currentDayOfMonth;

					// Advance the day
					currentDayOfMonth++;

					// Reset to the start of the next month. This record vests on the 1st day of the month.
					if (currentDayOfMonth == 30)
					{
						currentDayOfMonth = 0;
					}
				}
				// Reset the counter if this is a non-daily schedule row
				else if (currentDayOfMonth != 1)
				{
					currentDayOfMonth = 1;
				}
			}
		}

		[Transaction]
		public void CalculateMonths()
		{
			totalInputVar = 0;
			short curStartMonth = 0;

			for (int i = 0; i < schedule.Count; i++)
			{
				// Don't advance the number of months for daily rows
				if (!schedule[i].IsDaily && curStartMonth == 0)
					curStartMonth++;

				if (!schedule[i].InstantVest)
				{
					schedule[i].StartMonth = curStartMonth;

					// Don't advance the number of months for daily rows
					if (!schedule[i].IsDaily)
					{
						curStartMonth += schedule[i].TotalMonths;
						curStartMonth--;
					}

					if (schedule[i].OnGoing)
						schedule[i].EndMonth = 0;
					else
						schedule[i].EndMonth = curStartMonth;

					// Advance the month number if this record is for the last day of the month
					if (schedule[i].IsDaily)
					{
						curStartMonth += (short)((schedule[i].DayOfMonth == 29) ? 1 : 0);
					}
					else
					{
						curStartMonth++;
					}
				}

				totalInputVar += schedule[i].InputVar;
				schedule[i].Cumulative = totalInputVar;
			}
		}

		[Transaction]
		public void CalculateVesting(DateTime issueDate, decimal units, bool trueUp)
		{
			DateTime dtCurDate;
			dtCurDate = issueDate;
			Decimal cumUnits = 0;
			Decimal tmpCumUnits = 0;

			int rndUnits = 0;

			for (int i = 0; i < schedule.Count; i++)
			{
				if (schedule[i].InstantVest)
					schedule[i].VestDate = dtCurDate;
				else
				{
					if (schedule[i].StartDate != null)
						schedule[i].VestDate = Convert.ToDateTime(schedule[i].EndDate);
					else
					{
						int days = (schedule[i].DayOfMonth != null) ? (int)schedule[i].DayOfMonth : 0;
						schedule[i].VestDate = dtCurDate.AddMonths((int)schedule[i].EndMonth).AddDays(days);
					}
				}

				schedule[i].VestUnits = units * schedule[i].InputVar;

				if (trueUp)
				{
					tmpCumUnits += schedule[i].VestUnits;
					rndUnits += (int)Math.Round(schedule[i].VestUnits, 0, MidpointRounding.AwayFromZero);

					cumUnits += schedule[i].VestUnits;
					if ((int)Math.Round(tmpCumUnits, 0, MidpointRounding.AwayFromZero) != rndUnits)
					{
						//Adjust previous vestunits;
						schedule[i].VestUnits = Convert.ToInt32(Math.Round(schedule[i].VestUnits, 0, MidpointRounding.AwayFromZero)) - (rndUnits - (int)(Math.Round(tmpCumUnits, 0, MidpointRounding.AwayFromZero)));
						rndUnits = rndUnits - (rndUnits - (int)(Math.Round(tmpCumUnits, 0, MidpointRounding.AwayFromZero)));
					}
					else
						schedule[i].VestUnits = Math.Round(schedule[i].VestUnits);

					schedule[i].VestCumUnits = Math.Round(cumUnits, 0, MidpointRounding.AwayFromZero);
				}
				else
				{
					cumUnits += schedule[i].VestUnits;
					schedule[i].VestCumUnits = cumUnits;
				}
			}
		}

		[Trace]
		private Dictionary<string, object> GetSaveParameters(int curClientID, int curSecuritySeriesID, bool isOverrideCreate, bool isSaveAsNew, int capTableVersionId)
		{
			Dictionary<string, object> paramList = new Dictionary<string, object>();

			// Go ahead and set this here so it will be available to us later.
			// I believe we use this value when creating the ScheduleOverrideMap record
			// (we need to know both the before and after schedule IDs to create the record)
			if (isOverrideCreate && !isSaveAsNew && !string.IsNullOrEmpty( scheduleID ))
			{
				OrgScheduleID = scheduleID;
			}

			paramList.Add("@nClientID", curClientID);
			paramList.Add("@nSecuritySeriesID", curSecuritySeriesID);

			if (!isOverrideCreate)
				if (!string.IsNullOrEmpty(scheduleID))
					paramList.Add("@nScheduleID", scheduleID);

			paramList.Add("@nScheduleTypeID", scheduleTypeID);
			paramList.Add("@sScheduleDesc", scheduleName);
			paramList.Add("@bIsPublic", isPublic);
			paramList.Add("@bUsedScheduleWizard", usedWiz);
			paramList.Add("@sExternalKey", ExternalKey);
			paramList.Add("@nPreviousScheduleID", scheduleID);
			paramList.Add("@capTableVersionId", capTableVersionId);

			return paramList;
		}

		/*
		[Transaction]
		public int Save(int curClientID, int curSecuritySeriesID, bool isOverrideCreate, bool isSaveAsNew, Dictionary<int, int> scheduleIDChanges, int capTableVersionId)
		{
			DataAccess dt = new DataAccess();

			string prevScheduleID = scheduleID;

			Dictionary<string, object> paramList = GetSaveParameters(curClientID, curSecuritySeriesID, isOverrideCreate, isSaveAsNew, capTableVersionId);
			scheduleID = dt.ExecuteQuery("spEditSchedules", paramList, true);

			paramList.Clear();

			// Track the before and after ID values
			if (scheduleIDChanges != null && scheduleID != prevScheduleID)
			{
				scheduleIDChanges.Add(prevScheduleID, scheduleID); // Key is <previous schedule ID>, value is <new schedule ID>
			}

			paramList.Add("@nClientID", curClientID);
			paramList.Add("@nScheduleID", scheduleID);
			paramList.Add("@capTableVersionId", capTableVersionId);

			dt.ExecuteQuery("spDeleteScheduleDefinition", paramList, false);

			for (int i = 0; i < schedule.Count; i++)
			{
				schedule[i].Save(ScheduleID, i + 1, curClientID, capTableVersionId);
			}

			return scheduleID;
		}
		*/
		/*
		[Transaction]
		public int SaveBulk(int curClientID, int curSecuritySeriesID, bool isOverrideCreate, bool isSaveAsNew, Dictionary<int, int> scheduleIDChanges)
		{
			int prevScheduleID = scheduleID;

			var paramList = GetSaveParameters(curClientID, curSecuritySeriesID, isOverrideCreate, isSaveAsNew, 0);
			//var paramList = GetSaveParameters(curClientID, curSecuritySeriesID, isOverrideCreate, isSaveAsNew, CapTableVersion.DefaultVersion);

			int newScheduleId = 0;
			paramList.Add("@nReturnScheduleID", newScheduleId);
			var outputParams = new Dictionary<string, object> { { "@nReturnScheduleID", newScheduleId } };
			var definitionTable = ScheduleDefinition.GetBulkCopyTable(schedule);
			(new DataAccess()).BulkCopyData(definitionTable, "ScheduleDefinitionsTemp", true, null, "spEditScheduleBatch", paramList, outputParams);

			scheduleID = (int)outputParams["@nReturnScheduleID"];

			// Track the before and after ID values
			if (scheduleIDChanges != null && scheduleID != prevScheduleID)
			{
				scheduleIDChanges.Add(prevScheduleID, scheduleID); // Key is <previous schedule ID>, value is <new schedule ID>
			}

			return scheduleID;
		}
		*/

		[Transaction]
		public void Load(int curClientID, int capTableVersionId, AllClientData clientData = null)
		{

			string schedIdParam = null;
			Guid? schedGuidParam = null;

			if (!string.IsNullOrEmpty(scheduleID))
				schedIdParam = scheduleID;
			else if (ScheduleGUID != null)
				schedGuidParam = ScheduleGUID;

			if (clientData == null)
				clientData = new AllClientData(curClientID, capTableVersionId);

			clientData.PullData(this.GetType());

			var dataDetail = new DataProcedures.ScheduleProcData(curClientID, clientData, capTableVersionId).spGetScheduleDetail(schedIdParam, schedGuidParam).FirstOrDefault();
			if (dataDetail != null)
			{
				scheduleID = dataDetail.ScheduleID;
				ScheduleGUID = dataDetail.ScheduleGUID;
				scheduleTypeID = (ScheduleTypes)dataDetail.ScheduleTypeID;
				scheduleName = dataDetail.ScheduleDesc ?? "";
				isPublic = dataDetail.IsPublic;
				usedWiz = dataDetail.UsedScheduleWizard;
				isAssigned = dataDetail.IsAssigned;
				isAssignedGrants = dataDetail.IsAssignedGrants;
			}

			clientData.v_cc_ScheduleDefinitionData.Where(d => d.ScheduleID == scheduleID).OrderBy(d => d.Ordinal).ToList()
				.ForEach(defItem =>
				{
					ScheduleDefinition sd = new ScheduleDefinition();
					sd.StartMonth = defItem.StartMonth;
					sd.StartDate = defItem.StartDate;
					sd.EndMonth = defItem.EndMonth;
					sd.EndDate = defItem.EndDate;

					sd.InputVar = defItem.InputVariable;
					sd.FreqID = defItem.FrequencyID ?? 0;
					sd.InstantVest = defItem.IsInstantlyVesting ?? false;
					sd.OnGoing = defItem.IsOngoing ?? false;
					sd.Expires = defItem.IsExpiring ?? false;
					sd.IsEnteredAsYears = defItem.EnteredAsYears ?? false;
					sd.TotalMonths = defItem.TotalMonths;

					sd.DayOfMonth = defItem.DayOfMonth;

					schedule.Add(sd);
				});
		}
		
		[Transaction]
		public void Delete(int curClientID, int curSecuritySeriesID, int? curIssueID, int capTableVersionId)
		{
			DataAccess dt = new DataAccess();
			Dictionary<string, object> paramList = new Dictionary<string, object>();

			paramList.Add("@nClientID", curClientID);
			paramList.Add("@nSecuritySeriesID", curSecuritySeriesID);
			paramList.Add("@nScheduleID", scheduleID);
			paramList.Add("@capTableVersionId", capTableVersionId);

			if (curIssueID != null)
				paramList.Add("@nIssueID", curIssueID);

			dt.ExecuteQuery("spDeleteSchedule", paramList, false);
		}
		// Used by the Covertible Debt Schedule Grid to determine
		// if the custom schedule is Term (Months) based or Date based
		[Transaction]
		public bool IsDateBased()
		{
			bool isDateBased = false;

			if (CurSchedule.Count > 0)
			{
				isDateBased = (CurSchedule[0].StartDate != null);
			}

			return isDateBased;
		}
	}
}

