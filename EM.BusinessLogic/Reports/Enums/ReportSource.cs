using System.ComponentModel;

namespace EM.BusinessLogic.Reports.Enums
{
    public enum ReportSource
    {
        Other = 0,
        [Description("Standard for Report Builder")]
        Standard = 1,
        [Description("Data source for Report Builder")]
        ReportBuilder = 2,
        [Description("User Defined Report")]
        UserDefined = 3
    }
}
