using System.ComponentModel;

namespace EM.Tests.Core.Enums
{
    public enum DateRange
    {
        [Description("Monthly")]
        Monthly = 'm',

        [Description("Quartetly")]
        Quartetly = 'q',

        [Description("Yearly")]
        Yearly = 'y',

        [Description("Exect Dates")]
        ExectDates = 'e',
    }
}
