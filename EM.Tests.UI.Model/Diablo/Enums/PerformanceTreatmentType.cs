using System;
using System.ComponentModel;

namespace EM.Tests.UI.Model.Diablo.Enums
{
    [Obsolete("Use EM.BusinessLogic.Awards.Enums.PerformanceTreatmentType")]
    public enum PerformanceTreatment
    {
        [Description("Market based")]
        Market,

        [Description("Performance based")]
        Performance,
    }
}
