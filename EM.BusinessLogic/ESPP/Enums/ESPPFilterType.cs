using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.ESPP.Enums
{
    public enum ESPPFilterType
    {
        [Description("BAML ESPP Enrollments")]
        Standard,
        [Description("BAML ESPP Enrollment1")]
        TypeOne,
        [Description("BAML ESPP Enrollment2")]
        TypeTwo
    }
}
