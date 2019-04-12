using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.ESPP.Enums
{
    public enum ElectionContributionMethod
    {
        Dollar,
        Percentage,
        [Description("Lump Sum")]
        LumpSum,
        None
    }
}
