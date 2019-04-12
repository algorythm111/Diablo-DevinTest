using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.ESPP.Enums
{
    public enum ElectionSource
    {
        [Description("User Interface")]
        UserInterface,
        Upload,
        Importer,
        [Description("Roll Forward")]
        RollForward,
        [Description(" ")]
        OpenEnrollment,
        Unknown,
        [Description("Partner Integration")]
        PartnerIntegration,
        Reset,
        [Description("Undo Reset")]
        UndoReset
    }
}
