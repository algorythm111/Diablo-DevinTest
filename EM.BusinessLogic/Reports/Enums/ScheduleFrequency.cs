using System.ComponentModel;

namespace EM.BusinessLogic.Reports.Enums
{
    public enum ScheduleFrequency
    {
        Daily,
        Weekly,
        Monthly,
        [Description("Fiscal Monthly")]
        FiscalMonthly,
        [Description("Fiscal Quarterly")]
        FiscalQuarterly,
        [Description("Calendar Quarterly")]
        CalendarQuarterly
    }
}
