using System.ComponentModel;

namespace EM.Tests.Core.Enums
{
    public enum DateRange
    {
        [Description("Monthly")]
        Monthly = 'm',

        [Description("Quarterly")]
        Quarterly = 'q',

        [Description("Yearly")]
        Yearly = 'y',

        [Description("Exact Dates")]
        ExactDates = 'e',
    }
}
