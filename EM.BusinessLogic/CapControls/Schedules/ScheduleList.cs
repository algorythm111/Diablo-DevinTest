using System;
using System.Collections.Generic;
using EM.BusinessLogic.CapControls.Enum;
using EM.BusinessLogic.CapControls.ClientData;
using EM.BusinessLogic.CapControls.DataProcedures;
using EM.BusinessLogic.CapControls.Common;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.CapControls.Schedules
{
    [Serializable]
    public class ScheduleList
    {
        [Transaction]
        public static ScheduleTypes GetScheduleType(SecurityIssueTypes issueType)
        {
            ScheduleTypes scheduleType;

            switch (issueType)
            {
                case SecurityIssueTypes.Common:
                case SecurityIssueTypes.CommonUnits:
                    scheduleType = ScheduleTypes.Common;
                    break;
                case SecurityIssueTypes.RestrictedStock:
                case SecurityIssueTypes.RestrictedUnits:
                    scheduleType = ScheduleTypes.Restriction;
                    break;
                case SecurityIssueTypes.StockAppreciationRight:
                    scheduleType = ScheduleTypes.StockAppreciationRight;
                    break;
                case SecurityIssueTypes.Warrant:
                    scheduleType = ScheduleTypes.Warrant;
                    break;
                case SecurityIssueTypes.OptionPlan:
                    scheduleType = ScheduleTypes.OptionPlan;
                    break;
                default:
                    scheduleType = 0;
                    break;
            }
            return scheduleType;
        }

        #region Properties
        List<Schedule> displaySchedules;

        public List<Schedule> DisplaySchedules
        {
            get
            {
                displaySchedules.Clear();

                for (int i = 0; i < schedules.Count; i++)
                {
                    if (!schedules[i].MarkForDelete)
                    {
                        displaySchedules.Add(schedules[i]);
                    }
                }
                return displaySchedules;
            }
            set { displaySchedules = value; }
        }

        List<Schedule> schedules;

        public List<Schedule> Schedules
        {
            get { return schedules; }
            set { schedules = value; }
        }
        #endregion

        public ScheduleList()
        {
            schedules = new List<Schedule>();
            displaySchedules = new List<Schedule>();
        }

        [Transaction]
        public void Add(Schedule curSchedule, int internalID)
        {
            if (internalID != -1)
            {
                schedules[internalID] = curSchedule;
                curSchedule.InternalID = internalID;
            }
            else
            {
                schedules.Add(curSchedule);
                curSchedule.InternalID = schedules.Count - 1;
            }
        }

        /*
        [Transaction]
        public void Save(SecuritySeriesInformation curSeries, bool isOverrideCreate, bool isSaveAsNew, Dictionary<int, int> scheduleIDChanges, int capTableVersionId)
        {
            for (int i = 0; i < schedules.Count; i++)
            {
                // Delete existing schedules that have been marked for delete
                if (!isOverrideCreate)
                    if ((schedules[i].MarkForDelete) && (schedules[i].ScheduleID > 0))
                        schedules[i].Delete(curSeries.ClientID, curSeries.SecuritySeriesID, null, capTableVersionId);

                // Save not marked for delete
                if (!schedules[i].MarkForDelete)
                    schedules[i].Save(curSeries.ClientID, curSeries.SecuritySeriesID, isOverrideCreate, isSaveAsNew, scheduleIDChanges, capTableVersionId);
            }
        }
        */
        
        [Transaction]
        public void ClearAssign()
        {
            for (int i = 0; i < schedules.Count; i++)
            {
                schedules[i].IsAssigned = false;
                schedules[i].isAssignedGrants = false;
            }
        }

        [Transaction]
        public void Load(int curClientID, int capTableVersionId, AllClientData clientData = null)
        {
            Load(curClientID, null, capTableVersionId, clientData);
        }

        [Transaction]
        public void Load(int curClientID, string curSecID, int capTableVersionId, AllClientData clientData = null)
        {
            if (clientData == null)
                clientData = new AllClientData(curClientID, capTableVersionId);
            clientData.PullData(this.GetType());
            int i = 0;
            new ScheduleProcData(curClientID, clientData, capTableVersionId)
                .spGetSchedule(curSecID).ForEach(schedItem =>
                {
                    Schedule newSchedule = new Schedule();
                    newSchedule.ScheduleName = schedItem.ScheduleDesc ?? "";
                    newSchedule.ScheduleID = schedItem.ScheduleID;
                    newSchedule.ScheduleTypeID = (ScheduleTypes)schedItem.ScheduleTypeID;
                    newSchedule.UsedWiz = schedItem.UsedScheduleWizard;
                    newSchedule.InternalID = i++;
                    newSchedule.IsAssigned = schedItem.IsAssigned;
                    newSchedule.isAssignedGrants = schedItem.IsAssignedGrants;
                    newSchedule.Load(curClientID, capTableVersionId, clientData);
                    schedules.Add(newSchedule);
                });
        }

        [Transaction]
        public void MarkForDelete(int internalID)
        {
            schedules[internalID].MarkForDelete = true;
        }

        [Transaction]
        public List<Schedule> GetDisplaySchedules(ScheduleTypes? scheduleTypeID)
        {
            displaySchedules.Clear();
            for (int i = 0; i < schedules.Count; i++)
            {
                if ((!schedules[i].MarkForDelete) && (!schedules[i].UsedWiz))
                {
                    if (scheduleTypeID == null || schedules[i].ScheduleTypeID == scheduleTypeID)
                        displaySchedules.Add(schedules[i]);
                }
            }

            return displaySchedules;
        }

        [Transaction]
        public Schedule FindScheduleByScheduleID(string scheduleID)
        {
            Schedule s = null;

            for (int i = 0; i < schedules.Count; i++)
            {
                if ((!schedules[i].MarkForDelete) && (schedules[i].ScheduleID == scheduleID))
                {
                    s = schedules[i];
                    break;
                }
            }
            return s;
        }

        [Transaction]
        public Schedule FindScheduleByScheduleType(ScheduleTypes curType)
        {
            Schedule s = null;

            for (int i = 0; i < schedules.Count; i++)
            {
                if ((!schedules[i].MarkForDelete) && (schedules[i].ScheduleTypeID == curType) && !schedules[i].MarkOverrideAsIgnore)
                {
                    s = schedules[i];
                    break;
                }
            }
            return s;
        }
    }
}
