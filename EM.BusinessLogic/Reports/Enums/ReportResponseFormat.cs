using System.ComponentModel;

namespace EM.BusinessLogic.Reports.Enums
{
    public enum ReportResponseFormat
    {
        [Description("Web Report (HTML)")]
        Html = 1,
        [Description("Excel File (CSV)")]
        Csv = 2,
        [Description("Tab Delimited (TXT)")]
        Txt = 3
    }
}
