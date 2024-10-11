using System;
using System.Collections.Generic;
using EM.BusinessLogic.CapControls.Schedules;
using EM.BusinessLogic.CapControls.ClientData;
using EM.BusinessLogic.CapControls.Enum;
using NewRelic.Api.Agent;
using EM.BusinessLogic.CapControls.DataProcedures;

namespace EM.BusinessLogic.CapControls.Common
{ 
    public class DebtScheduleItem
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal InterestRate { get; set; }

        public DebtScheduleItem(DateTime startDate, DateTime endDate, decimal interestRate)
        {
            StartDate = startDate;
            EndDate = endDate;
            InterestRate = interestRate;
        }
    }
    public class DebtScheduleList
    {
        public List<DebtScheduleItem> DebtSchedule { get; set; }

        public DebtScheduleList()
        {
            DebtSchedule = new List<DebtScheduleItem>();
        }

        [Transaction]
        public void LoadSchedule(int clientID, string securitySeriesID, int capTableVersionId, DateTime? comDate, ScheduleTypes sType, DateTime? closeDate, ScheduleList tSL = null, AllClientData clientData = null)
        {
            ScheduleList sl;

            if (tSL != null)
                sl = tSL;
            else
            {
                sl = new ScheduleList();
                sl.Load(clientID, securitySeriesID, capTableVersionId, clientData);
            }

            Schedule s = sl.FindScheduleByScheduleType(sType);

            foreach (ScheduleDefinition sd in s.CurSchedule)
            {
                DateTime startDate;
                DateTime endDate = DateTime.Now;
                if (sd.StartDate != null)
                {
                    startDate = (DateTime)sd.StartDate;

                    if (sd.OnGoing)
                    {
                        if (closeDate != null)
                            endDate = (DateTime)closeDate;
                    }
                    else
                        endDate = (DateTime)sd.EndDate;
                }
                else
                {
                    if (comDate != null)
                    {
                        startDate = (DateTime)comDate;
                    }
                    else 
                    { 
                        startDate = DateTime.MinValue;
                    }
                    if (sd.StartMonth > 1)
                        startDate = DebtSchedule[DebtSchedule.Count - 1].EndDate.AddDays(1);

                    if (comDate != null)
                    {
                        if (sd.OnGoing)
                        {
                            if (closeDate != null)
                                endDate = (DateTime)closeDate;
                        }
                        else
                            endDate = ((DateTime)comDate).AddMonths((int)sd.EndMonth).AddDays(-1);
                    }
                }

                DebtSchedule.Add(new DebtScheduleItem(startDate, endDate, sd.InputVar));
            }
        }

        [Transaction]
        public void AddItem(DateTime startDate, DateTime endDate, decimal intRate)
        {
            DebtSchedule.Add(new DebtScheduleItem(startDate, endDate, intRate));
        }

        [Transaction]
        public decimal GetInterestRate(DateTime curDate, int period, short freqMonthAdd, short freqPeriodPerYear, bool inRemain, DebtFreqency freq, DebtDaysYears dayYears)
        {
            decimal ir = 0;
            decimal pir = 0;

            //Get previous period date
            DateTime prevPeriodDate;

            if (period > 0)
                prevPeriodDate = (freq == DebtFreqency.Daily) ? DebtSchedule[0].StartDate.AddDays((period - 1) * freqMonthAdd) : DebtSchedule[0].StartDate.AddMonths((period - 1) * freqMonthAdd);
            else
                prevPeriodDate = curDate;

            // Subtract a day (per Danny) to get
            // the correct interest period
            curDate = curDate.AddDays(-1);

            DateTime ppDirDate = DateTime.Now;
            foreach (DebtScheduleItem di in DebtSchedule)
            {
                if (prevPeriodDate >= di.StartDate && prevPeriodDate <= di.EndDate)
                {
                    pir = di.InterestRate;
                    ppDirDate = di.EndDate;
                    ir = pir;
                }

                if (curDate >= di.StartDate && curDate <= di.EndDate)
                {
                    ir = di.InterestRate;

                    if (!inRemain)
                    {
                        if ((pir != ir) && (prevPeriodDate != curDate) && ((curDate != di.StartDate) && (curDate != di.EndDate)))
                        {
                            // Add a day (per Danny) to get
                            // the correct days between a period
                            curDate = curDate.AddDays(1);

                            // found partial period so adjust ir
                            decimal daysBetweenA = Math.Abs(CapHelper.GetDaysBetween(prevPeriodDate, ppDirDate));
                            decimal daysBetweenB = Math.Abs(CapHelper.GetDaysBetween(di.StartDate, curDate));

                            ir = (((daysBetweenA / (decimal)((dayYears == DebtDaysYears.Y365) ? 365 : 360)) * pir) + ((daysBetweenB / 365) * ir)) * freqPeriodPerYear;
                        }
                    }
                    break;
                }
            }

            return ir;
        }
    }
}
