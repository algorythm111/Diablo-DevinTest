using System;
using System.Collections.Generic;
using System.Data;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.CapControls.Schedules
{
    [Serializable]
    public class ScheduleDefinition
    {
        private byte freqValue;
        public byte FreqValue
        {
            get { return freqValue; }
            set { freqValue = value; }
        }

        private byte freqID;
        public byte FreqID
        {
            get { return freqID; }
            set { freqID = value; }
        }

        private string freqName;
        public string FreqName
        {
            get { return (freqID == 0) ? "Immediately" : freqName; }
            set { freqName = value; }
        }

        private short? startMonth;
        public short? StartMonth
        {
            get { return startMonth; }
            set { startMonth = value; }
        }
        public string DisplayStartMonth
        {
            get { return ((startMonth == 0 && !IsDaily) || (startMonth == null)) ? "Immediately" : startMonth.ToString(); }
        }
        public string VestStartMonth
        {
            get { return ((endMonth == 0 && !IsDaily) || (endMonth == null)) ? "Immediately" : (endMonth + 1).ToString(); }
        }
        public string VestStartDay
        {
            get { return (DayOfMonth == null) ? "-" : (DayOfMonth + 1).ToString(); }
        }

        private short? endMonth;
        public short? EndMonth
        {
            get { return endMonth; }
            set { endMonth = value; }
        }
        public short? DayOfMonth { get; set; }
        public bool IsDaily { get { return FreqValue == 99; } }

        public string DisplayEndMonth
        {
            get
            {
                string rVal = endMonth.ToString();

                if (instantVest)
                    rVal = "Immediately";

                if (onGoing)
                    rVal = "Non-expiring";

                if (expires)
                    rVal = endMonth.ToString() + " (Expiring)";

                return rVal;
            }
        }
        public string DisplayEndDate
        {
            get
            {
                string rVal = Convert.ToDateTime(endDate).ToShortDateString();

                if (instantVest)
                    rVal = "Immediately";

                if (onGoing)
                    rVal = "Non-expiring";

                if (expires)
                    rVal = Convert.ToDateTime(endDate).ToShortDateString() + " (Expiring)";

                return rVal;
            }
        }

        private decimal inputVar;
        public decimal InputVar
        {
            get { return inputVar; }
            set { inputVar = value; }
        }

        private decimal cumulative;
        public decimal Cumulative
        {
            get { return cumulative; }
            set { cumulative = value; }
        }

        private short totalMonths;
        public short TotalMonths
        {
            get { return totalMonths; }
            set { totalMonths = value; }
        }

        private bool instantVest;
        public bool InstantVest
        {
            get { return instantVest; }
            set { instantVest = value; }
        }

        private bool onGoing;
        public bool OnGoing
        {
            get { return onGoing; }
            set { onGoing = value; }
        }

        private bool expires;
        public bool Expires
        {
            get { return expires; }
            set { expires = value; }
        }

        private DateTime vestDate;
        public DateTime VestDate
        {
            get { return vestDate; }
            set { vestDate = value; }
        }

        public string VestDateDisplay
        {
            get { return vestDate.ToShortDateString(); }
        }

        private decimal vestUnits;
        public decimal VestUnits
        {
            get { return vestUnits; }
            set { vestUnits = value; }
        }

        private decimal vestCumUnits;
        public decimal VestCumUnits
        {
            get { return vestCumUnits; }
            set { vestCumUnits = value; }
        }

        private bool isEnteredAsYears;
        public bool IsEnteredAsYears
        {
            get { return isEnteredAsYears; }
            set { isEnteredAsYears = value; }
        }

        private DateTime? startDate;
        public DateTime? StartDate
        {
            get { return startDate; }
            set { startDate = value; }
        }
        private DateTime? endDate;
        public DateTime? EndDate
        {
            get { return endDate; }
            set { endDate = value; }
        }

        public ScheduleDefinition()
        {
        }

        [Trace]
        private byte GetFrequencyId()
        {
            if (freqID == 0)
            {
                freqID = freqValue;

                // Get the frequencyID for the current frequencyValue
                // FrequencyID will be 0 if it's date based, vests immediately, or vests over a specific period of time (e.g., after 3 months)
                // FrequencyID will be > 0 if it vests over time
                if (freqValue != 0)
                {
                    DataTable dt = (DataTable)System.Web.HttpContext.Current.Application["Frequency"];
                    DataRow row = dt.Rows.Find(freqValue);
                    freqID = (byte)row["FrequencyID"];
                }
            }
            return freqID;
        }

        [Transaction]
        public static DataTable GetBulkCopyTable(List<ScheduleDefinition> definitions)
        {
            DataTable table = new DataTable();
            table.Columns.Add(new DataColumn("ordinal", Type.GetType("System.Int16")));
            table.Columns.Add(new DataColumn("startMonth", Type.GetType("System.Int16")));
            table.Columns.Add(new DataColumn("startDate", Type.GetType("System.DateTime")));
            table.Columns.Add(new DataColumn("endMonth", Type.GetType("System.Int16")));
            table.Columns.Add(new DataColumn("endDate", Type.GetType("System.DateTime")));
            table.Columns.Add(new DataColumn("inputVariable", Type.GetType("System.Decimal")));
            table.Columns.Add(new DataColumn("frequencyId", Type.GetType("System.Int16")));
            table.Columns.Add(new DataColumn("isInstantlyVesting", Type.GetType("System.Boolean")));
            table.Columns.Add(new DataColumn("isExpiring", Type.GetType("System.Boolean")));
            table.Columns.Add(new DataColumn("isOngoing", Type.GetType("System.Boolean")));
            table.Columns.Add(new DataColumn("enteredAsYears", Type.GetType("System.Boolean")));
            table.Columns.Add(new DataColumn("totalMonths", Type.GetType("System.Int16")));
            table.Columns.Add(new DataColumn("dayOfMonth", Type.GetType("System.Int16")));

            int ordinal = 1;
            DataRow row = null;
            definitions.ForEach(d =>
            {
                row = table.NewRow();

                row["ordinal"] = ordinal++;
                if (!d.StartDate.HasValue)
                    row["startMonth"] = d.StartMonth;

                if (!d.EndDate.HasValue && !d.StartDate.HasValue)
                    row["endMonth"] = d.EndMonth;

                row["inputVariable"] = d.InputVar;
                row["frequencyID"] = d.GetFrequencyId();
                row["isInstantlyVesting"] = d.InstantVest;
                row["isExpiring"] = d.Expires;
                row["isOngoing"] = d.OnGoing;
                row["enteredAsYears"] = d.IsEnteredAsYears;
                row["totalMonths"] = d.TotalMonths;

                if (d.DayOfMonth.HasValue)
                    row["dayOfMonth"] = d.DayOfMonth;

                if (d.StartDate.HasValue)
                    row["startDate"] = d.StartDate;

                if (d.EndDate.HasValue)
                    row["endDate"] = d.EndDate;

                table.Rows.Add(row);
            });

            return table;
        }

        [Transaction]
        public void Save(int curScheduleID, int curDefID, int curClientID, int capTableVersionId)
        {
            DataAccess da = new DataAccess();
            Dictionary<string, object> paramList = new Dictionary<string, object>();

            // Look up the frequencyID using the FrequencyValue
            freqID = GetFrequencyId();

            paramList.Add("@nClientID", curClientID);
            paramList.Add("@nScheduleID", curScheduleID);
            paramList.Add("@nOrdinal", curDefID);

            if (startDate == null)
                paramList.Add("@nStartMonth", startMonth);

            if ((endDate == null) && (startDate == null))
                paramList.Add("@nEndMonth", endMonth);

            paramList.Add("@nInputVariable", inputVar);
            paramList.Add("@nFrequencyID", freqID);
            paramList.Add("@bIsInstantlyVesting", instantVest);
            paramList.Add("@bIsExpiring", expires);
            paramList.Add("@bIsOngoing", onGoing);
            paramList.Add("@bEnteredAsYears", isEnteredAsYears);
            paramList.Add("@nTotalMonths", totalMonths);

            if (DayOfMonth != null)
                paramList.Add("@nDayOfMonth", DayOfMonth);

            if (startDate != null)
                paramList.Add("@dtStartDate", startDate);

            if (endDate != null)
                paramList.Add("@dtEndDate", endDate);

            paramList.Add("@capTableVersionId", capTableVersionId);

            da.ExecuteQuery("spEditScheduleDefinition", paramList, false);
        }
    }
}
