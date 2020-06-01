using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Documents.Envelopes
{
    public enum EnvelopeStatus
    {
        Processing = 1,
        Released,
        WaitingForOthers,
        Completed,
        Declined,
        Error,
        Voided
    }
}
